namespace Idioma.Aplicacao.Niveis;

/// O usuário pediu um lugar (ou o início) de um nível acima do atual dele. A API responde `403`.
public sealed class NivelNaoAlcancado(string codigoDoNivel)
    : Exception($"O nível {codigoDoNivel} ainda não foi alcançado: conclua os lugares do nível atual primeiro.")
{
    public string CodigoDoNivel { get; } = codigoDoNivel;
}
