import { fileURLToPath, URL } from 'node:url';

import { defineConfig } from 'vite';
import plugin from '@vitejs/plugin-vue';
import vueDevTools from 'vite-plugin-vue-devtools'
import vuetify from 'vite-plugin-vuetify'


export default defineConfig({
  plugins: [
    vueDevTools(),
    plugin(),
    vuetify({ autoImport: true })
  ],

  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url))
    }
  },
  server: {
    proxy: {
      '^/api': {
        target: 'http://server:8080',
        secure: false,
        changeOrigin: true
      }
    },

    port: 5173,
    host: '0.0.0.0'
  }
})
