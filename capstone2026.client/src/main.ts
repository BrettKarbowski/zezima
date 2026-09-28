import './assets/main.css'

import { createApp } from 'vue'
import App from './App.vue'
import router from './routers'

import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'

import { createVuetify } from 'vuetify'

import { createPinia } from 'pinia'

const store = createPinia()

const vuetify = createVuetify({
  theme: {
    defaultTheme: 'zezimadark',

    themes: {
      zezimadark: {
        dark: true,

        colors: {
          background: '#101525',
          surface: '#161c2c',
          'surface-variant': '#1a2136',
          primary: '#8b7cf6',
          secondary: '#6f5cf0',

          'on-background': '#eef1f8',
          'on-surface': '#eef1f8',
          'on-surface-variant': '#9aa4c2'
        }
      }
    }
  }
})

const app = createApp(App)
app.use(router)
app.use(store)
app.use(vuetify)
app.mount('#app')
