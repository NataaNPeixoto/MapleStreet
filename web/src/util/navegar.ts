/** Endereços das páginas usados nos links e nos redirecionamentos da sessão. */
export const PAGINAS = {
  inicio: '/',
  historico: '/historico.html',
  boasVindas: '/bem-vindo.html',
  entrar: '/entrar.html',
} as const;

/**
 * Troca de página sem deixar a atual no histórico (o "voltar" não leva de novo a uma página que redirecionaria).
 * Isolado aqui para os testes poderem substituí-lo com `vi.mock`.
 */
export function irPara(endereco: string): void {
  window.location.replace(endereco);
}
