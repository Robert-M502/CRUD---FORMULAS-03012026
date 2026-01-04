using DtaAccess.BsnLogic;
using DtaAccess.BsnLogic.Interfaces;
using DtaAccess.BsnLogic.Services;
using DtaAccess.BsnLogic.Core;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuration ConnectionString
var conn = builder.Configuration.GetConnectionString("DefaultConnection");

// Agregar DbContext con SQL Server y migraciones
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(conn,
        b => b.MigrationsAssembly("DtaAccess.BsnLogic"))
);

// Registrar servicios
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IFormulaService, FormulaService>();

// Configurar autenticación con cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";          // Ruta del login
        options.AccessDeniedPath = "/Account/AccessDenied";   // Ruta acceso denegado
    });

// Configurar autorización 
builder.Services.AddAuthorization();

// Agregar MVC con vistas
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Middleware: manejo de errores y HTTPS
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();  // Autenticación
app.UseAuthorization();   // Autorización

// Definir rutas 
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// Ejecutar la app
app.Run();
