import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import federation from '@originjs/vite-plugin-federation'

export default defineConfig({
  plugins: [
    react(),
    federation({
      name: 'residentApp',
      filename: 'remoteEntry.js',
      exposes: {
        './ResidentsPage': './src/ResidentsPage.tsx',
      },
      shared: ['react', 'react-dom'],
    }),
  ],
  build: {
    target: 'esnext',
    modulePreload: { polyfill: false },
  },
  server: {
    port: 5174,
  },
  preview: {
    port: 5174,
  },
})
