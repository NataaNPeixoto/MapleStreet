// @vitest-environment happy-dom
import { beforeEach, describe, expect, it, vi } from 'vitest';
import type { ResultadoDoAcesso } from '../api/tipos';
import {
  ligarTelaDeEntrada, MENSAGENS, modoDaUrl, montarTelaDeEntrada, validarFormulario, validarNomeDeUsuario, validarSenha,
  type DependenciasDaEntrada, type Modo,
} from './entrar';

describe('validação dos campos', () => {
  it.each([
    ['', MENSAGENS.nomeVazio],
    ['   ', MENSAGENS.nomeVazio],
    ['ab', MENSAGENS.nomeTamanho],
    ['a'.repeat(21), MENSAGENS.nomeTamanho],
    ['joão', MENSAGENS.nomeCaracteres],
    ['natan peixoto', MENSAGENS.nomeCaracteres],
    ['natan@x', MENSAGENS.nomeCaracteres],
    ['abc', null],
    ['a'.repeat(20), null],
    ['Natan.P_2-x', null],
  ])('cadastro: nome "%s" → %s', (valor, esperado) => {
    expect(validarNomeDeUsuario(valor, 'cadastro')).toBe(esperado);
  });

  it.each([
    ['', MENSAGENS.senhaVazia],
    ['1234567', MENSAGENS.senhaTamanho],
    ['x'.repeat(101), MENSAGENS.senhaTamanho],
    ['12345678', null],
    ['x'.repeat(100), null],
    ['senhasemsimbolo', null],
  ])('cadastro: senha "%s" → %s', (valor, esperado) => {
    expect(validarSenha(valor, 'cadastro')).toBe(esperado);
  });

  it('no entrar só exige os campos preenchidos', () => {
    expect(validarNomeDeUsuario('jo', 'entrar')).toBeNull();
    expect(validarSenha('123', 'entrar')).toBeNull();
    expect(validarFormulario('entrar', '', '')).toEqual({ nomeDeUsuario: MENSAGENS.nomeVazio, senha: MENSAGENS.senhaVazia });
  });

  it('as mensagens repetem as regras da API', () => {
    expect(MENSAGENS.nomeTamanho).toBe('O nome de usuário deve ter de 3 a 20 caracteres.');
    expect(MENSAGENS.senhaTamanho).toBe('A senha deve ter de 8 a 100 caracteres.');
  });

  it('o modo vem de ?modo=, com "entrar" como padrão', () => {
    expect(modoDaUrl('?modo=cadastro')).toBe('cadastro');
    expect(modoDaUrl('?modo=entrar')).toBe('entrar');
    expect(modoDaUrl('')).toBe('entrar');
    expect(modoDaUrl('?modo=<script>')).toBe('entrar');
  });
});

describe('montarTelaDeEntrada', () => {
  it('abre a aba pedida e esconde a outra', () => {
    document.body.innerHTML = montarTelaDeEntrada('cadastro');

    expect(document.querySelector('#aba-cadastro')!.getAttribute('aria-selected')).toBe('true');
    expect(document.querySelector('#aba-entrar')!.getAttribute('aria-selected')).toBe('false');
    expect(document.querySelector<HTMLElement>('#painel-cadastro')!.hidden).toBe(false);
    expect(document.querySelector<HTMLElement>('#painel-entrar')!.hidden).toBe(true);
  });

  it('usa o autocomplete certo em cada formulário e só o entrar tem "Manter conectado"', () => {
    document.body.innerHTML = montarTelaDeEntrada('entrar');

    expect(document.querySelector('#cadastro-usuario')!.getAttribute('autocomplete')).toBe('username');
    expect(document.querySelector('#entrar-usuario')!.getAttribute('autocomplete')).toBe('username');
    expect(document.querySelector('#cadastro-senha')!.getAttribute('autocomplete')).toBe('new-password');
    expect(document.querySelector('#entrar-senha')!.getAttribute('autocomplete')).toBe('current-password');
    expect(document.querySelector('#painel-entrar [name="lembrar"]')).not.toBeNull();
    expect(document.querySelector('#painel-cadastro [name="lembrar"]')).toBeNull();
  });

  it('liga cada campo a um rótulo, à dica e ao lugar do erro', () => {
    document.body.innerHTML = montarTelaDeEntrada('cadastro');

    for (const id of ['cadastro-usuario', 'cadastro-senha', 'entrar-usuario', 'entrar-senha']) {
      expect(document.querySelector(`label[for="${id}"]`)).not.toBeNull();
      const descritores = document.querySelector(`#${id}`)!.getAttribute('aria-describedby')!.split(' ');
      expect(descritores).toContain(`${id}-erro`);
      for (const descritor of descritores) expect(document.getElementById(descritor)).not.toBeNull();
    }
    expect(document.querySelectorAll('[role="alert"]')).toHaveLength(2);
  });
});

const ok: ResultadoDoAcesso = { ok: true, sessao: { nome: 'natan' } };

function montar(modo: Modo, extra: Partial<DependenciasDaEntrada> = {}) {
  document.body.innerHTML = `<div id="app">${montarTelaDeEntrada(modo)}</div>`;
  const raiz = document.querySelector<HTMLElement>('#app')!;
  const dependencias = {
    criarConta: vi.fn(async (): Promise<ResultadoDoAcesso> => ok),
    entrar: vi.fn(async (): Promise<ResultadoDoAcesso> => ok),
    aoConcluir: vi.fn(),
    aoTrocarDeModo: vi.fn(),
    ...extra,
  };
  ligarTelaDeEntrada(raiz, dependencias);
  return { raiz, dependencias };
}

const campo = (seletor: string) => document.querySelector<HTMLInputElement>(seletor)!;
const enviar = async (modo: Modo) => {
  document.querySelector<HTMLFormElement>(`#painel-${modo}`)!.dispatchEvent(new Event('submit', { cancelable: true }));
  await new Promise(resolver => setTimeout(resolver, 0));
};
const erroDe = (id: string) => document.querySelector(`#${id}-erro`)!.textContent!.trim();
const aviso = (modo: Modo) => document.querySelector<HTMLElement>(`#painel-${modo} [data-aviso]`)!;

describe('ligarTelaDeEntrada', () => {
  beforeEach(() => { document.body.innerHTML = ''; });

  it('troca de aba no clique, levando o nome digitado e avisando a página', () => {
    const { dependencias } = montar('entrar');
    campo('#entrar-usuario').value = 'natan';

    document.querySelector<HTMLButtonElement>('#aba-cadastro')!.click();

    expect(document.querySelector('#aba-cadastro')!.getAttribute('aria-selected')).toBe('true');
    expect(document.querySelector<HTMLElement>('#painel-entrar')!.hidden).toBe(true);
    expect(document.querySelector<HTMLElement>('#painel-cadastro')!.hidden).toBe(false);
    expect(campo('#cadastro-usuario').value).toBe('natan');
    expect(document.querySelector('[data-frase]')!.textContent).toBe('Bem-vindo à vizinhança. A chave é sua.');
    expect(dependencias.aoTrocarDeModo).toHaveBeenCalledWith('cadastro');
  });

  it('troca de aba com as setas e leva o foco junto', () => {
    montar('cadastro');
    const abaCadastro = document.querySelector<HTMLButtonElement>('#aba-cadastro')!;

    abaCadastro.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowRight', bubbles: true }));

    const abaEntrar = document.querySelector<HTMLButtonElement>('#aba-entrar')!;
    expect(abaEntrar.getAttribute('aria-selected')).toBe('true');
    expect(abaEntrar.tabIndex).toBe(0);
    expect(abaCadastro.tabIndex).toBe(-1);
    expect(document.activeElement).toBe(abaEntrar);
  });

  it('o link do rodapé do formulário troca de aba e põe o foco no nome', () => {
    montar('cadastro');

    document.querySelector<HTMLButtonElement>('#painel-cadastro [data-ir-para="entrar"]')!.click();

    expect(document.querySelector<HTMLElement>('#painel-entrar')!.hidden).toBe(false);
    expect(document.activeElement).toBe(campo('#entrar-usuario'));
  });

  it('mostra e oculta a senha', () => {
    montar('entrar');
    const botao = document.querySelector<HTMLButtonElement>('#painel-entrar [data-acao="mostrar-senha"]')!;

    botao.click();
    expect(campo('#entrar-senha').type).toBe('text');
    expect(botao.getAttribute('aria-pressed')).toBe('true');
    expect(botao.getAttribute('aria-label')).toBe('Ocultar senha');

    botao.click();
    expect(campo('#entrar-senha').type).toBe('password');
    expect(botao.getAttribute('aria-pressed')).toBe('false');
  });

  it('valida ao sair do campo e limpa o erro enquanto corrige', () => {
    montar('cadastro');
    const nome = campo('#cadastro-usuario');

    nome.value = 'jo';
    nome.dispatchEvent(new Event('blur'));
    expect(nome.getAttribute('aria-invalid')).toBe('true');
    expect(erroDe('cadastro-usuario')).toBe(MENSAGENS.nomeTamanho);

    nome.value = 'joe';
    nome.dispatchEvent(new Event('input'));
    expect(nome.hasAttribute('aria-invalid')).toBe(false);
    expect(erroDe('cadastro-usuario')).toBe('');
  });

  it('não acusa campo vazio só por passar por ele', () => {
    montar('cadastro');

    campo('#cadastro-usuario').dispatchEvent(new Event('blur'));

    expect(campo('#cadastro-usuario').hasAttribute('aria-invalid')).toBe(false);
  });

  it('marca o medidor da senha quando chega a 8 caracteres', () => {
    montar('cadastro');
    const senha = campo('#cadastro-senha');
    const medidor = document.querySelector('#painel-cadastro [data-medidor]')!;

    senha.value = '1234567';
    senha.dispatchEvent(new Event('input'));
    expect(medidor.classList.contains('ok')).toBe(false);
    senha.value = '12345678';
    senha.dispatchEvent(new Event('input'));
    expect(medidor.classList.contains('ok')).toBe(true);
  });

  it('ao enviar com erros, não chama a API e põe o foco no primeiro campo errado', async () => {
    const { dependencias } = montar('cadastro');
    campo('#cadastro-usuario').value = 'natan';
    campo('#cadastro-senha').value = '123';

    await enviar('cadastro');

    expect(dependencias.criarConta).not.toHaveBeenCalled();
    expect(erroDe('cadastro-senha')).toBe(MENSAGENS.senhaTamanho);
    expect(document.activeElement).toBe(campo('#cadastro-senha'));
  });

  it('cria a conta e segue para o início', async () => {
    const { dependencias } = montar('cadastro');
    campo('#cadastro-usuario').value = 'natan';
    campo('#cadastro-senha').value = 'senha1234';

    await enviar('cadastro');

    expect(dependencias.criarConta).toHaveBeenCalledWith({ nomeDeUsuario: 'natan', senha: 'senha1234' });
    expect(dependencias.aoConcluir).toHaveBeenCalled();
  });

  it('entra mandando o "Manter conectado"', async () => {
    const { dependencias } = montar('entrar');
    campo('#entrar-usuario').value = 'natan';
    campo('#entrar-senha').value = 'senha1234';
    campo('#painel-entrar [name="lembrar"]').checked = true;

    await enviar('entrar');

    expect(dependencias.entrar).toHaveBeenCalledWith({ nomeDeUsuario: 'natan', senha: 'senha1234', lembrar: true });
    expect(dependencias.aoConcluir).toHaveBeenCalled();
  });

  it('mostra o carregando no botão e ignora um segundo envio enquanto espera', async () => {
    let responder!: (resultado: ResultadoDoAcesso) => void;
    const entrar = vi.fn(() => new Promise<ResultadoDoAcesso>(resolver => { responder = resolver; }));
    montar('entrar', { entrar });
    campo('#entrar-usuario').value = 'natan';
    campo('#entrar-senha').value = 'senha1234';
    const botao = document.querySelector<HTMLButtonElement>('#painel-entrar .botao-enviar')!;

    await enviar('entrar');
    expect(botao.getAttribute('aria-busy')).toBe('true');
    expect(botao.getAttribute('aria-disabled')).toBe('true');
    expect(botao.classList.contains('carregando')).toBe(true);
    expect(botao.textContent).toContain('Abrindo a porta…');

    await enviar('entrar');
    expect(entrar).toHaveBeenCalledTimes(1);

    responder({ ok: false, erros: { geral: 'Usuário ou senha incorretos.' } });
    await new Promise(resolver => setTimeout(resolver, 0));
    expect(botao.getAttribute('aria-busy')).toBe('false');
    expect(botao.textContent).toContain('Entrar na Maple Street');
  });

  it('no 401 mostra a mensagem geral, limpa a senha e põe o foco nela', async () => {
    const entrar = vi.fn(async (): Promise<ResultadoDoAcesso> => ({ ok: false, erros: { geral: 'Usuário ou senha incorretos.' } }));
    const { dependencias } = montar('entrar', { entrar });
    campo('#entrar-usuario').value = 'natan';
    campo('#entrar-senha').value = 'errada123';

    await enviar('entrar');

    expect(aviso('entrar').hidden).toBe(false);
    expect(aviso('entrar').textContent!.trim()).toBe('Usuário ou senha incorretos.');
    expect(campo('#entrar-senha').value).toBe('');
    expect(document.activeElement).toBe(campo('#entrar-senha'));
    expect(dependencias.aoConcluir).not.toHaveBeenCalled();
  });

  it('no 409 mostra a mensagem geral e volta ao nome', async () => {
    const criarConta = vi.fn(async (): Promise<ResultadoDoAcesso> => ({ ok: false, erros: { geral: 'Esse nome de usuário já está em uso.' } }));
    montar('cadastro', { criarConta });
    campo('#cadastro-usuario').value = 'natan';
    campo('#cadastro-senha').value = 'senha1234';

    await enviar('cadastro');

    expect(aviso('cadastro').textContent!.trim()).toBe('Esse nome de usuário já está em uso.');
    expect(document.activeElement).toBe(campo('#cadastro-usuario'));
  });

  it('no 400 põe cada erro no seu campo, escapando o texto', async () => {
    const criarConta = vi.fn(async (): Promise<ResultadoDoAcesso> => ({ ok: false, erros: { nomeDeUsuario: '<b>nome</b> ruim' } }));
    montar('cadastro', { criarConta });
    campo('#cadastro-usuario').value = 'natan';
    campo('#cadastro-senha').value = 'senha1234';

    await enviar('cadastro');

    expect(erroDe('cadastro-usuario')).toBe('<b>nome</b> ruim');
    expect(document.querySelector('#cadastro-usuario-erro b')).toBeNull();
    expect(campo('#cadastro-usuario').getAttribute('aria-invalid')).toBe('true');
    expect(aviso('cadastro').hidden).toBe(true);
    expect(document.activeElement).toBe(campo('#cadastro-usuario'));
  });
});

describe('identidade Maple Street na tela de entrada', () => {
  it('tem a marca, o seletor de hora e os dois protagonistas decorativos (Lia e Noah)', () => {
    document.body.innerHTML = montarTelaDeEntrada('entrar');
    expect(document.querySelector('.marca')!.getAttribute('aria-label')).toContain('Maple Street');
    expect(document.querySelector('.botao-hora')).not.toBeNull();
    expect(document.querySelector('.entrar-lado')!.getAttribute('aria-hidden')).toBe('true');
    expect([...document.querySelectorAll<SVGElement>('.entrar-lado svg[data-personagem]')].map(svg => svg.dataset.personagem)).toEqual(['lia', 'noah']);
    expect(document.querySelector('#painel-entrar .botao-enviar')!.textContent).toContain('Entrar na Maple Street');
  });
});
