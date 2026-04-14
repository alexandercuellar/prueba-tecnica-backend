using Application.Behaviours;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    //clase para implementar nuestros servicios o de terceros
    public  static class ServiceExtensions
    {

        public static void AddApplicationLayer(this IServiceCollection services)
        {
            
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            var assembly = typeof(ServiceExtensions).Assembly;
               
            services.AddAutoMapper(assembly);

            services.AddValidatorsFromAssembly(assembly);

            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(assembly)
            );

            services.AddTransient(
                typeof(IPipelineBehavior<,>),
                typeof(ValidationBehavior<,>)
            );
        }
    }
}
