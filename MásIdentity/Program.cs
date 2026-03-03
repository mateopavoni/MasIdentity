using DotNetEnv; // <--- 1. Importamos el paquete
using MásIdentity.Datos;
using MásIdentity.Models;
using MásIdentity.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// 2. Cargamos las variables del archivo .env ANTES de inicializar el builder
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// 3. Forzamos a la configuración a leer las nuevas variables de entorno cargadas
builder.Configuration.AddEnvironmentVariables();

// 4. Obtenemos la conexión priorizando el .env
var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING")
                       ?? builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<AppUsuarios, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication().
    AddFacebook(opciones =>
    {
        // Priorizamos .env, si no existe, busca en appsettings (útil para producción)
        opciones.AppId = Environment.GetEnvironmentVariable("FACEBOOK_APP_ID") ?? builder.Configuration["Authentication:Facebook:AppId"];
        opciones.AppSecret = Environment.GetEnvironmentVariable("FACEBOOK_APP_SECRET") ?? builder.Configuration["Authentication:Facebook:AppSecret"];

        opciones.AccessDeniedPath = "/Account/Login";
    });

builder.Services.AddAuthentication().
    AddGoogle(opciones =>
    {
        opciones.ClientId = Environment.GetEnvironmentVariable("GOOGLE_CLIENT_ID") ?? builder.Configuration["Authentication:Google:ClientId"];
        opciones.ClientSecret = Environment.GetEnvironmentVariable("GOOGLE_CLIENT_SECRET") ?? builder.Configuration["Authentication:Google:ClientSecret"];

        opciones.AccessDeniedPath = "/Account/Login";
        opciones.CallbackPath = "/signin-google";
    });

// Gracias a que en el .env usamos "EmailSettings__Propiedad", .NET mapea esta sección automáticamente
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddTransient<IEmailSender, EmailSender>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.SlidingExpiration = true;

    options.Events = new CookieAuthenticationEvents
    {
        OnValidatePrincipal = SecurityStampValidator.ValidatePrincipalAsync
    };

    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";

    options.ReturnUrlParameter = "ReturnUrl";

    options.Cookie.Name = "AspNetCore.Identity.Application";

    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    options.User.RequireUniqueEmail = true;
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

    options.SignIn.RequireConfirmedEmail = true;
    options.SignIn.RequireConfirmedPhoneNumber = false;
    options.SignIn.RequireConfirmedAccount = true;

    options.Tokens.AuthenticatorTokenProvider = TokenOptions.DefaultAuthenticatorProvider;
});

builder.Services.AddAuthorization(opciones =>
{
    opciones.AddPolicy("PuedeCrear", policy => policy.RequireClaim("Permiso.Crear"));
    opciones.AddPolicy("PuedeEditar", policy => policy.RequireClaim("Permiso.Editar"));
    opciones.AddPolicy("PuedeEliminar", policy => policy.RequireClaim("Permiso.Eliminar"));
    opciones.AddPolicy("PlanPremium", policy => policy.RequireClaim("Plan.Premium"));

    opciones.AddPolicy("GestorCompleto", policy =>
        policy.RequireClaim("Permiso.Crear")
              .RequireClaim("Permiso.Editar")
              .RequireClaim("Permiso.Eliminar"));

    opciones.AddPolicy("AdminVIP", policy =>
        policy.RequireRole("Administrador")
              .RequireClaim("Plan.Premium"));
});

builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromMinutes(30);
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await IdentitySeeder.SeedRolesAsync(roleManager);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();