using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Restaurante.Data;
using Restaurante.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Protege todas las páginas por defecto para que nadie entre sin iniciar sesión
builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});

// Configuración sencilla de inicio de sesión con cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.LogoutPath = "/Cuenta/CerrarSesion";
        options.AccessDeniedPath = "/Cuenta/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddDbContext<RestauranteContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RestauranteDB")));
builder.Services.AddScoped<IClienteService, ClienteService>();

var app = builder.Build();

// Al iniciar, creamos la base de datos, las tablas y los procedimientos almacenados.
// Si SQL Server no está disponible, mostramos un mensaje claro en la consola.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RestauranteContext>();
    try
    {
        await BaseDatosPreparacion.PrepararAsync(db);
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine();
        Console.WriteLine("No se pudo preparar la base de datos SQL Server.");
        Console.WriteLine("Revisa la cadena de conexión en appsettings.Development.json.");
        Console.WriteLine("Asegúrate de que SQL Server esté encendido y que la contraseña sea correcta.");
        Console.WriteLine($"Detalle: {ex.Message}");
        Console.ResetColor();
        throw;
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cuenta}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
