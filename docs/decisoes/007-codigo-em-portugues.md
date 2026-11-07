# 007 — Código em português

**Situação:** aceita (2026-11-06)

## Contexto
O projeto é pessoal e em português; o domínio (nível, tema, tentativa, palavra de reforço) é pensado em português.

## Decisão
Todo identificador é em português e sem acento: classes, métodos, propriedades, variáveis, tabelas, colunas, rotas, arquivos e o schema JSON da IA. Exceções: nomes impostos pelo framework (`Controller`, `DbContext`, `Program`), nomes de pacotes e o conteúdo em inglês que o app ensina.

## Alternativas consideradas
- **Código em inglês:** padrão de mercado, mas criaria duas línguas para o mesmo conceito (`Theme` no código, "tema" na conversa e na documentação).

## Consequências
- Código, banco, documentação e conversa usam as mesmas palavras.
- Convivência com nomes em inglês do framework, aceita como exceção.
