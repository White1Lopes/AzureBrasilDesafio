<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center justify-between">
      <div>
        <h1 class="text-2xl font-bold text-gray-900 mb-1">Usuários do Tenant</h1>
        <p class="text-gray-600">Lista de usuários cadastrados no Azure Entra ID</p>
      </div>
      <div class="mt-4 sm:mt-0">
        <span class="inline-flex items-center px-3 py-1 rounded-full text-sm font-medium bg-blue-100 text-blue-800">
          <svg class="w-4 h-4 mr-1" fill="currentColor" viewBox="0 0 20 20">
            <path d="M13 6a3 3 0 11-6 0 3 3 0 016 0zM18 8a2 2 0 11-4 0 2 2 0 014 0zM14 15a4 4 0 00-8 0v3h8v-3zM6 8a2 2 0 11-4 0 2 2 0 014 0zM16 18v-3a5.972 5.972 0 00-.75-2.906A3.005 3.005 0 0119 15v3h-3zM4.75 12.094A5.973 5.973 0 004 15v3H1v-3a3 3 0 013.75-2.906z"></path>
          </svg>
          {{ filteredUsers.length }} {{ filteredUsers.length === 1 ? 'usuário' : 'usuários' }}
        </span>
      </div>
    </div>

    <!-- Search -->
    <div class="card">
      <SearchBox 
        v-model="searchQuery" 
        placeholder="Pesquisar usuários por nome..."
      />
    </div>

    <!-- Loading State -->
    <div v-if="isLoading" class="card">
      <LoadingSpinner text="Carregando usuários..." />
    </div>

    <!-- Empty State -->
    <div v-if="!isLoading && users.length === 0" class="card text-center py-12">
      <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197m13.5-9a4 4 0 11-8 0 4 4 0 018 0z"></path>
      </svg>
      <h3 class="mt-2 text-lg font-medium text-gray-900">Nenhum usuário encontrado</h3>
      <p class="mt-1 text-gray-500">Carregue os dados do tenant para ver os usuários.</p>
    </div>

    <!-- No Results State -->
    <div v-if="!isLoading && filteredUsers.length === 0 && users.length > 0" class="card text-center py-12">
      <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"></path>
      </svg>
      <h3 class="mt-2 text-lg font-medium text-gray-900">Nenhum usuário encontrado</h3>
      <p class="mt-1 text-gray-500">Tente ajustar sua busca ou limpar o filtro.</p>
      <button @click="searchQuery = ''" class="mt-3 btn-secondary hover:scale-105 transform transition-all duration-200">
        Limpar filtro
      </button>
    </div>

    <!-- Users Grid -->
    <div v-if="!isLoading && filteredUsers.length > 0" class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-4">
      <div 
        v-for="user in filteredUsers" 
        :key="user.id" 
        class="card hover:shadow-lg hover:scale-105 transform transition-all duration-200 cursor-pointer"
      >
        <div class="flex items-center space-x-3">
          <!-- Avatar -->
          <div class="flex-shrink-0">
            <div class="h-10 w-10 rounded-full bg-gradient-to-r from-blue-500 to-purple-600 flex items-center justify-center text-white text-sm font-bold">
              {{ getUserInitials(user.displayName) }}
            </div>
          </div>
          
          <!-- User Info -->
          <div class="flex-1 min-w-0">
            <p class="text-sm font-medium text-gray-900 truncate" :title="user.displayName">
              {{ user.displayName }}
            </p>
            <p class="text-xs text-gray-500">Usuário do tenant</p>
          </div>
        </div>
      </div>
    </div>

    <!-- Load More (if needed) -->
    <div v-if="!isLoading && filteredUsers.length > 0 && hasMoreUsers" class="text-center">
      <button 
        @click="loadMoreUsers"
        class="btn-secondary hover:shadow-md hover:scale-105 transform transition-all duration-200"
      >
        <svg class="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15"></path>
        </svg>
        Carregar mais usuários
      </button>
    </div>
  </div>
</template>

<script>
import SearchBox from '../components/ui/SearchBox.vue'
import LoadingSpinner from '../components/ui/LoadingSpinner.vue'

export default {
  name: 'Users',
  components: {
    SearchBox,
    LoadingSpinner
  },
  props: {
    users: {
      type: Array,
      default: () => []
    },
    isLoading: {
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      searchQuery: '',
      hasMoreUsers: false
    }
  },
  computed: {
    filteredUsers() {
      if (!this.searchQuery) {
        return this.users
      }
      
      const query = this.searchQuery.toLowerCase()
      return this.users.filter(user => 
        user.displayName.toLowerCase().includes(query)
      )
    }
  },
  methods: {
    getUserInitials(name) {
      if (name) {
        return name
          .split(' ')
          .map(word => word[0])
          .slice(0, 2)
          .join('')
          .toUpperCase()
      }
      return '?'
    },
    loadMoreUsers() {
      this.$emit('load-more-users')
    }
  }
}
</script>
