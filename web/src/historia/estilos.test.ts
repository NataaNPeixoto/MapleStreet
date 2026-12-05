import { describe, expect, it } from 'vitest';
import css from './historia.css?raw';

// O happy-dom não calcula layout: estes testes conferem no texto do CSS as regras que mantêm a página sem rolagem
// (a conferência visual, com scrollHeight == innerHeight em 360x740, 390x844 e 844x390, é feita no navegador).
function regra(seletor: string, dentroDe = css): string {
  const escapado = seletor.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
  const achada = new RegExp(`(?:^|\\n)\\s*${escapado}\\s*\\{([^}]*)\\}`).exec(dentroDe);
  if (!achada) throw new Error(`Regra "${seletor}" não encontrada.`);
  return achada[1];
}

function blocoDaMidia(condicao: string): string {
  const inicio = css.indexOf(`@media ${condicao} {`);
  if (inicio < 0) throw new Error(`@media ${condicao} não encontrada.`);
  let profundidade = 0;
  for (let i = css.indexOf('{', inicio); i < css.length; i++) {
    if (css[i] === '{') profundidade++;
    if (css[i] === '}' && --profundidade === 0) return css.slice(inicio, i + 1);
  }
  throw new Error('Bloco sem fechamento.');
}

describe('historia.css', () => {
  it('a tela ocupa a altura da janela e só o histórico rola', () => {
    expect(regra('.tela-historia')).toMatch(/height:\s*100dvh/);
    expect(regra('.tela-historia')).toMatch(/overflow:\s*hidden/);
    expect(regra('.historico')).toMatch(/overflow-y:\s*auto/);
  });

  it('o histórico contém os .sr-only das traduções, que são absolutos e esticavam o documento', () => {
    expect(regra('.sr-only')).toMatch(/position:\s*absolute/);
    expect(regra('.historico')).toMatch(/position:\s*relative/);
  });

  it('o celular deitado usa duas colunas: palco à esquerda, histórico e rodapé à direita', () => {
    const paisagem = blocoDaMidia('(orientation: landscape) and (max-height: 520px)');
    expect(regra('.tela-historia', paisagem)).toMatch(/grid-template-areas:\s*"barra barra"\s*"palco historico"\s*"palco rodape"/);
    expect(regra('.palco', paisagem)).toMatch(/height:\s*auto/);
  });

  it('o aviso de rejogar cobre a tela por dentro, sem esticar a página', () => {
    expect(regra('.tela-historia')).toMatch(/position:\s*relative/);
    expect(regra('.aviso-rejogar')).toMatch(/position:\s*absolute/);
    expect(regra('.aviso-rejogar')).toMatch(/inset:\s*0/);
    const paisagem = blocoDaMidia('(orientation: landscape) and (max-height: 520px)');
    expect(regra('.aviso-rejogar-cartao', paisagem)).toMatch(/grid-template-columns/);
  });

  it('as regras de tela larga não valem no celular deitado (o palco dele é estreito)', () => {
    expect(css).not.toMatch(/@media \(min-width: 720px\) \{/);
    expect(css).toMatch(/@media \(min-width: 720px\) and \(min-height: 521px\)/);
  });
});
