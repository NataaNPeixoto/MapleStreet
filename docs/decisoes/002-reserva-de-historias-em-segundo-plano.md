# 002 — Reserva de histórias geradas em segundo plano

**Situação:** aceita (2026-11-06)

## Contexto
Gerar uma história (roteiro, validação, revisão e áudio de cada fala) leva de 10 a 30 segundos e depende de serviços externos.

## Decisão
O backend mantém uma história pronta por tema. Quando o aluno termina uma, um serviço em segundo plano gera, valida e sintetiza a próxima.

## Alternativas consideradas
- **Gerar na hora:** simples, mas o aluno espera a cada história e fica sem história se o serviço falhar.
- **Biblioteca gerada uma vez:** previsível, mas perde a rejogabilidade e a adaptação aos erros.

## Consequências
- O aluno nunca espera.
- Há tempo para validar com calma e tentar de novo.
- A geração respeita com folga os limites por minuto do plano gratuito.
- Mais uma peça com estado (fila e serviço em segundo plano) para manter e depurar.
- Se a geração atrasar ou falhar repetidamente, o aluno recebe uma história-base em vez de uma nova.
