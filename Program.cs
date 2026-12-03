
using DSWI_T2_04.Data;
using DSWI_T2_04.Repositories;
using DSWI_T2_04.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configurar controladores y vistas MVC
builder.Services.AddControllersWithViews();

// Configurar conexión a base de datos
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Inyección de dependencias del Repository
builder.Services.AddScoped<
    IStudentRegistrationRepository,
    StudentRegistrationRepository
>();

// Inyección de dependencias del Service
builder.Services.AddScoped<
    IStudentService,
    StudentService
>();

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Rutas para Web API
app.MapControllers();

// Rutas para MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
