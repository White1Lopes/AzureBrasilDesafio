<template>
  <div class="space-y-8">
    <!-- Header -->
    <div class="text-center">
      <h1 class="text-2xl font-bold text-gray-900 mb-2">Meu Perfil</h1>
      <p class="text-gray-600">Informações da sua conta autenticada no Azure Entra ID</p>
    </div>

    <!-- User Information -->
    <div class="max-w-4xl mx-auto">
      <div class="card">
        <div class="flex flex-col lg:flex-row lg:items-center space-y-6 lg:space-y-0 lg:space-x-8">
          <!-- Avatar Section -->
          <div class="flex-shrink-0 text-center">
            <div class="mx-auto h-24 w-24 rounded-full bg-gradient-to-r from-blue-500 to-blue-600 flex items-center justify-center text-white text-2xl font-bold">
              {{ getUserInitials() }}
            </div>
            <div class="mt-4">
              <span class="inline-flex items-center px-3 py-1 rounded-full text-sm font-medium bg-green-100 text-green-800">
                <svg class="w-3 h-3 mr-1" fill="currentColor" viewBox="0 0 20 20">
                  <path fill-rule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z" clip-rule="evenodd"></path>
                </svg>
                Autenticado
              </span>
            </div>
          </div>

          <!-- User Details -->
          <div class="flex-1 space-y-6">
            <!-- Name -->
            <div class="bg-gradient-to-r from-blue-50 to-blue-100 rounded-lg p-4">
              <div class="flex items-center">
                <div class="flex-shrink-0">
                  <svg class="h-8 w-8 text-blue-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"></path>
                  </svg>
                </div>
                <div class="ml-4">
                  <p class="text-sm font-medium text-blue-900">Nome Completo</p>
                  <p class="text-lg font-semibold text-blue-800">
                    <span v-if="userInfo.name">{{ userInfo.name }}</span>
                    <span v-else class="flex items-center">
                      <svg class="animate-spin h-4 w-4 mr-2 text-blue-600" fill="none" viewBox="0 0 24 24">
                        <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                        <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                      </svg>
                      Carregando...
                    </span>
                  </p>
                </div>
              </div>
            </div>

            <!-- Tenant ID -->
            <div class="bg-gradient-to-r from-green-50 to-green-100 rounded-lg p-4">
              <div class="flex items-center">
                <div class="flex-shrink-0">
                  <svg class="h-8 w-8 text-green-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 21V5a2 2 0 00-2-2H7a2 2 0 00-2 2v16m14 0h2m-2 0h-5m-9 0H3m2 0h5M9 7h1m-1 4h1m4-4h1m-1 4h1m-5 10v-5a1 1 0 011-1h2a1 1 0 011 1v5m-4 0h4"></path>
                  </svg>
                </div>
                <div class="ml-4 flex-1">
                  <p class="text-sm font-medium text-green-900">Tenant ID</p>
                  <p class="text-sm font-mono text-green-800 break-all">
                    <span v-if="userInfo.tenantId">{{ userInfo.tenantId }}</span>
                    <span v-else class="flex items-center">
                      <svg class="animate-spin h-4 w-4 mr-2 text-green-600" fill="none" viewBox="0 0 24 24">
                        <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                        <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                      </svg>
                      Carregando...
                    </span>
                  </p>
                </div>
                <button 
                  v-if="userInfo.tenantId"
                  @click="copyTenantId"
                  class="ml-2 p-2 text-green-600 hover:text-green-700 hover:bg-green-200 rounded-md transition-colors duration-200"
                  title="Copiar Tenant ID"
                >
                  <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 16H6a2 2 0 01-2-2V6a2 2 0 012-2h8a2 2 0 012 2v2m-6 12h8a2 2 0 002-2v-8a2 2 0 00-2-2h-8a2 2 0 00-2 2v8a2 2 0 002 2z"></path>
                  </svg>
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Session Info -->
      <div class="card">
        <h3 class="text-lg font-semibold text-gray-900 mb-4">Informações da Sessão</h3>
        <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div class="flex items-center p-3 bg-gray-50 rounded-lg">
            <svg class="h-5 w-5 text-gray-400 mr-3" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z"></path>
            </svg>
            <div>
              <p class="text-sm font-medium text-gray-700">Método de Autenticação</p>
              <p class="text-sm text-gray-600">Azure Entra ID (OAuth2)</p>
            </div>
          </div>
          
          <div class="flex items-center p-3 bg-gray-50 rounded-lg">
            <svg class="h-5 w-5 text-gray-400 mr-3" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"></path>
            </svg>
            <div>
              <p class="text-sm font-medium text-gray-700">Sessão Iniciada</p>
              <p class="text-sm text-gray-600">{{ getCurrentDateTime() }}</p>
            </div>
          </div>
        </div>
      </div>

      <!-- Account Actions -->
      <div class="card">
        <h3 class="text-lg font-semibold text-gray-900 mb-4">Ações da Conta</h3>
        <div class="flex flex-col sm:flex-row space-y-3 sm:space-y-0 sm:space-x-4">
          <button 
            @click="refreshUserInfo"
            class="btn-secondary hover:shadow-md hover:scale-105 transform transition-all duration-200"
          >
            <svg class="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15"></path>
            </svg>
            Atualizar Informações
          </button>
          
          <button 
            @click="$emit('logout')"
            class="btn-secondary hover:bg-red-50 hover:text-red-700 hover:border-red-200 hover:shadow-md hover:scale-105 transform transition-all duration-200"
          >
            <svg class="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1"></path>
            </svg>
            Sair da Conta
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'UserProfile',
  props: {
    userInfo: {
      type: Object,
      default: () => ({ name: '', tenantId: '' })
    }
  },
  methods: {
    getUserInitials() {
      if (this.userInfo.name) {
        return this.userInfo.name
          .split(' ')
          .map(word => word[0])
          .slice(0, 2)
          .join('')
          .toUpperCase()
      }
      return '?'
    },
    getCurrentDateTime() {
      return new Date().toLocaleString('pt-BR')
    },
    async copyTenantId() {
      if (this.userInfo.tenantId) {
        try {
          await navigator.clipboard.writeText(this.userInfo.tenantId)
          alert('Tenant ID copiado para a área de transferência!')
        } catch (err) {
          alert('Erro ao copiar Tenant ID')
        }
      }
    },
    refreshUserInfo() {
      this.$emit('refresh-user-info')
    }
  }
}
</script>
