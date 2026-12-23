using EventManagement.Application.DTOs.Perfiles;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using EventManagement.Application.Exceptions;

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

    public async Task<PerfilResponseDto?> GetByIdAsync(int id)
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
        if (IsReserved(dto.Nombre))
            throw AppException.Conflict("El nombre está reservado para un perfil del sistema.");

        if (await _unitOfWork.Perfiles.ExistsByNombreAsync(dto.Nombre))
            throw AppException.Conflict("Ya existe un perfil con este nombre.");

        var perfil = new Perfil
        {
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

    public async Task<PerfilResponseDto> UpdateAsync(int id, PerfilUpdateDto dto)
    {
        var perfil = await _unitOfWork.Perfiles.GetByIdAsync(id);
        if (perfil == null)
            throw AppException.NotFound("Perfil", id);

        if (IsReserved(perfil.Nombre) || IsReserved(dto.Nombre))
            throw AppException.Conflict("Los perfiles del sistema no se pueden renombrar ni usar como nombre nuevo.");

        if (perfil.Nombre != dto.Nombre && await _unitOfWork.Perfiles.ExistsByNombreAsync(dto.Nombre))
            throw AppException.Conflict("Ya existe otro perfil con este nombre.");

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

    public async Task<bool> DeleteAsync(int id)
    {
        var perfil = await _unitOfWork.Perfiles.GetByIdAsync(id);
        if (perfil == null) return false;

        if (IsReserved(perfil.Nombre))
            throw AppException.Conflict("Los perfiles del sistema no se pueden eliminar.");

        if (await _unitOfWork.Usuarios.CountByPerfilAsync(id) > 0)
            throw AppException.Conflict("No se puede eliminar un perfil que tenga usuarios asignados.");

        _unitOfWork.Perfiles.Remove(perfil);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private static bool IsReserved(string name)
        => string.Equals(name, "Admin", StringComparison.OrdinalIgnoreCase) ||
           string.Equals(name, "Usuario", StringComparison.OrdinalIgnoreCase);
}
