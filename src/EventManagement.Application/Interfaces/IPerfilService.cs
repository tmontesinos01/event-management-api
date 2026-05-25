using EventManagement.Application.DTOs.Perfiles;

namespace EventManagement.Application.Interfaces;

public interface IPerfilService
{
    Task<IEnumerable<PerfilResponseDto>> GetAllAsync();
    Task<PerfilResponseDto?> GetByIdAsync(int id);
    Task<PerfilResponseDto> CreateAsync(PerfilCreateDto dto);
    Task<PerfilResponseDto> UpdateAsync(int id, PerfilUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
