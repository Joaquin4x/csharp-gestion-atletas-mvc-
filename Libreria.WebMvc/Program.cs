using Obligatorio.Compartido.Dtos.Atletas;
using Obligatorio.Compartido.Dtos.Disciplinas;
using Obligatorio.Compartido.Dtos.Eventos;
using Obligatorio.Compartido.Dtos.Participantes;
using Obligatorio.Compartido.Dtos.Usuarios;
using Obligatorio.LogicaAccesoDatos.EF;
using Obligatorio.LogicaAplicacion.CasoUso.AtletasCU;
using Obligatorio.LogicaAplicacion.CasoUso.DisciplinasCU;
using Obligatorio.LogicaAplicacion.CasoUso.EventosCU;
using Obligatorio.LogicaAplicacion.CasoUso.ParticipantesCU;
using Obligatorio.LogicaAplicacion.CasoUso.UsuariosCU;
using Obligatorio.LogicaNegocio.InterfacesCasoUso;
using Obligatorio.LogicaNegocio.InterfacesRepositorios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//inyecto los repositorios
builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
builder.Services.AddScoped<IRepositorioAtleta, RepositorioAtleta>();
builder.Services.AddScoped<IRepositorioPais, RepositorioPais>();
builder.Services.AddScoped<IRepositorioParticipante, RepositorioParticipante>();
builder.Services.AddScoped<IRepositorioEvento, RepositorioEvento>();
builder.Services.AddScoped<IRepositorioDisciplina, RepositorioDisciplina>();

//inyecto los casos de uso
//para usuarios
builder.Services.AddScoped<IAlta<UsuarioAltaDto>, AltaUsuario>();
builder.Services.AddScoped<IListar<UsuarioListarDto>, ListarUsuario>();
//para atletas
builder.Services.AddScoped<IListar<AtletaListarDto>, ListarAtleta>();
//para eventos
builder.Services.AddScoped<IAlta<EventoRegistroDto>, RegistrarEvento>();
//para disciplinas
builder.Services.AddScoped<IAlta<DisciplinaRegistroDto>, RegistrarDisciplina>();
builder.Services.AddScoped<IListar<DisciplinaListarDto>, ListarDisciplina>();
//para participantes
builder.Services.AddScoped<IListar<ParticipanteListarDto>, ListarParticipante>();

// inyecto el Contex
builder.Services.AddDbContext<ObligatorioContext>();

//inyecto la session
builder.Services.AddSession();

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

app.UseAuthorization();

app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Login}/{id?}");

app.Run();
