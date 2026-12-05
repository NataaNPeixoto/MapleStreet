import { fileURLToPath } from 'node:url';
import { defineConfig } from 'vitest/config';

export default defineConfig({
  server: {
    host: true,
    port: 5173,
    strictPort: true,
    proxy: { '/api': 'http://localhost:5100' },
  },
  build: {
    rollupOptions: {
      input: {
        inicio: fileURLToPath(new URL('./index.html', import.meta.url)),
        vitrine: fileURLToPath(new URL('./vitrine.html', import.meta.url)),
        historia: fileURLToPath(new URL('./historia.html', import.meta.url)),
        historico: fileURLToPath(new URL('./historico.html', import.meta.url)),
        bemVindo: fileURLToPath(new URL('./bem-vindo.html', import.meta.url)),
        entrar: fileURLToPath(new URL('./entrar.html', import.meta.url)),
      },
    },
  },
  // css.include: os testes que conferem regras de CSS (historia.css, estilos.css, inicio.css, base.css, rua.css) leem o arquivo com ?raw; sem isso o Vitest entrega CSS vazio.
  test: { environment: 'node', css: { include: [/historia\.css/, /estilos\.css/, /inicio\.css/, /base\.css/, /rua\.css/] } },
});
