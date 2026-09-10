import './assets/main.css'

import { createApp } from 'vue'
import App from './App.vue'

import { createRouter, createWebHistory } from 'vue-router'
import { createPinia } from 'pinia'
import Home from './views/Home.vue'

const store = createPinia()
const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/',
      name: 'Home',
      component: Home
    }
  ]
})

const app = createApp(App)
app.use(router)
app.use(store)
app.mount('#app')
