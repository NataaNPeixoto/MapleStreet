namespace Idioma.Aplicacao.Audios;

/// Guarda os áudios gerados, identificados pelo hash do pedido.
public interface IArmazenamentoDeAudios
{
    /// Duração e fonemas de um áudio guardado, ou nulo se ele não existir.
    Task<AudioPreparadoDto?> ObterDados(string hash, CancellationToken cancelamento);

    Task Guardar(string hash, VozGerada voz, CancellationToken cancelamento);

    /// Caminho absoluto do WAV, ou nulo se não existir.
    string? CaminhoDoArquivo(string hash);
}
