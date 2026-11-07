# 006 — Tela da história híbrida com avanço manual

**Situação:** aceita (2026-11-06), validada em protótipo no desktop e no celular

## Contexto
O aluno precisa ver os personagens animados e, ao mesmo tempo, conseguir reler as falas no próprio ritmo.

## Decisão
Palco com os personagens no topo e histórico de falas com rolagem embaixo, como um chat. O botão de interação aparece no rodapé quando necessário. A história só avança quando o aluno toca em "Continuar", que é liberado ao fim do áudio da fala.

## Alternativas consideradas
- **Feed de conversa:** fácil de reler, mas os personagens quase não aparecem.
- **Palco com um balão por vez:** mais vivo, mas reler exige abrir um histórico.
- **Avanço automático:** mais fluido, mas atropela quem ainda está entendendo a frase.

## Consequências
- Personagens e leitura convivem na mesma tela.
- O ritmo é do aluno.
- O palco fica menor (cerca de um terço da tela no celular), o que limita o tamanho dos personagens e dos gestos.
