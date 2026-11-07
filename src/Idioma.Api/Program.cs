using Idioma.Aplicacao;
using Idioma.Aplicacao.Usuarios;
using Idioma.Api.Usuarios;
using Idioma.Infraestrutura;
using Idioma.Infraestrutura.Dados;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AdicionarAplicacao();
builder.Services.AdicionarInfraestrutura();
builder.Services.AddSingleton<IUsuarioAtual, UsuarioUnico>();

var app = builder.Build();

app.Services.PrepararBanco(app.Configuration);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.Run();

public partial class Program;
