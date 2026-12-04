import { escaparHtml } from '../util/html';
import { ICONES } from '../util/icones';

export type Aba = 'inicio' | 'historico';

/** A inicial do nome, para o "avatar" redondo do botão da conta. */
export function inicialDoNome(nome: string): string {
  return (nome.trim()[0] ?? '?').toUpperCase();
}

function montarConta(nome: string): string {
  const seguro = escaparHtml(nome);
  return `<div class="conta">
        <button type="button" class="aba conta-botao" aria-expanded="false" aria-controls="menu-da-conta" aria-label="Conta de ${seguro}">
          <span class="conta-inicial" aria-hidden="true">${escaparHtml(inicialDoNome(nome))}</span><span class="conta-nome">${seguro}</span>${ICONES.abaixo}
        </button>
        <div class="conta-menu" id="menu-da-conta" hidden>
          <p>Conectado como <b>${seguro}</b></p>
          <button type="button" class="conta-sair" data-acao="sair">${ICONES.sair}Sair</button>
        </div>
      </div>`;
}

/**
 * Navegação principal. No celular é a barra fixa do rodapé (ícone + rótulo); a partir de 900 px vira a barra do
 * topo, com a marca "Idioma" à esquerda (ver `estilos.css`). A aba ativa leva `aria-current="page"`.
 * Com o `nome` da sessão, ganha o botão da conta (inicial + nome), que abre o menu com "Sair".
 */
export function montarNavegacao(ativa: Aba, nome?: string): string {
  const aba = (codigo: Aba, rotulo: string, href: string, icone: string) =>
    `<a class="aba${codigo === ativa ? ' ativa' : ''}" href="${href}"${codigo === ativa ? ' aria-current="page"' : ''}>${icone}<span>${rotulo}</span></a>`;
  return `<nav class="navegacao" aria-label="Navegação principal">
      <span class="marca">${ICONES.balao}Idioma</span>
      <div class="abas${nome ? ' com-conta' : ''}">${aba('inicio', 'Início', '/', ICONES.casa)}${aba('historico', 'Histórico', '/historico.html', ICONES.relogio)}${nome ? montarConta(nome) : ''}</div>
    </nav>`;
}

/**
 * Liga o menu da conta (abre/fecha no botão, fecha com Esc ou clique fora) e o "Sair".
 * `aoSair` é injetado para os testes; na página é o `sair` do cliente da API.
 */
export function ligarMenuDaConta(raiz: ParentNode, aoSair: () => Promise<void>): void {
  const botao = raiz.querySelector<HTMLButtonElement>('.conta-botao');
  const menu = raiz.querySelector<HTMLElement>('.conta-menu');
  const botaoSair = raiz.querySelector<HTMLButtonElement>('[data-acao="sair"]');
  if (!botao || !menu || !botaoSair) return;

  const abrir = (aberto: boolean) => {
    menu.hidden = !aberto;
    botao.setAttribute('aria-expanded', String(aberto));
  };
  botao.addEventListener('click', () => {
    abrir(botao.getAttribute('aria-expanded') !== 'true');
    if (!menu.hidden) botaoSair.focus();
  });
  document.addEventListener('keydown', evento => {
    if (evento.key === 'Escape' && !menu.hidden) {
      abrir(false);
      botao.focus();
    }
  });
  document.addEventListener('click', evento => {
    const alvo = evento.target as Node | null;
    if (!menu.hidden && alvo && !botao.contains(alvo) && !menu.contains(alvo)) abrir(false);
  });
  botaoSair.addEventListener('click', () => {
    botaoSair.disabled = true;
    botaoSair.setAttribute('aria-busy', 'true');
    botaoSair.lastChild!.textContent = 'Saindo…';
    void aoSair();
  });
}
