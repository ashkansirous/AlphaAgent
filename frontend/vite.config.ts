import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// Forward /api/* to the .NET backend (http launch profile) and strip the
// /api prefix so /api/health hits the backend's /health endpoint.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5249',
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/api/, ''),
      },
    },
  },
})
