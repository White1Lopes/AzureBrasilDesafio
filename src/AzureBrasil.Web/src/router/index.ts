import { createRouter, createWebHistory } from 'vue-router'
import Dashboard from '../views/Dashboard.vue'
import RecentLogins from '../views/RecentLogins.vue'
import UserProfile from '../views/UserProfile.vue'
import Users from '../views/Users.vue'
import Groups from '../views/Groups.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'dashboard',
      component: Dashboard,
      meta: { title: 'Dashboard' }
    },
    {
      path: '/logins',
      name: 'logins',
      component: RecentLogins,
      meta: { title: 'Logins Recentes' }
    },
    {
      path: '/profile',
      name: 'profile',
      component: UserProfile,
      meta: { title: 'Meu Perfil' }
    },
    {
      path: '/users',
      name: 'users',
      component: Users,
      meta: { title: 'Usuários' }
    },
    {
      path: '/groups',
      name: 'groups',
      component: Groups,
      meta: { title: 'Grupos' }
    }
  ],
})

export default router
