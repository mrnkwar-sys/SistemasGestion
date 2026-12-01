using Container;

var builder = WebApplication.CreateBuilder(args);

// Registra MVC y las dependencias de acceso a datos y casos de uso.
builder.Services.AddControllersWithViews();
builder.Services.AddContainer(builder.Configuration);

var app = builder.Build();

// Configura el manejo de errores y el enrutamiento de la aplicación.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Misiones/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Misiones}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
