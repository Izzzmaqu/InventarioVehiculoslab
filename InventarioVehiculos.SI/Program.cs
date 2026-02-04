var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Inventario de Vehículos API", Version = "v1" });
});

// Inyección de dependencias
builder.Services.AddScoped<InventarioVehiculos.BL.IVehiculoRepository, InventarioVehiculos.DA.VehiculoRepository>();
builder.Services.AddScoped<InventarioVehiculos.BL.IAdministradorDeVehiculos, InventarioVehiculos.BL.AdministradorDeVehiculos>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
