import { ICONES } from '../util/icones';
import { aparenciaDoTema, montarFachada } from './fachadas';

/** Os quatro lugares do A2, na ordem da rua (as fachadas vêm do registro da identidade "Rua ilustrada"). */
const LOJAS_DA_RUA = ['cafe', 'restaurante', 'saude', 'trabalho'] as const;

export const CADASTRO = '/entrar.html?modo=cadastro';
export const ENTRAR = '/entrar.html?modo=entrar';

/** A Maple Street do herói: céu, as quatro fachadas, o poste com a placa, a calçada e a Lia e o Marcus conversando. */
function montarCena(): string {
  return `
      <div class="cena" role="img" aria-label="A Maple Street: um café, um bistrô, uma farmácia e um escritório. Na calçada, a Lia pergunta ao Marcus em inglês se ele quer um café, e ele aceita.">
        <span class="cena-sol"></span>
        <span class="cena-nuvem cena-nuvem-1"></span>
        <span class="cena-nuvem cena-nuvem-2"></span>
        <div class="cena-rua">${LOJAS_DA_RUA.map(codigo => `<span class="cena-predio">${montarFachada(codigo)}</span>`).join('')}</div>
        <div class="cena-calcada"></div>
        <div class="cena-poste"><span class="cena-lampiao"></span><span class="placa">MAPLE ST.</span></div>
        <svg class="cena-personagem cena-lia" data-personagem="lia"></svg>
        <svg class="cena-personagem cena-marcus" data-personagem="marcus"></svg>
        <p class="balao balao-lia"><span lang="en">Hi, Marcus! Coffee?</span><small>Oi, Marcus! Um café?</small></p>
        <p class="balao balao-marcus"><span lang="en">Sure! My treat.</span><small>Claro! Eu pago.</small></p>
      </div>`;
}

/** Passo 1: três lojas da rua, com o café em destaque e o selo NOVA. */
function ilustrarLugares(): string {
  const loja = (codigo: string, classe: string) =>
    `<span class="mini-loja ${classe}" style="--ceu-do-tema:${aparenciaDoTema(codigo).ceu}">${montarFachada(codigo)}</span>`;
  return `${loja('restaurante', 'mini-loja-esquerda')}${loja('saude', 'mini-loja-direita')}${loja('cafe', 'mini-loja-centro')}
      <span class="selo selo-nova">Nova</span>`;
}

/** Passo 2: uma fala com o botão de ouvir e duas opções, a certa marcada. */
function ilustrarConversa(): string {
  return `
      <span class="mini-fala"><span class="mini-som">${ICONES.som}</span><span lang="en">Would you like some sugar?</span></span>
      <span class="mini-opcao mini-opcao-certa"><span class="mini-letra">${ICONES.check}</span><span lang="en">Yes, please.</span></span>
      <span class="mini-opcao"><span class="mini-letra">B</span><span lang="en">Yes, I like.</span></span>`;
}

/** Passo 3: as palavras erradas, em fichas empilhadas, e o chip de reforço da tela inicial. */
function ilustrarReforco(): string {
  const ficha = (en: string, pt: string) => `<span class="mini-ficha"><b lang="en">${en}</b><small>${pt}</small></span>`;
  return `
      <span class="mini-fichas">${ficha('receipt', 'recibo')}${ficha('refill', 'refil')}${ficha('change', 'troco')}</span>
      <span class="chip chip-reforco">${ICONES.reforco}3 para reforçar</span>`;
}

const PASSOS = [
  {
    classe: 'passo-lugar',
    titulo: 'Escolha um lugar',
    texto: 'Cada loja da rua é um tema do dia a dia: pedir um café, jantar fora, ir à farmácia, falar com o chefe.',
    ilustracao: ilustrarLugares,
  },
  {
    classe: 'passo-conversa',
    titulo: 'Ouça e responda',
    texto: 'Os personagens falam em voz alta, em inglês. Você escolhe a resposta, completa a frase ou fala por eles — e sabe na hora se acertou.',
    ilustracao: ilustrarConversa,
  },
  {
    classe: 'passo-reforco',
    titulo: 'O que você erra, volta',
    texto: 'As palavras que escaparam reaparecem nas próximas histórias, até ficarem suas.',
    ilustracao: ilustrarReforco,
  },
];

/** A página pública de apresentação: herói com a rua, "Como funciona" em 3 passos e o convite para criar conta. */
export function montarApresentacao(): string {
  return `
    <header class="topo-publico">
      <a class="marca" href="/bem-vindo.html">${ICONES.balao}Idioma</a>
      <a class="botao-contorno botao-pequeno" href="${ENTRAR}">Entrar</a>
    </header>
    <main class="apresentacao">
      <section class="heroi" aria-labelledby="titulo-heroi">
        <div class="heroi-texto">
          <p class="sobretitulo">Inglês em histórias curtas</p>
          <h1 id="titulo-heroi">Inglês se aprende <em>conversando.</em></h1>
          <p class="heroi-sub">Passeie pela Maple Street em histórias de poucos minutos: os personagens falam com você em voz alta, você responde e a correção vem na hora.</p>
          <div class="heroi-acoes">
            <a class="botao botao-grande" href="${CADASTRO}">Criar conta${ICONES.seta}</a>
            <a class="botao-contorno botao-grande" href="${ENTRAR}">Já tenho conta</a>
          </div>
          <ul class="heroi-pontos">
            <li>${ICONES.som}Voz em inglês</li>
            <li>${ICONES.check}Correção na hora</li>
            <li>${ICONES.reforco}Revisão do que errou</li>
          </ul>
        </div>
        ${montarCena()}
      </section>

      <section class="como-funciona" aria-labelledby="titulo-como-funciona">
        <header class="secao-publica">
          <p class="sobretitulo">Três passos, poucos minutos</p>
          <h2 id="titulo-como-funciona">Como funciona</h2>
        </header>
        <ol class="passos">
          ${PASSOS.map((passo, indice) => `
          <li class="passo ${passo.classe}">
            <div class="passo-ilus" aria-hidden="true">${passo.ilustracao()}</div>
            <span class="passo-numero" aria-hidden="true">${indice + 1}</span>
            <h3>${passo.titulo}</h3>
            <p>${passo.texto}</p>
          </li>`).join('')}
        </ol>
      </section>

      <section class="convite" aria-labelledby="titulo-convite">
        <div class="convite-toldo" aria-hidden="true"></div>
        <div class="convite-corpo">
          <h2 id="titulo-convite">Sua primeira história <em>já está servida.</em></h2>
          <p>Sem e-mail e sem formulário comprido: só um nome de usuário e uma senha.</p>
          <a class="botao botao-grande botao-mostarda" href="${CADASTRO}">Criar minha conta${ICONES.seta}</a>
        </div>
      </section>
    </main>
    <footer class="rodape-publico">Idioma · prática de inglês na Maple Street</footer>`;
}
