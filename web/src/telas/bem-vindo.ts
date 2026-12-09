import { montarCena } from '../rua/cena';
import { comporRua } from '../rua/composicao';
import { moradoresDaRua } from '../rua/moradores';
import { montarDefinicoesDaRua, predioBistro, predioCafe, predioFarmacia } from '../rua/predios';
import { escaparHtml } from '../util/html';
import { ICONES } from '../util/icones';
import { apresentacaoDoProtagonista, LIA, NOAH } from '../util/protagonista';
import { PAGINAS } from '../util/navegar';
import { montarControles } from '../visual/controles';
import { montarMarca, NOME_DO_PRODUTO } from '../visual/marca';

export const CADASTRO = `${PAGINAS.entrar}?modo=cadastro`;
export const ENTRAR = `${PAGINAS.entrar}?modo=entrar`;

/** Os seis lugares do A2, na ordem da rua, e quem fica diante de cada um (a página é pública: sem API). */
export const TEMAS_DA_VITRINE = ['cafe', 'restaurante', 'saude', 'trabalho', 'mercado', 'estacao'];
const FIGURANTES: Record<string, string[]> = { cafe: ['marcus'], restaurante: ['garcom'], saude: ['farmaceutico'], trabalho: ['chefe'], mercado: ['caixa'], estacao: ['bilheteiro'] };

/** Os protagonistas (ADR 021): a página é pública, então são os dois, na ordem da escolha. */
export const PROTAGONISTAS = [LIA, NOAH];

/** Os vizinhos que a pessoa encontra (os protagonistas ficam na seção própria). */
export const VIZINHOS: readonly { codigo: string; nome: string; frase: string }[] = [
  { codigo: 'marcus', nome: 'Marcus', frase: 'barista, lembra de todo pedido' },
  { codigo: 'oliver', nome: 'Oliver', frase: 'o vizinho que fala do tempo' },
  { codigo: 'grace', nome: 'Grace', frase: 'conhece a rua desde 1970' },
  { codigo: 'theo', nome: 'Theo', frase: 'neto da Grace, pergunta tudo' },
  { codigo: 'priya', nome: 'Priya', frase: 'colega de estúdio, adora uma reunião' },
  { codigo: 'garcom', nome: 'Ben', frase: 'garçom do bistrô, sempre guarda um canto' },
];

/** "Quem vai se mudar para a Maple Street?": a Lia e o Noah lado a lado; a escolha é feita ao criar a conta. */
function montarProtagonistas(): string {
  return `
          <section class="protagonistas" aria-labelledby="titulo-protagonistas">
            <h2 class="titulo-vizinhos" id="titulo-protagonistas">Quem vai se mudar <em>para a Maple Street?</em></h2>
            <p class="protagonistas-texto">Dois recém-chegados, a mesma rua. Você escolhe com quem vai passear ao criar a conta — e pode trocar depois, sem perder nada.</p>
            <ul class="protagonistas-lista">
              ${PROTAGONISTAS.map(p => `
              <li class="protagonista" data-protagonista="${escaparHtml(p.codigo)}">
                <div class="protagonista-figura" aria-hidden="true"><svg data-personagem="${escaparHtml(p.codigo)}" focusable="false"></svg></div>
                <div class="protagonista-texto"><h3>${escaparHtml(p.nome)}</h3><p>${escaparHtml(apresentacaoDoProtagonista(p))}</p></div>
              </li>`).join('')}
            </ul>
            <a class="botao" href="${CADASTRO}">Escolher na hora de criar a conta${SETA}</a>
          </section>`;
}

const SETA = `<span class="seta-circ" aria-hidden="true">${ICONES.seta}</span>`;

function montarHeroi(): string {
  const rua = comporRua(TEMAS_DA_VITRINE, 'B1');
  const sobreOCeu = `
        <header class="topo-heroi">
          ${montarMarca(PAGINAS.boasVindas, NOME_DO_PRODUTO)}
          <span class="espaco"></span>
          ${montarControles({ pagina: 'apresentacao' })}
        </header>
        <div class="heroi-texto">
          <span class="olho">Uma rua inteira que fala inglês</span>
          <h1 id="titulo-heroi">Inglês se aprende <em>de conversa em conversa.</em></h1>
          <p>Histórias de poucos minutos com os vizinhos da Maple Street. Eles falam em voz alta, você responde e a correção vem na hora — com carinho.</p>
        </div>
        <div class="heroi-acoes">
          <a class="botao" href="${CADASTRO}">Criar conta${SETA}</a>
          <a class="botao botao-papel" href="${ENTRAR}">Já moro aqui · Entrar</a>
        </div>`;
  return montarCena(rua, moradoresDaRua(rua, FIGURANTES), {
    interativa: false,
    sobreOCeu,
    descricao: 'A Maple Street: um café, um bistrô, uma farmácia, um estúdio e um prédio em obra, com os vizinhos na calçada.',
  });
}

const miniPredio = (desenho: { w: number; base: string }) =>
  `<svg viewBox="0 0 ${desenho.w} 560" aria-hidden="true" focusable="false">${desenho.base}</svg>`;

const PASSOS = [
  {
    titulo: 'Escolha uma porta',
    texto: 'Cada lugar da rua é um tema do dia a dia: pedir um café, jantar fora, ir à farmácia, encarar a reunião de segunda.',
    arte: () => `<div class="passo-arte arte-porta">${miniPredio(predioBistro())}${miniPredio(predioCafe())}${miniPredio(predioFarmacia())}</div>`,
  },
  {
    titulo: 'Ouça e responda',
    texto: 'Os vizinhos falam em inglês, em voz alta. Você escolhe a resposta ou completa a frase e descobre na hora se acertou.',
    arte: () => `<div class="passo-arte arte-balao">
              <div class="mini-balao" lang="en"><b>MARCUS</b>Would you like some sugar?</div>
              <div class="mini-opcao certa" lang="en">${ICONES.check}Yes, please.</div>
              <div class="mini-opcao" lang="en">Yes, I like.</div>
            </div>`,
  },
  {
    titulo: 'O que escapa, volta',
    texto: 'A palavra que escorregou reaparece nas próximas histórias, até virar sua. Sem planilha, sem decoreba.',
    arte: () => '<div class="passo-arte arte-volta"><span lang="en">receipt</span><span lang="en">refill</span><span lang="en">change</span></div>',
  },
];

/** A página pública de apresentação: a rua viva no herói, "Como a rua funciona", os vizinhos e o convite. */
export function montarApresentacao(): string {
  return `
    ${montarDefinicoesDaRua()}
    <main class="tela-apresentacao" aria-labelledby="titulo-heroi">
      <section class="heroi">${montarHeroi()}</section>

      <section class="como" aria-labelledby="titulo-como">
        <div class="envelope">
          <span class="olho olho-pagina">Três passos, poucos minutos</span>
          <h2 id="titulo-como">Como a rua funciona</h2>
          <ol class="passos">
            ${PASSOS.map((passo, indice) => `
            <li class="passo-card">
              ${passo.arte()}
              <span class="num" aria-hidden="true">${indice + 1}</span>
              <h3>${passo.titulo}</h3>
              <p>${passo.texto}</p>
            </li>`).join('')}
          </ol>
          ${montarProtagonistas()}
          <h2 class="titulo-vizinhos" id="titulo-vizinhos">Quem você vai encontrar</h2>
          <ul class="vizinhos" aria-labelledby="titulo-vizinhos">
            ${VIZINHOS.map(v => `<li><svg class="rosto" data-avatar="${v.codigo}" aria-hidden="true" focusable="false"></svg><div><b>${v.nome}</b><span>${v.frase}</span></div></li>`).join('')}
          </ul>
        </div>
      </section>

      <section class="cta-final" aria-labelledby="titulo-cta">
        <div class="cta-envelope">
          <h2 id="titulo-cta">Tem uma casa vaga <em>com o seu nome.</em></h2>
          <p>Só um nome de usuário e uma senha. Sem e-mail, sem formulário comprido.</p>
          <a class="botao" href="${CADASTRO}">Quero morar aqui${SETA}</a>
        </div>
      </section>
    </main>
    <footer class="rodape">${NOME_DO_PRODUTO} · prática de inglês em histórias curtas</footer>`;
}
