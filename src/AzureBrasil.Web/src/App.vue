<template>
  <div id="app" class="min-h-screen bg-gray-50">
    <!-- Authentication Section (when not authenticated) -->
    <div v-if="!isAuthenticated" class="min-h-screen flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8">
      <div class="card max-w-md mx-auto">
        <div class="text-center">
          <div class="mx-auto flex items-center justify-center h-16 w-16 rounded-full bg-blue-100 mb-6">
            <svg class="h-8 w-8 text-blue-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z">
              </path>
            </svg>
          </div>
          <h1 class="text-2xl font-bold text-gray-900 mb-2">{{ appName }}</h1>
          <h3 class="text-lg font-medium text-gray-900 mb-2">Autenticação Necessária</h3>
          <p class="text-gray-500 mb-8">Entre com sua conta do Azure Entra ID para continuar e acessar o dashboard</p>
          <button @click="login"
            class="btn-primary w-full hover:shadow-lg hover:scale-105 transform transition-all duration-200 flex items-center justify-center">
            <ArrowRightOnRectangleIcon class="w-4 h-4 mr-2" />
            Fazer Login com Azure
          </button>
        </div>
      </div>
    </div>

    <!-- Authenticated App Layout -->
    <div v-if="isAuthenticated">
      <!-- Header -->
      <Header :isAuthenticated="isAuthenticated" :userInfo="userInfo" @logout="logout" />

      <!-- Main Content -->
      <main class="max-w-7xl mx-auto py-8 px-4 sm:px-6 lg:px-8">
        <router-view :isAuthenticated="isAuthenticated" :userInfo="userInfo" :tenantData="tenantData"
          :isLoadingPremium="isLoadingPremium" :isLoadingDemo="isLoadingDemo" :loginsError="loginsError"
          :logins="tenantData.logins" :users="tenantData.users" @fetch-tenant-data="fetchTenantData"
          @refresh-user-info="fetchUserInfo" @logout="logout" />
      </main>

      <!-- Footer -->
      <footer class="bg-white border-t border-gray-200 mt-16">
        <div class="max-w-7xl mx-auto py-6 px-4 sm:px-6 lg:px-8">
          <div class="flex flex-col sm:flex-row justify-between items-center">
            <p class="text-sm text-gray-500">
              Aplicação .NET + Vue com Azure Entra ID - {{ new Date().getFullYear() }}
            </p>
            <div class="mt-2 sm:mt-0 flex space-x-4">
              <span class="text-xs text-gray-400">Versão {{ appVersion }}</span>
              <span class="text-xs text-gray-400">•</span>
              <span class="text-xs text-gray-400">{{ $route.meta.title || 'Dashboard' }}</span>
            </div>
          </div>
        </div>
      </footer>
    </div>
  </div>
</template>

<script>
import Header from './components/Header.vue'
import { loginRequest, apiTokenRequest } from './authConfig'
import config from './config/env'
import axios from 'axios'
import {
  ArrowRightOnRectangleIcon,
} from '@heroicons/vue/24/outline'

export default {
  name: 'App',
  components: {
    Header,
    ArrowRightOnRectangleIcon
  },
  data() {
    return {
      isLoadingPremium: false,
      isLoadingDemo: false,
      isAuthenticated: false,
      userInfo: {
        name: '',
        tenantId: ''
      },
      tenantData: {
        users: [],
        groups: [],
        logins: []
      },
      loginsError: null
    }
  },
  computed: {
    appName() {
      return config.app.name
    },
    appVersion() {
      return config.app.version
    },
    apiBaseUrl() {
      return config.api.baseUrl
    }
  },
  async created() {
    const accounts = this.$msal.getAllAccounts()
    if (accounts.length > 0) {
      this.isAuthenticated = true
      this.$msal.setActiveAccount(accounts[0])
      await this.fetchUserInfo()
      await this.fetchTenantData(true)
    }
  },
  methods: {
    async login() {
      try {
        await this.$msal.loginPopup(loginRequest)
        const accounts = this.$msal.getAllAccounts()
        if (accounts.length > 0) {
          this.isAuthenticated = true
          this.$msal.setActiveAccount(accounts[0])
          await this.fetchUserInfo()
          await this.fetchTenantData(true)
          if (this.$route.path !== '/') {
            this.$router.push('/')
          }
        }
      } catch (error) {
      }
    },
    async logout() {
      try {
        await this.$msal.logoutPopup()
        this.isAuthenticated = false
        this.userInfo = { name: '', tenantId: '' }
        this.tenantData = { users: [], groups: [], logins: [] }
        this.loginsError = null
        this.$router.push('/')
      } catch (error) {
      }
    },
    async getToken() {
      const account = this.$msal.getActiveAccount()
      if (!account) throw new Error("Nenhuma conta ativa encontrada.")
      try {
        const response = await this.$msal.acquireTokenSilent({
          ...apiTokenRequest,
          account: account
        })
        return response.accessToken
      } catch (error) {
        if (error.name === "InteractionRequiredAuthError") {
          const response = await this.$msal.acquireTokenPopup(apiTokenRequest)
          return response.accessToken
        }
        throw error
      }
    },
    async fetchUserInfo() {
      try {
        const token = await this.getToken()
        const response = await axios.get(`${this.apiBaseUrl}/me`, {
          headers: { Authorization: `Bearer ${token}` }
        })

        this.userInfo = response.data.data

      } catch (error) {
        this.logout()
      }
    },
    async fetchTenantData(useMockLogins = false) {
      if (useMockLogins) {
        this.isLoadingDemo = true
      } else {
        this.isLoadingPremium = true
      }

      this.loginsError = null
      this.tenantData.logins = []

      try {
        const token = await this.getToken()
        const headers = { Authorization: `Bearer ${token}` }

        const loginsUrl = `${this.apiBaseUrl}/tenant/recent-logins?useMock=${useMockLogins}`

        const [usersResponse, groupsResponse, loginsResponse] = await Promise.all([
          axios.get(`${this.apiBaseUrl}/tenant/users`, { headers }).catch(() => ({ data: { success: false, data: null, messages: ['Erro ao carregar usuários'] } })),
          axios.get(`${this.apiBaseUrl}/tenant/groups`, { headers }).catch(() => ({ data: { success: false, data: null, messages: ['Erro ao carregar grupos'] } })),
          axios.get(loginsUrl, { headers }).catch(error => {
            this.loginsError = error.response?.data?.messages?.[0] || error.response?.data?.detail || "Falha ao carregar logins."
            return { data: { success: false, data: null, messages: [this.loginsError] } }
          })
        ])
        if (usersResponse.data.success) {
          this.tenantData.users = usersResponse.data.data.value || []
        }
        else {
          this.tenantData.users = []
        }

        if (groupsResponse.data.success) {
          this.tenantData.groups = groupsResponse.data.data.value || []
        }
        else {
          this.tenantData.groups = []
        }

        if (loginsResponse && loginsResponse.data.success) {
          this.tenantData.logins = loginsResponse.data.data || []
        }
        else {
          this.tenantData.logins = []
        }

      } catch (error) {
        this.loginsError = error.response?.data?.messages?.[0] || "Erro ao carregar dados do tenant"
      } finally {
        if (useMockLogins) {
          this.isLoadingDemo = false
        } else {
          this.isLoadingPremium = false
        }
      }
    }
  }
}
</script>