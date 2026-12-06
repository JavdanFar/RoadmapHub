namespace RoadmapHub.Web.Middleware;

public static class RequestTimingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestTiming(this IApplicationBuilder app)
    {
        return app.UseMiddleware<RequestTimingMiddleware>();
    }
}


public class RequestTimingMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;


    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        Console.WriteLine($"IN ===> {context.Request.Method} {context.Request.Path}");

        await _next(context);

        stopwatch.Stop();
        Console.WriteLine($"OUT ===> {context.Request.Path} - {stopwatch.ElapsedMilliseconds}ms");
    }
}
