# Camada de domínio (`Idioma.Dominio`)

Contém as entidades do negócio. Não referencia nenhum outro projeto nem pacote.

## Entidades

| Entidade | O que representa |
|---|---|
| `Nivel` | Um nível da escala CEFR (ex.: A2). `Regras` descreve, em texto, os limites de gramática e vocabulário que a IA deve respeitar. |
| `Tema` | Um cenário dentro de um nível (Café, Restaurante...). Guarda descrição, cenário, situações possíveis e vocabulário-alvo (um item por linha), além das metas de conclusão: `MinimoDeHistorias` e `AcertoMinimo` (0,80 = 80%). `Ordem` define a posição do tema na tela inicial. |
| `Personagem` | Um personagem que fala nas histórias. `Personalidade` e `JeitoDeFalar` entram no prompt da IA. `Figurante` diferencia o elenco fixo de personagens de apoio (garçom, farmacêutico...). `VozAzure` é preenchida na entrega 05. |
| `TemaPersonagem` | Quem participa de cada tema; `Protagonista` marca quem conduz a história (a Lia em todos os temas do A2). |
| `Usuario` | Quem estuda. Por enquanto existe só o usuário 1; o login vem depois. |
| `Historia` | Uma história de um tema. `Conteudo` guarda o JSON do roteiro (ver abaixo); `Origem` diz se é `Base` (escrita à mão) ou `Gerada` (pela IA, a partir da entrega 06); `Situacao` em que ponto do ciclo está (`Gerando`, `Pronta`, `Jogada`, `Descartada`); `UsuarioId` é nulo nas histórias-base, que servem a qualquer usuário. |

## Conteúdo da história

`ConteudoDaHistoria` (`Historias/ConteudoDaHistoria.cs`) é o roteiro de uma história: título em inglês e português, a situação e as listas de `Passos` e `Vocabulario`. É um **modelo de valor**, não uma entidade do EF — o mesmo formato que a IA vai produzir na entrega 06 — e por isso pode sair da Aplicação dentro do `HistoriaDto`, sem violar a regra de que entidades não saem da Aplicação.

`Passo` é uma hierarquia de registros, serializada pelo campo `tipo` (`[JsonPolymorphic]`/`[JsonDerivedType]`): `narracao` (`PassoDeNarracao`), `fala` (`PassoDeFala`) e as quatro interações `compreensao` (`PassoDeCompreensao`), `suaVez` (`PassoSuaVez`), `escuta` (`PassoDeEscuta`) e `completar` (`PassoDeCompletar`). `Emocao` é serializada em minúsculas (`neutra`, `feliz`, `triste`, `confusa`, `surpresa`).

`SerializacaoDaHistoria.Ler`/`Escrever` fazem a ida e volta com `System.Text.Json`. As opções usam `AllowOutOfOrderMetadataProperties = true` porque a IA não garante que o `tipo` venha antes das demais propriedades do passo. Um `tipo` desconhecido sempre gera `JsonException` (o .NET lança `NotSupportedException`, que é relançada como `JsonException` para manter um único tipo de erro de contrato).

## Regras

Nesta entrega o domínio, além do conteúdo da história, só guarda dados. As regras de progresso (conclusão de tema e de nível, XP, palavras fracas) chegam na entrega 04 e serão documentadas aqui.
