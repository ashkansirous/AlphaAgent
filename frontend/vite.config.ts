import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// Forward /api/* to the .NET backend (http launch profile) unchanged so the SPA
// stays same-origin with the API in dev — the session cookie set by Google
// sign-in is then sent on every request.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5249',
        changeOrigin: true,
      },
    },
  },
})
