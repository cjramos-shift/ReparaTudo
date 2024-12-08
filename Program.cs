using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using DinkToPdf;
using DinkToPdf.Contracts;
// using Minio;
using ReparaTudo;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// string endpoint = builder.Configuration.GetSection("Minio")["Endpoint"] ?? throw new ArgumentException("Invalid Endpoint");
// string accessKey = builder.Configuration.GetSection("Minio")["AccessKey"] ?? throw new ArgumentException("Invalid Access Key");
// string secretKey = builder.Configuration.GetSection("Minio")["SecretKey"] ?? throw new ArgumentException("Invalid Secret Key");

// Configurando o DbContext com MySQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("MySqlConnection"),
        new MySqlServerVersion(new Version(8, 0, 40)) // Versão do MySQL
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

// builder.Services.AddMinio(configureClient => configureClient
//           .WithEndpoint(endpoint)
//           .WithCredentials(accessKey, secretKey)
//           .WithSSL(false)
//           .Build());

builder.Services.AddSingleton<IConverter, SynchronizedConverter>(
    provider => new SynchronizedConverter(new PdfTools())
);

// Configurar a licença QuestPDF
QuestPDF.Settings.License = LicenseType.Community;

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

// Desabilitado HTTPS para que o NGINX consiga administrar essa parte
// app.UseHttpsRedirection();
// Habilida o middleware para que o NGINX use o proxy reverso
app.UseForwardedHeaders();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
