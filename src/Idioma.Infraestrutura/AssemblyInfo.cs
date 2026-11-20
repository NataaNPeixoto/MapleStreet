using System.Runtime.CompilerServices;

// Permite aos testes exercitar partes internas puras (ex.: tokenização e busca de voz do
// GeradorDeVozKokoro) sem carregar o modelo ONNX real.
[assembly: InternalsVisibleTo("Idioma.Testes")]
