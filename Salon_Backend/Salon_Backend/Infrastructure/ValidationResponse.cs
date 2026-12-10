using Microsoft.AspNetCore.Mvc;

namespace Salon_Backend.Infrastructure;

public static class ValidationResponse
{
    public static IActionResult Create(ActionContext context) => new BadRequestObjectResult(new
    {
        error = "La solicitud contiene errores de validación.",
        errors = context.ModelState.Where(x => x.Value?.Errors.Count > 0).ToDictionary(x => x.Key, x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray())
    });
}
