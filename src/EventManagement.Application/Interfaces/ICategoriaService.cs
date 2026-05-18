using EventManagement.Application.DTOs.Categorias;

namespace EventManagement.Application.Interfaces;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaResponseDto>> GetAllAsync();
    Task<CategoriaResponseDto?> GetByIdAsync(string id);
    Task<CategoriaResponseDto> CreateAsync(CategoriaCreateDto dto);
    Task<CategoriaResponseDto> UpdateAsync(string id, CategoriaUpdateDto dto);
    Task<bool> DeleteAsync(string id);
}
