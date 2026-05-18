using EventManagement.Application.DTOs.Perfiles;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;

namespace EventManagement.Application.Services;

public class PerfilService : IPerfilService
{
    private readonly IUnitOfWork _unitOfWork;

    public PerfilService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<PerfilResponseDto>> GetAllAsync()
    {
        var perfiles = await _unitOfWork.Perfiles.GetAllAsync();
        return perfiles.Select(p => new PerfilResponseDto
        {
            Id = p.Id,
            Nombre = p.Nombre,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        });
    }

    public async Task<PerfilResponseDto?> GetByIdAsync(string id)
    {
        var perfil = await _unitOfWork.Perfiles.GetByIdAsync(id);
        if (perfil == null) return null;

        return new PerfilResponseDto
        {
            Id = perfil.Id,
            Nombre = perfil.Nombre,
            CreatedAt = perfil.CreatedAt,
            UpdatedAt = perfil.UpdatedAt
        };
    }

    public async Task<PerfilResponseDto> CreateAsync(PerfilCreateDto dto)
    {
        if (await _unitOfWork.Perfiles.ExistsByNombreAsync(dto.Nombre))
            throw new Exception("Ya existe un perfil con este nombre.");

        var perfil = new Perfil
        {
            Id = Guid.NewGuid().ToString(),
            Nombre = dto.Nombre,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Perfiles.AddAsync(perfil);
        await _unitOfWork.SaveChangesAsync();

        return new PerfilResponseDto
        {
            Id = perfil.Id,
            Nombre = perfil.Nombre,
            CreatedAt = perfil.CreatedAt,
            UpdatedAt = perfil.UpdatedAt
        };
    }

    public async Task<PerfilResponseDto> UpdateAsync(string id, PerfilUpdateDto dto)
    {
        var perfil = await _unitOfWork.Perfiles.GetByIdAsync(id);
        if (perfil == null)
            throw new Exception("Perfil no encontrado.");

        if (perfil.Nombre != dto.Nombre && await _unitOfWork.Perfiles.ExistsByNombreAsync(dto.Nombre))
            throw new Exception("Ya existe otro perfil con este nombre.");

        perfil.Nombre = dto.Nombre;
        perfil.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Perfiles.Update(perfil);
        await _unitOfWork.SaveChangesAsync();

        return new PerfilResponseDto
        {
            Id = perfil.Id,
            Nombre = perfil.Nombre,
            CreatedAt = perfil.CreatedAt,
            UpdatedAt = perfil.UpdatedAt
        };
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var perfil = await _unitOfWork.Perfiles.GetByIdAsync(id);
        if (perfil == null) return false;

        _unitOfWork.Perfiles.Remove(perfil);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
