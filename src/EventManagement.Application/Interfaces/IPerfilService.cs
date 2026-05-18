using EventManagement.Application.DTOs.Perfiles;

namespace EventManagement.Application.Interfaces;

public interface IPerfilService
{
    Task<IEnumerable<PerfilResponseDto>> GetAllAsync();
    Task<PerfilResponseDto?> GetByIdAsync(string id);
    Task<PerfilResponseDto> CreateAsync(PerfilCreateDto dto);
    Task<PerfilResponseDto> UpdateAsync(string id, PerfilUpdateDto dto);
    Task<bool> DeleteAsync(string id);
}
