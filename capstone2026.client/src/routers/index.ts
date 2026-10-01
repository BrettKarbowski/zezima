import { createRouter, createWebHistory } from 'vue-router';

import Home from '../views/Home.vue';
import Board from '../views/Board.vue';
import Backlog from '../views/Backlog.vue';
import Login from '../views/Login.vue';
import Register from '../views/Register.vue';
import TaskDetails from '../views/TaskDetails.vue';

const router = createRouter({
  history: createWebHistory(),

  routes: [
    {
      path: '/',
      name: 'Home',
      component: Home
    },
    {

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
    {
      path: '/login',
      name: 'Login',
      component: Login
    },
    {
      path: '/register',
      name: 'Register',
      component: Register
    },
    {
      path: '/tasks/:taskId',
      name: 'TaskDetails',
      component: TaskDetails
    },
  ]

});

export default router;
