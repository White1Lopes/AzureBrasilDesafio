export const config = {
    api: {
        baseUrl: import.meta.env.VITE_API_BASE_URL || 'http://localhost:5184',
        timeout: Number(import.meta.env.VITE_API_TIMEOUT) || 10000,
    },


    app: {
        name: import.meta.env.VITE_APP_NAME || 'Azure Brasil',
        version: import.meta.env.VITE_APP_VERSION || '1.0.0',
        debugMode: import.meta.env.VITE_DEBUG_MODE === 'true',
    },

    azure: {
        clientId: import.meta.env.VITE_AZURE_CLIENT_ID,
        tenantId: import.meta.env.VITE_AZURE_TENANT_ID,
        authority: import.meta.env.VITE_AZURE_AUTHORITY,
        serverId: import.meta.env.VITE_AZURE_SERVER_ID,
        redirectUri: import.meta.env.VITE_AZURE_REDIRECT_URI || window.location.origin,
        scopes: ['User.Read', `api://${import.meta.env.VITE_AZURE_SERVER_ID}/User.Access`],
    },


    features: {
        enableMockData: import.meta.env.VITE_ENABLE_MOCK_DATA === 'true',
        enableAnalytics: import.meta.env.VITE_ENABLE_ANALYTICS === 'true',
        enableDebugLogs: import.meta.env.VITE_ENABLE_DEBUG_LOGS === 'true',
    },

    env: {
        isDevelopment: import.meta.env.DEV,
        isProduction: import.meta.env.PROD,
        mode: import.meta.env.MODE,
    }
}

export function validateConfig() {
    const required = [
        'VITE_AZURE_CLIENT_ID',
        'VITE_AZURE_TENANT_ID',
    ]

    const missing = required.filter(key => !import.meta.env[key])

    if (missing.length > 0) {
        console.error('❌ Variáveis de ambiente obrigatórias não encontradas:', missing)
        throw new Error(`Missing required environment variables: ${missing.join(', ')}`)
    }

    console.log('✅ Configuração validada com sucesso')
}

export function logConfig() {
    if (config.app.debugMode) {
        console.group('🔧 Configuração da Aplicação')
        console.log('Environment:', config.env.mode)
        console.log('API Base URL:', config.api.baseUrl)
        console.log('App Name:', config.app.name)
        console.log('Version:', config.app.version)
        console.log('Azure Client ID:', config.azure.clientId ? '***' + config.azure.clientId.slice(-4) : 'Not set')
        console.log('Azure Server ID:', config.azure.serverId ? '***' + config.azure.serverId.slice(-4) : 'Not set')
        console.groupEnd()
    }
}

export default config
