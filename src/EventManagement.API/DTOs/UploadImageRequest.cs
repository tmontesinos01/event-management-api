using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EventManagement.API.DTOs;

public class UploadImageRequest
{
    [Required(ErrorMessage = "El archivo es requerido.")]
    public IFormFile File { get; set; } = null!;
}
