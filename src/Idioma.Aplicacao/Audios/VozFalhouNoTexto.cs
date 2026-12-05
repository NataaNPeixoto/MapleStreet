namespace Idioma.Aplicacao.Audios;

/// O gerador rodou, mas não produziu um áudio audível para este texto (ex.: o modelo devolveu
/// NaN ou silêncio). <see cref="PrepararAudio"/> converte em <see cref="Comum.ErroDeValidacao"/>
/// sem guardar nada: só esta fala cai na voz do navegador (um 503 pausaria a pré-carga inteira).
public sealed class VozFalhouNoTexto(string mensagem) : Exception(mensagem);
