namespace Yassarnalak.Application.Interfaces;

/// <summary>
/// The single enforcement point for who may see a child (rules 4 and 5).
/// </summary>
public interface IChildAccessChecker
{
    /// <summary>Rule 5: the child belongs to this parent.</summary>
    Task<bool> IsParentOfAsync(string parentId, string childId, CancellationToken ct = default);

    /// <summary>Rule 4: the professional has an ACTIVE link to the child.</summary>
    Task<bool> IsLinkedAsync(string professionalId, string childId, CancellationToken ct = default);

    /// <summary>Batch Rule 4 check: returns the subset of childIds actively linked to the professional.</summary>
    Task<HashSet<string>> GetLinkedChildIdsAsync(
        string professionalId,
        IReadOnlyCollection<string> childIds,
        CancellationToken ct = default);
}
