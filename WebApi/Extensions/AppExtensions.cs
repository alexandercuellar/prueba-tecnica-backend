using WebApi.Milldleware;

namespace WebApi.Extensions
{
    public static class AppExtensions
    {

        public static void UseErrorHandlerMilldleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<ErrorHandlerMilldleware>();
        }
    }
}
