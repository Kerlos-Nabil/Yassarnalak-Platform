using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Tests;

/// <summary>Test double: you decide exactly who is a parent and who is linked.</summary>
public class FakeChildAccessChecker : IChildAccessChecker
{
    public HashSet<(string ParentId, string ChildId)> Parents { get; } = new();

    public HashSet<(string ProfessionalId, string ChildId)> Links { get; } = new();

    public Task<bool> IsParentOfAsync(string parentId, string childId, CancellationToken ct = default) =>
        Task.FromResult(Parents.Contains((parentId, childId)));

    public Task<bool> IsLinkedAsync(string professionalId, string childId, CancellationToken ct = default) =>
        Task.FromResult(Links.Contains((professionalId, childId)));
}
