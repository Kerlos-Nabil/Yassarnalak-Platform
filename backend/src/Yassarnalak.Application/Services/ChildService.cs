
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Application.Services;

public class ChildService : IChildService
{
    private readonly IChildRepository _repository;

    public ChildService(IChildRepository repository)
    {
        _repository = repository;
    }

    public async Task<ChildProfessionalLinkDto?> CreateProfessionalLinkAsync(
        string childId,
        string parentId,
        CreateChildProfessionalLinkDto dto)
    {
        return await _repository.CreateProfessionalLinkAsync(
            childId, parentId, dto);
    }

    public async Task<List<ChildProfessionalLinkDto>> GetChildLinksAsync(
        string childId,
        string parentId)
    {
        return await _repository.GetChildLinksAsync(childId, parentId);
    }

    public async Task<bool> EndProfessionalLinkAsync(
        string childId,
        string linkId,
        string parentId)
    {
        return await _repository.EndProfessionalLinkAsync(
            childId, linkId, parentId);
    }
}
