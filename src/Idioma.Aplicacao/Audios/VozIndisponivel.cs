namespace Idioma.Aplicacao.Audios;

/// A voz ainda não está pronta (modelo baixando/carregando); a API responde 503.
public sealed class VozIndisponivel() : Exception("A voz ainda está sendo preparada.");
