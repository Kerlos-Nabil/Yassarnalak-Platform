
using Yassarnalak.Application.DTOs;

namespace Yassarnalak.Application.Interfaces;

public interface IChildRepository
{
    Task<ChildProfessionalLinkDto?> CreateProfessionalLinkAsync(
        string childId,
        string parentId,
        CreateChildProfessionalLinkDto dto);

    Task<List<ChildProfessionalLinkDto>> GetChildLinksAsync(
        string childId,
        string parentId);

    Task<bool> EndProfessionalLinkAsync(
        string childId,
        string linkId,
        string parentId);
}

