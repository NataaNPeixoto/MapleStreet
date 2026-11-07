import { defineConfig } from 'vitest/config';

export default defineConfig({
  server: {
    host: true,
    port: 5173,
    proxy: { '/api': 'http://localhost:5100' },
  },
  test: { environment: 'node' },
});
