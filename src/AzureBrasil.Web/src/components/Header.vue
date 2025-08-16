<template>
  <header class="bg-white shadow-sm border-b border-gray-200 sticky top-0 z-50">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <div class="flex justify-between items-center h-16">
        <!-- Logo and Navigation -->
        <div class="flex items-center space-x-8">
          <div class="flex-shrink-0">
            <router-link to="/"
              class="text-xl font-bold text-gray-900 hover:text-blue-600 transition-colors duration-200">
              Azure Brasil
            </router-link>
          </div>

          <!-- Desktop Navigation Menu -->
          <nav v-if="isAuthenticated" class="hidden md:flex space-x-6">
            <router-link v-for="item in navigationItems" :key="item.name" :to="item.path"
              class="flex items-center text-gray-600 hover:text-blue-600 px-3 py-2 rounded-md text-sm font-medium transition-colors duration-200"
              :class="{ 'text-blue-600 bg-blue-50': $route.path === item.path }">
              <component :is="item.icon" class="w-4 h-4 mr-2" />
              {{ item.name }}
            </router-link>
          </nav>
        </div>

        <!-- User Menu -->
        <div class="flex items-center space-x-4">

          <div v-if="isAuthenticated" class="flex items-center space-x-3">
            <!-- User Info -->
            <div class="hidden sm:block text-right">
              <p class="text-sm font-medium text-gray-900">{{ userInfo.name || 'Carregando...' }}</p>
              <p class="text-xs text-gray-500">Autenticado</p>
            </div>

            <!-- Logout Button -->
            <button @click="logout"
              class="inline-flex items-center px-3 py-2 border border-gray-300 shadow-sm text-sm leading-4 font-medium rounded-md text-gray-700 bg-white hover:bg-red-50 hover:text-red-700 hover:border-red-200 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500 transition-all duration-200">
              <ArrowRightStartOnRectangleIcon class="w-4 h-4 mr-2" />
              Sair
            </button>
          </div>

          <!-- Mobile menu button -->
          <button v-if="isAuthenticated" @click="toggleMobileMenu"
            class="md:hidden inline-flex items-center justify-center p-2 rounded-md text-gray-600 hover:text-blue-600 hover:bg-gray-100 focus:outline-none focus:ring-2 focus:ring-inset focus:ring-blue-500 transition-colors duration-200"
            :class="{ 'text-blue-600 bg-blue-50': mobileMenuOpen }">
            <span class="sr-only">Abrir menu principal</span>
            <Bars3Icon v-if="!mobileMenuOpen" class="block h-6 w-6" />
            <XMarkIcon v-else class="block h-6 w-6" />
          </button>
        </div>
      </div>

      <!-- Mobile Navigation Menu -->
      <Transition enter-active-class="transition duration-200 ease-out" enter-from-class="transform scale-95 opacity-0"
        enter-to-class="transform scale-100 opacity-100" leave-active-class="transition duration-75 ease-in"
        leave-from-class="transform scale-100 opacity-100" leave-to-class="transform scale-95 opacity-0">
        <div v-if="isAuthenticated && mobileMenuOpen" class="md:hidden">
          <div class="border-t border-gray-200 pt-4 pb-3 space-y-1">
            <!-- User info on mobile -->
            <div class="flex items-center px-4 mb-3">
              <div class="flex-shrink-0">
                <div class="h-10 w-10 rounded-full bg-blue-100 flex items-center justify-center">
                  <UserIcon class="h-6 w-6 text-blue-600" />
                </div>
              </div>
              <div class="ml-3">
                <div class="text-base font-medium text-gray-800">{{ userInfo.name || 'Usuário' }}</div>
                <div class="text-sm text-gray-500">Autenticado</div>
              </div>
            </div>

            <!-- Mobile Navigation Links -->
            <router-link v-for="item in navigationItems" :key="item.name" :to="item.path" @click="closeMobileMenu"
              class="flex items-center text-gray-600 hover:text-blue-600 hover:bg-gray-50 block px-4 py-3 rounded-md text-base font-medium transition-colors duration-200"
              :class="{ 'text-blue-600 bg-blue-50': $route.path === item.path }">
              <component :is="item.icon" class="w-5 h-5 mr-3" />
              {{ item.name }}
            </router-link>

            <!-- Mobile Logout -->
            <button @click="logout"
              class="flex items-center w-full text-left text-gray-600 hover:text-red-600 hover:bg-red-50 px-4 py-3 rounded-md text-base font-medium transition-colors duration-200">
              <ArrowRightStartOnRectangleIcon class="w-5 h-5 mr-3" />
              Sair
            </button>
          </div>
        </div>
      </Transition>
    </div>
  </header>
</template>

<script>
import {
  Squares2X2Icon,
  ArrowRightOnRectangleIcon,
  UserIcon,
  UsersIcon,
  UserGroupIcon,
  ArrowRightStartOnRectangleIcon,
  Bars3Icon,
  XMarkIcon
} from '@heroicons/vue/24/outline'

export default {
  name: 'Header',
  components: {
    Squares2X2Icon,
    ArrowRightOnRectangleIcon,
    UserIcon,
    UsersIcon,
    UserGroupIcon,
    ArrowRightStartOnRectangleIcon,
    Bars3Icon,
    XMarkIcon
  },
  props: {
    isAuthenticated: {
      type: Boolean,
      default: false
    },
    userInfo: {
      type: Object,
      default: () => ({ name: '', tenantId: '' })
    }
  },
  data() {
    return {
      mobileMenuOpen: false
    }
  },
  computed: {
    navigationItems() {
      return [
        {
          name: 'Dashboard',
          path: '/',
          icon: Squares2X2Icon,
          description: 'Visão geral das informações'
        },
        {
          name: 'Logins Recentes',
          path: '/logins',
          icon: ArrowRightOnRectangleIcon,
          description: 'Histórico de acessos'
        },
        {
          name: 'Meu Perfil',
          path: '/profile',
          icon: UserIcon,
          description: 'Informações da conta'
        },
        {
          name: 'Usuários',
          path: '/users',
          icon: UsersIcon,
          description: 'Gerenciar usuários'
        },
        {
          name: 'Grupos',
          path: '/groups',
          icon: UserGroupIcon,
          description: 'Gerenciar grupos'
        }
      ]
    }
  },
  methods: {
    logout() {
      this.$emit('logout')
      this.closeMobileMenu()
    },
    toggleMobileMenu() {
      this.mobileMenuOpen = !this.mobileMenuOpen
    },
    closeMobileMenu() {
      this.mobileMenuOpen = false
    },
    handleClickOutside(event) {
      if (this.mobileMenuOpen && !this.$el.contains(event.target)) {
        this.closeMobileMenu()
      }
    }
  },
  mounted() {
    document.addEventListener('click', this.handleClickOutside)
  },
  beforeUnmount() {
    document.removeEventListener('click', this.handleClickOutside)
  },
  watch: {
    $route() {
      this.closeMobileMenu()
    }
  }
}
</script>
