using System.Net.Mail;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Services;

public class ChildService : IChildService
{
    private readonly IChildRepository _children;
    private readonly IIdentityService _identityService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public ChildService(
        IChildRepository children,
        IIdentityService identityService,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _children = children;
        _identityService = identityService;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    // #8 Add child
    public async Task<ChildDto> CreateChildAsync(CreateChildDto dto, CancellationToken cancellationToken = default)
    {
        var parentId = GetCurrentParentId();

        ValidateNameAndBirthDate(dto.Name, dto.BirthDate);

        var email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        if (email is not null && !IsValidEmail(email))
            throw new DomainValidationException("Please provide a valid email address for the child.");

        var username = string.IsNullOrWhiteSpace(dto.Username) ? email : dto.Username.Trim();
        if (string.IsNullOrWhiteSpace(username))
            throw new DomainValidationException("Username or email is required.");

        var gender = dto.Gender?.Trim().ToLowerInvariant();
        if (gender is not ("male" or "female"))
            throw new DomainValidationException("Gender must be 'male' or 'female'.");

        if (!IsValidChildSecret(dto.Pin))
            throw new DomainValidationException("Password/PIN must be between 4 and 50 characters with no spaces.");

        var parentExists = await _children.ParentExistsAsync(parentId, cancellationToken);
        if (!parentExists)
            throw new KeyNotFoundException("Parent not found.");

        if (email is not null && await _identityService.FindByEmailAsync(email, cancellationToken) is not null)
            throw new ConflictException("Email is already taken.");

        if (await _identityService.FindByNameAsync(username, cancellationToken) is not null)
            throw new ConflictException("Username is already taken.");

        var child = new Child
        {
            UserName = username,
            Email = email,
            FullName = dto.Name.Trim(),
            BirthDate = dto.BirthDate,
            Gender = gender,
            LearningDifficulty = dto.LearningDifficulty,
            ParentId = parentId,
            IsActive = true
        };

        // Hash the child's password/PIN directly so parents can choose either a 4+ digit PIN or a full password.
        child.PasswordHash = _identityService.HashPassword(child, dto.Pin);

        await _identityService.CreateUserWithRoleAsync(child, password: null, "Child", cancellationToken);

        return ToDto(child);
    }

    // #9 List my children
    public async Task<List<ChildDto>> GetMyChildrenAsync(CancellationToken cancellationToken = default)
    {
        var parentId = GetCurrentParentId();

        var children = await _children.GetActiveByParentAsync(parentId, cancellationToken);

        return children.Select(ToDto).ToList();
    }

    public async Task<List<ChildDto>> GetManagedChildrenAsync(string specialistId, CancellationToken cancellationToken = default)
    {
        var children = await _children.GetManagedBySpecialistAsync(specialistId, cancellationToken);
        return children.Select(ToDto).ToList();
    }

    // #10 Child details
    public async Task<ChildDto> GetChildAsync(string id, CancellationToken cancellationToken = default)
    {
        var parentId = GetCurrentParentId();

        var child = await _children.GetActiveOwnedByIdReadOnlyAsync(id, parentId, cancellationToken)
            ?? throw new KeyNotFoundException("Child not found.");

        return ToDto(child);
    }

    // #11 Update child
    public async Task<ChildDto> UpdateChildAsync(string id, UpdateChildDto dto, CancellationToken cancellationToken = default)
    {
        var parentId = GetCurrentParentId();

        ValidateNameAndBirthDate(dto.Name, dto.BirthDate);

        if (dto.Avatar is { Length: > 255 })
            throw new ArgumentException("Avatar must be at most 255 characters.");

        var child = await GetOwnedChildAsync(id, parentId, cancellationToken);

        child.FullName = dto.Name.Trim();
        child.BirthDate = dto.BirthDate;
        child.LearningDifficulty = dto.LearningDifficulty;
        child.Avatar = dto.Avatar;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(child);
    }

    // #12 Deactivate child (soft delete)
    public async Task DeactivateChildAsync(string id, CancellationToken cancellationToken = default)
    {
        var parentId = GetCurrentParentId();

        var child = await GetOwnedChildAsync(id, parentId, cancellationToken);

        child.Disable();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // #13 Reset child PIN
    public async Task ResetPinAsync(string id, ResetPinDto dto, CancellationToken cancellationToken = default)
    {
        var parentId = GetCurrentParentId();

        if (!IsValidChildSecret(dto.Pin))
            throw new DomainValidationException("Password/PIN must be between 4 and 50 characters with no spaces.");

        var child = await GetOwnedChildAsync(id, parentId, cancellationToken);

        child.PasswordHash = _identityService.HashPassword(child, dto.Pin);
        child.SecurityStamp = Guid.NewGuid().ToString();

        child.AccessFailedCount = 0;
        child.LockoutEnd = null;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // ----- Helpers -----

    private string GetCurrentParentId() =>
        _currentUser.UserId
        ?? throw new UnauthorizedAccessException("User is not authenticated.");

    private async Task<Child> GetOwnedChildAsync(string id, string parentId, CancellationToken cancellationToken) =>
        await _children.GetActiveOwnedByIdAsync(id, parentId, cancellationToken)
        ?? throw new KeyNotFoundException("Child not found.");

    private static void ValidateNameAndBirthDate(string? name, DateOnly birthDate)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        if (birthDate > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException("Birth date cannot be in the future.");
    }

    private static bool IsValidChildSecret(string? secret) =>
        !string.IsNullOrEmpty(secret)
        && secret.Length is >= 4 and <= 50
        && !secret.Any(char.IsWhiteSpace);

    private static bool IsValidEmail(string email) =>
        MailAddress.TryCreate(email, out var addr)
        && string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase)
        && email.Contains('.');

    private static ChildDto ToDto(Child child) => new()
    {
        Id = child.Id,
        Name = child.FullName,
        BirthDate = child.BirthDate,
        AgeText = CalculateAgeText(child.BirthDate),
        Gender = child.Gender,
        LearningDifficulty = child.LearningDifficulty,
        IsActive = child.IsActive,
        Email = child.Email,
        Username = child.UserName ?? string.Empty,
        Avatar = child.Avatar,
        Points = child.Points,
        CurrentStreak = child.CurrentStreak,
        LongestStreak = child.LongestStreak
    };

    private static string CalculateAgeText(DateOnly birthDate)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var months = (today.Year - birthDate.Year) * 12 + today.Month - birthDate.Month;
        if (today.Day < birthDate.Day) months--;
        if (months < 0) months = 0;

        return $"{months / 12} سنوات و {months % 12} شهور";
    }
}