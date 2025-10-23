using Microsoft.AspNetCore.Authentication.JwtBearer;
// Importa el paquete necesario para configurar autenticación JWT (usado por Auth0).

var builder = WebApplication.CreateBuilder(args);
// Inicializa el builder para configurar la aplicación web (Minimal API).

builder.AddServiceDefaults();
// Agrega servicios comunes como telemetría, descubrimiento de servicios y health checks (usando Aspire).

// Configura autenticación JWT con Auth0
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.Authority = "https://dev-nk4i5e0gxte3my3l.us.auth0.com/";
    // Especifica el dominio de Auth0 que emitirá los tokens.
    options.Audience = "https://api.validator.mensajeria.utn"; 
    // Define el Audience, que debe coincidir con el Identifier de tu API en Auth0.
});

builder.Services.AddOpenApi();
// Agrega servicios para documentación OpenAPI/Swagger.

var app = builder.Build();
// Construye la aplicación web con la configuración definida.

app.MapDefaultEndpoints();
// Mapea los endpoints por defecto, como los de health checks.

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // En entorno de desarrollo, habilita el endpoint de documentación OpenAPI.
}

app.UseHttpsRedirection();
// Redirige automáticamente las solicitudes HTTP a HTTPS para mayor seguridad.

app.UseAuthentication();
// Habilita el middleware de autenticación para validar tokens JWT en las solicitudes.

app.UseAuthorization();
// Habilita el middleware de autorización para controlar el acceso a los endpoints según la autenticación.

app.Run();
// Inicia la aplicación y comienza a escuchar solicitudes HTTP.
