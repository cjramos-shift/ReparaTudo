using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ReparaTudo;

var builder = WebApplication.CreateBuilder(args);

// Configurando o DbContext com MySQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("MySqlConnection"),
        new MySqlServerVersion(new Version(8, 0, 39)) // Versão do MySQL
    )
);

// Configurar autenticação baseada em cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
            options.LoginPath = "/Adm/Login"; // Página de login para redirecionamento
            options.AccessDeniedPath = "/Home/Index"; // Página de acesso negado
            options.SlidingExpiration = false;
            //options.ExpireTimeSpan = TimeSpan.FromSeconds(40);
            options.ExpireTimeSpan = TimeSpan.FromHours(1);

            options.Events = new CookieAuthenticationEvents
            {
                OnValidatePrincipal = context =>
                {
                    // Aqui você pode adicionar uma lógica personalizada, se necessário
                    if (DateTime.UtcNow > context.Properties.IssuedUtc + options.ExpireTimeSpan)
                    {
                        context.RejectPrincipal();
                    }
                    return Task.CompletedTask;
                }
            };
        });

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<FtpService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
