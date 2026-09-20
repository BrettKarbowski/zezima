import { createRouter, createWebHistory } from 'vue-router';

import Home from '../views/Home.vue';
import Board from '../views/Board.vue';

const router = createRouter({
  history: createWebHistory(),

  routes: [
    {
      path: '/',
      name: 'Home',
      component: Home
    },
    {
      path: '/board',
      name: 'Board',
      component: Board
    },
  ]

});

export default router;
