import { createRouter, createWebHistory } from 'vue-router';

import Home from '../views/Home.vue';
import Board from '../views/Board.vue';
import Backlog from '../views/Backlog.vue';
import Login from '../views/Login.vue';
import Register from '../views/Register.vue';
import TaskDetails from '../views/TaskDetails.vue';
import Projects from '../views/Projects.vue';
import ArchiveProjects from '../views/ArchivedProjects.vue';
import ForgotPassword from '../views/ForgotPassword.vue';
import ResetPassword from '../views/ResetPassword.vue';

const router = createRouter({
  history: createWebHistory(),

  routes: [
    {
      path: '/',
      name: 'Home',
      component: Home
    },
    {
      path: '/projects',
      name: 'Projects',
      component: Projects
    },
    {
      path: '/projects/:projectId',
      name: 'Board',
      component: Board
    },
    {
      path: '/projects/:projectId/backlog',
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
    {
      path: '/projects/archived',
      name: 'ArchivedProjects',
      component: ArchiveProjects
    },
    {
      path: '/forgot-password',
      name: 'ForgotPassword',
      component: ForgotPassword
    },
    {
      path: '/reset-password',
      name: 'ResetPassword',
      component: ResetPassword
    },
  ]

});

export default router;
