using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;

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

    public async Task<ChildDto> CreateChildAsync(CreateChildDto dto)
    {
        var parentId = _currentUser.UserId
            ?? throw new UnauthorizedAccessException("User is not authenticated.");

        // 1) Validation
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Name is required.");

        if (string.IsNullOrWhiteSpace(dto.Username))
            throw new ArgumentException("Username is required.");

        var gender = dto.Gender?.Trim().ToLowerInvariant();
        if (gender is not ("male" or "female"))
            throw new ArgumentException("Gender must be 'male' or 'female'.");

        if (dto.BirthDate > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException("Birth date cannot be in the future.");

        if (!IsValidPin(dto.Pin))
            throw new ArgumentException("PIN must be 4 to 6 digits.");

        // 2) The parent must exist
        var parentExists = await _context.Parents.AnyAsync(p => p.Id == parentId);
        if (!parentExists)
            throw new KeyNotFoundException("Parent not found.");

        // 3) Username must be unique
        var username = dto.Username.Trim();
        if (await _userManager.FindByNameAsync(username) is not null)
            throw new InvalidOperationException("Username is already taken.");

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

        var result = await _userManager.CreateAsync(child);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        if (!await _roleManager.RoleExistsAsync("Child"))
        {
            await _roleManager.CreateAsync(new IdentityRole("Child"));
        }

        await _userManager.AddToRoleAsync(child, "Child");

        return ToDto(child);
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