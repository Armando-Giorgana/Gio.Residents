import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import federation from '@originjs/vite-plugin-federation'

export default defineConfig({
  plugins: [
    react(),
    federation({
      name: 'host',
      remotes: {
        residentApp: 'http://localhost:5174/assets/remoteEntry.js',
translationApp: 'http://localhost:5176/assets/remoteEntry.js',
        eventsApp: 'http://localhost:5177/assets/remoteEntry.js',
      },
      shared: ['react', 'react-dom'],
    }),
  ],
  build: {
    target: 'esnext',
    modulePreload: { polyfill: false },
  },
  server: {
    port: 5173,
  },
})
