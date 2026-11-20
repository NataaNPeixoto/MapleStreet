namespace Idioma.Aplicacao.Audios;

/// O gerador não conseguiu transformar o texto em fala (ex.: só emoji, ou nenhum fonema
/// reconhecido) ou a voz pedida não existe nele; <see cref="PrepararAudio"/> converte isso
/// em <see cref="Comum.ErroDeValidacao"/> (400) para não vazar tipos da Infraestrutura.
public sealed class TextoOuVozInvalidos(string mensagem) : Exception(mensagem);
