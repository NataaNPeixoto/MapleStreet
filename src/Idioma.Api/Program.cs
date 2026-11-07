using Idioma.Aplicacao;
using Idioma.Aplicacao.Usuarios;
using Idioma.Api.Usuarios;
using Idioma.Infraestrutura;
using Idioma.Infraestrutura.Dados;

var construtor = WebApplication.CreateBuilder(args);

construtor.Services.AddControllers();
construtor.Services.AddOpenApi();
construtor.Services.AdicionarAplicacao();
construtor.Services.AdicionarInfraestrutura();
construtor.Services.AddSingleton<IUsuarioAtual, UsuarioUnico>();

var aplicacao = construtor.Build();

aplicacao.Services.PrepararBanco(aplicacao.Configuration);

if (aplicacao.Environment.IsDevelopment())
{
    aplicacao.MapOpenApi();
}

aplicacao.MapControllers();
aplicacao.Run();

public partial class Program;
