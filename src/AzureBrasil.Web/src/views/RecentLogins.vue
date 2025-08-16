<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center justify-between">
      <div>
        <h1 class="text-2xl font-bold text-gray-900 mb-1">Logins Recentes</h1>
        <p class="text-gray-600">Histórico detalhado das atividades de autenticação</p>
      </div>
      <div class="mt-4 sm:mt-0">
        <span class="inline-flex items-center px-3 py-1 rounded-full text-sm font-medium bg-blue-100 text-blue-800">
          <svg class="w-4 h-4 mr-1" fill="currentColor" viewBox="0 0 20 20">
            <path fill-rule="evenodd"
              d="M3 3a1 1 0 000 2v8a2 2 0 002 2h2.586l-1.293 1.293a1 1 0 101.414 1.414L10 15.414l2.293 2.293a1 1 0 001.414-1.414L12.414 15H15a2 2 0 002-2V5a1 1 0 100-2H3zm11.707 4.707a1 1 0 00-1.414-1.414L10 9.586 8.707 8.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z"
              clip-rule="evenodd"></path>
          </svg>
          {{ filteredLogins.length }} {{ filteredLogins.length === 1 ? 'registro' : 'registros' }}
        </span>
      </div>
    </div>

    <!-- Search and Filters -->
    <div class="card">
      <div class="flex flex-col sm:flex-row sm:items-center space-y-4 sm:space-y-0 sm:space-x-4">
        <div class="flex-1">
          <SearchBox v-model="searchQuery" placeholder="Pesquisar por usuário, IP ou status..." />
        </div>
        <div class="flex space-x-2">
          <button @click="statusFilter = 'all'" :class="statusFilter === 'all' ? 'btn-primary' : 'btn-secondary'"
            class="hover:scale-105 transform transition-all duration-200">
            Todos
          </button>
          <button @click="statusFilter = 'success'"
            :class="statusFilter === 'success' ? 'btn-primary' : 'btn-secondary'"
            class="hover:scale-105 transform transition-all duration-200">
            Sucesso
          </button>
          <button @click="statusFilter = 'failed'" :class="statusFilter === 'failed' ? 'btn-primary' : 'btn-secondary'"
            class="hover:scale-105 transform transition-all duration-200">
            Falhas
          </button>
        </div>
      </div>
    </div>

    <!-- Loading State -->
    <div v-if="isLoading" class="card">
      <LoadingSpinner text="Carregando logins..." />
    </div>

    <!-- Error State -->
    <div v-if="loginsError && !isLoading" class="bg-red-50 border border-red-200 rounded-lg p-4">
      <div class="flex">
        <svg class="h-5 w-5 text-red-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
            d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"></path>
        </svg>
        <div class="ml-3">
          <h3 class="text-sm font-medium text-red-800">Erro ao carregar logins</h3>
          <div class="mt-1 text-sm text-red-700">{{ loginsError }}</div>
        </div>
      </div>
    </div>

    <!-- Empty State -->
    <div v-if="!isLoading && !loginsError && logins.length === 0" class="card text-center py-12">
      <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
          d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z">
        </path>
      </svg>
      <h3 class="mt-2 text-lg font-medium text-gray-900">Nenhum login encontrado</h3>
      <p class="mt-1 text-gray-500">Carregue os dados do tenant para ver os logins recentes.</p>
    </div>

    <!-- No Results State -->
    <div v-if="!isLoading && filteredLogins.length === 0 && logins.length > 0" class="card text-center py-12">
      <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
          d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"></path>
      </svg>
      <h3 class="mt-2 text-lg font-medium text-gray-900">Nenhum resultado encontrado</h3>
      <p class="mt-1 text-gray-500">Tente ajustar os filtros ou a busca.</p>
    </div>

    <!-- Logins Table -->
    <div v-if="!isLoading && filteredLogins.length > 0" class="card">
      <div class="overflow-hidden shadow-sm ring-1 ring-gray-200 rounded-xl">
        <div class="overflow-x-auto">
          <table class="min-w-full divide-y divide-gray-200">
            <thead class="bg-gray-50">
              <tr>
                <th class="px-6 py-4 text-left text-xs font-semibold text-gray-600 uppercase tracking-wider">Data & Hora
                </th>
                <th class="px-6 py-4 text-left text-xs font-semibold text-gray-600 uppercase tracking-wider">Usuário
                </th>
                <th class="px-6 py-4 text-left text-xs font-semibold text-gray-600 uppercase tracking-wider">Endereço IP
                </th>
                <th class="px-6 py-4 text-left text-xs font-semibold text-gray-600 uppercase tracking-wider">Status</th>
              </tr>
            </thead>
            <tbody class="bg-white divide-y divide-gray-200">
              <tr v-for="login in filteredLogins" :key="login.id"
                class="hover:bg-gray-50 transition-colors duration-150">
                <td class="px-6 py-4 whitespace-nowrap">
                  <div class="text-sm font-medium text-gray-900">
                    {{ new Date(login.createdDateTime).toLocaleDateString('pt-BR') }}
                  </div>
                  <div class="text-xs text-gray-500">
                    {{ new Date(login.createdDateTime).toLocaleTimeString('pt-BR') }}
                  </div>
                </td>
                <td class="px-6 py-4">
                  <div class="flex items-center">
                    <svg class="h-5 w-5 text-gray-400 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                        d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"></path>
                    </svg>
                    <span class="text-sm font-medium text-gray-900 truncate">{{ login.userPrincipalName }}</span>
                  </div>
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <span class="text-sm text-gray-500 font-mono bg-gray-100 px-2 py-1 rounded">
                    {{ login.ipAddress }}
                  </span>
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <span v-if="login.status.errorCode === 0"
                    class="inline-flex items-center px-3 py-1 rounded-full text-xs font-medium bg-green-100 text-green-800">
                    <svg class="w-3 h-3 mr-1" fill="currentColor" viewBox="0 0 20 20">
                      <path fill-rule="evenodd"
                        d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z"
                        clip-rule="evenodd"></path>
                    </svg>
                    Sucesso
                  </span>
                  <span v-else
                    class="inline-flex items-center px-3 py-1 rounded-full text-xs font-medium bg-red-100 text-red-800">
                    <svg class="w-3 h-3 mr-1" fill="currentColor" viewBox="0 0 20 20">
                      <path fill-rule="evenodd"
                        d="M18 10a8 8 0 11-16 0 8 8 0 0116 0zm-7 4a1 1 0 11-2 0 1 1 0 012 0zm-1-9a1 1 0 00-1 1v4a1 1 0 102 0V6a1 1 0 00-1-1z"
                        clip-rule="evenodd"></path>
                    </svg>
                    Falha
                  </span>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import SearchBox from '../components/ui/SearchBox.vue'
import LoadingSpinner from '../components/ui/LoadingSpinner.vue'

export default {
  name: 'RecentLogins',
  components: {
    SearchBox,
    LoadingSpinner
  },
  props: {
    logins: {
      type: Array,
      default: () => []
    },
    isLoading: {
      type: Boolean,
      default: false
    },
    loginsError: {
      type: String,
      default: null
    }
  },
  data() {
    return {
      searchQuery: '',
      statusFilter: 'all'
    }
  },
  computed: {
    filteredLogins() {
      let filtered = this.logins


      if (this.statusFilter === 'success') {
        filtered = filtered.filter(login => login.status.errorCode === 0)
      } else if (this.statusFilter === 'failed') {
        filtered = filtered.filter(login => login.status.errorCode !== 0)
      }


      if (this.searchQuery) {
        const query = this.searchQuery.toLowerCase()
        filtered = filtered.filter(login =>
          login.userPrincipalName.toLowerCase().includes(query) ||
          login.ipAddress.toLowerCase().includes(query) ||
          (login.status.errorCode === 0 ? 'sucesso' : 'falha').includes(query)
        )
      }

      return filtered
    }
  }
}
</script>
