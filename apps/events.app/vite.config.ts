import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import federation from '@originjs/vite-plugin-federation'

export default defineConfig({
  plugins: [
    react(),
    federation({
      name: 'eventsApp',
      filename: 'remoteEntry.js',
      exposes: { './EventsPage': './src/EventsPage.tsx' },
      shared: ['react', 'react-dom'],
    }),
  ],
  build: { target: 'esnext', modulePreload: { polyfill: false } },
  server: { port: 5177 },
  preview: { port: 5177 },
})
