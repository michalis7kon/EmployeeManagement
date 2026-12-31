using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Προχώρα στο επόμενο βήμα, μέχρι τον controller
            await _next(context);
        }
        catch (Exception ex)
        {
            // Γράφουμε τις λεπτομέρειες στα logs, για εμάς
            _logger.LogError(ex, "Απρόβλεπτο σφάλμα");

            // Στέλνουμε ένα απλό μήνυμα σε όποιον κάλεσε το API
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = 500,
                Title = "Κάτι πήγε στραβά. Δοκίμασε ξανά αργότερα."
            });
        }
    }
}