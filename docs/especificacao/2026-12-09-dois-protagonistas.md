# Dois protagonistas

Data: 2026-12-09. Pedido do usuário: "devemos ter dois personagens principais, e podemos escolher no início qual queremos". Respostas dele: o segundo protagonista é **um homem**; a escolha acontece **ao criar a conta** e pode ser trocada depois pelo menu da conta. Complementa a [progressão e níveis](2026-12-07-progressao-e-niveis.md) e o [ADR 020](../decisoes/020-elenco-exclusivo-por-lugar.md) (elenco exclusivo).

## 1. Os protagonistas

| | Lia | Noah |
|---|---|---|
| Quem é | recém-chegada à Maple Street (como hoje) | recém-chegado à Maple Street, da mesma idade da Lia |
| Código | `lia` | `noah` |
| Gênero nos textos | feminino (she/her; "obrigada", "bem-vinda", "ela") | masculino (he/his/him; "obrigado", "bem-vindo", "ele") |

- Os dois são as **únicas exceções** à regra do elenco exclusivo: participam de todos os lugares. A regra (e o teste `ElencoDosTemasTestes`) passa a dizer "fora os protagonistas".
- Cada história tem **um** protagonista (nunca os dois juntos).
- O Noah tem ficha própria no kit (visual distinto da Lia e dos 28 personagens) e **voz própria**. As 28 vozes em inglês do Kokoro-82M v1.0 já estão em uso; a voz do Noah sai de uma **mistura de duas vozes masculinas** (se a biblioteca permitir) ou da troca da voz de um figurante, o que for mais limpo — decisão registrada no ADR.

## 2. Escolha e troca

- **Ao criar a conta**, depois do cadastro, a tela "Quem vai se mudar para a Maple Street?" mostra os dois lado a lado (figura, nome, uma frase). Escolher leva à rua. Quem fecha a tela sem escolher fica com a Lia (padrão).
- **Contas existentes** (a do usuário inclusive) ficam com a **Lia**, sem perguntar.
- **Trocar depois**: no menu da conta (o botão com a inicial, no canto), "Trocar de protagonista". O progresso (XP, degraus, lugares, nível, palavras) é da **conta**, não do protagonista: nada se perde.

## 3. Histórias

- O gênero está nos textos, então trocar só o nome não basta. Cada **história-base** (42 hoje) ganha a **versão do Noah**, escrita como as demais e aprovada pelo mesmo validador. As duas versões são do mesmo degrau; a versão vem do protagonista da conta.
- O **Gemini** gera para o protagonista da conta: o prompt leva o nome e o gênero (pronomes em inglês, concordância em português na narração do A2/B1, nas perguntas em português e nas traduções `pt`).
- A **reserva** gera para o protagonista atual. Ao trocar de protagonista, a reserva pronta do outro é descartada e reposta.
- **Progresso:** "2 histórias distintas do degrau" conta histórias de qualquer protagonista (as duas versões de uma história-base contam como **a mesma** história, para não concluir um degrau jogando a mesma história duas vezes com protagonistas diferentes).
- **Histórico:** cada jogada mantém o protagonista com que foi jogada (rejogar mostra a mesma versão).

## 4. Telas

- Rua, palco, resumo, saudações e textos das lojas usam o protagonista da conta (nada fixo com "Lia" fora das histórias da Lia).
- A tela de apresentação (`bem-vindo.html`) mostra os dois.

## Nota: feito no backend (2026-12-09)

O backend da entrega 20 está pronto ([plano](../planos/2026-12-09-entrega-20-dois-protagonistas.md), [ADR 021](../decisoes/021-dois-protagonistas.md)): o Noah (Id 29, voz misturada `am_fenrir+am_puck`) é protagonista dos 14 temas; o `Usuario` guarda o protagonista (padrão Lia; contas existentes com a Lia e sem a tela de escolha; contas novas com a escolha pendente); cada história-base tem a versão do Noah (ids 2001–2042, ligadas à da Lia por `HistoriaOriginalId`), e as duas versões contam como a mesma história no progresso; a próxima história, a reserva, a geração (prompt com nome, gênero e pronomes) e o validador (regra 19: nenhum texto cita outro protagonista) seguem o protagonista da conta; `PUT /api/conta/protagonista` escolhe ou troca (descarta a reserva pronta do outro e repõe); `GET /api/inicio` traz `usuario.protagonista`, `usuario.escolheuProtagonista` e `protagonistas`; a `HistoriaDto` traz `protagonista`. Migration `DoisProtagonistas` verificada numa cópia do banco real. Falta o front (§2 telas, §4): ficha do Noah, tela de escolha, menu, rua/palco/textos e apresentação.

## Nota: feito no front (2026-12-09)

A ficha `noah` no kit (flanela xadrez e a mochila da mudança, com planta e chaveiro da casa nova), a tela "Quem vai se mudar para a Maple Street?" depois do cadastro (fechar fica com a Lia), "Trocar de protagonista" no menu da conta (o atual marcado; a rua recarrega com o novo, sem perder progresso), o protagonista da conta diante da primeira casa e nas vozes das lojas, o palco e o resumo pelo protagonista da história e a apresentação e o entrar com os dois. Detalhes em [front.md](../camadas/front.md#dois-protagonistas-entrega-20).

## 5. Entrega

| # | Entrega | Pronto quando |
|---|---|---|
| 20 | **Dois protagonistas** | Uma conta nova escolhe o Noah, joga uma história do café com o Noah (voz, figura e textos no masculino) e troca para a Lia pelo menu sem perder o progresso |
