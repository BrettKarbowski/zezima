import { createRouter, createWebHistory } from 'vue-router';

import HomeView from '../views/HomeView.vue';
import BacklogView from '../views/BacklogView.vue';

const router = createRouter({
  history: createWebHistory(),

  routes: [
    {
      path: '/',
      name: 'Home',
      component: HomeView
    },
    {
      path: '/backlog',
      name: 'Backlog',
      component: BacklogView
    }
  ]
});

export default router;
