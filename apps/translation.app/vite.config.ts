import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import federation from '@originjs/vite-plugin-federation'

export default defineConfig({
  plugins: [
    react(),
    federation({
      name: 'translationApp',
      filename: 'remoteEntry.js',
      exposes: {
        './TranslationPage': './src/TranslationPage.tsx',
      },
      shared: ['react', 'react-dom'],
    }),
  ],
  build: {
    target: 'esnext',
    modulePreload: { polyfill: false },
  },
  server: {
    port: 5176,
  },
  preview: {
    port: 5176,
  },
})
