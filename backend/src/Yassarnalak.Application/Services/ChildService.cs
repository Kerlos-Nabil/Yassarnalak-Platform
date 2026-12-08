using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Services;

public class ChildService : IChildService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ChildService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IPasswordHasher<ApplicationUser> passwordHasher,
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _passwordHasher = passwordHasher;
        _context = context;
        _currentUser = currentUser;
    }

    // #8 Add child
    public async Task<ChildDto> CreateChildAsync(CreateChildDto dto, CancellationToken cancellationToken = default)
    {
        var parentId = GetCurrentParentId();

        // 1) Validation
        ValidateNameAndBirthDate(dto.Name, dto.BirthDate);

        if (string.IsNullOrWhiteSpace(dto.Username))
            throw new ArgumentException("Username is required.");

        var gender = dto.Gender?.Trim().ToLowerInvariant();
        if (gender is not ("male" or "female"))
            throw new ArgumentException("Gender must be 'male' or 'female'.");

        if (!IsValidPin(dto.Pin))
            throw new ArgumentException("PIN must be 4 to 6 digits.");

        // 2) The parent must exist
        var parentExists = await _context.Parents.AnyAsync(p => p.Id == parentId, cancellationToken);
        if (!parentExists)
            throw new KeyNotFoundException("Parent not found.");

        // 3) Username must be unique
        var username = dto.Username.Trim();
        if (await _userManager.FindByNameAsync(username) is not null)
            throw new ConflictException("Username is already taken.");

        // 4) Create the child account
        var child = new Child
        {
            UserName = username,
            FullName = dto.Name.Trim(),
            BirthDate = dto.BirthDate,
            Gender = gender,
            LearningDifficulty = dto.LearningDifficulty,
            ParentId = parentId,
            IsActive = true
        };

        // The PIN is the child's password. We hash it directly because
        // Identity's password rules (min 6 chars) are meant for parents.
        child.PasswordHash = _passwordHasher.HashPassword(child, dto.Pin);

        await IdentityRegistrationHelper.CreateUserWithRoleAsync(
            _context, _userManager, _roleManager, child, password: null, "Child", cancellationToken);

        return ToDto(child);
    }

    // #9 List my children
    public async Task<List<ChildDto>> GetMyChildrenAsync(CancellationToken cancellationToken = default)
    {
        var parentId = GetCurrentParentId();

        var children = await _context.Children
            .AsNoTracking()
            .Where(c => c.ParentId == parentId && c.IsActive)
            .OrderBy(c => c.FullName)
            .ToListAsync(cancellationToken);

        return children.Select(ToDto).ToList();
    }

    // #10 Child details
    public async Task<ChildDto> GetChildAsync(string id, CancellationToken cancellationToken = default)
    {
        var parentId = GetCurrentParentId();

        var child = await GetOwnedChildAsync(id, parentId, cancellationToken);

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

        await _context.SaveChangesAsync(cancellationToken);

        return ToDto(child);
    }

    // #12 Deactivate child (soft delete)
    public async Task DeactivateChildAsync(string id, CancellationToken cancellationToken = default)
    {
        var parentId = GetCurrentParentId();

        var child = await GetOwnedChildAsync(id, parentId, cancellationToken);

        child.IsActive = false;
        child.Status = UserStatus.Inactive;

        await _context.SaveChangesAsync(cancellationToken);
    }

    // #13 Reset child PIN
    public async Task ResetPinAsync(string id, ResetPinDto dto, CancellationToken cancellationToken = default)
    {
        var parentId = GetCurrentParentId();

        if (!IsValidPin(dto.Pin))
            throw new ArgumentException("PIN must be 4 to 6 digits.");

        var child = await GetOwnedChildAsync(id, parentId, cancellationToken);

        child.PasswordHash = _passwordHasher.HashPassword(child, dto.Pin);
        child.SecurityStamp = Guid.NewGuid().ToString();

        // Clears any lockout
        child.AccessFailedCount = 0;
        child.LockoutEnd = null;

        await _context.SaveChangesAsync(cancellationToken);
    }

    // ----- Helpers -----

    private string GetCurrentParentId() =>
        _currentUser.UserId
        ?? throw new UnauthorizedAccessException("User is not authenticated.");

    // Rule 5: a parent sees only their own children.
    // Someone else's child (or an inactive one) is reported as "not found" (404).
    private async Task<Child> GetOwnedChildAsync(string id, string parentId, CancellationToken cancellationToken)
    {
        var child = await _context.Children
            .FirstOrDefaultAsync(c => c.Id == id && c.ParentId == parentId && c.IsActive, cancellationToken);

        return child ?? throw new KeyNotFoundException("Child not found.");
    }

    private static void ValidateNameAndBirthDate(string? name, DateOnly birthDate)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        if (birthDate > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException("Birth date cannot be in the future.");
    }

    private static bool IsValidPin(string? pin) =>
        !string.IsNullOrEmpty(pin)
        && pin.Length is >= 4 and <= 6
        && pin.All(c => c is >= '0' and <= '9');

    private static ChildDto ToDto(Child child) => new()
    {
        Id = child.Id,
        Name = child.FullName,
        BirthDate = child.BirthDate,
        AgeText = CalculateAgeText(child.BirthDate),
        Gender = child.Gender,
        LearningDifficulty = child.LearningDifficulty,
        IsActive = child.IsActive,
        Username = child.UserName ?? string.Empty,
        Avatar = child.Avatar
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