import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

vi.mock('../util/navegar', () => ({ irPara: vi.fn(), PAGINAS: { inicio: '/', boasVindas: '/bem-vindo.html', entrar: '/entrar.html' } }));

import { irPara } from '../util/navegar';
import {
  consultarSessao, criarConta, entrar, exigirSessao, interpretarAcesso, obterHistorico, obterInicio, registrarTentativa,
  sair, SemSessaoErro,
} from './cliente';

const resposta = (status: number, corpo?: unknown) =>
  new Response(corpo === undefined ? null : JSON.stringify(corpo), { status, headers: { 'Content-Type': 'application/json' } });

let fetchFalso: ReturnType<typeof vi.fn>;

beforeEach(() => {
  fetchFalso = vi.fn();
  vi.stubGlobal('fetch', fetchFalso);
  vi.mocked(irPara).mockClear();
});
afterEach(() => vi.unstubAllGlobals());

describe('sessão nas páginas do app', () => {
  it('exigirSessao devolve o nome quando há sessão', async () => {
    fetchFalso.mockResolvedValue(resposta(200, { nome: 'natan' }));

    await expect(exigirSessao()).resolves.toEqual({ nome: 'natan' });
    expect(fetchFalso).toHaveBeenCalledWith('/api/sessao', undefined);
    expect(irPara).not.toHaveBeenCalled();
  });

  it('exigirSessao manda para a apresentação no 401', async () => {
    fetchFalso.mockResolvedValue(resposta(401));

    await expect(exigirSessao()).rejects.toBeInstanceOf(SemSessaoErro);
    expect(irPara).toHaveBeenCalledWith('/bem-vindo.html');
  });

  it.each([
    ['o início', () => obterInicio()],
    ['o histórico', () => obterHistorico()],
    ['o registro da tentativa', () => registrarTentativa(1, { iniciadaEm: '2026-12-04T10:00:00Z', respostas: [] })],
  ])('qualquer chamada do app com 401 (%s) também redireciona', async (_, chamada) => {
    fetchFalso.mockResolvedValue(resposta(401));

    await expect(chamada()).rejects.toBeInstanceOf(SemSessaoErro);
    expect(irPara).toHaveBeenCalledWith('/bem-vindo.html');
  });

  it('outros erros continuam virando Error comum, sem redirecionar', async () => {
    fetchFalso.mockResolvedValue(resposta(500));

    await expect(obterInicio()).rejects.toThrow('A API respondeu 500 ao buscar o início');
    expect(irPara).not.toHaveBeenCalled();
  });

  it('consultarSessao (páginas públicas) devolve null sem redirecionar, inclusive sem rede', async () => {
    fetchFalso.mockResolvedValueOnce(resposta(401)).mockRejectedValueOnce(new TypeError('Failed to fetch'));

    await expect(consultarSessao()).resolves.toBeNull();
    await expect(consultarSessao()).resolves.toBeNull();
    expect(irPara).not.toHaveBeenCalled();
  });
});

describe('criar conta e entrar', () => {
  it('cria a conta com POST /api/contas e devolve a sessão no 201', async () => {
    fetchFalso.mockResolvedValue(resposta(201, { nome: 'natan' }));

    const resultado = await criarConta({ nomeDeUsuario: 'natan', senha: 'senha1234' });

    expect(resultado).toEqual({ ok: true, sessao: { nome: 'natan' } });
    const [endereco, opcoes] = fetchFalso.mock.calls[0];
    expect(endereco).toBe('/api/contas');
    expect(opcoes.method).toBe('POST');
    expect(JSON.parse(opcoes.body)).toEqual({ nomeDeUsuario: 'natan', senha: 'senha1234' });
  });

  it('entra com POST /api/sessao levando o "lembrar"', async () => {
    fetchFalso.mockResolvedValue(resposta(200, { nome: 'natan' }));

    await entrar({ nomeDeUsuario: 'natan', senha: 'senha1234', lembrar: true });

    const [endereco, opcoes] = fetchFalso.mock.calls[0];
    expect(endereco).toBe('/api/sessao');
    expect(JSON.parse(opcoes.body)).toEqual({ nomeDeUsuario: 'natan', senha: 'senha1234', lembrar: true });
  });

  it('o 401 do entrar é erro do formulário, não redirecionamento', async () => {
    fetchFalso.mockResolvedValue(resposta(401, { detail: 'Usuário ou senha incorretos.' }));

    const resultado = await entrar({ nomeDeUsuario: 'natan', senha: 'errada123', lembrar: false });

    expect(resultado).toEqual({ ok: false, erros: { geral: 'Usuário ou senha incorretos.' } });
    expect(irPara).not.toHaveBeenCalled();
  });

  it('falha de rede vira mensagem geral', async () => {
    fetchFalso.mockRejectedValue(new TypeError('Failed to fetch'));

    const resultado = await criarConta({ nomeDeUsuario: 'natan', senha: 'senha1234' });

    expect(resultado).toEqual({ ok: false, erros: { geral: 'Não foi possível falar com o servidor. Confira a conexão e tente de novo.' } });
  });
});

describe('interpretarAcesso', () => {
  it('no 400 põe a primeira mensagem de cada campo no lugar certo', async () => {
    const resultado = await interpretarAcesso(resposta(400, {
      errors: { nomeDeUsuario: ['O nome de usuário deve ter de 3 a 20 caracteres.', 'outra'], senha: ['A senha deve ter de 8 a 100 caracteres.'] },
    }));

    expect(resultado).toEqual({
      ok: false,
      erros: { nomeDeUsuario: 'O nome de usuário deve ter de 3 a 20 caracteres.', senha: 'A senha deve ter de 8 a 100 caracteres.' },
    });
  });

  it('aceita as chaves em PascalCase e manda campos desconhecidos para a mensagem geral', async () => {
    const resultado = await interpretarAcesso(resposta(400, { errors: { NomeDeUsuario: ['Nome inválido.'], Outro: ['Algo errado.'] } }));

    expect(resultado).toEqual({ ok: false, erros: { nomeDeUsuario: 'Nome inválido.', geral: 'Algo errado.' } });
  });

  it.each([
    [409, { detail: 'Esse nome de usuário já está em uso.' }, 'Esse nome de usuário já está em uso.'],
    [423, { detail: 'Muitas tentativas. Tente de novo em alguns minutos.' }, 'Muitas tentativas. Tente de novo em alguns minutos.'],
    [423, undefined, 'Muitas tentativas. Tente de novo em alguns minutos.'],
    [401, {}, 'Usuário ou senha incorretos.'],
    [500, undefined, 'O servidor respondeu 500. Tente de novo.'],
  ])('status %i vira mensagem geral', async (status, corpo, mensagem) => {
    await expect(interpretarAcesso(resposta(status, corpo))).resolves.toEqual({ ok: false, erros: { geral: mensagem } });
  });
});

describe('sair', () => {
  it('apaga a sessão e volta para a apresentação', async () => {
    fetchFalso.mockResolvedValue(resposta(204));

    await sair();

    expect(fetchFalso).toHaveBeenCalledWith('/api/sessao', { method: 'DELETE' });
    expect(irPara).toHaveBeenCalledWith('/bem-vindo.html');
  });

  it('volta para a apresentação mesmo se a chamada falhar', async () => {
    fetchFalso.mockRejectedValue(new TypeError('Failed to fetch'));

    await expect(sair()).resolves.toBeUndefined();
    expect(irPara).toHaveBeenCalledWith('/bem-vindo.html');
  });
});
