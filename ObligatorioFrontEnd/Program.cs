// Punto de entrada de SIGA (Blazor Server).
// Registra el cliente HTTP de ApiSiga, los adaptadores por módulo, la sesión,
// la empresa activa y el pipeline mínimo de la aplicación.
using System.Globalization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using ObligatorioFrontEnd.Api;
using ObligatorioFrontEnd.Components;
using ObligatorioFrontEnd.Services;

// Cultura única para todo el frontend: fechas, números y moneda de Uruguay.
var culture = CultureInfo.GetCultureInfo("es-UY");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);

// Blazor Server interactivo: cada pestaña abre un circuito propio en el servidor.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// El login de demostración sigue disponible mientras no se configure la API.
builder.Services.AddScoped<DemoAuthService>();
builder.Services.AddScoped<TokenStore>();
builder.Services.AddScoped<CacheDatos>();
builder.Services.AddScoped<NotificadorDatos>();

// La sesión vive en el servidor y el navegador solo guarda un id opaco; así el F5
// no pierde el login. El almacén es singleton porque comparte datos entre circuitos.
builder.Services.AddSingleton<AlmacenSesiones>();
builder.Services.AddScoped<ProtectedSessionStorage>();
builder.Services.AddScoped<SesionPersistencia>();
builder.Services.AddScoped<IContextoEmpresa, ContextoEmpresa>();

// Todos los datos y el login vienen de ApiSiga. Development usa localhost;
// Production exige configurar ApiSiga__BaseUrl (o appsettings.Production.json).
var baseUrl = builder.Configuration["ApiSiga:BaseUrl"];

if (string.IsNullOrWhiteSpace(baseUrl))
{
    throw new InvalidOperationException(
        "Falta configurar ApiSiga:BaseUrl. En Production definí la variable de entorno " +
        "ApiSiga__BaseUrl con la URL de ApiSiga.");
}

if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var apiUri) ||
    (apiUri.Scheme != Uri.UriSchemeHttp && apiUri.Scheme != Uri.UriSchemeHttps))
{
    throw new InvalidOperationException(
        $"ApiSiga:BaseUrl no es una URL absoluta válida: '{baseUrl}'.");
}

builder.Services.AddHttpClient<ClienteApi>(http =>
{
    http.BaseAddress = apiUri;
    http.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddScoped<SesionService>();

// ApiSiga:UseApi decide únicamente si el login usa la API real o el usuario demo.
var useApi = builder.Configuration.GetValue<bool>("ApiSiga:UseApi");

if (useApi)
{
    builder.Services.AddScoped<IAuthService>(sp => sp.GetRequiredService<SesionService>());
}
else
{
    builder.Services.AddScoped<IAuthService>(sp => sp.GetRequiredService<DemoAuthService>());
}

// Adaptadores HTTP por módulo: única capa que conoce las rutas de ApiSiga.
builder.Services.AddScoped<ServicioEmpresasApi>();
builder.Services.AddScoped<ServicioEstablecimientosApi>();
builder.Services.AddScoped<ServicioGeoEstablecimientos>();
builder.Services.AddScoped<ServicioPotrerosApi>();
builder.Services.AddScoped<ServicioCultivosApi>();
builder.Services.AddScoped<ServicioCampanasApi>();
builder.Services.AddScoped<ServicioUsuariosApi>();
builder.Services.AddScoped<ServicioTiposEventoApi>();
builder.Services.AddScoped<ServicioTiposTareaApi>();
builder.Services.AddScoped<ServicioEventosApi>();
builder.Services.AddScoped<ServicioFotografiasApi>();
builder.Services.AddScoped<ServicioTareasApi>();
builder.Services.AddScoped<ServicioInsumosApi>();
builder.Services.AddScoped<ServicioMaquinariaApi>();
builder.Services.AddScoped<ServicioContratistasApi>();
builder.Services.AddScoped<ServicioAuditoriaApi>();
builder.Services.AddScoped<ServicioReportesApi>();

// Las páginas dependen de las interfaces; esta es la única tabla de resolución.
builder.Services.AddScoped<IServicioEmpresas>(sp => sp.GetRequiredService<ServicioEmpresasApi>());
builder.Services.AddScoped<IServicioEstablecimientos>(sp => sp.GetRequiredService<ServicioEstablecimientosApi>());
builder.Services.AddScoped<IServicioGeoEstablecimientos>(sp => sp.GetRequiredService<ServicioGeoEstablecimientos>());
builder.Services.AddScoped<IServicioPotreros>(sp => sp.GetRequiredService<ServicioPotrerosApi>());
builder.Services.AddScoped<IServicioCultivos>(sp => sp.GetRequiredService<ServicioCultivosApi>());
builder.Services.AddScoped<IServicioCampanas>(sp => sp.GetRequiredService<ServicioCampanasApi>());
builder.Services.AddScoped<IServicioUsuarios>(sp => sp.GetRequiredService<ServicioUsuariosApi>());
builder.Services.AddScoped<IServicioTiposEvento>(sp => sp.GetRequiredService<ServicioTiposEventoApi>());
builder.Services.AddScoped<IServicioTiposTarea>(sp => sp.GetRequiredService<ServicioTiposTareaApi>());
builder.Services.AddScoped<IServicioEventos>(sp => sp.GetRequiredService<ServicioEventosApi>());
builder.Services.AddScoped<IServicioFotografias>(sp => sp.GetRequiredService<ServicioFotografiasApi>());
builder.Services.AddScoped<IServicioTareas>(sp => sp.GetRequiredService<ServicioTareasApi>());
builder.Services.AddScoped<IServicioInsumos>(sp => sp.GetRequiredService<ServicioInsumosApi>());
builder.Services.AddScoped<IServicioMaquinaria>(sp => sp.GetRequiredService<ServicioMaquinariaApi>());
builder.Services.AddScoped<IServicioContratistas>(sp => sp.GetRequiredService<ServicioContratistasApi>());
builder.Services.AddScoped<IServicioAuditoria>(sp => sp.GetRequiredService<ServicioAuditoriaApi>());
builder.Services.AddScoped<IServicioReportes>(sp => sp.GetRequiredService<ServicioReportesApi>());

// El alcance del usuario (empresa/establecimientos) también sale de la sesión.
builder.Services.AddScoped<IUserScope>(sp => sp.GetRequiredService<IAuthService>());

var app = builder.Build();

// Pipeline HTTP: errores, redirección a HTTPS y recursos estáticos.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

// Las rutas Razor se sirven con interactividad del lado del servidor.
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
