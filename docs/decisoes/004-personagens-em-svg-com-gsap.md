# 004 — Personagens em SVG animados com GSAP

**Situação:** aceita (2026-11-06)

## Contexto
Os personagens precisam piscar, falar com a boca sincronizada, mudar de expressão e gesticular, sem custo e sob controle total do código.

## Decisão
Personagens desenhados em SVG em camadas, no próprio código, animados com GSAP. Um esqueleto comum (olhos com pálpebras, boca com visemas, braços em dois segmentos com cinemática inversa, 5 expressões) recebe uma ficha por personagem. O Canva serve só para o conceito visual.

## Alternativas consideradas
- **Rive:** animação de esqueleto muito fluida (é o que o Duolingo usa), mas a arte é montada num editor externo e há limites no plano gratuito.
- **Lottie:** animações leves, mas o caminho usual de criação passa pelo After Effects, que é pago; as alternativas gratuitas são menos maduras.
- **Imagens estáticas do Canva:** simples, mas sem lip sync nem gestos.

## Consequências
- Tudo versionado no repositório, sem dependência de ferramenta externa.
- Figurantes saem do mesmo esqueleto trocando a ficha.
- O estilo precisa ser flat e geométrico; detalhe e textura não cabem.
