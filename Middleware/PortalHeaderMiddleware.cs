using Microsoft.Extensions.Options;
using CampusHub.ConfigCenter.Models;

namespace CampusHub.ConfigCenter.Middleware;

public class PortalHeaderMiddleware
{
    private readonly RequestDelegate _next;
    private readonly PortalOptions _portalOptions;

    public PortalHeaderMiddleware(RequestDelegate next, IOptions<PortalOptions> options)
    {
        _next = next;
        _portalOptions = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers.Append("X-Portal-Title", _portalOptions.Title);
        context.Response.Headers.Append("X-Portal-Semester", _portalOptions.Semester);
        
        await _next(context);
    }
}