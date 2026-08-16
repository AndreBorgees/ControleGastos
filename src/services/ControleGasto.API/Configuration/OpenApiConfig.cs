namespace ControleGasto.API.Configuration
{
    public static class OpenApiConfig
    {
        public static IServiceCollection AddOpenApiConfiguration(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddOpenApi();
            return services;
        }

        public static WebApplication UseOpenApiConfiguration(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/openapi/v1.json", "Controle de Gastos API");
                });
            }

            return app;
        }
    }
}
