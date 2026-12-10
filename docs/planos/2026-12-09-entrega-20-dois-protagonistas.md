# Entrega 20 — Dois protagonistas — plano de implementação

> **Para agentes:** use superpowers:executing-plans (ou subagent-driven-development) para executar tarefa a tarefa. Passos com caixa (`- [ ]`) para acompanhar. Backend primeiro (tarefas 1–9), front depois (tarefas 10–15), documentação e verificação no fim (tarefas 16–17). As tarefas de front são feitas por outro agente, pelo **contrato da API** abaixo.

**Objetivo:** a Maple Street ganha um segundo protagonista, o **Noah** (homem, da mesma idade da Lia), escolhido ao criar a conta e trocado depois pelo menu da conta, sem perder progresso. Especificação: [2026-12-09-dois-protagonistas.md](../especificacao/2026-12-09-dois-protagonistas.md). Decisões: [ADR 021](../decisoes/021-dois-protagonistas.md).

**Arquitetura:** o protagonista é um **personagem** (`noah`, Id 29) que participa de todos os temas como protagonista, como a Lia; o `Usuario` guarda o protagonista escolhido (`ProtagonistaId`, padrão Lia) e se a escolha ainda está pendente; cada `Historia` é de **um** protagonista (`ProtagonistaId`). Cada história-base ganha a **versão do Noah** como uma história própria (ids 2001–2042), ligada à da Lia por `HistoriaOriginalId`: o progresso conta as duas versões como a mesma história. A geração, a reserva, a próxima história e o início filtram pelo protagonista da conta. A voz do Noah é uma **mistura** de duas vozes masculinas do Kokoro.

**Tecnologias:** ASP.NET Core 10, EF Core 10 + LocalDB, xUnit; KokoroSharp 0.8.4 (mistura de vozes); Vite + TypeScript (Vitest).

**Pronto quando:** uma conta nova escolhe o Noah, recebe a história do café na versão do Noah (textos no masculino, falante `noah`, voz própria), troca para a Lia pelo menu sem perder o progresso e recebe a versão da Lia; as 84 histórias-base passam no validador; a migration aplica numa cópia do banco real sem perder nada e a conta existente fica com a Lia; `dotnet test`, `npm test` e `npm run build` verdes; ADR 021, docs das camadas, spec e README atualizados.

**Fora do escopo:** um terceiro protagonista (o modelo aceita, mas sem conteúdo); histórias com os dois protagonistas juntos; protagonista por nível; mostrar no Histórico com que protagonista cada história foi jogada (o `historiaId` já leva à versão jogada).

---

## Decisões tomadas neste plano

1. **O Noah é um personagem** (`Personagens`, Id 29, código `noah`, nome Noah, 24 anos, designer recém-chegado, `Figurante = false`) e participa dos **14 temas como protagonista** (`TemasPersonagens.Protagonista = true`). A regra do elenco exclusivo passa a ser: **os protagonistas** (Lia e Noah) participam de todos os temas; qualquer outro personagem participa de um tema só.
2. **Gênero no personagem.** `Personagem.Genero` (`Feminino`/`Masculino`, texto no banco) para os 29: o prompt diz o gênero e os pronomes do protagonista (e dos demais participantes, o que ajuda a IA com she/he).
3. **O protagonista fica no `Usuario`** (domínio), não na `ContaDeUsuario` (Identity, infraestrutura): é ele que decide que versão servir e para quem gerar, como o nível atual. `Usuario.ProtagonistaId` (FK → `Personagens`, padrão 1 = Lia no banco, então as contas existentes ficam com a Lia) e `Usuario.EscolhaDeProtagonistaPendente` (padrão `false`, então as contas existentes **não** são perguntadas; a conta criada a partir desta entrega nasce com `true`).
4. **Uma história por protagonista.** `Historia.ProtagonistaId` (FK → `Personagens`, padrão 1 = Lia: as histórias que já existem são todas da Lia) e `Historia.HistoriaOriginalId` (FK para a própria `Historias`, nulo): a versão do Noah de uma história-base aponta para a da Lia. **Chave da história** para o progresso = `HistoriaOriginalId ?? Id`: as duas versões de uma base contam como a mesma história nos "2 de 2" do degrau, e jogar uma depois da outra é "já jogada".
5. **Ids das versões do Noah: 2001–2042**, na ordem do seed da Lia: 2001–2004 ↔ 1–4; 2005–2012 ↔ 1001–1008; 2013–2018 ↔ 1101–1106; 2019–2030 ↔ 1201–1212; 2031–2042 ↔ 1301–1312 (a centena livre seguinte, como no ADR 017; a correspondência fica explícita em `HistoriaOriginalId`). Depois da seed, a identidade de `Historias` continua de 2043.
6. **Versão do Noah ao lado da da Lia:** cada classe de `Dados/HistoriasBase/` ganha a constante `JsonDoNoah`, escrita à mão (nome, falante, pronomes em inglês e concordância em português na narração, perguntas, opções, dicas e em todo `pt`); o título (`Titulo`/`tituloPt`) é o mesmo (os 42 já são neutros).
7. **Voz do Noah:** mistura 50/50 de `am_fenrir` e `am_puck` (`Voz = "am_fenrir+am_puck"`), feita com `KokoroVoiceManager.Mix` do KokoroSharp 0.8.4; o `GeradorDeVozKokoro` entende `voz1+voz2` (pesos iguais) ou `voz1*0.6+voz2*0.4` e guarda a mistura em memória. O hash do cache já inclui o nome da voz, então a mistura tem áudios próprios.
8. **Textos do seed sem "Lia":** os cenários dos temas e as personalidades que citavam a Lia passam a dizer "o protagonista"; a descrição do tema Trabalho fica neutra. O prompt diz quem é o protagonista.
9. **Troca de protagonista:** `PUT /api/conta/protagonista` grava o protagonista, tira a pendência, **descarta as geradas prontas de outro protagonista** e pede a reserva dos lugares do nível atual (que gera para o protagonista novo). A reposição também descarta as geradas prontas de outro protagonista (uma geração que terminou depois da troca).
10. **Validador:** confere a `falaSeguinte` do protagonista pedido (já fazia), só aceita falantes do elenco **desta** história (o tema sem o outro protagonista) e reprova um texto que cite pelo nome outro protagonista (regra 19, nova): uma história do Noah não pode falar da Lia.

---

## Contrato da API (para o front)

### `GET /api/inicio` (campos novos; nada saiu)

```jsonc
{
  "usuario": {
    "nome": "natan",
    "protagonista": { "codigo": "noah", "nome": "Noah" },
    "escolheuProtagonista": false // false = mostrar "Quem vai se mudar para a Maple Street?"
  },
  "protagonistas": [ { "codigo": "lia", "nome": "Lia" }, { "codigo": "noah", "nome": "Noah" } ],
  // temas[].personagens e continuar.personagens: o protagonista DA CONTA e o elenco do lugar
  // (o outro protagonista não aparece). Ex. café com o Noah: [ {noah, Noah}, {marcus, Marcus} ]
  ...
}
```

- `escolheuProtagonista`: `false` só numa conta criada a partir desta entrega que ainda não escolheu; contas antigas vêm `true` (com a Lia).
- `protagonistas`: os personagens que podem ser protagonista, por id (Lia, Noah).

### `PUT /api/conta/protagonista`

```jsonc
// pedido
{ "codigo": "noah" }
```

- `204` sem corpo: protagonista gravado (também vale escolher o mesmo de novo; tira a pendência).
- `400` ProblemDetails (`title`: "Protagonista inválido.", `detail`: "'x' não é um protagonista; escolha lia ou noah.") com código vazio, inexistente ou de personagem que não é protagonista.
- `404` se o usuário da sessão não existir (não deve acontecer com uma sessão válida).
- `401` sem sessão.
- Efeitos: `GET /api/inicio` passa a vir com o protagonista novo e `escolheuProtagonista: true`; a próxima história de cada lugar é a versão do protagonista novo; a reserva pronta do outro é descartada e reposta em segundo plano. O progresso (XP, degraus, lugares, nível, palavras) não muda.
- Fechar a tela de escolha sem escolher: o front manda `{ "codigo": "lia" }` (fica com a Lia e não pergunta de novo).

### `HistoriaDto` (`GET /api/temas/{codigo}/proxima-historia` e `GET /api/historias/{id}`)

```jsonc
{
  "id": 2001,
  "protagonista": { "codigo": "noah", "nome": "Noah" }, // novo: o protagonista DESTA história
  "personagens": [ { "codigo": "noah", "nome": "Noah", "protagonista": true }, { "codigo": "marcus", "nome": "Marcus", "protagonista": false } ],
  ...
}
```

- `personagens` traz só o protagonista da história (nunca os dois).
- A próxima história vem na versão do protagonista **da conta**; pelo id (Histórico), vem a versão jogada, com o protagonista com que foi jogada.
- `jaJogada` é verdadeiro também quando o usuário jogou a **outra versão** da mesma história-base.

### Áudio

- `POST /api/audios` com `personagem: "noah"` funciona como os demais (voz misturada no servidor).

---

## Tarefa 1: plano e ADR 021
- [x] Este plano e `docs/decisoes/021-dois-protagonistas.md`; commit.

## Tarefa 2: Noah no seed e regra do elenco (TDD)
- [x] `ElencoDosTemasTestes`: os protagonistas (Lia e Noah) em todos os temas, ninguém mais protagonista; fora os protagonistas, ninguém em mais de um tema. Falha antes do seed.
- [x] `Genero` no `Personagem` (enum `Genero`), seed dos 29 com gênero; Noah (Id 29, voz misturada); participações do Noah nos 14 temas.
- [x] Cenários dos temas e personalidades sem "Lia" (o protagonista).

## Tarefa 3: voz misturada (TDD)
- [x] `GeradorDeVozKokoroTestes`: `ObterVoz("am_fenrir+am_puck")` devolve a média das duas; com pesos; voz inexistente na mistura lança `TextoOuVozInvalidos`; toda voz do seed existe (ou se mistura).
- [x] `GeradorDeVozKokoro.ObterVoz` com `KokoroVoiceManager.Mix` e cache das misturas.
- [x] Spike: sintetizar as falas do Noah com o modelo fp32 e conferir que nenhuma sai muda.

## Tarefa 4: modelo (protagonista no usuário e na história) e migration
- [x] `Usuario.ProtagonistaId`, `Usuario.EscolhaDeProtagonistaPendente`; `Historia.ProtagonistaId`, `Historia.HistoriaOriginalId`; configurações com padrão 1 (Lia).
- [x] `CadastroDeContas`: conta nova (e a que herda o usuário 1) nasce com a escolha pendente.
- [x] `dotnet ef migrations add DoisProtagonistas` (sem edição); `has-pending-model-changes` limpo.

## Tarefa 5: progresso pela chave da história (TDD)
- [x] `RegrasDeProgressoTestes`: as duas versões de uma base contam uma história só.
- [x] `RegrasDeProgresso.ChaveDaHistoria`; `IRepositorioDeTentativas.UsuarioJaJogou` pela chave.

## Tarefa 6: versões do Noah das 42 histórias-base
- [x] `JsonDoNoah` em cada classe; seed 2001–2042 com `ProtagonistaId = 29` e `HistoriaOriginalId`.
- [x] `HistoriasBaseTestes`: as 84 passam no validador (participantes do tema com o protagonista da versão); correspondência (mesmos passos, tipos, respostas certas, falantes com o protagonista trocado, mesmo título); nenhuma marca feminina da Lia na versão do Noah ("Lia", she/her da protagonista, obrigada, bem-vinda, cansada...) com exceções conferidas à mão para outras personagens.

## Tarefa 7: próxima história, início, histórico e tentativa pelo protagonista (TDD)
- [x] `ObterProximaHistoria`: base e gerada pronta do protagonista da conta; `jaJogada` pela chave.
- [x] `ObterInicio`: `usuario.protagonista`, `escolheuProtagonista`, `protagonistas`; elenco dos lugares com o protagonista da conta; título da próxima história da versão certa.
- [x] `HistoriaDto.Protagonista`; `personagens` sem o outro protagonista.
- [x] Histórico e rejogar: a versão jogada.

## Tarefa 8: geração, revisor, reserva e validador pelo protagonista (TDD)
- [x] `GerarHistoria`: participantes com o protagonista da conta; `Historia.ProtagonistaId`; contexto com os nomes dos outros protagonistas.
- [x] `MontadorDoPrompt`: nome, gênero e pronomes do protagonista (inglês e português) nas regras e exemplos; exemplo de formato na versão do protagonista; revisor confere a concordância.
- [x] `ReporReserva`: descarta as geradas prontas de outro protagonista ou de outro degrau.
- [x] `ValidadorDeHistoria`, regra 19: nenhum texto cita outro protagonista.

## Tarefa 9: troca de protagonista na API (TDD)
- [x] `EscolherProtagonista` (Aplicação) e `PUT /api/conta/protagonista` (204/400/401).
- [x] Integração: conta nova escolhe o Noah, recebe o café do Noah, joga, troca para a Lia sem perder progresso e recebe a versão da Lia (a mesma história conta como jogada).

## Tarefa 10 (front): tipos e cliente
- [x] `api/tipos.ts`: `Inicio.usuario.protagonista`, `Inicio.usuario.escolheuProtagonista`, `Inicio.protagonistas`, `Historia.protagonista` (opcional no tipo, com padrão Lia para respostas antigas).
- [x] `api/cliente.ts`: `escolherProtagonista(codigo)` → `PUT /api/conta/protagonista`.

## Tarefa 11 (front): ficha do Noah
- [x] Ficha `noah` no kit (visual distinto da Lia e dos 28; mesmo esqueleto, mesma idade), na vitrine e no teste das fichas.

## Tarefa 12 (front): tela de escolha e menu da conta
- [x] Depois do cadastro (`escolheuProtagonista === false`): "Quem vai se mudar para a Maple Street?", os dois lado a lado (figura, nome, uma frase); escolher → `PUT` → rua. Fechar sem escolher → `PUT { codigo: "lia" }`.
- [x] Menu da conta (botão com a inicial): "Trocar de protagonista" abre a mesma escolha (o atual marcado); depois do `204`, recarrega o início.
- [x] Acessível (botões, foco, `aria-pressed`/`aria-current`), cabe em 390×844.

## Tarefa 13 (front): rua, palco e textos pelo protagonista
- [x] Rua, saudações, textos das lojas, palco, resumo e cupons: o protagonista da conta (`inicio.usuario.protagonista`) ou da história (`historia.protagonista`), sem "Lia" fixo fora das histórias da Lia.
- [x] `elencoDaHistoria` e o palco aceitam `noah` como protagonista.

## Tarefa 14 (front): apresentação
- [x] `bem-vindo.html` mostra os dois protagonistas.

## Tarefa 15 (front): testes
- [x] Vitest das telas novas e do palco com o Noah; `npm test` e `npm run build`.

## Tarefa 16: documentação
- [x] `docs/camadas/*.md` afetadas, `personagens.md`, ADR 010 (voz misturada), spec (nota "feito"), `docs/README.md` (backend; o front completa as seções dele).
- [x] Front: `front.md`, `historia.md`, `personagens.md`, a seção "Front" do ADR 021, a nota da spec e o `README.md`.

## Tarefa 17: verificação
- [x] `dotnet test -o "$TEMP/idioma-t20"`: 860 testes verdes (eram 597).
- [x] Cópia do banco real (`IdiomaCopia20`, backup COPY_ONLY): API na porta 5198 com `--no-launch-profile`; migration aplicada sem perder dados; a conta existente com a Lia e `escolheuProtagonista: true`; apagar a cópia e o `.bak` (ver "Migrations" em [infraestrutura.md](../camadas/infraestrutura.md)).
- [x] Front: `npm test --prefix web` (521 testes), `npm run build --prefix web` e teste no navegador com API (5194, `IdiomaVerificacao20f`) e Vite (5291) próprios: conta nova escolhe o Noah, rua e café do Noah até o resumo, troca para a Lia pelo menu sem perder o progresso (ver [front.md](../camadas/front.md#dois-protagonistas-entrega-20)).
