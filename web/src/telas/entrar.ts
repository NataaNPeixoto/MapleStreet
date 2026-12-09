import type { DadosDeCadastro, DadosDeEntrada, ErrosDeAcesso, ResultadoDoAcesso } from '../api/tipos';
import { escaparHtml } from '../util/html';
import { ICONES } from '../util/icones';
import { montarFundos } from '../rua/cena';
import { PAGINAS } from '../util/navegar';
import { montarControles } from '../visual/controles';
import { montarMarca } from '../visual/marca';

/** As duas abas do cartão: criar conta ou entrar numa conta existente (`?modo=cadastro|entrar`). */
export type Modo = 'cadastro' | 'entrar';
type Campo = 'nomeDeUsuario' | 'senha';

/** Regras da conta (as mesmas da API): nome 3–20 caracteres sem acento, senha 8–100, sem exigir símbolos. */
export const REGRAS = {
  nomeMinimo: 3,
  nomeMaximo: 20,
  senhaMinima: 8,
  senhaMaxima: 100,
} as const;

const CARACTERES_DO_NOME = /^[A-Za-z0-9._-]+$/;

export const MENSAGENS = {
  nomeVazio: 'Informe o nome de usuário.',
  nomeTamanho: `O nome de usuário deve ter de ${REGRAS.nomeMinimo} a ${REGRAS.nomeMaximo} caracteres.`,
  nomeCaracteres: 'Use só letras sem acento, números, ponto (.), hífen (-) ou sublinhado (_).',
  senhaVazia: 'Informe a senha.',
  senhaTamanho: `A senha deve ter de ${REGRAS.senhaMinima} a ${REGRAS.senhaMaxima} caracteres.`,
} as const;

/**
 * Valida o nome de usuário; devolve a mensagem de erro ou `null`. No "Entrar" só exige o campo preenchido:
 * quem decide se o nome existe é a API, e uma regra nova não pode trancar contas antigas.
 */
export function validarNomeDeUsuario(valor: string, modo: Modo = 'cadastro'): string | null {
  if (valor.trim() === '') return MENSAGENS.nomeVazio;
  if (modo === 'entrar') return null;
  if (valor.length < REGRAS.nomeMinimo || valor.length > REGRAS.nomeMaximo) return MENSAGENS.nomeTamanho;
  if (!CARACTERES_DO_NOME.test(valor)) return MENSAGENS.nomeCaracteres;
  return null;
}

export function validarSenha(valor: string, modo: Modo = 'cadastro'): string | null {
  if (valor === '') return MENSAGENS.senhaVazia;
  if (modo === 'entrar') return null;
  if (valor.length < REGRAS.senhaMinima || valor.length > REGRAS.senhaMaxima) return MENSAGENS.senhaTamanho;
  return null;
}

/** Os erros do formulário inteiro (vazio quando tudo está certo). */
export function validarFormulario(modo: Modo, nomeDeUsuario: string, senha: string): ErrosDeAcesso {
  const erros: ErrosDeAcesso = {};
  const erroDoNome = validarNomeDeUsuario(nomeDeUsuario, modo);
  const erroDaSenha = validarSenha(senha, modo);
  if (erroDoNome) erros.nomeDeUsuario = erroDoNome;
  if (erroDaSenha) erros.senha = erroDaSenha;
  return erros;
}

export function modoDaUrl(busca: string): Modo {
  return new URLSearchParams(busca).get('modo') === 'cadastro' ? 'cadastro' : 'entrar';
}

const TEXTOS: Record<Modo, {
  aba: string; titulo: string; subtitulo: string; botao: string; carregando: string;
  frase: string; trocar: string; trocarPara: string;
}> = {
  cadastro: {
    aba: 'Criar conta',
    titulo: 'Tem uma casa vaga com o seu nome.',
    subtitulo: 'Escolha um nome para a caixa de correio e uma senha. Seu progresso fica guardado nela.',
    botao: 'Criar minha conta',
    carregando: 'Pintando seu nome na caixa…',
    frase: 'Bem-vindo à vizinhança. <em>A chave é sua.</em>',
    trocar: 'Já mora aqui?',
    trocarPara: 'Entrar',
  },
  entrar: {
    aba: 'Entrar',
    titulo: 'Que bom te ver de novo.',
    subtitulo: 'O Marcus perguntou de você hoje cedo. Entre para continuar de onde parou.',
    botao: 'Entrar na Maple Street',
    carregando: 'Abrindo a porta…',
    frase: 'A porta tá encostada. <em>É só dizer quem é.</em>',
    trocar: 'Ainda não mora aqui?',
    trocarPara: 'Criar conta',
  },
};

const outro = (modo: Modo): Modo => (modo === 'cadastro' ? 'entrar' : 'cadastro');
const SETA = `<span class="seta-circ" aria-hidden="true">${ICONES.seta}</span>`;

function montarCampoDoNome(modo: Modo): string {
  const id = `${modo}-usuario`;
  const dica = modo === 'cadastro'
    ? `<p class="campo-dica" id="${id}-dica">${REGRAS.nomeMinimo} a ${REGRAS.nomeMaximo} caracteres: letras sem acento, números, ponto, hífen ou sublinhado.</p>`
    : '';
  return `
          <div class="campo">
            <label for="${id}">Nome de usuário</label>
            <input id="${id}" name="nomeDeUsuario" type="text" autocomplete="username" autocapitalize="none" autocorrect="off" spellcheck="false"
              maxlength="${REGRAS.nomeMaximo}" required aria-describedby="${modo === 'cadastro' ? `${id}-dica ` : ''}${id}-erro" />
            ${dica}
            <p class="campo-erro" id="${id}-erro" data-erro="nomeDeUsuario"></p>
          </div>`;
}

function montarCampoDaSenha(modo: Modo): string {
  const id = `${modo}-senha`;
  const dica = modo === 'cadastro'
    ? `<p class="campo-dica medidor" id="${id}-dica" data-medidor>${ICONES.check}<span>Pelo menos ${REGRAS.senhaMinima} caracteres, sem precisar de símbolos.</span></p>`
    : '';
  return `
          <div class="campo">
            <label for="${id}">Senha</label>
            <div class="campo-senha">
              <input id="${id}" name="senha" type="password" autocomplete="${modo === 'cadastro' ? 'new-password' : 'current-password'}"
                maxlength="${REGRAS.senhaMaxima}" required aria-describedby="${modo === 'cadastro' ? `${id}-dica ` : ''}${id}-erro" />
              <button type="button" class="mostrar-senha" data-acao="mostrar-senha" aria-controls="${id}" aria-pressed="false" aria-label="Mostrar senha">${ICONES.olho}</button>
            </div>
            ${dica}
            <p class="campo-erro" id="${id}-erro" data-erro="senha"></p>
          </div>`;
}

function montarFormulario(modo: Modo, ativo: boolean): string {
  const textos = TEXTOS[modo];
  return `
        <form class="formulario" id="painel-${modo}" role="tabpanel" aria-labelledby="aba-${modo}" data-modo="${modo}" novalidate${ativo ? '' : ' hidden'}>
          <h1>${textos.titulo}</h1>
          <p class="ficha-voz">${textos.subtitulo}</p>
          <div class="erro-geral" role="alert" data-aviso hidden></div>
          ${montarCampoDoNome(modo)}
          ${montarCampoDaSenha(modo)}
          ${modo === 'entrar' ? `
          <label class="lembrar"><input type="checkbox" name="lembrar" /><span class="caixinha" aria-hidden="true">${ICONES.check}</span>Manter conectado neste aparelho</label>` : ''}
          <button type="submit" class="botao botao-enviar" data-rotulo="${textos.botao}" data-carregando="${textos.carregando}">
            <span class="rotulo">${textos.botao}</span>${SETA}
          </button>
          <p class="trocar">${textos.trocar} <button type="button" class="link" data-ir-para="${outro(modo)}">${textos.trocarPara}</button></p>
        </form>`;
}

/** O céu da hora, os prédios do fundo e a calçada (só decoração). */
function montarFundo(): string {
  return `
    <div class="entrar-fundo" aria-hidden="true">
      <div class="ceu-camada ceu-manha"></div><div class="ceu-camada ceu-tarde"></div>
      <div class="ceu-camada ceu-entardecer"></div><div class="ceu-camada ceu-noite"></div>
      <div class="entrar-skyline">${montarFundos(1600).fundo.replace('xMinYMax slice', 'xMidYMax slice')}</div>
      <div class="entrar-calcada"></div>
    </div>`;
}

/** A página inteira de "Entrar / Criar conta", com a aba `modo` aberta. */
export function montarTelaDeEntrada(modo: Modo): string {
  const aba = (codigo: Modo) => `<button type="button" role="tab" class="aba-da-ficha" id="aba-${codigo}" aria-controls="painel-${codigo}"
            aria-selected="${codigo === modo}" tabindex="${codigo === modo ? 0 : -1}" data-modo="${codigo}">${TEXTOS[codigo].aba}</button>`;
  return `
    <main class="tela-entrar entrada" data-modo-atual="${modo}">
      ${montarFundo()}
      <header class="topo-heroi">
        ${montarMarca(PAGINAS.boasVindas, 'Maple Street, voltar para a apresentação')}
        <span class="espaco"></span>
        ${montarControles({ pagina: 'entrar' })}
      </header>
      <div class="entrar-envelope">
        <div class="entrar-lado" aria-hidden="true">
          <p class="entrar-frase" data-frase>${TEXTOS[modo].frase}</p>
          <div class="entrar-dupla">
            <svg class="entrar-personagem" data-personagem="lia" focusable="false"></svg>
            <svg class="entrar-personagem" data-personagem="noah" focusable="false"></svg>
          </div>
        </div>
        <article class="ficha">
          <div class="ficha-selo" aria-hidden="true"><span>MAPLE ST.</span><b>correio</b></div>
          <div class="abas-da-ficha" role="tablist" aria-label="Entrar ou criar conta">
            ${aba('entrar')}${aba('cadastro')}
          </div>
          ${montarFormulario('entrar', modo === 'entrar')}
          ${montarFormulario('cadastro', modo === 'cadastro')}
        </article>
      </div>
    </main>`;
}

export interface DependenciasDaEntrada {
  criarConta: (dados: DadosDeCadastro) => Promise<ResultadoDoAcesso>;
  entrar: (dados: DadosDeEntrada) => Promise<ResultadoDoAcesso>;
  /** Chamado depois de criar a conta ou entrar (na página: ir para `/`). */
  aoConcluir: () => void;
  /** Chamado ao trocar de aba (na página: atualizar `?modo=` e a personagem). */
  aoTrocarDeModo?: (modo: Modo) => void;
}

/**
 * Liga o comportamento da tela já montada em `raiz`: abas (clique e setas), mostrar/ocultar senha, validação ao
 * sair do campo e ao enviar, envio com estado de carregando e os erros da API no lugar certo.
 */
export function ligarTelaDeEntrada(raiz: HTMLElement, dependencias: DependenciasDaEntrada): { trocarPara: (modo: Modo) => void } {
  const abas = [...raiz.querySelectorAll<HTMLButtonElement>('[role="tab"]')];
  const principal = raiz.querySelector<HTMLElement>('.entrada')!;
  const formulario = (modo: Modo) => raiz.querySelector<HTMLFormElement>(`#painel-${modo}`)!;
  const entrada = (form: HTMLFormElement, campo: Campo) => form.querySelector<HTMLInputElement>(`[name="${campo}"]`)!;

  const trocarPara = (modo: Modo, focarAba = false) => {
    const anterior = principal.dataset.modoAtual as Modo;
    if (anterior === modo) return;
    // Leva o nome digitado para a outra aba, se lá ainda estiver vazio.
    const nome = entrada(formulario(anterior), 'nomeDeUsuario').value;
    const destino = entrada(formulario(modo), 'nomeDeUsuario');
    if (!destino.value) destino.value = nome;
    principal.dataset.modoAtual = modo;
    for (const aba of abas) {
      const ativa = aba.dataset.modo === modo;
      aba.setAttribute('aria-selected', String(ativa));
      aba.tabIndex = ativa ? 0 : -1;
      if (ativa && focarAba) aba.focus();
    }
    formulario(anterior).hidden = true;
    formulario(modo).hidden = false;
    const frase = raiz.querySelector('[data-frase]');
    if (frase) frase.innerHTML = TEXTOS[modo].frase;
    dependencias.aoTrocarDeModo?.(modo);
  };

  abas.forEach((aba, indice) => {
    aba.addEventListener('click', () => trocarPara(aba.dataset.modo as Modo));
    aba.addEventListener('keydown', evento => {
      if (!['ArrowLeft', 'ArrowRight', 'Home', 'End'].includes(evento.key)) return;
      evento.preventDefault();
      const proximo = evento.key === 'Home' ? 0
        : evento.key === 'End' ? abas.length - 1
          : (indice + (evento.key === 'ArrowRight' ? 1 : -1) + abas.length) % abas.length;
      trocarPara(abas[proximo].dataset.modo as Modo, true);
    });
  });

  raiz.querySelectorAll<HTMLButtonElement>('[data-ir-para]').forEach(botao => {
    botao.addEventListener('click', () => {
      const modo = botao.dataset.irPara as Modo;
      trocarPara(modo);
      entrada(formulario(modo), 'nomeDeUsuario').focus();
    });
  });

  raiz.querySelectorAll<HTMLButtonElement>('[data-acao="mostrar-senha"]').forEach(botao => {
    botao.addEventListener('click', () => {
      const campo = raiz.querySelector<HTMLInputElement>(`#${botao.getAttribute('aria-controls')}`)!;
      const mostrar = campo.type === 'password';
      campo.type = mostrar ? 'text' : 'password';
      botao.setAttribute('aria-pressed', String(mostrar));
      botao.setAttribute('aria-label', mostrar ? 'Ocultar senha' : 'Mostrar senha');
      botao.innerHTML = mostrar ? ICONES.olhoFechado : ICONES.olho;
    });
  });

  for (const modo of ['cadastro', 'entrar'] as const) {
    ligarFormulario(formulario(modo), modo, dependencias);
  }

  return { trocarPara: modo => trocarPara(modo) };
}

function mostrarErroDoCampo(form: HTMLFormElement, campo: Campo, mensagem: string | null | undefined): void {
  const input = form.querySelector<HTMLInputElement>(`[name="${campo}"]`)!;
  const alvo = form.querySelector<HTMLElement>(`[data-erro="${campo}"]`)!;
  if (mensagem) {
    input.setAttribute('aria-invalid', 'true');
    alvo.innerHTML = `${ICONES.alerta}<span>${escaparHtml(mensagem)}</span>`;
  } else {
    input.removeAttribute('aria-invalid');
    alvo.textContent = '';
  }
}

function mostrarAviso(form: HTMLFormElement, mensagem: string | undefined): void {
  const aviso = form.querySelector<HTMLElement>('[data-aviso]')!;
  aviso.hidden = !mensagem;
  aviso.innerHTML = mensagem ? `${ICONES.alerta}<span>${escaparHtml(mensagem)}</span>` : '';
}

function ligarFormulario(form: HTMLFormElement, modo: Modo, dependencias: DependenciasDaEntrada): void {
  const nome = form.querySelector<HTMLInputElement>('[name="nomeDeUsuario"]')!;
  const senha = form.querySelector<HTMLInputElement>('[name="senha"]')!;
  const lembrar = form.querySelector<HTMLInputElement>('[name="lembrar"]');
  const botao = form.querySelector<HTMLButtonElement>('.botao-enviar')!;
  const medidor = form.querySelector<HTMLElement>('[data-medidor]');
  const validadores: Record<Campo, (valor: string) => string | null> = {
    nomeDeUsuario: valor => validarNomeDeUsuario(valor, modo),
    senha: valor => validarSenha(valor, modo),
  };
  let enviando = false;

  for (const [campo, input] of [['nomeDeUsuario', nome], ['senha', senha]] as const) {
    // Ao sair do campo: valida o que foi digitado (um campo vazio só reclama no envio).
    input.addEventListener('blur', () => {
      if (input.value !== '' || input.hasAttribute('aria-invalid')) {
        mostrarErroDoCampo(form, campo, validadores[campo](input.value));
      }
    });
    // Enquanto digita: só limpa/atualiza um erro que já está na tela, sem acusar antes da hora.
    input.addEventListener('input', () => {
      if (input.hasAttribute('aria-invalid')) mostrarErroDoCampo(form, campo, validadores[campo](input.value));
      if (campo === 'senha' && medidor) medidor.classList.toggle('ok', input.value.length >= REGRAS.senhaMinima);
    });
  }

  const definirCarregando = (carregando: boolean) => {
    enviando = carregando;
    // aria-disabled (e não disabled): o botão continua com o foco enquanto espera a API.
    botao.setAttribute('aria-disabled', String(carregando));
    botao.classList.toggle('carregando', carregando);
    botao.setAttribute('aria-busy', String(carregando));
    botao.querySelector('.rotulo')!.textContent = carregando ? botao.dataset.carregando! : botao.dataset.rotulo!;
  };

  form.addEventListener('submit', async evento => {
    evento.preventDefault();
    if (enviando) return;
    mostrarAviso(form, undefined);
    const erros = validarFormulario(modo, nome.value, senha.value);
    mostrarErroDoCampo(form, 'nomeDeUsuario', erros.nomeDeUsuario);
    mostrarErroDoCampo(form, 'senha', erros.senha);
    if (erros.nomeDeUsuario) return nome.focus();
    if (erros.senha) return senha.focus();

    definirCarregando(true);
    const resultado = modo === 'cadastro'
      ? await dependencias.criarConta({ nomeDeUsuario: nome.value, senha: senha.value })
      : await dependencias.entrar({ nomeDeUsuario: nome.value, senha: senha.value, lembrar: lembrar?.checked ?? false });
    if (resultado.ok) {
      botao.querySelector('.rotulo')!.textContent = 'Tudo certo!';
      dependencias.aoConcluir();
      return;
    }
    definirCarregando(false);
    const { nomeDeUsuario: erroDoNome, senha: erroDaSenha, geral } = resultado.erros;
    mostrarErroDoCampo(form, 'nomeDeUsuario', erroDoNome);
    mostrarErroDoCampo(form, 'senha', erroDaSenha);
    mostrarAviso(form, geral);
    if (erroDoNome) nome.focus();
    else if (erroDaSenha) senha.focus();
    else if (modo === 'cadastro') {
      // 409 (nome em uso): volta ao nome, já selecionado para trocar.
      nome.focus();
      nome.select();
    } else {
      // Usuário ou senha incorretos: a senha costuma ser o que precisa ser redigitado.
      senha.value = '';
      senha.focus();
    }
  });
}
