# 001 — Histórias geradas por IA com trilhos

**Situação:** aceita (2026-11-06)

## Contexto
O modo *Stories* do Duolingo usa conteúdo fixo, escrito por uma equipe. Para um projeto pessoal, escrever todo o conteúdo à mão é inviável, e conteúdo fixo perde a graça depois da primeira vez.

## Decisão
As histórias são geradas por IA (Gemini, plano gratuito), mas dentro de trilhos definidos pelo projeto: cenário e situações do tema, personagens com ficha de personalidade, regras do nível e vocabulário-alvo. A IA devolve JSON num schema fixo, validado em C# e revisado por uma segunda chamada de IA antes de ser usado.

## Alternativas consideradas
- **Conteúdo fixo escrito à mão:** qualidade garantida, mas pouco conteúdo e nenhuma rejogabilidade.
- **IA totalmente livre (conversa sem roteiro):** máxima variedade, mas qualidade imprevisível e difícil de encaixar nas interações e no progresso.

## Consequências
- Rejogabilidade e adaptação aos erros do aluno.
- Exige validador, revisor, tentativas e histórias-base de reserva para quando a IA falhar.
- Dependência de um serviço externo gratuito, isolada atrás de `IGeradorDeHistorias`.
