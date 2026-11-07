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

## Regras

Nesta entrega o domínio só guarda dados. As regras de progresso (conclusão de tema e de nível, XP, palavras fracas) chegam na entrega 04 e serão documentadas aqui.
