import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import HomeView from '@/views/HomeView.vue'
import HomeDetailsView from '@/views/HomeDetailsView.vue'
import SettingsView from '@/views/SettingsView.vue'
import TasksView from '@/views/TasksView.vue'
import WorkoutPlansView from '@/views/WorkoutPlansView.vue'
import WorkoutTemplatesView from '@/views/WorkoutTemplatesView.vue'
import WorkoutRunView from '@/views/WorkoutRunView.vue'
import WorkoutHistoryView from '@/views/WorkoutHistoryView.vue'
import LoginView from '@/views/LoginView.vue'
import RegisterView from '@/views/RegisterView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/login',
      name: 'login',
      component: LoginView,
      meta: { guest: true }
    },
    {
      path: '/register',
      name: 'register',
      component: RegisterView,
      meta: { guest: true }
    },
    {
      path: '/',
      name: 'home',
      component: HomeView,
      meta: { requiresAuth: true }
    },
    {
      path: '/tasks',
      name: 'tasks',
      component: TasksView,
      meta: { requiresAuth: true }
    },
    {
      path: '/plans',
      name: 'plans',
      component: WorkoutPlansView,
      meta: { requiresAuth: true }
    },
    {
      path: '/templates',
      name: 'templates',
      component: WorkoutTemplatesView,
      meta: { requiresAuth: true }
    },
    {
      path: '/sessions/run/:id',
      name: 'workout-run',
      component: WorkoutRunView,
      meta: { requiresAuth: true }
    },
    {
      path: '/history',
      name: 'history',
      component: WorkoutHistoryView,
      meta: { requiresAuth: true }
    },
    {
      path: '/workouts',
      redirect: '/plans'
    },
    {
      path: '/workouts/history',
      redirect: '/history'
    },
    {
      path: '/home/details',
      name: 'home-details',
      component: HomeDetailsView,
      meta: {
        requiresAuth: true,
        breadcrumbs: [
          { label: 'Home', path: '/' },
          { label: 'Details', path: '/home/details' }
        ]
      }
    },
    {
      path: '/settings',
      name: 'settings',
      component: SettingsView,
      meta: { requiresAuth: true }
    }
  ]
})

router.beforeEach(async (to) => {
  const auth = useAuthStore()

  if (to.meta.requiresAuth && !auth.isAuthenticated) {
    return { name: 'login', query: { redirect: to.fullPath } }
  }

  if (to.meta.guest && auth.isAuthenticated) {
    return { name: 'home' }
  }
})

export default router
