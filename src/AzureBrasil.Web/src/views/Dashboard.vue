<template>
  <div class="space-y-8">
    <!-- Welcome Section -->
    <div class="text-center">
      <h1 class="text-3xl font-bold text-gray-900 mb-2">Dashboard</h1>
      <p class="text-gray-600">Visão geral das informações do Azure Entra ID</p>
    </div>

    <!-- Stats Cards -->
    <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
      <StatsCard 
        title="Status da Sessão"
        :value="isAuthenticated ? 'Autenticado' : 'Não Autenticado'"
        :variant="isAuthenticated ? 'green' : 'red'"
        icon="login"
      />
      <StatsCard 
        title="Usuários"
        :value="tenantData.users.length"
        variant="blue"
        icon="users"
        subtitle="usuários no tenant"
      />
      <StatsCard 
        title="Grupos"
        :value="tenantData.groups.length"
        variant="purple"
        icon="groups"
        subtitle="grupos disponíveis"
      />
      <StatsCard 
        title="Logins Recentes"
        :value="tenantData.logins.length"
        variant="orange"
        icon="login"
        subtitle="últimas atividades"
      />
    </div>

    <!-- Action Buttons -->
    <div class="card">
      <div class="mb-6">
        <h3 class="text-xl font-semibold text-gray-900 mb-2">Carregar Dados do Tenant</h3>
        <p class="text-gray-600">Escolha uma das opções abaixo para carregar informações do tenant</p>
      </div>
      <div class="grid grid-cols-1 sm:grid-cols-2 gap-6">
        <div class="relative">
          <button 
            @click="fetchTenantData(false)" 
            :disabled="isLoadingPremium || isLoadingDemo"
            class="w-full btn-primary disabled:opacity-50 disabled:cursor-not-allowed relative min-h-[80px] flex flex-col items-center justify-center hover:shadow-lg hover:scale-105 transform transition-all duration-200"
          >
            <svg v-if="!isLoadingPremium" class="w-6 h-6 mb-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 7v10c0 2.21 1.79 4 4 4h8c2.21 0 4-1.79 4-4V7c0-2.21-1.79-4-4-4H8c-2.21 0-4 1.79-4 4z"></path>
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="m9 12l2 2l4-4"></path>
            </svg>
            <LoadingSpinner v-if="isLoadingPremium" />
            <span class="text-base font-medium">{{ isLoadingPremium ? 'Carregando...' : 'Dados Reais' }}</span>
            <span class="text-xs opacity-75">{{ isLoadingPremium ? 'Aguarde...' : '(Premium)' }}</span>
          </button>
          <div class="absolute top-2 right-2">
            <span class="inline-flex items-center px-2 py-1 rounded-full text-xs font-medium bg-yellow-100 text-yellow-800">
              Premium
            </span>
          </div>
        </div>
        
        <div class="relative">
          <button 
            @click="fetchTenantData(true)" 
            :disabled="isLoadingPremium || isLoadingDemo"
            class="w-full btn-secondary disabled:opacity-50 disabled:cursor-not-allowed min-h-[80px] flex flex-col items-center justify-center hover:shadow-md hover:scale-105 transform transition-all duration-200"
          >
            <svg v-if="!isLoadingDemo" class="w-6 h-6 mb-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 10V3L4 14h7v7l9-11h-7z"></path>
            </svg>
            <LoadingSpinner v-if="isLoadingDemo" />
            <span class="text-base font-medium">{{ isLoadingDemo ? 'Carregando...' : 'Dados Simulados' }}</span>
            <span class="text-xs opacity-75">{{ isLoadingDemo ? 'Aguarde...' : '(Mock)' }}</span>
          </button>
          <div class="absolute top-2 right-2">
            <span class="inline-flex items-center px-2 py-1 rounded-full text-xs font-medium bg-green-100 text-green-800">
              Demo
            </span>
          </div>
        </div>
      </div>
    </div>

    <!-- Error Alert -->
    <div v-if="loginsError" class="bg-red-50 border border-red-200 rounded-lg p-4">
      <div class="flex">
        <svg class="h-5 w-5 text-red-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"></path>
        </svg>
        <div class="ml-3">
          <h3 class="text-sm font-medium text-red-800">Erro ao buscar dados</h3>
          <div class="mt-1 text-sm text-red-700">{{ loginsError }}</div>
        </div>
      </div>
    </div>

    <!-- Quick Overview -->
    <div v-if="tenantData.users.length > 0 || tenantData.groups.length > 0 || tenantData.logins.length > 0" class="space-y-8">
      <!-- Recent Logins Preview -->
      <div v-if="tenantData.logins.length > 0" class="card">
        <div class="flex items-center justify-between mb-6">
          <h3 class="text-xl font-semibold text-gray-900">Últimos Logins</h3>
          <router-link to="/logins" class="text-blue-600 hover:text-blue-700 font-medium hover:underline transition-colors duration-200">
            Ver todos →
          </router-link>
        </div>
        <div class="space-y-3">
          <div v-for="login in tenantData.logins.slice(0, 5)" :key="login.id" class="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
            <div class="flex items-center space-x-3">
              <svg class="h-5 w-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"></path>
              </svg>
              <div>
                <p class="text-sm font-medium text-gray-900">{{ login.userPrincipalName }}</p>
                <p class="text-xs text-gray-500">{{ new Date(login.createdDateTime).toLocaleString('pt-BR') }}</p>
              </div>
            </div>
            <span v-if="login.status.errorCode === 0" class="inline-flex items-center px-2 py-1 rounded-full text-xs font-medium bg-green-100 text-green-800">
              Sucesso
            </span>
            <span v-else class="inline-flex items-center px-2 py-1 rounded-full text-xs font-medium bg-red-100 text-red-800">
              Falha
            </span>
          </div>
        </div>
      </div>

      <!-- Quick Data Grid -->
      <div class="grid grid-cols-1 lg:grid-cols-2 gap-8">
        <!-- Users Preview -->
        <div v-if="tenantData.users.length > 0" class="card">
          <div class="flex items-center justify-between mb-4">
            <h3 class="text-lg font-semibold text-gray-900">Usuários Recentes</h3>
            <router-link to="/users" class="text-blue-600 hover:text-blue-700 font-medium hover:underline transition-colors duration-200">
              Ver todos →
            </router-link>
          </div>
          <div class="space-y-2">
            <div v-for="user in tenantData.users.slice(0, 5)" :key="user.id" class="flex items-center p-2 rounded-lg hover:bg-gray-50 transition-colors duration-150">
              <svg class="h-5 w-5 text-gray-400 mr-3" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"></path>
              </svg>
              <span class="text-sm font-medium text-gray-900">{{ user.displayName }}</span>
            </div>
          </div>
        </div>

        <!-- Groups Preview -->
        <div v-if="tenantData.groups.length > 0" class="card">
          <div class="flex items-center justify-between mb-4">
            <h3 class="text-lg font-semibold text-gray-900">Grupos Disponíveis</h3>
            <span class="text-sm text-gray-500">{{ tenantData.groups.length }} grupos</span>
          </div>
          <div class="space-y-2">
            <div v-for="group in tenantData.groups.slice(0, 5)" :key="group.id" class="flex items-center p-2 rounded-lg hover:bg-gray-50 transition-colors duration-150">
              <svg class="h-5 w-5 text-gray-400 mr-3" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"></path>
              </svg>
              <span class="text-sm font-medium text-gray-900">{{ group.displayName }}</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import StatsCard from '../components/ui/StatsCard.vue'
import LoadingSpinner from '../components/ui/LoadingSpinner.vue'

export default {
  name: 'Dashboard',
  components: {
    StatsCard,
    LoadingSpinner
  },
  props: {
    isAuthenticated: {
      type: Boolean,
      default: false
    },
    tenantData: {
      type: Object,
      default: () => ({
        users: [],
        groups: [],
        logins: []
      })
    },
    isLoadingPremium: {
      type: Boolean,
      default: false
    },
    isLoadingDemo: {
      type: Boolean,
      default: false
    },
    loginsError: {
      type: String,
      default: null
    }
  },
  methods: {
    fetchTenantData(useMock) {
      this.$emit('fetch-tenant-data', useMock)
    }
  }
}
</script>
