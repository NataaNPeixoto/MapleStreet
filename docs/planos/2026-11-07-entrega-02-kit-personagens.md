# Entrega 02 — Kit de personagens: plano de implementação

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Objetivo:** portar o kit de personagens do protótipo (`prototipos/elenco-svg.html`) para TypeScript em `web/src/personagens/`: esqueleto SVG comum, as fichas dos 6 personagens, expressões, cinemática dos braços, lip sync por visemas e reações, mais uma página vitrine (`/vitrine.html`) para ver o elenco animado.

**Arquitetura:** funções puras e testadas (expressões, visemas, cinemática, montagem da marcação SVG) e uma classe `Personagem` que monta o SVG **uma única vez** e guarda as referências das peças para animá-las com GSAP. Fichas são dados (`FichaDePersonagem`). A vitrine é uma segunda entrada do Vite, separada da tela inicial. Especificação: `docs/especificacao/2026-11-06-especificacao-inicial.md` §5.2; ADR `docs/decisoes/004-personagens-em-svg-com-gsap.md`.

**Tecnologias:** TypeScript 7, Vite 8, Vitest 5, GSAP 3, happy-dom (DOM simulado só nos testes da classe `Personagem`).

**Convenções obrigatórias:** identificadores em português sem acento; commits em português; branch `entrega/02-kit-personagens` (já criada a partir da `main`). Toda a entrega acontece em `web/` e `docs/`; o backend não muda.

**Fora do escopo:** voz e áudio (entrega 05 — aqui o lip sync é demonstrado sem som), tela da história (03), figurantes (08), mudança do DTO de personagens para `{ codigo, nome }` (03).

---

## Mapa de arquivos

```
web/
  package.json                      (+ gsap, happy-dom)
  vite.config.ts                    (+ segunda entrada: vitrine.html)
  vitrine.html
  src/vitrine.ts, src/vitrine.css
  src/personagens/
    tipos.ts                        tipos do kit
    expressoes.ts (+ .test.ts)      as 5 expressões e a mescla com a ficha
    visemas.ts (+ .test.ts)         letra -> formato de boca, sequência por palavra
    cinematica.ts (+ .test.ts)      pose do braço por cinemática inversa
    marcacao.ts (+ .test.ts)        monta o SVG de uma ficha (string, usada uma vez)
    personagem.ts (+ .test.ts)      classe que anima um personagem montado
    fichas/comum.ts                 peças repetidas (sapatos, cadarços)
    fichas/lia.ts, oliver.ts, grace.ts, theo.ts, priya.ts, marcus.ts
    fichas/index.ts (+ fichas.test.ts)
docs/
  camadas/personagens.md            (novo)
  guias/criar-um-personagem.md      (novo)
  camadas/front.md, README.md       (atualizados)
CLAUDE.md                           (atualizado)
```

Comandos a partir da raiz do repositório (`D:\Projetos ASP .NET\Idioma`), em PowerShell.

---

### Tarefa 1: Dependências

**Arquivos:** Modificar `web/package.json`, `web/package-lock.json`

- [ ] **Passo 1: Instalar**

```powershell
npm install --prefix web gsap
npm install --prefix web -D happy-dom
```

Esperado: `gsap` em `dependencies` e `happy-dom` em `devDependencies`; `npm audit` sem vulnerabilidades altas.

- [ ] **Passo 2: Conferir que nada quebrou**

Rodar: `npm test --prefix web` → `3 passed`; `npm run build --prefix web` → sem erros.

- [ ] **Passo 3: Commit**

```powershell
git add web/package.json web/package-lock.json
git commit -m "Adiciona GSAP e happy-dom ao front"
```

---

### Tarefa 2: Tipos e expressões (TDD)

**Arquivos:**
- Criar: `web/src/personagens/tipos.ts`, `web/src/personagens/expressoes.ts`
- Teste: `web/src/personagens/expressoes.test.ts`

- [ ] **Passo 1: Criar `tipos.ts`**

```ts
export type NomeDaExpressao = 'neutra' | 'feliz' | 'triste' | 'confusa' | 'surpresa';
export type FormaDaBoca = 'repouso' | 'sorrisoTorto' | 'sorriso' | 'tristeza' | 'duvida' | 'espanto';
export type Visema = 'X' | 'A' | 'E' | 'O' | 'U' | 'F' | 'L';
export type Gesto = 'queixo' | 'rosto';
export type EfeitoVisual = 'duvida' | 'espanto';
export type Lado = 'esquerdo' | 'direito';

export interface PosicaoDaSobrancelha {
  y: number;
  rotacao: number;
}

export interface Expressao {
  sobrancelhaEsquerda: PosicaoDaSobrancelha;
  sobrancelhaDireita: PosicaoDaSobrancelha;
  escalaDosOlhos: number;
  /** 0 = olho aberto, 1 = fechado. */
  palpebra: number;
  boca: FormaDaBoca;
  /** Graus de inclinação da cabeça. */
  inclinacao: number;
  /** Deslocamento das pupilas; null = olhar padrão do personagem. */
  olhar: [number, number] | null;
  gesto: Gesto | null;
  efeito: EfeitoVisual | null;
}

export interface Pele {
  base: string;
  palpebra: string;
  orelha: string;
  pescoco: string;
  nariz: string;
  bochecha: string;
  opacidadeDaBochecha: number;
}

export interface Bracos {
  /** Coordenada x dos ombros esquerdo e direito. */
  ombros: [number, number];
  largura: number;
  manga: string;
  mangaLonga?: boolean;
  punho?: string;
}

/** Trechos de SVG próprios do personagem, na ordem em que são desenhados. */
export interface CamadasDaFicha {
  pernas: string;
  costas?: string;
  tronco: string;
  frenteDoTronco?: string;
  nuca?: string;
  rosto?: string;
  brincos?: string;
  sobRosto?: string;
  cabeloFrontal?: string;
  sobreRosto?: string;
}

export interface FichaDePersonagem {
  codigo: string;
  nome: string;
  escala?: number;
  pele: Pele;
  sobrancelha: { cor: string; espessura: number };
  bracos: Bracos;
  expressoesProprias?: Partial<Record<NomeDaExpressao, Partial<Expressao>>>;
  camadas: CamadasDaFicha;
}
```

- [ ] **Passo 2: Escrever o teste que falha — `expressoes.test.ts`**

```ts
import { describe, expect, it } from 'vitest';
import { EXPRESSOES_BASE, NOMES_DAS_EXPRESSOES, resolverExpressoes } from './expressoes';
import type { FichaDePersonagem } from './tipos';

const fichaDeTeste = (extra: Partial<FichaDePersonagem> = {}): FichaDePersonagem => ({
  codigo: 'teste',
  nome: 'Teste',
  pele: { base: '#000', palpebra: '#000', orelha: '#000', pescoco: '#000', nariz: '#000', bochecha: '#000', opacidadeDaBochecha: 0.4 },
  sobrancelha: { cor: '#000', espessura: 6 },
  bracos: { ombros: [118, 242], largura: 22, manga: '#000' },
  camadas: { pernas: '', tronco: '' },
  ...extra,
});

describe('resolverExpressoes', () => {
  it('devolve as cinco expressões base quando a ficha não sobrescreve nada', () => {
    const expressoes = resolverExpressoes(fichaDeTeste());

    expect(Object.keys(expressoes)).toEqual(NOMES_DAS_EXPRESSOES);
    expect(expressoes.feliz).toEqual(EXPRESSOES_BASE.feliz);
  });

  it('mescla só os campos que a ficha sobrescreve', () => {
    const ficha = fichaDeTeste({ expressoesProprias: { neutra: { palpebra: 0.3, boca: 'sorrisoTorto' } } });

    const neutra = resolverExpressoes(ficha).neutra;

    expect(neutra.palpebra).toBe(0.3);
    expect(neutra.boca).toBe('sorrisoTorto');
    expect(neutra.inclinacao).toBe(EXPRESSOES_BASE.neutra.inclinacao);
  });

  it('não altera as expressões base', () => {
    resolverExpressoes(fichaDeTeste({ expressoesProprias: { neutra: { boca: 'sorrisoTorto' } } }));

    expect(EXPRESSOES_BASE.neutra.boca).toBe('repouso');
  });

  it('confusa leva a mão ao queixo e surpresa leva as mãos ao rosto', () => {
    expect(EXPRESSOES_BASE.confusa.gesto).toBe('queixo');
    expect(EXPRESSOES_BASE.surpresa.gesto).toBe('rosto');
  });
});
```

- [ ] **Passo 3: Rodar e ver falhar**

Rodar: `npm test --prefix web` → FALHA ao resolver `./expressoes`.

- [ ] **Passo 4: Implementar `expressoes.ts`**

```ts
import type { Expressao, FichaDePersonagem, NomeDaExpressao } from './tipos';

export const NOMES_DAS_EXPRESSOES: NomeDaExpressao[] = ['neutra', 'feliz', 'triste', 'confusa', 'surpresa'];

export const EXPRESSOES_BASE: Record<NomeDaExpressao, Expressao> = {
  neutra: {
    sobrancelhaEsquerda: { y: 0, rotacao: 0 }, sobrancelhaDireita: { y: 0, rotacao: 0 },
    escalaDosOlhos: 1, palpebra: 0, boca: 'repouso', inclinacao: 0, olhar: null, gesto: null, efeito: null,
  },
  feliz: {
    sobrancelhaEsquerda: { y: -4, rotacao: -3 }, sobrancelhaDireita: { y: -4, rotacao: 3 },
    escalaDosOlhos: 1, palpebra: 0, boca: 'sorriso', inclinacao: -3, olhar: null, gesto: null, efeito: null,
  },
  triste: {
    sobrancelhaEsquerda: { y: 2, rotacao: -13 }, sobrancelhaDireita: { y: 2, rotacao: 13 },
    escalaDosOlhos: 1, palpebra: 0.35, boca: 'tristeza', inclinacao: 4, olhar: [0, 3], gesto: null, efeito: null,
  },
  confusa: {
    sobrancelhaEsquerda: { y: 2, rotacao: 6 }, sobrancelhaDireita: { y: -8, rotacao: -8 },
    escalaDosOlhos: 1, palpebra: 0.12, boca: 'duvida', inclinacao: 7, olhar: [4, -5], gesto: 'queixo', efeito: 'duvida',
  },
  surpresa: {
    sobrancelhaEsquerda: { y: -9, rotacao: 0 }, sobrancelhaDireita: { y: -9, rotacao: 0 },
    escalaDosOlhos: 1.15, palpebra: 0, boca: 'espanto', inclinacao: 0, olhar: [0, 0], gesto: 'rosto', efeito: 'espanto',
  },
};

export function resolverExpressoes(ficha: FichaDePersonagem): Record<NomeDaExpressao, Expressao> {
  const resultado = {} as Record<NomeDaExpressao, Expressao>;
  for (const nome of NOMES_DAS_EXPRESSOES) {
    resultado[nome] = { ...EXPRESSOES_BASE[nome], ...ficha.expressoesProprias?.[nome] };
  }
  return resultado;
}
```

- [ ] **Passo 5: Rodar e ver passar**

Rodar: `npm test --prefix web` → todos passando (os 3 da tela inicial + 4 novos).

- [ ] **Passo 6: Commit**

```powershell
git add web/src/personagens/tipos.ts web/src/personagens/expressoes.ts web/src/personagens/expressoes.test.ts
git commit -m "Adiciona os tipos do kit de personagens e as cinco expressões"
```

---

### Tarefa 3: Visemas (TDD)

**Arquivos:**
- Criar: `web/src/personagens/visemas.ts`
- Teste: `web/src/personagens/visemas.test.ts`

O tempo usa a unidade que quem chama escolher (segundos na classe `Personagem`); os testes usam 100 para trabalhar com inteiros.

- [ ] **Passo 1: Escrever o teste que falha**

```ts
import { describe, expect, it } from 'vitest';
import { sequenciaDeVisemas, visemaDaLetra } from './visemas';

describe('visemaDaLetra', () => {
  it('mapeia vogais, labiais e labiodentais', () => {
    expect(visemaDaLetra('a')).toBe('A');
    expect(visemaDaLetra('E')).toBe('E');
    expect(visemaDaLetra('o')).toBe('O');
    expect(visemaDaLetra('w')).toBe('U');
    expect(visemaDaLetra('m')).toBe('X');
    expect(visemaDaLetra('v')).toBe('F');
  });

  it('usa a boca semiaberta para as demais letras', () => {
    expect(visemaDaLetra('t')).toBe('L');
  });
});

describe('sequenciaDeVisemas', () => {
  it('marca o início de cada formato e fecha a boca no fim', () => {
    expect(sequenciaDeVisemas('Hi', 100)).toEqual([
      { visema: 'L', tempo: 0 },
      { visema: 'A', tempo: 100 },
      { visema: 'X', tempo: 200 },
    ]);
  });

  it('junta letras seguidas com o mesmo formato', () => {
    expect(sequenciaDeVisemas('boom', 100)).toEqual([
      { visema: 'X', tempo: 0 },
      { visema: 'O', tempo: 100 },
      { visema: 'X', tempo: 300 },
      { visema: 'X', tempo: 400 },
    ]);
  });

  it('ignora pontuação e apóstrofo', () => {
    expect(sequenciaDeVisemas("I'm!", 100)).toEqual([
      { visema: 'A', tempo: 0 },
      { visema: 'X', tempo: 100 },
      { visema: 'X', tempo: 200 },
    ]);
  });

  it('palavra sem letras só fecha a boca', () => {
    expect(sequenciaDeVisemas('...', 100)).toEqual([{ visema: 'X', tempo: 0 }]);
  });
});
```

- [ ] **Passo 2: Rodar e ver falhar**

Rodar: `npm test --prefix web` → FALHA ao resolver `./visemas`.

- [ ] **Passo 3: Implementar `visemas.ts`**

```ts
import type { Visema } from './tipos';

const VISEMA_POR_LETRA: Record<string, Visema> = {
  a: 'A', i: 'A', e: 'E', o: 'O', u: 'U', w: 'U', q: 'U', m: 'X', b: 'X', p: 'X', f: 'F', v: 'F',
};

export interface MudancaDeBoca {
  visema: Visema;
  tempo: number;
}

export function visemaDaLetra(letra: string): Visema {
  return VISEMA_POR_LETRA[letra.toLowerCase()] ?? 'L';
}

/** Formatos de boca de uma palavra estimados pelas letras, até a entrega 05 trazer os visemas da Azure. */
export function sequenciaDeVisemas(palavra: string, duracaoPorLetra: number): MudancaDeBoca[] {
  const letras = palavra.toLowerCase().replace(/[^a-z]/g, '');
  const sequencia: MudancaDeBoca[] = [];
  [...letras].forEach((letra, indice) => {
    const visema = visemaDaLetra(letra);
    if (sequencia.at(-1)?.visema !== visema) {
      sequencia.push({ visema, tempo: indice * duracaoPorLetra });
    }
  });
  sequencia.push({ visema: 'X', tempo: letras.length * duracaoPorLetra });
  return sequencia;
}
```

- [ ] **Passo 4: Rodar e ver passar**

Rodar: `npm test --prefix web` → todos passando.

- [ ] **Passo 5: Commit**

```powershell
git add web/src/personagens/visemas.ts web/src/personagens/visemas.test.ts
git commit -m "Adiciona o cálculo de visemas por palavra"
```

---

### Tarefa 4: Cinemática dos braços (TDD)

**Arquivos:**
- Criar: `web/src/personagens/cinematica.ts`
- Teste: `web/src/personagens/cinematica.test.ts`

Convenção de ângulos: graus, sentido horário do SVG, 0 = braço apontando para baixo. A direção de um segmento girado `θ` é `(-sen θ, cos θ)`. O ângulo do cotovelo é relativo ao braço.

- [ ] **Passo 1: Escrever o teste que falha**

```ts
import { describe, expect, it } from 'vitest';
import { calcularPoseDoBraco, COMPRIMENTO_DO_ANTEBRACO, COMPRIMENTO_DO_BRACO, posicaoDaMao, type Ombro } from './cinematica';

const ombroEsquerdo: Ombro = { x: 118, y: 262, lado: 1 };
const ombroDireito: Ombro = { x: 242, y: 262, lado: -1 };

describe('posicaoDaMao', () => {
  it('com o braço reto a mão fica abaixo do ombro', () => {
    const mao = posicaoDaMao(ombroEsquerdo, { ombro: 0, cotovelo: 0 });

    expect(mao.x).toBeCloseTo(118);
    expect(mao.y).toBeCloseTo(262 + COMPRIMENTO_DO_BRACO + COMPRIMENTO_DO_ANTEBRACO);
  });
});

describe('calcularPoseDoBraco', () => {
  it('leva a mão esquerda até o queixo com o cotovelo para dentro', () => {
    const alvo = { x: 168, y: 238 };

    const mao = posicaoDaMao(ombroEsquerdo, calcularPoseDoBraco(ombroEsquerdo, alvo, true));

    expect(mao.x).toBeCloseTo(alvo.x, 1);
    expect(mao.y).toBeCloseTo(alvo.y, 1);
  });

  it('leva a mão direita até o rosto com o cotovelo para fora', () => {
    const alvo = { x: 218, y: 206 };

    const mao = posicaoDaMao(ombroDireito, calcularPoseDoBraco(ombroDireito, alvo, false));

    expect(mao.x).toBeCloseTo(alvo.x, 1);
    expect(mao.y).toBeCloseTo(alvo.y, 1);
  });

  it('com alvo fora de alcance estica o braço na direção dele', () => {
    const mao = posicaoDaMao(ombroEsquerdo, calcularPoseDoBraco(ombroEsquerdo, { x: 618, y: 262 }, true));

    expect(mao.y).toBeCloseTo(262, 0);
    expect(mao.x).toBeGreaterThan(118 + 115);
  });

  it('mantém cada braço numa faixa de ângulos que não cruza por trás do corpo', () => {
    const esquerdo = calcularPoseDoBraco(ombroEsquerdo, { x: 82, y: 166 }, false);
    const direito = calcularPoseDoBraco(ombroDireito, { x: 278, y: 166 }, false);

    expect(esquerdo.ombro).toBeGreaterThan(-120);
    expect(esquerdo.ombro).toBeLessThanOrEqual(240);
    expect(direito.ombro).toBeGreaterThan(-240);
    expect(direito.ombro).toBeLessThanOrEqual(120);
  });
});
```

- [ ] **Passo 2: Rodar e ver falhar**

Rodar: `npm test --prefix web` → FALHA ao resolver `./cinematica`.

- [ ] **Passo 3: Implementar `cinematica.ts`**

```ts
export const COMPRIMENTO_DO_BRACO = 62;
export const COMPRIMENTO_DO_ANTEBRACO = 60;

export interface Ponto {
  x: number;
  y: number;
}

/** `lado` 1 = braço do lado esquerdo da tela; -1 = lado direito. */
export interface Ombro extends Ponto {
  lado: 1 | -1;
}

/** Ângulos em graus: `ombro` absoluto, `cotovelo` relativo ao braço. */
export interface PoseDoBraco {
  ombro: number;
  cotovelo: number;
}

const emGraus = (radianos: number) => (radianos * 180) / Math.PI;
const emRadianos = (graus: number) => (graus * Math.PI) / 180;

export function calcularPoseDoBraco(ombro: Ombro, alvo: Ponto, cotoveloParaDentro: boolean): PoseDoBraco {
  const dx = alvo.x - ombro.x;
  const dy = alvo.y - ombro.y;
  const braco = COMPRIMENTO_DO_BRACO;
  const antebraco = COMPRIMENTO_DO_ANTEBRACO;
  const distancia = Math.max(Math.abs(braco - antebraco) + 1, Math.min(braco + antebraco - 1, Math.hypot(dx, dy)));

  const direcaoDoAlvo = emGraus(Math.atan2(-dx, dy));
  const aberturaNoOmbro = emGraus(Math.acos((braco ** 2 + distancia ** 2 - antebraco ** 2) / (2 * braco * distancia)));
  const aberturaNoCotovelo = emGraus(Math.acos((braco ** 2 + antebraco ** 2 - distancia ** 2) / (2 * braco * antebraco)));
  const sinal = ombro.lado * (cotoveloParaDentro ? 1 : -1);

  // A faixa evita que a animação gire o braço por trás do corpo ou por cima da cabeça.
  const limiteInferior = ombro.lado === 1 ? -120 : -240;
  let anguloDoOmbro = direcaoDoAlvo + sinal * aberturaNoOmbro;
  while (anguloDoOmbro <= limiteInferior) anguloDoOmbro += 360;
  while (anguloDoOmbro > limiteInferior + 360) anguloDoOmbro -= 360;

  return { ombro: anguloDoOmbro, cotovelo: -sinal * (180 - aberturaNoCotovelo) };
}

export function posicaoDaMao(ombro: Ponto, pose: PoseDoBraco): Ponto {
  const anguloDoBraco = emRadianos(pose.ombro);
  const anguloDoAntebraco = emRadianos(pose.ombro + pose.cotovelo);
  const cotovelo = {
    x: ombro.x - Math.sin(anguloDoBraco) * COMPRIMENTO_DO_BRACO,
    y: ombro.y + Math.cos(anguloDoBraco) * COMPRIMENTO_DO_BRACO,
  };
  return {
    x: cotovelo.x - Math.sin(anguloDoAntebraco) * COMPRIMENTO_DO_ANTEBRACO,
    y: cotovelo.y + Math.cos(anguloDoAntebraco) * COMPRIMENTO_DO_ANTEBRACO,
  };
}
```

- [ ] **Passo 4: Rodar e ver passar**

Rodar: `npm test --prefix web` → todos passando.

- [ ] **Passo 5: Commit**

```powershell
git add web/src/personagens/cinematica.ts web/src/personagens/cinematica.test.ts
git commit -m "Adiciona a cinemática inversa dos braços"
```

---

### Tarefa 5: Marcação SVG do esqueleto (TDD)

**Arquivos:**
- Criar: `web/src/personagens/marcacao.ts`
- Teste: `web/src/personagens/marcacao.test.ts`

A marcação é gerada uma única vez, na montagem do personagem. As peças animadas são identificadas por `data-parte` e as formas de boca por `data-boca`; os ids dos recortes dos olhos levam um prefixo para que dois personagens convivam na mesma página.

- [ ] **Passo 1: Escrever o teste que falha**

```ts
import { describe, expect, it } from 'vitest';
import { montarMarcacaoDoPersonagem } from './marcacao';
import type { FichaDePersonagem } from './tipos';

const ficha: FichaDePersonagem = {
  codigo: 'teste',
  nome: 'Teste',
  pele: { base: '#F3C29C', palpebra: '#E8AF86', orelha: '#EDB48C', pescoco: '#E3A982', nariz: '#D9946E', bochecha: '#F29A8A', opacidadeDaBochecha: 0.45 },
  sobrancelha: { cor: '#3B2219', espessura: 6 },
  bracos: { ombros: [118, 242], largura: 22, manga: '#F3B947' },
  camadas: { pernas: '<rect data-camada="pernas"/>', tronco: '<path data-camada="tronco"/>' },
};

describe('montarMarcacaoDoPersonagem', () => {
  it('usa o prefixo nos recortes dos olhos', () => {
    const marcacao = montarMarcacaoDoPersonagem(ficha, 'lia');

    expect(marcacao).toContain('id="lia-recorte-olho-esquerdo"');
    expect(marcacao).toContain('clip-path="url(#lia-recorte-olho-direito)"');
    expect(montarMarcacaoDoPersonagem(ficha, 'marcus')).not.toContain('lia-recorte');
  });

  it('inclui todas as formas de boca e visemas', () => {
    const marcacao = montarMarcacaoDoPersonagem(ficha, 'p');

    for (const forma of ['repouso', 'sorrisoTorto', 'sorriso', 'tristeza', 'duvida', 'espanto',
      'visema-X', 'visema-A', 'visema-E', 'visema-O', 'visema-U', 'visema-F', 'visema-L']) {
      expect(marcacao).toContain(`data-boca="${forma}"`);
    }
  });

  it('inclui as peças animadas', () => {
    const marcacao = montarMarcacaoDoPersonagem(ficha, 'p');

    for (const parte of ['corpo', 'tronco-superior', 'cabeca', 'olho-esquerdo', 'olho-direito', 'sobrancelha-esquerda',
      'sobrancelha-direita', 'braco-esquerdo', 'antebraco-esquerdo', 'braco-direito', 'antebraco-direito', 'dedo',
      'efeito-duvida', 'efeito-espanto', 'confete', 'sombra']) {
      expect(marcacao).toContain(`data-parte="${parte}"`);
    }
  });

  it('inclui as camadas da ficha', () => {
    const marcacao = montarMarcacaoDoPersonagem(ficha, 'p');

    expect(marcacao).toContain('data-camada="pernas"');
    expect(marcacao).toContain('data-camada="tronco"');
  });

  it('aplica a escala da ficha a partir do chão', () => {
    expect(montarMarcacaoDoPersonagem(ficha, 'p')).toContain('scale(1)');
    expect(montarMarcacaoDoPersonagem({ ...ficha, escala: 0.84 }, 'p')).toContain('scale(0.84)');
  });

  it('com manga longa pinta o antebraço com a manga e desenha o punho', () => {
    const longa = montarMarcacaoDoPersonagem({ ...ficha, bracos: { ...ficha.bracos, manga: '#A98BCB', mangaLonga: true, punho: '#9A7BBE' } }, 'p');

    expect(longa).toContain('fill="#9A7BBE"');
    expect(montarMarcacaoDoPersonagem(ficha, 'p')).not.toContain('fill="#9A7BBE"');
  });
});
```

- [ ] **Passo 2: Rodar e ver falhar**

Rodar: `npm test --prefix web` → FALHA ao resolver `./marcacao`.

- [ ] **Passo 3: Implementar `marcacao.ts`**

```ts
import type { Bracos, FichaDePersonagem, Lado } from './tipos';

export const LARGURA_DA_CENA = 360;
export const ALTURA_DA_CENA = 570;
export const ALTURA_DO_OMBRO = 262;
const CHAO = 552;

const BOCA = `
  <g data-parte="boca" fill="#7A2E2E" stroke="#7A3B2E" stroke-width="4" stroke-linecap="round" stroke-linejoin="round">
    <path data-boca="repouso" d="M170 210 Q180 217 190 210" fill="none"/>
    <path data-boca="sorrisoTorto" d="M169 212 Q182 215 192 206" fill="none" opacity="0"/>
    <g data-boca="sorriso" opacity="0" stroke="none"><path d="M162 204 Q180 236 198 204 Q180 209 162 204 Z"/><path d="M166 205 Q180 210 194 205 L193 209 Q180 214 167 209 Z" fill="#fff"/><ellipse cx="180" cy="223" rx="8" ry="4" fill="#E8737A"/></g>
    <path data-boca="tristeza" d="M170 217 Q180 208 190 217" fill="none" opacity="0"/>
    <path data-boca="duvida" d="M171 214 Q177 210 182 214 Q187 217 191 212" fill="none" opacity="0"/>
    <ellipse data-boca="espanto" cx="180" cy="215" rx="7" ry="9" stroke="none" opacity="0"/>
    <path data-boca="visema-X" d="M171 212 L189 212" fill="none" opacity="0"/>
    <g data-boca="visema-A" opacity="0" stroke="none"><ellipse cx="180" cy="213" rx="10" ry="9"/><ellipse cx="180" cy="218" rx="6" ry="2.5" fill="#E8737A"/></g>
    <ellipse data-boca="visema-E" cx="180" cy="212" rx="12" ry="5" stroke="none" opacity="0"/>
    <ellipse data-boca="visema-O" cx="180" cy="213" rx="7" ry="8.5" stroke="none" opacity="0"/>
    <ellipse data-boca="visema-U" cx="180" cy="213" rx="4.5" ry="5.5" stroke="none" opacity="0"/>
    <g data-boca="visema-F" opacity="0" stroke="none"><ellipse cx="180" cy="213" rx="10" ry="4"/><rect x="173" y="209" width="14" height="3.5" rx="1" fill="#fff"/></g>
    <ellipse data-boca="visema-L" cx="180" cy="213" rx="8" ry="5.5" stroke="none" opacity="0"/>
  </g>`;

function montarOlho(prefixo: string, lado: Lado, centroX: number, corDaPalpebra: string): string {
  return `
    <g data-parte="olho-${lado}"><g clip-path="url(#${prefixo}-recorte-olho-${lado})">
      <ellipse cx="${centroX}" cy="172" rx="15" ry="17" fill="#fff"/>
      <g data-parte="pupila"><circle cx="${centroX}" cy="174" r="11" fill="#2A1A14"/><circle cx="${centroX + 4}" cy="169" r="3.5" fill="#fff"/><circle cx="${centroX - 4}" cy="179" r="1.5" fill="#fff" opacity=".8"/></g>
      <rect data-parte="palpebra" x="${centroX - 18}" y="154" width="36" height="36" fill="${corDaPalpebra}"/>
    </g></g>`;
}

function montarBraco(lado: Lado, ombroX: number, bracos: Bracos, corDaPele: string, corDaMao: string): string {
  const largura = bracos.largura;
  const larguraDoAntebraco = largura - 2;
  const corDoBraco = bracos.mangaLonga ? bracos.manga : corDaPele;
  const punho = bracos.mangaLonga
    ? `<rect x="${ombroX - largura / 2}" y="364" width="${largura}" height="12" rx="5" fill="${bracos.punho ?? bracos.manga}"/>`
    : '';
  const dedo = lado === 'esquerdo'
    ? `<rect data-parte="dedo" x="${ombroX - 3}" y="388" width="6" height="13" rx="3" fill="${corDaMao}" opacity="0"/>`
    : '';
  return `
    <g data-parte="braco-${lado}">
      <rect x="${ombroX - largura / 2}" y="${ALTURA_DO_OMBRO}" width="${largura}" height="64" rx="${largura / 2}" fill="${corDoBraco}"/>
      <g data-parte="antebraco-${lado}">
        <rect x="${ombroX - larguraDoAntebraco / 2}" y="318" width="${larguraDoAntebraco}" height="${bracos.mangaLonga ? 56 : 66}" rx="${larguraDoAntebraco / 2}" fill="${corDoBraco}"/>
        ${punho}${dedo}
        <circle cx="${ombroX}" cy="384" r="12" fill="${corDaMao}"/>
      </g>
      <rect x="${ombroX - (largura + 6) / 2}" y="250" width="${largura + 6}" height="${bracos.mangaLonga ? 30 : 36}" rx="12" fill="${bracos.manga}"/>
    </g>`;
}

/** Conteúdo do `<svg>` de um personagem (viewBox 0 0 360 570). O prefixo isola os ids de cada personagem na página. */
export function montarMarcacaoDoPersonagem(ficha: FichaDePersonagem, prefixo: string): string {
  const { pele, camadas, sobrancelha, bracos } = ficha;
  const escala = ficha.escala ?? 1;
  const [ombroEsquerdo, ombroDireito] = bracos.ombros;
  return `
    <defs>
      <clipPath id="${prefixo}-recorte-olho-esquerdo"><ellipse cx="152" cy="172" rx="15" ry="17"/></clipPath>
      <clipPath id="${prefixo}-recorte-olho-direito"><ellipse cx="208" cy="172" rx="15" ry="17"/></clipPath>
    </defs>
    <ellipse data-parte="sombra" cx="180" cy="${CHAO}" rx="${90 * escala}" ry="9" fill="rgba(90,60,40,.14)"/>
    <g transform="translate(180 ${CHAO}) scale(${escala}) translate(-180 -${CHAO})">
      <g data-parte="corpo">
        <g data-parte="pernas">${camadas.pernas}</g>
        <g data-parte="tronco-superior">
          ${camadas.costas ?? ''}${camadas.tronco}
          <rect x="168" y="230" width="24" height="18" rx="6" fill="${pele.pescoco}"/>
          ${camadas.frenteDoTronco ?? ''}
          <g data-parte="cabeca">
            ${camadas.nuca ?? ''}
            ${camadas.rosto ?? `<ellipse cx="180" cy="172" rx="70" ry="72" fill="${pele.base}"/>`}
            <circle cx="111" cy="182" r="11" fill="${pele.orelha}"/><circle cx="249" cy="182" r="11" fill="${pele.orelha}"/>
            ${camadas.brincos ?? ''}
            <ellipse cx="140" cy="200" rx="12" ry="7" fill="${pele.bochecha}" opacity="${pele.opacidadeDaBochecha}"/>
            <ellipse cx="220" cy="200" rx="12" ry="7" fill="${pele.bochecha}" opacity="${pele.opacidadeDaBochecha}"/>
            ${camadas.sobRosto ?? ''}
            ${montarOlho(prefixo, 'esquerdo', 152, pele.palpebra)}${montarOlho(prefixo, 'direito', 208, pele.palpebra)}
            <path d="M176 192 Q180 196 184 192" fill="none" stroke="${pele.nariz}" stroke-width="3" stroke-linecap="round"/>
            ${BOCA}
            ${camadas.cabeloFrontal ?? ''}
            <path data-parte="sobrancelha-esquerda" d="M137 146 Q151 138 166 145" fill="none" stroke="${sobrancelha.cor}" stroke-width="${sobrancelha.espessura}" stroke-linecap="round"/>
            <path data-parte="sobrancelha-direita" d="M194 145 Q209 138 223 146" fill="none" stroke="${sobrancelha.cor}" stroke-width="${sobrancelha.espessura}" stroke-linecap="round"/>
            ${camadas.sobreRosto ?? ''}
          </g>
          ${montarBraco('esquerdo', ombroEsquerdo, bracos, pele.base, pele.orelha)}
          ${montarBraco('direito', ombroDireito, bracos, pele.base, pele.orelha)}
          <text data-parte="efeito-duvida" x="262" y="122" font-size="46" font-weight="900" fill="#8E5BB5" opacity="0" font-family="Nunito, Segoe UI, sans-serif">?</text>
          <g data-parte="efeito-espanto" opacity="0" stroke="#8E5BB5" stroke-width="5" stroke-linecap="round"><path d="M262 92 L272 76"/><path d="M270 104 L288 96"/><path d="M272 118 L290 120"/></g>
        </g>
      </g>
      <g data-parte="confete"></g>
    </g>`;
}
```

- [ ] **Passo 4: Rodar e ver passar**

Rodar: `npm test --prefix web` → todos passando.

- [ ] **Passo 5: Commit**

```powershell
git add web/src/personagens/marcacao.ts web/src/personagens/marcacao.test.ts
git commit -m "Adiciona a marcação SVG do esqueleto dos personagens"
```

---

### Tarefa 6: Fichas dos 6 personagens

**Arquivos:**
- Criar: `web/src/personagens/fichas/comum.ts`, `lia.ts`, `oliver.ts`, `grace.ts`, `theo.ts`, `priya.ts`, `marcus.ts`, `index.ts`
- Teste: `web/src/personagens/fichas/fichas.test.ts`

As fichas portam os dados validados no brainstorm, que estão em `prototipos/elenco-svg.html` no objeto `CAST` (Lia na linha ~112, Oliver ~152, Grace ~186, Theo ~229, Priya ~259, Marcus ~291).

**Regra de conversão do protótipo para `FichaDePersonagem`** (vale para os 5 personagens além da Lia, cujo código está completo abaixo):

| Protótipo (`CAST.<codigo>`) | Ficha |
|---|---|
| `name` | `nome` (e `codigo` = a chave: `oliver`, `grace`...) |
| `scale` | `escala` |
| `skin.base / lid / ear / neck / nose / cheek / cheekOp` | `pele.base / palpebra / orelha / pescoco / nariz / bochecha / opacidadeDaBochecha` |
| `brow.color / w` | `sobrancelha.cor / espessura` |
| `arms.sx / w / sleeve / long / cuff` | `bracos.ombros / largura / manga / mangaLonga / punho` |
| `overrides.neutral = { lid: .3, mouth: 'm-smirk' }` (Oliver) | `expressoesProprias: { neutra: { palpebra: 0.3, boca: 'sorrisoTorto' } }` |
| `legs`, `back`, `torso`, `torsoFront`, `headBack`, `face`, `earrings`, `faceUnder`, `hairFront`, `faceOver` | `camadas.pernas`, `costas`, `tronco`, `frenteDoTronco`, `nuca`, `rosto`, `brincos`, `sobRosto`, `cabeloFrontal`, `sobreRosto` — **copiar o texto SVG sem alterar nada** |
| `${shoes('<cor>')}` dentro de `legs` | `${sapatos('<cor>')}` |
| o `<path d="M140 532 L152 530 ...` (cadarços) dentro de `legs` | `${CADARCOS}` |
| camadas vazias (`back: ''`, `torsoFront: ''`) | omitir o campo |
| `role`, `voice`, `lines` | não entram na ficha (são da história e da voz, entregas 03 e 05) |

- [ ] **Passo 1: Criar `fichas/comum.ts`**

```ts
export function sapatos(cor: string, corDaSola = '#FFFFFF'): string {
  return `
    <path d="M114 546 C112 530 130 524 150 526 C166 528 178 536 180 546 Z" fill="${cor}"/>
    <path d="M180 546 C182 536 194 528 210 526 C230 524 248 530 246 546 Z" fill="${cor}"/>
    <rect x="112" y="542" width="70" height="7" rx="3" fill="${corDaSola}"/><rect x="178" y="542" width="70" height="7" rx="3" fill="${corDaSola}"/>`;
}

export const CADARCOS =
  '<path d="M140 532 L152 530 M144 538 L156 536 M208 530 L220 532 M204 536 L216 538" stroke="#fff" stroke-width="2" stroke-linecap="round"/>';
```

- [ ] **Passo 2: Criar `fichas/lia.ts`** (exemplo completo da conversão)

```ts
import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

export const lia: FichaDePersonagem = {
  codigo: 'lia',
  nome: 'Lia',
  pele: { base: '#F3C29C', palpebra: '#E8AF86', orelha: '#EDB48C', pescoco: '#E3A982', nariz: '#D9946E', bochecha: '#F29A8A', opacidadeDaBochecha: 0.45 },
  sobrancelha: { cor: '#3B2219', espessura: 6 },
  bracos: { ombros: [118, 242], largura: 22, manga: '#F3B947' },
  camadas: {
    pernas: `
      <rect x="112" y="346" width="136" height="12" fill="#4F76BB"/>
      <path d="M112 352 L248 352 L250 508 L184 508 L180 384 L176 508 L110 508 Z" fill="#5B83C9"/>
      <rect x="108" y="498" width="70" height="20" rx="4" fill="#7FA3DE"/><rect x="182" y="498" width="70" height="20" rx="4" fill="#7FA3DE"/>
      <rect x="126" y="516" width="40" height="12" fill="#FFFFFF"/><rect x="194" y="516" width="40" height="12" fill="#FFFFFF"/>
      ${sapatos('#F07C9B')}`,
    costas: `
      <rect x="82" y="298" width="12" height="42" rx="5" fill="#E9A6C4" transform="rotate(-12 88 320)"/>
      <rect x="97" y="292" width="12" height="46" rx="5" fill="#9DB7E6" transform="rotate(-5 103 316)"/>
      <rect x="70" y="326" width="68" height="78" rx="10" fill="#F6F0E4"/>
      <rect x="84" y="352" width="26" height="22" rx="6" fill="#DCCDB9"/>`,
    tronco: `
      <path d="M116 266 C116 252 134 244 158 242 L202 242 C226 244 244 252 244 266 L248 356 L112 356 Z" fill="#F3B947"/>
      <path d="M162 242 Q180 260 198 242 Z" fill="#E3A982"/>
      <path d="M150 304 L166 276 L182 304 Z" fill="#F28AA0"/>
      <circle cx="202" cy="282" r="7" fill="#6E95D6"/><circle cx="216" cy="292" r="4" fill="#6E95D6"/>
      <path d="M196 306 L205 297 L214 306 L205 315 Z" fill="#4FA59A"/>`,
    frenteDoTronco: `
      <path d="M122 252 C110 278 100 304 94 330" fill="none" stroke="#EFE6D6" stroke-width="6" stroke-linecap="round"/>
      <path d="M134 256 C132 284 130 308 128 330" fill="none" stroke="#EFE6D6" stroke-width="6" stroke-linecap="round"/>`,
    nuca: `
      <circle cx="180" cy="74" r="27" fill="#4A2C21"/>
      <path d="M196 56 Q216 46 210 70" fill="none" stroke="#4A2C21" stroke-width="3" stroke-linecap="round"/>
      <path d="M94 232 C82 150 110 88 180 88 C250 88 278 150 266 232 C258 246 240 246 234 236 L126 236 C120 246 102 246 94 232 Z" fill="#4A2C21"/>`,
    brincos: '<circle cx="112" cy="199" r="6" fill="#FDFBF6"/><circle cx="248" cy="199" r="6" fill="#FDFBF6"/>',
    cabeloFrontal: '<path d="M110 160 C104 116 138 94 182 94 C228 94 258 120 252 162 C244 140 226 124 204 118 C192 127 168 131 140 129 C126 133 116 145 110 160 Z" fill="#4A2C21"/>',
  },
};
```

Antes de seguir, comparar cada camada da Lia com `CAST.lia` no protótipo: devem ser idênticas.

- [ ] **Passo 3: Criar `oliver.ts`, `grace.ts`, `theo.ts`, `priya.ts`, `marcus.ts`**

Um arquivo por personagem, no mesmo formato da Lia (`export const oliver: FichaDePersonagem = { ... }`), aplicando a tabela de conversão a `CAST.oliver`, `CAST.grace`, `CAST.theo`, `CAST.priya` e `CAST.marcus`. Importar `sapatos` e, quando o protótipo tiver cadarços (Oliver e Marcus), `CADARCOS`. Theo tem `escala: 0.84`; Grace e Priya têm `mangaLonga: true` e `punho`; Oliver tem `expressoesProprias`.

- [ ] **Passo 4: Criar `fichas/index.ts`**

```ts
import type { FichaDePersonagem } from '../tipos';
import { grace } from './grace';
import { lia } from './lia';
import { marcus } from './marcus';
import { oliver } from './oliver';
import { priya } from './priya';
import { theo } from './theo';

export const ELENCO: FichaDePersonagem[] = [lia, oliver, grace, theo, priya, marcus];

export function obterFicha(codigo: string): FichaDePersonagem | undefined {
  return ELENCO.find(ficha => ficha.codigo === codigo);
}
```

- [ ] **Passo 5: Escrever o teste `fichas/fichas.test.ts` e rodar**

```ts
import { describe, expect, it } from 'vitest';
import { montarMarcacaoDoPersonagem } from '../marcacao';
import { ELENCO, obterFicha } from './index';

describe('fichas do elenco', () => {
  it('tem os seis personagens fixos com os mesmos códigos do banco', () => {
    expect(ELENCO.map(ficha => ficha.codigo)).toEqual(['lia', 'oliver', 'grace', 'theo', 'priya', 'marcus']);
  });

  it('gera marcação completa para cada personagem', () => {
    for (const ficha of ELENCO) {
      const marcacao = montarMarcacaoDoPersonagem(ficha, ficha.codigo);

      expect(marcacao, ficha.codigo).not.toContain('undefined');
      expect(marcacao, ficha.codigo).not.toContain('${');
    }
  });

  it('guarda as particularidades de cada personagem', () => {
    expect(obterFicha('theo')?.escala).toBe(0.84);
    expect(obterFicha('grace')?.bracos.mangaLonga).toBe(true);
    expect(obterFicha('oliver')?.expressoesProprias?.neutra?.boca).toBe('sorrisoTorto');
    expect(obterFicha('ninguem')).toBeUndefined();
  });
});
```

Rodar: `npm test --prefix web` → todos passando. (O teste é escrito depois das fichas porque elas são dados portados; ele protege contra erro de conversão.)

- [ ] **Passo 6: Commit**

```powershell
git add web/src/personagens/fichas
git commit -m "Adiciona as fichas dos seis personagens do elenco"
```

---

### Tarefa 7: Classe `Personagem` (TDD)

**Arquivos:**
- Criar: `web/src/personagens/personagem.ts`
- Teste: `web/src/personagens/personagem.test.ts`

O teste roda com DOM simulado (happy-dom) e com o GSAP substituído por um dublê, porque o objetivo é verificar o estado do SVG e da classe, não a animação em si (que é conferida na vitrine).

- [ ] **Passo 1: Escrever o teste que falha**

```ts
// @vitest-environment happy-dom
import { beforeEach, describe, expect, it, vi } from 'vitest';

vi.mock('gsap', () => {
  const criarAnimacao = () => {
    const animacao: Record<string, unknown> = { kill: vi.fn() };
    animacao.to = vi.fn(() => animacao);
    animacao.call = vi.fn(() => animacao);
    return animacao;
  };
  return {
    gsap: {
      set: vi.fn(),
      to: vi.fn(criarAnimacao),
      fromTo: vi.fn(criarAnimacao),
      timeline: vi.fn(criarAnimacao),
      killTweensOf: vi.fn(),
    },
  };
});

import { gsap } from 'gsap';
import { lia } from './fichas/lia';
import { Personagem } from './personagem';

function criarSvg(): SVGSVGElement {
  const svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
  document.body.append(svg);
  return svg;
}

function bocasVisiveis(svg: SVGSVGElement): (string | null)[] {
  return [...svg.querySelectorAll<SVGElement>('[data-boca]')]
    .filter(elemento => elemento.style.opacity === '1')
    .map(elemento => elemento.getAttribute('data-boca'));
}

describe('Personagem', () => {
  beforeEach(() => {
    vi.useFakeTimers();
    vi.clearAllMocks();
    document.body.innerHTML = '';
  });

  it('monta o esqueleto da ficha dentro do svg', () => {
    const svg = criarSvg();

    new Personagem(svg, lia);

    expect(svg.querySelector('[data-parte="cabeca"]')).not.toBeNull();
    expect(svg.querySelectorAll('[data-parte="palpebra"]')).toHaveLength(2);
    expect(svg.getAttribute('viewBox')).toBe('0 0 360 570');
  });

  it('começa neutro, com a boca de repouso', () => {
    const svg = criarSvg();

    const personagem = new Personagem(svg, lia);

    expect(personagem.expressao).toBe('neutra');
    expect(bocasVisiveis(svg)).toEqual(['repouso']);
  });

  it('mostra a boca da expressão escolhida', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);

    personagem.definirExpressao('feliz');

    expect(personagem.expressao).toBe('feliz');
    expect(bocasVisiveis(svg)).toEqual(['sorriso']);
  });

  it('enquanto fala, a troca de expressão não tira a boca de fala', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);

    personagem.comecarAFalar();
    personagem.mostrarBoca('visema-A');
    personagem.definirExpressao('triste');

    expect(bocasVisiveis(svg)).toEqual(['visema-A']);

    personagem.pararDeFalar();

    expect(bocasVisiveis(svg)).toEqual(['tristeza']);
  });

  it('para de piscar e limpa o svg ao ser destruído', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);

    personagem.destruir();
    const chamadasAntes = vi.mocked(gsap.timeline).mock.calls.length;
    vi.advanceTimersByTime(20000);

    expect(vi.mocked(gsap.timeline).mock.calls.length).toBe(chamadasAntes);
    expect(svg.innerHTML).toBe('');
  });
});
```

- [ ] **Passo 2: Rodar e ver falhar**

Rodar: `npm test --prefix web` → FALHA ao resolver `./personagem`.

- [ ] **Passo 3: Implementar `personagem.ts`**

```ts
import { gsap } from 'gsap';
import { calcularPoseDoBraco, COMPRIMENTO_DO_BRACO, type Ombro, type Ponto, type PoseDoBraco } from './cinematica';
import { resolverExpressoes } from './expressoes';
import { ALTURA_DA_CENA, ALTURA_DO_OMBRO, LARGURA_DA_CENA, montarMarcacaoDoPersonagem } from './marcacao';
import type { Expressao, FichaDePersonagem, FormaDaBoca, Lado, NomeDaExpressao, Visema } from './tipos';
import { sequenciaDeVisemas } from './visemas';

interface EstadoDoBraco extends PoseDoBraco {
  ombroNoSvg: Ombro;
  repouso: PoseDoBraco;
  elementoDoBraco: SVGGElement;
  elementoDoAntebraco: SVGGElement;
}

const CORES_DO_CONFETE = ['#F3B947', '#6E95D6', '#4FA59A', '#F28AA0'];

/** Um personagem montado num `<svg>`: monta a marcação uma vez e anima as peças com GSAP. */
export class Personagem {
  readonly ficha: FichaDePersonagem;
  /** Braço usado nos gestos de fala; depende do lado em que o personagem está no palco. */
  bracoQueGesticula: Lado = 'direito';

  private readonly raiz: SVGSVGElement;
  private readonly expressoes: Record<NomeDaExpressao, Expressao>;
  private readonly bracos: Record<Lado, EstadoDoBraco>;
  private expressaoAtual: NomeDaExpressao = 'neutra';
  private olharPadrao: [number, number] = [0, 0];
  private falando = false;
  private destruido = false;
  private temporizadorDaPiscada?: ReturnType<typeof setTimeout>;
  private linhaDaPalavra?: gsap.core.Timeline;
  private linhaDoGesto?: gsap.core.Timeline;

  constructor(raiz: SVGSVGElement, ficha: FichaDePersonagem, prefixo = ficha.codigo) {
    this.raiz = raiz;
    this.ficha = ficha;
    if (!raiz.hasAttribute('viewBox')) {
      raiz.setAttribute('viewBox', `0 0 ${LARGURA_DA_CENA} ${ALTURA_DA_CENA}`);
    }
    raiz.innerHTML = montarMarcacaoDoPersonagem(ficha, prefixo);
    this.expressoes = resolverExpressoes(ficha);

    const [ombroEsquerdo, ombroDireito] = ficha.bracos.ombros;
    this.bracos = {
      esquerdo: this.criarEstadoDoBraco('esquerdo', { x: ombroEsquerdo, y: ALTURA_DO_OMBRO, lado: 1 }, { ombro: 8, cotovelo: -4 }),
      direito: this.criarEstadoDoBraco('direito', { x: ombroDireito, y: ALTURA_DO_OMBRO, lado: -1 }, { ombro: -8, cotovelo: 4 }),
    };
    this.aplicarBraco('esquerdo');
    this.aplicarBraco('direito');

    gsap.set(this.parte('cabeca'), { transformOrigin: '50% 95%' });
    gsap.set(this.parte('corpo'), { transformOrigin: '50% 100%' });
    gsap.set(
      [this.parte('olho-esquerdo'), this.parte('olho-direito'), this.parte('sobrancelha-esquerda'),
        this.parte('sobrancelha-direita'), this.parte('efeito-duvida'), this.parte('efeito-espanto')],
      { transformOrigin: '50% 50%' },
    );
    gsap.set(this.partes('palpebra'), { transformOrigin: '50% 0%', scaleY: 0 });
    gsap.to(this.parte('tronco-superior'), { y: -2.5, duration: 1.6 + Math.random() * 0.4, repeat: -1, yoyo: true, ease: 'sine.inOut' });

    this.definirExpressao('neutra');
    this.temporizadorDaPiscada = setTimeout(() => this.piscar(), 1200 + Math.random() * 1500);
  }

  get expressao(): NomeDaExpressao {
    return this.expressaoAtual;
  }

  definirExpressao(nome: NomeDaExpressao): void {
    const expressao = this.expressoes[nome];
    this.expressaoAtual = nome;

    gsap.to(this.parte('sobrancelha-esquerda'), { y: expressao.sobrancelhaEsquerda.y, rotation: expressao.sobrancelhaEsquerda.rotacao, duration: 0.3, ease: 'power2.out' });
    gsap.to(this.parte('sobrancelha-direita'), { y: expressao.sobrancelhaDireita.y, rotation: expressao.sobrancelhaDireita.rotacao, duration: 0.3, ease: 'power2.out' });
    gsap.to([this.parte('olho-esquerdo'), this.parte('olho-direito')], { scale: expressao.escalaDosOlhos, duration: 0.3, ease: 'back.out(2)' });
    gsap.to(this.partes('palpebra'), { scaleY: expressao.palpebra, duration: 0.25 });
    gsap.to(this.parte('cabeca'), { rotation: expressao.inclinacao, duration: 0.4, ease: 'power2.out' });
    const [olharX, olharY] = expressao.olhar ?? this.olharPadrao;
    gsap.to(this.partes('pupila'), { x: olharX, y: olharY, duration: 0.3, overwrite: 'auto' });
    gsap.to(this.parte('dedo'), { opacity: expressao.gesto === 'queixo' ? 1 : 0, duration: 0.15 });
    if (!this.falando) {
      this.mostrarBoca(expressao.boca);
    }
    this.posicionarBracos(expressao);
    this.mostrarEfeito(expressao);
  }

  /** Olhar usado quando a expressão não define um (ex.: um personagem olhando para o outro no palco). */
  definirOlharPadrao(olhar: [number, number]): void {
    this.olharPadrao = olhar;
    this.definirExpressao(this.expressaoAtual);
  }

  mostrarBoca(forma: FormaDaBoca | `visema-${Visema}`): void {
    this.raiz.querySelectorAll<SVGElement>('[data-boca]').forEach(elemento => {
      elemento.style.opacity = elemento.getAttribute('data-boca') === forma ? '1' : '0';
    });
  }

  animarPalavra(palavra: string, segundosPorLetra: number): void {
    this.linhaDaPalavra?.kill();
    const linha = gsap.timeline();
    for (const mudanca of sequenciaDeVisemas(palavra, segundosPorLetra)) {
      linha.call(() => this.mostrarBoca(`visema-${mudanca.visema}`), [], mudanca.tempo);
    }
    this.linhaDaPalavra = linha;
  }

  comecarAFalar(): void {
    this.falando = true;
    const gesto = this.expressoes[this.expressaoAtual].gesto;
    const lado = this.bracoQueGesticula;
    if (gesto === 'rosto' || (gesto === 'queixo' && lado === 'esquerdo')) {
      return;
    }
    const braco = this.bracos[lado];
    const sentido = lado === 'direito' ? 1 : -1;
    const ida = calcularPoseDoBraco(braco.ombroNoSvg, { x: braco.ombroNoSvg.x + 44 * sentido, y: 312 }, false);
    const volta = calcularPoseDoBraco(braco.ombroNoSvg, { x: braco.ombroNoSvg.x + 52 * sentido, y: 290 }, false);
    this.linhaDoGesto = gsap.timeline({ repeat: -1, yoyo: true })
      .to(braco, { ombro: ida.ombro, cotovelo: ida.cotovelo, duration: 0.45, ease: 'sine.inOut', onUpdate: () => this.aplicarBraco(lado) })
      .to(braco, { ombro: volta.ombro, cotovelo: volta.cotovelo, duration: 0.45, ease: 'sine.inOut', onUpdate: () => this.aplicarBraco(lado) });
  }

  pararDeFalar(): void {
    this.falando = false;
    this.linhaDaPalavra?.kill();
    this.linhaDaPalavra = undefined;
    this.linhaDoGesto?.kill();
    this.linhaDoGesto = undefined;
    this.definirExpressao(this.expressaoAtual);
  }

  comemorar(): void {
    this.definirExpressao('feliz');
    this.lancarConfete();
    const { esquerdo, direito } = this.bracos;
    this.moverBracoPara('esquerdo', { x: esquerdo.ombroNoSvg.x - 36, y: 166 }, false, 0.25, 'back.out(2)');
    this.moverBracoPara('direito', { x: direito.ombroNoSvg.x + 36, y: 166 }, false, 0.25, 'back.out(2)');
    const corpo = this.parte('corpo');
    gsap.timeline()
      .to(corpo, { scaleY: 0.92, scaleX: 1.05, duration: 0.1 })
      .to(corpo, { y: -30, scaleY: 1.03, scaleX: 0.98, duration: 0.24, ease: 'power2.out' })
      .to(corpo, { y: 0, scaleY: 1, scaleX: 1, duration: 0.24, ease: 'power2.in' })
      .to(corpo, { scaleY: 0.95, scaleX: 1.03, duration: 0.07 })
      .to(corpo, { scaleY: 1, scaleX: 1, duration: 0.35, ease: 'elastic.out(1, .4)' })
      .call(() => this.definirExpressao('feliz'));
  }

  lamentar(): void {
    this.definirExpressao('triste');
    gsap.to(this.parte('cabeca'), { keyframes: { x: [0, -7, 7, -5, 5, 0] }, duration: 0.55, ease: 'none' });
  }

  destruir(): void {
    this.destruido = true;
    clearTimeout(this.temporizadorDaPiscada);
    this.linhaDaPalavra?.kill();
    this.linhaDoGesto?.kill();
    gsap.killTweensOf([this.bracos.esquerdo, this.bracos.direito]);
    gsap.killTweensOf(this.raiz.querySelectorAll('*'));
    this.raiz.innerHTML = '';
  }

  private criarEstadoDoBraco(lado: Lado, ombroNoSvg: Ombro, repouso: PoseDoBraco): EstadoDoBraco {
    return {
      ...repouso,
      ombroNoSvg,
      repouso,
      elementoDoBraco: this.parte(`braco-${lado}`) as SVGGElement,
      elementoDoAntebraco: this.parte(`antebraco-${lado}`) as SVGGElement,
    };
  }

  private parte(nome: string): Element {
    const elemento = this.raiz.querySelector(`[data-parte="${nome}"]`);
    if (!elemento) {
      throw new Error(`Peça "${nome}" não encontrada no personagem ${this.ficha.codigo}.`);
    }
    return elemento;
  }

  private partes(nome: string): NodeListOf<Element> {
    return this.raiz.querySelectorAll(`[data-parte="${nome}"]`);
  }

  private aplicarBraco(lado: Lado): void {
    const braco = this.bracos[lado];
    const { x, y } = braco.ombroNoSvg;
    braco.elementoDoBraco.setAttribute('transform', `rotate(${braco.ombro} ${x} ${y})`);
    braco.elementoDoAntebraco.setAttribute('transform', `rotate(${braco.cotovelo} ${x} ${y + COMPRIMENTO_DO_BRACO})`);
  }

  private moverBraco(lado: Lado, pose: PoseDoBraco, duracao = 0.35, suavizacao = 'power2.out'): void {
    gsap.to(this.bracos[lado], {
      ombro: pose.ombro,
      cotovelo: pose.cotovelo,
      duration: duracao,
      ease: suavizacao,
      overwrite: true,
      onUpdate: () => this.aplicarBraco(lado),
    });
  }

  private moverBracoPara(lado: Lado, alvo: Ponto, cotoveloParaDentro: boolean, duracao: number, suavizacao: string): void {
    this.moverBraco(lado, calcularPoseDoBraco(this.bracos[lado].ombroNoSvg, alvo, cotoveloParaDentro), duracao, suavizacao);
  }

  private posicionarBracos(expressao: Expressao): void {
    const gesticulando = (lado: Lado) => this.falando && this.linhaDoGesto !== undefined && this.bracoQueGesticula === lado;
    if (expressao.gesto === 'queixo') {
      this.moverBracoPara('esquerdo', { x: 168, y: 238 }, true, 0.4, 'back.out(1.4)');
      if (!gesticulando('direito')) this.moverBraco('direito', this.bracos.direito.repouso, 0.4, 'power2.inOut');
    } else if (expressao.gesto === 'rosto') {
      this.moverBracoPara('esquerdo', { x: 142, y: 206 }, false, 0.4, 'back.out(1.6)');
      this.moverBracoPara('direito', { x: 218, y: 206 }, false, 0.4, 'back.out(1.6)');
    } else {
      for (const lado of ['esquerdo', 'direito'] as const) {
        if (!gesticulando(lado)) this.moverBraco(lado, this.bracos[lado].repouso, 0.4, 'power2.inOut');
      }
    }
  }

  private mostrarEfeito(expressao: Expressao): void {
    for (const [parte, efeito] of [['efeito-duvida', 'duvida'], ['efeito-espanto', 'espanto']] as const) {
      const elemento = this.parte(parte);
      if (expressao.efeito === efeito) {
        gsap.fromTo(elemento, { opacity: 0, scale: 0.4 }, { opacity: 1, scale: 1, duration: 0.35, ease: 'back.out(3)' });
      } else {
        gsap.to(elemento, { opacity: 0, duration: 0.15 });
      }
    }
  }

  private lancarConfete(): void {
    const camada = this.parte('confete');
    CORES_DO_CONFETE.concat(CORES_DO_CONFETE, CORES_DO_CONFETE).forEach((cor, indice, todas) => {
      const ponto = document.createElementNS('http://www.w3.org/2000/svg', 'circle');
      ponto.setAttribute('cx', '180');
      ponto.setAttribute('cy', '130');
      ponto.setAttribute('r', String(3 + Math.random() * 4));
      ponto.setAttribute('fill', cor);
      camada.append(ponto);
      const angulo = (indice / todas.length) * Math.PI * 2;
      const alcance = 90 + Math.random() * 40;
      gsap.fromTo(ponto, { x: 0, y: 0, opacity: 1 }, {
        x: Math.cos(angulo) * alcance, y: Math.sin(angulo) * alcance, opacity: 0,
        duration: 0.85, ease: 'power2.out', onComplete: () => ponto.remove(),
      });
    });
  }

  private piscar(): void {
    if (this.destruido) {
      return;
    }
    const abertura = this.expressoes[this.expressaoAtual].palpebra;
    gsap.timeline()
      .to(this.partes('palpebra'), { scaleY: 1, duration: 0.07 })
      .to(this.partes('palpebra'), { scaleY: abertura, duration: 0.09 });
    this.temporizadorDaPiscada = setTimeout(() => this.piscar(), 1800 + Math.random() * 3200);
  }
}
```

Se o TypeScript reclamar de `gsap.core.Timeline` como tipo, usar `ReturnType<typeof gsap.timeline>`.

- [ ] **Passo 4: Rodar e ver passar; checar tipos**

Rodar: `npm test --prefix web` → todos passando. Rodar `npm run build --prefix web` → `tsc` sem erros.

- [ ] **Passo 5: Commit**

```powershell
git add web/src/personagens/personagem.ts web/src/personagens/personagem.test.ts
git commit -m "Adiciona a classe Personagem com expressões, fala, gestos e reações"
```

---

### Tarefa 8: Vitrine do elenco

**Arquivos:**
- Criar: `web/vitrine.html`, `web/src/vitrine.ts`, `web/src/vitrine.css`
- Modificar: `web/vite.config.ts`

- [ ] **Passo 1: Segunda entrada no `vite.config.ts`**

```ts
import { fileURLToPath } from 'node:url';
import { defineConfig } from 'vitest/config';

export default defineConfig({
  server: {
    host: true,
    port: 5173,
    proxy: { '/api': 'http://localhost:5100' },
  },
  build: {
    rollupOptions: {
      input: {
        inicio: fileURLToPath(new URL('./index.html', import.meta.url)),
        vitrine: fileURLToPath(new URL('./vitrine.html', import.meta.url)),
      },
    },
  },
  test: { environment: 'node' },
});
```

Se o Vite 8 avisar que `rollupOptions` foi renomeado, usar o nome indicado no aviso (ex.: `rolldownOptions`) com o mesmo conteúdo.

- [ ] **Passo 2: Criar `web/vitrine.html`**

```html
<!doctype html>
<html lang="pt-BR">
  <head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <title>Idioma · Vitrine do elenco</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Nunito:wght@600;700;800;900&display=swap" />
  </head>
  <body>
    <main class="vitrine">
      <h1>Vitrine do elenco</h1>
      <nav class="vitrine-elenco" id="elenco" aria-label="Personagem"></nav>
      <section class="vitrine-palco">
        <svg id="palco" role="img" aria-label="Personagem"></svg>
      </section>
      <section class="vitrine-controles">
        <div class="vitrine-grupo" id="expressoes" aria-label="Expressões"></div>
        <div class="vitrine-grupo">
          <button type="button" id="falar">Demonstrar fala</button>
          <button type="button" id="comemorar">Acertou</button>
          <button type="button" id="lamentar">Errou</button>
        </div>
      </section>
    </main>
    <script type="module" src="/src/vitrine.ts"></script>
  </body>
</html>
```

- [ ] **Passo 3: Criar `web/src/vitrine.ts`**

```ts
import './estilos.css';
import './vitrine.css';
import { NOMES_DAS_EXPRESSOES } from './personagens/expressoes';
import { ELENCO } from './personagens/fichas';
import { Personagem } from './personagens/personagem';
import type { NomeDaExpressao } from './personagens/tipos';

const ROTULOS: Record<NomeDaExpressao, string> = {
  neutra: 'Neutra', feliz: 'Feliz', triste: 'Triste', confusa: 'Confusa', surpresa: 'Surpresa',
};
const FRASE_DE_DEMONSTRACAO = 'Hello! Nice to meet you.';
const SEGUNDOS_POR_LETRA = 0.07;

const palco = document.querySelector<SVGSVGElement>('#palco')!;
const elenco = document.querySelector<HTMLElement>('#elenco')!;
const expressoes = document.querySelector<HTMLElement>('#expressoes')!;
let atual: Personagem | null = null;

function criarBotao(texto: string, aoClicar: () => void): HTMLButtonElement {
  const botao = document.createElement('button');
  botao.type = 'button';
  botao.textContent = texto;
  botao.addEventListener('click', aoClicar);
  return botao;
}

function marcarAtivo(grupo: HTMLElement, indice: number): void {
  [...grupo.children].forEach((filho, posicao) => filho.classList.toggle('ativo', posicao === indice));
}

function carregar(indice: number): void {
  atual?.destruir();
  atual = new Personagem(palco, ELENCO[indice]);
  marcarAtivo(elenco, indice);
  marcarAtivo(expressoes, 0);
}

function demonstrarFala(): void {
  const personagem = atual;
  if (!personagem) return;
  personagem.comecarAFalar();
  let inicio = 0;
  for (const palavra of FRASE_DE_DEMONSTRACAO.split(' ')) {
    setTimeout(() => { if (atual === personagem) personagem.animarPalavra(palavra, SEGUNDOS_POR_LETRA); }, inicio * 1000);
    inicio += palavra.replace(/[^a-z]/gi, '').length * SEGUNDOS_POR_LETRA + (/[.!?,]$/.test(palavra) ? 0.25 : 0.08);
  }
  setTimeout(() => { if (atual === personagem) personagem.pararDeFalar(); }, inicio * 1000);
}

ELENCO.forEach((ficha, indice) => elenco.append(criarBotao(ficha.nome, () => carregar(indice))));
NOMES_DAS_EXPRESSOES.forEach((nome, indice) => expressoes.append(criarBotao(ROTULOS[nome], () => {
  atual?.definirExpressao(nome);
  marcarAtivo(expressoes, indice);
})));
document.querySelector('#falar')!.addEventListener('click', demonstrarFala);
document.querySelector('#comemorar')!.addEventListener('click', () => atual?.comemorar());
document.querySelector('#lamentar')!.addEventListener('click', () => atual?.lamentar());

carregar(0);
```

- [ ] **Passo 4: Criar `web/src/vitrine.css`**

```css
.vitrine { display: grid; gap: 16px; }
.vitrine h1 { margin: 0; font-size: 24px; font-weight: 900; }

.vitrine-elenco, .vitrine-grupo { display: flex; flex-wrap: wrap; gap: 8px; }
.vitrine-controles { display: grid; gap: 10px; }

.vitrine button {
  border: 2px solid var(--linha); border-bottom-width: 4px; background: var(--superficie); color: var(--tinta);
  border-radius: 999px; padding: 8px 14px; font: inherit; font-weight: 800; cursor: pointer;
}
.vitrine button.ativo { background: var(--destaque); border-color: var(--destaque); color: #fff; }
.vitrine button:focus-visible { outline: 3px solid var(--destaque); outline-offset: 2px; }

.vitrine-palco {
  display: grid; place-items: center; padding: 16px; border-radius: 20px;
  background: linear-gradient(#FBF6EF 0 72%, #EFE2D2 72% 100%);
}
#palco { width: min(100%, 320px); height: auto; overflow: visible; }
```

- [ ] **Passo 5: Conferir build e vitrine**

Rodar: `npm run build --prefix web` → `tsc` sem erros e o build gerando `dist/index.html` e `dist/vitrine.html`.

Rodar `npm run dev --prefix web` e abrir `http://localhost:5173/vitrine.html`. Conferir, para cada um dos 6 personagens: as 5 expressões (confusa com a mão no queixo e "?", surpresa com as mãos no rosto), "Demonstrar fala" (boca mexendo e braço gesticulando), "Acertou" (pulo com confete) e "Errou" (balança a cabeça). Conferir também na largura de celular (390 px). Se for possível, tirar prints com o Edge em modo headless (`--user-data-dir` temporário fora do repositório) e olhar.

- [ ] **Passo 6: Commit**

```powershell
git add web/vitrine.html web/src/vitrine.ts web/src/vitrine.css web/vite.config.ts
git commit -m "Adiciona a vitrine do elenco animado"
```

---

### Tarefa 9: Documentação

**Arquivos:**
- Criar: `docs/camadas/personagens.md`, `docs/guias/criar-um-personagem.md`
- Modificar: `docs/camadas/front.md`, `docs/README.md`, `CLAUDE.md`

- [ ] **Passo 1: Criar `docs/camadas/personagens.md`**

````markdown
# Kit de personagens (`web/src/personagens/`)

Os personagens são desenhados em SVG no próprio código e animados com GSAP (ver [ADR 004](../decisoes/004-personagens-em-svg-com-gsap.md)). Um **esqueleto comum** recebe uma **ficha** por personagem: o esqueleto sabe piscar, falar, mudar de expressão e gesticular; a ficha diz como o personagem é.

## Arquivos

| Arquivo | Responsabilidade |
|---|---|
| `tipos.ts` | Tipos do kit: ficha, expressão, formas de boca, visemas |
| `expressoes.ts` | As 5 expressões base e a mescla com o que a ficha sobrescreve |
| `visemas.ts` | Formato da boca para cada letra e a sequência de formatos de uma palavra |
| `cinematica.ts` | Cinemática inversa: os ângulos de ombro e cotovelo para a mão chegar a um ponto |
| `marcacao.ts` | Monta o SVG de uma ficha (chamado uma única vez, na montagem) |
| `personagem.ts` | Classe `Personagem`: anima um personagem montado num `<svg>` |
| `fichas/` | Uma ficha por personagem e o `ELENCO` |

## A ficha (`FichaDePersonagem`)

| Campo | O que define |
|---|---|
| `codigo`, `nome` | Identificação; o código é o mesmo da tabela `Personagens` do banco |
| `escala` | Tamanho relativo, a partir do chão (o Theo é 0,84) |
| `pele` | Cores da pele, pálpebra, orelha (também usada nas mãos), pescoço, nariz e bochecha |
| `sobrancelha` | Cor e espessura |
| `bracos` | Posição dos ombros, largura, cor da manga; `mangaLonga` e `punho` para mangas compridas |
| `expressoesProprias` | Ajustes numa expressão (a neutra do Oliver tem pálpebras baixas e sorriso torto) |
| `camadas` | Trechos de SVG próprios do personagem: pernas, costas, tronco, frente do tronco, nuca, rosto, brincos, sob o rosto, cabelo frontal, sobre o rosto |

A cena tem `viewBox="0 0 360 570"`, chão em y = 552, ombros em y = 262 e olhos em (152, 172) e (208, 172). As camadas precisam respeitar essas medidas para encaixar no esqueleto.

## O esqueleto

As peças animadas são marcadas com `data-parte`: `corpo`, `tronco-superior`, `cabeca`, `olho-esquerdo`/`olho-direito`, `pupila`, `palpebra`, `sobrancelha-esquerda`/`sobrancelha-direita`, `braco-*`/`antebraco-*`, `dedo`, `efeito-duvida`, `efeito-espanto`, `confete`, `sombra`. As formas de boca são marcadas com `data-boca` (`repouso`, `sorriso`, ..., `visema-A`...). Os recortes dos olhos usam ids com prefixo, para que vários personagens convivam na mesma página.

A marcação é gerada uma vez. Depois, a classe só altera atributos e transformações das peças, sem remontar o SVG.

## Expressões

| Expressão | Sobrancelhas | Olhos | Boca | Gesto e efeito |
|---|---|---|---|---|
| Neutra | normais | abertos | repouso | — |
| Feliz | levantadas | abertos | sorriso | — |
| Triste | pontas internas para cima | pálpebras a 35% | tristeza | olhar para baixo |
| Confusa | uma sobe, outra desce | pálpebras a 12% | dúvida | mão esquerda no queixo, "?" |
| Surpresa | bem levantadas | 15% maiores | espanto | mãos no rosto, linhas de espanto |

## Braços

Cada braço tem dois segmentos (62 + 60). `calcularPoseDoBraco` recebe o ombro, um ponto-alvo e se o cotovelo deve ficar para dentro ou para fora, e devolve os ângulos. Os ângulos ficam presos a uma faixa por braço, para que a animação nunca gire o braço por trás do corpo.

## Fala

`animarPalavra(palavra, segundosPorLetra)` troca a boca pelos visemas estimados a partir das letras (`visemas.ts`). `comecarAFalar()` liga o gesto de fala no `bracoQueGesticula` e impede que mudanças de expressão tirem a boca de fala; `pararDeFalar()` volta à boca da expressão. Na entrega 05, os visemas virão da Azure com o tempo exato.

## API da classe `Personagem`

| Membro | Uso |
|---|---|
| `new Personagem(svg, ficha, prefixo?)` | Monta o personagem no `<svg>` (define o `viewBox` se não houver) e começa a respirar e piscar |
| `expressao` | Expressão atual |
| `definirExpressao(nome)` | Troca de expressão (sobrancelhas, olhos, boca, cabeça, braços, efeitos) |
| `definirOlharPadrao([x, y])` | Para onde o personagem olha quando a expressão não define (ex.: para o outro personagem) |
| `bracoQueGesticula` | `'esquerdo'` ou `'direito'`, conforme o lado do palco |
| `mostrarBoca(forma)` | Mostra uma forma de boca ou visema |
| `animarPalavra(palavra, segundosPorLetra)` | Lip sync de uma palavra |
| `comecarAFalar()` / `pararDeFalar()` | Liga e desliga o modo de fala |
| `comemorar()` / `lamentar()` | Reações a acerto e erro |
| `destruir()` | Para timers e animações e limpa o `<svg>` |

## Vitrine

`http://localhost:5173/vitrine.html` mostra o elenco: troca de personagem, as 5 expressões, demonstração de fala (sem som) e as reações. É a forma de conferir o visual depois de qualquer mudança no kit.

## Testes

- Funções puras (`expressoes`, `visemas`, `cinematica`, `marcacao`, `fichas`): Vitest em ambiente Node.
- `personagem.test.ts`: roda com happy-dom e com o GSAP substituído por um dublê; verifica o estado do SVG (peças montadas, boca visível) e o ciclo de vida, não a animação.
- A animação em si é conferida na vitrine.
````

- [ ] **Passo 2: Criar `docs/guias/criar-um-personagem.md`**

````markdown
# Criar um personagem

1. **Conceito.** Gere uma ficha visual (corpo inteiro e as 5 expressões) no Canva, no estilo flat do elenco (ver `conceitos/`).
2. **Ficha.** Crie `web/src/personagens/fichas/<codigo>.ts` exportando uma `FichaDePersonagem`. Comece copiando uma ficha parecida (ex.: `lia.ts`) e troque:
   - `codigo` e `nome` (o código deve ser o mesmo da tabela `Personagens` do banco);
   - as cores de `pele` e `sobrancelha`;
   - `bracos` (ombros mais afastados para personagens largos, `mangaLonga` e `punho` para mangas compridas);
   - as `camadas` de SVG: roupa (`pernas`, `tronco`, `frenteDoTronco`), cabelo (`nuca`, `cabeloFrontal`) e detalhes (`brincos`, `sobRosto` para barba, `sobreRosto` para óculos e bigode). Use `sapatos(cor)` e `CADARCOS` de `comum.ts`.
3. **Medidas.** Respeite a cena de 360 × 570: chão em y = 552, ombros em y = 262, olhos em (152, 172) e (208, 172), boca em torno de (180, 212).
4. **Personalidade.** Se uma expressão precisar ser diferente, use `expressoesProprias` (ex.: a neutra do Oliver).
5. **Elenco.** Adicione a ficha ao `ELENCO` em `fichas/index.ts` e ajuste o teste `fichas.test.ts`.
6. **Conferir.** Rode `npm test --prefix web` e abra `http://localhost:5173/vitrine.html` para ver o personagem nas 5 expressões, falando e reagindo.
````

- [ ] **Passo 3: Atualizar `docs/camadas/front.md`**

Na tabela "Estrutura", acrescentar as linhas:

```markdown
| `src/personagens/` | Kit de personagens SVG + GSAP (ver [personagens.md](personagens.md)) |
| `vitrine.html`, `src/vitrine.ts` | Vitrine do elenco, segunda entrada do Vite |
```

Substituir a frase "Nas próximas entregas entram `src/personagens/` (kit SVG + GSAP) e `src/historia/` (motor da história)." por "Na próxima entrega entra `src/historia/` (motor da história)."

Na seção "Desenvolvimento", acrescentar depois do bloco de comandos: "A vitrine do elenco fica em `http://localhost:5173/vitrine.html`. Os testes do kit que precisam de DOM usam happy-dom, declarado no topo do arquivo de teste (`// @vitest-environment happy-dom`)."

- [ ] **Passo 4: Atualizar `docs/README.md` e `CLAUDE.md`**

Em `docs/README.md`, na tabela "Mapa da documentação", depois da linha de `camadas/front.md`:

```markdown
| [camadas/personagens.md](camadas/personagens.md) | Kit de personagens: fichas, esqueleto, expressões, fala |
```

Em `CLAUDE.md`, no bloco de comandos, depois da linha do `npm run dev`:

```
# vitrine do elenco: http://localhost:5173/vitrine.html
```

- [ ] **Passo 5: Commit**

```powershell
git add docs CLAUDE.md
git commit -m "Documenta o kit de personagens e o guia para criar um personagem"
```

---

### Tarefa 10: Verificação final e Pull Request

- [ ] **Passo 1: Rodar tudo**

```powershell
dotnet build
dotnet test
npm test --prefix web
npm run build --prefix web
```

Esperado: .NET sem mudanças e com 6 testes passando; front com todos os testes passando (3 da tela inicial + os do kit); build gerando `index.html` e `vitrine.html`.

- [ ] **Passo 2: Conferir a vitrine** (Tarefa 8, Passo 5) e a tela inicial (`http://localhost:5173`), que não pode ter mudado.

- [ ] **Passo 3: Descrição do PR**

Criar `docs/planos/descricao-pr-entrega-02.md`:

```markdown
## O que foi entregue

- Kit de personagens em `web/src/personagens/`: esqueleto SVG comum, as 5 expressões, braços com cinemática inversa, lip sync por visemas estimados, gestos de fala e reações de acerto e erro.
- Fichas dos 6 personagens (Lia, Oliver, Grace, Theo, Priya, Marcus), portadas do protótipo validado no brainstorm.
- Vitrine do elenco em `/vitrine.html`.
- Documentação: `docs/camadas/personagens.md` e `docs/guias/criar-um-personagem.md`.

## Testes

- Funções puras do kit (expressões, visemas, cinemática, marcação, fichas) e a classe `Personagem` com happy-dom.

## Como testar

1. `npm test --prefix web`.
2. `npm run dev --prefix web` e abrir `http://localhost:5173/vitrine.html`: trocar de personagem, testar as 5 expressões, "Demonstrar fala", "Acertou" e "Errou".

Plano: `docs/planos/2026-11-07-entrega-02-kit-personagens.md`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
```

- [ ] **Passo 4: Commit, push e PR**

```powershell
git add docs/planos/descricao-pr-entrega-02.md
git commit -m "Adiciona a descrição do PR da entrega 02"
git push -u origin entrega/02-kit-personagens
gh pr create --base main --title "Entrega 02: kit de personagens" --body-file docs/planos/descricao-pr-entrega-02.md
```

Esperado: a URL do PR. O merge só depois da revisão do usuário.
