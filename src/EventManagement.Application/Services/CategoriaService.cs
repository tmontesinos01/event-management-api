using EventManagement.Application.DTOs.Categorias;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using EventManagement.Application.Exceptions;

namespace EventManagement.Application.Services;

public class CategoriaService : ICategoriaService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<CategoriaResponseDto>> GetAllAsync()
    {
        var categorias = await _unitOfWork.Categorias.GetActiveCategoriesAsync();
        return categorias.Select(c => new CategoriaResponseDto
        {
            Id = c.Id,
            Nombre = c.Nombre,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        });
    }

    public async Task<CategoriaResponseDto?> GetByIdAsync(int id)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id);
        if (categoria == null || categoria.IsDeleted) return null;

        return new CategoriaResponseDto
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            CreatedAt = categoria.CreatedAt,
            UpdatedAt = categoria.UpdatedAt
        };
    }

    public async Task<CategoriaResponseDto> CreateAsync(CategoriaCreateDto dto)
    {
        if (await _unitOfWork.Categorias.ExistsByNombreAsync(dto.Nombre))
            throw AppException.Conflict("Ya existe una categoría con este nombre.");

        var categoria = new Categoria
        {
            Nombre = dto.Nombre,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Categorias.AddAsync(categoria);
        await _unitOfWork.SaveChangesAsync();

        return new CategoriaResponseDto
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            CreatedAt = categoria.CreatedAt,
            UpdatedAt = categoria.UpdatedAt
        };
    }

    public async Task<CategoriaResponseDto> UpdateAsync(int id, CategoriaUpdateDto dto)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id);
        if (categoria == null || categoria.IsDeleted)
            throw AppException.NotFound("Categoría", id);

        if (categoria.Nombre != dto.Nombre && await _unitOfWork.Categorias.ExistsByNombreAsync(dto.Nombre))
            throw AppException.Conflict("Ya existe otra categoría con este nombre.");

        categoria.Nombre = dto.Nombre;
        categoria.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Categorias.Update(categoria);
        await _unitOfWork.SaveChangesAsync();

        return new CategoriaResponseDto
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            CreatedAt = categoria.CreatedAt,
            UpdatedAt = categoria.UpdatedAt
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id);
        if (categoria == null || categoria.IsDeleted) return false;

        // Soft delete
        categoria.IsDeleted = true;
        categoria.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Categorias.Update(categoria);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
