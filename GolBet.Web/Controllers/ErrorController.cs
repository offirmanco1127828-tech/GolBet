using System.Diagnostics;
using GolBet.Web.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace GolBet.Web.Controllers;

public class ErrorController : Controller
{
    private readonly ILogger<ErrorController> _logger;

    public ErrorController(ILogger<ErrorController> logger)
    {
        _logger = logger;
    }

    [Route("Error/{statusCode:int}")]
    public IActionResult HttpStatusCodeHandler(int statusCode)
    {
        var statusCodeFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
        _logger.LogWarning(
            "HTTP {StatusCode} en {Path}{QueryString}",
            statusCode,
            statusCodeFeature?.OriginalPath ?? HttpContext.Request.Path.Value,
            statusCodeFeature?.OriginalQueryString ?? HttpContext.Request.QueryString.Value);

        Response.StatusCode = statusCode;
        return View("General", new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            StatusCode = statusCode
        });
    }

    [Route("Error/General")]
    public IActionResult General()
    {
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionFeature?.Error is not null)
        {
            _logger.LogError(
                exceptionFeature.Error,
                "Excepción no controlada en {Path}",
                exceptionFeature.Path);
        }

        Response.StatusCode = 500;
        return View("General", new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            StatusCode = 500
        });
    }
}