using PedidosDonaTere.Api.Data;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Api.Services;
using PedidosDonaTere.Api.Validators;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var cs = builder.Configuration.GetConnectionString("PedidosDonaTereConnectionString");

builder.Services.AddDbContext<PedidosDonaTereContext>(options =>
    options.UseMySql(cs, ServerVersion.AutoDetect(cs)));
builder.Services.AddScoped(typeof(Repository<>));


builder.Services.AddTransient<CategoriaService>();
builder.Services.AddTransient<ProductoService>();
builder.Services.AddTransient<ClienteService>();
builder.Services.AddTransient<PedidoService>();
builder.Services.AddTransient<ReporteService>();


builder.Services.AddTransient<NewCategoriaValidator>();
builder.Services.AddTransient<EditCategoriaValidator>();
builder.Services.AddTransient<DeleteCategoriaValidator>();
builder.Services.AddTransient<NewProductoValidator>();
builder.Services.AddTransient<EditProductoValidator>();
builder.Services.AddTransient<NewClienteValidator>();
builder.Services.AddTransient<EditClienteValidator>();
builder.Services.AddTransient<NewPedidoValidator>();
builder.Services.AddTransient<EditPedidoEstadoValidator>();

var app = builder.Build();
app.MapControllers();

app.Run();


