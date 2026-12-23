using System.Text.RegularExpressions;
using EventManagement.Application.Interfaces;
using EventManagement.Infrastructure.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace EventManagement.API.Controllers;

[ApiController]
[Route("uploads")]
public sealed class MediaController : ControllerBase
{
    private static readonly Regex SafeObjectName = new(
        "^[A-Za-z0-9][A-Za-z0-9._-]{0,254}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    [HttpGet("{objectName}")]
    [AllowAnonymous]
    public IActionResult GetLegacyMediaUrl(
        string objectName,
        [FromServices] IOptions<FileStorageSettings> settings,
        [FromServices] IFileStorageService storage)
    {
        if (!string.Equals(settings.Value.Provider, "Gcs", StringComparison.OrdinalIgnoreCase))
            return NotFound();
        if (!SafeObjectName.IsMatch(objectName))
            return NotFound();

        return Redirect(storage.GetPublicUrl(objectName));
    }
}
