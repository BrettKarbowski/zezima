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
import ArchiveTask from '../views/ArchivedTasks.vue';
import ProjectReports from '../views/ProjectReports.vue';
import SprintReport from '../views/SprintReport.vue';

const router = createRouter({
  history: createWebHistory(),

  routes: [
    {
      path: '/',
      name: 'Home',
      component: Home,
      meta: { title: 'Zezima - Home' }
    },
    {
      path: '/projects',
      name: 'Projects',
      component: Projects,
      meta: { title: 'Zezima - Projects' }
    },
    {
      path: '/projects/:projectId',
      name: 'Board',
      component: Board,
      meta: { title: 'Zezima - Board' }
    },
    {
      path: '/projects/:projectId/backlog',
      name: 'Backlog',
      component: Backlog,
      meta: { title: 'Zezima - Backlog' }
    },
    {
      path: '/login',
      name: 'Login',
      component: Login,
      meta: { title: 'Zezima - Login' }
    },
    {
      path: '/register',
      name: 'Register',
      component: Register,
      meta: { title: 'Zezima - Register' }
    },
    {
      path: '/tasks/:taskId',
      name: 'TaskDetails',
      component: TaskDetails,
      meta: { title: 'Zezima - Details' }
    },
    {
      path: '/projects/archived',
      name: 'ArchivedProjects',
      component: ArchiveProjects,
      meta: { title: 'Zezima - Archived' }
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
    {
      path: '/projects/:projectId/archive',
      name: 'ArchivedTasks',
      component: ArchiveTask,
      meta: { requiresAuth: true}
    },
    {
      path: '/projects/:projectId/reports',
      name: 'ProjectReports',
      component: ProjectReports,
      meta: { title: 'Zezima - Project Reports' }
    },
    {
      path: '/projects/:projectId/reports/:sprintId',
      name: 'SprintReport',
      component: SprintReport,
      meta: { title: 'Zezima - Sprint Report' }
    },
  ]

});

router.beforeEach((to, from, next) => {
  document.title = to.meta.title as string || 'Zezima'
  next()
});

export default router;
