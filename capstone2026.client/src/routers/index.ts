import { createRouter, createWebHistory } from 'vue-router';

import Home from '../views/Home.vue';
import Board from '../views/Board.vue';
import Backlog from '../views/Backlog.vue';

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
    {
      path: '/backlog',
      name: 'Backlog',
      component: Backlog
    },
  ]

});

export default router;
