# 🚀 AzureBrasil - Projeto Desafio Azure Entra ID

## 📖 Sobre o Projeto

**AzureBrasil** é uma aplicação full-stack desenvolvida para o desafio de integração com Azure Entra ID, demonstrando autenticação e integração com serviços Microsoft Graph. O projeto implementa todas as funcionalidades solicitadas no desafio de forma moderna e escalável.

### ✅ Requisitos do Desafio Implementados

- ✅ **Web API .NET** com autenticação Azure Entra ID
- ✅ **Frontend SPA Vue.js** com MSAL Browser
- ✅ **Informações do usuário autenticado** (Nome e Tenant ID)
- ✅ **Tentativas de login recentes** via Microsoft Graph
- ✅ **Usuários do Tenant** com dados relevantes
- ✅ **Grupos do Tenant** organizacionais
- ✅ **Docker Compose** para execução completa

## 🏗️ Arquitetura da Aplicação

```
┌─────────────────┐    ┌───────────────────┐    ┌─────────────────┐
│   Frontend      │    │    Backend        │    │   Azure         │
│   Vue.js SPA    │◄──►│   .NET Web API    │◄──►│   Entra ID      │
│   (Port 8080)   │    │   (Port 5184)     │    │   Graph API     │
└─────────────────┘    └───────────────────┘    └─────────────────┘
        │                        │
        └────────────────────────┘
            Docker Network
```

### 🔧 Tecnologias Utilizadas

**Backend (.NET 10)**
- ASP.NET Core Web API
- Microsoft.Identity.Web (Azure Entra ID)
- Microsoft Graph SDK
- JWT Bearer Authentication

**Frontend (Vue.js 3)**
- Vue 3 + TypeScript
- MSAL Browser (Microsoft Authentication Library)
- Tailwind CSS
- Vue Router + Pinia

**DevOps**
- Docker & Docker Compose
- Multi-stage builds
- Nginx (frontend)

## 📋 Pré-requisitos

- [Docker](https://www.docker.com/get-started) instalado
- [Docker Compose](https://docs.docker.com/compose/install/) instalado
- Conta no Azure com acesso ao Entra ID (opcional para desenvolvimento)

## 🚀 Como Executar o Projeto

### 1. Clone o Repositório

```bash
git clone <url-do-repositorio>
cd AzureBrasil
```

### 2. Configure as Variáveis de Ambiente

Crie um arquivo `.env.production` na raiz do projeto Web:
<br>
Obs.: Tem um exemplo de `.env.example` na raiz do projeto.

```env
# ============================================
# CONFIGURAÇÕES FAKE PARA DEMONSTRAÇÃO
# ============================================

VITE_API_BASE_URL=http://localhost:5184
VITE_APP_NAME=Azure Brasil
VITE_APP_VERSION=1.0.0
VITE_AZURE_CLIENT_ID= //Client ID do Azure Entra ID da app web
VITE_AZURE_REDIRECT_URI=http://localhost:8080 //Redirect URI configurado na app web
VITE_AZURE_TENANT_ID= //Tenant ID do Azure Entra ID
VITE_AZURE_AUTHORITY= //https://login.microsoftonline.com/<seu-tenant-id>
VITE_AZURE_SERVER_ID= //Client ID do Azure Entra ID da app server

```

### 3. Atualize o Docker Compose

Edite o arquivo `compose.yaml` para usar dados fake seguros:

```yaml
services:
  azurebrasil.api:
    image: azurebrasil.api
    build:
      context: src/AzureBrasil.Api
      dockerfile: Dockerfile
    environment:
      # ⚠️ CONFIGURAÇÕES FAKE - SUBSTITUA PELOS SEUS VALORES REAIS
      - AzureAd__Instance=https://login.microsoftonline.com/
      - AzureAd__Domain=demo-company.onmicrosoft.com
      - AzureAd__TenantId=12345678-1234-1234-1234-123456789abc
      - AzureAd__ClientId=87654321-4321-4321-4321-abcdef123456
      - AzureAd__ClientSecret=fake_demo_secret_replace_with_real
      - AzureAd__Scopes=User.Access
      - APP_UID=1000
      - ASPNETCORE_URLS=http://[::]:5184
    ports:
      - "5184:5184"
    networks:
      - azurebrasil-network

  azurebrasil.web:
    build:
      context: src/AzureBrasil.Web
      dockerfile: Dockerfile
    ports:
      - "8080:8080"
    environment:
      - NODE_ENV=production
    depends_on:
      - azurebrasil.api
    networks:
      - azurebrasil-network
    restart: unless-stopped

networks:
  azurebrasil-network:
    driver: bridge
```

### 4. Execute a Aplicação

```bash
# Construir e executar todos os serviços
docker-compose up --build

# Ou executar em background
docker-compose up --build -d
```

### 5. Acesse a Aplicação

- **Frontend**: http://localhost:8080
- **Backend API**: http://localhost:5184

## 🔍 Como Funciona Cada Parte

### 🔐 Sistema de Autenticação

**Como funciona:**
1. Usuário faz login no frontend via MSAL
2. MSAL redireciona para Azure Entra ID
3. Após autenticação, Azure retorna JWT token
4. Frontend envia token no header `Authorization: Bearer`
5. Backend valida token e extrai claims do usuário

### 📊 Endpoints da API

#### 1. `/me` - Informações do Usuário
```json
{
  "success": true,
  "data": {
    "Name": "João Silva",
    "TenantId": "12345678-1234-1234-1234-123456789abc"
  }
}
```

#### 2. `/tenant/recent-logins` - Tentativas de Login
```json
{
  "success": true,
  "data": [
    {
      "id": "login-123",
      "createdDateTime": "2024-01-15T10:30:00Z",
      "userPrincipalName": "joao.silva@empresa.com",
      "ipAddress": "187.55.123.45",
      "status": {
        "errorCode": 0,
        "failureReason": null
      }
    }
  ]
}
```

#### 3. `/tenant/users` - Usuários do Tenant
```json
{
  "success": true,
  "data": {
    "value": [
      {
        "id": "user-456",
        "displayName": "Maria Santos",
        "userPrincipalName": "maria.santos@empresa.com"
      }
    ]
  }
}
```

#### 4. `/tenant/groups` - Grupos do Tenant
```json
{
  "success": true,
  "data": {
    "value": [
      {
        "id": "group-789",
        "displayName": "Desenvolvedores",
        "userPrincipalName": null
      }
    ]
  }
}
```

### 🎨 Interface do Usuário

A aplicação possui uma interface moderna e responsiva com:

1. **Tela de Login**: Autenticação via Azure Entra ID
2. **Dashboard**: Visão geral com estatísticas
3. **Perfil do Usuário**: Informações detalhadas
4. **Usuários**: Lista de usuários do tenant
5. **Grupos**: Grupos organizacionais
6. **Logins Recentes**: Atividades de autenticação

### 🔄 Fluxo de Dados

```
1. Usuário acessa localhost:8080
2. Frontend detecta que usuário não está autenticado
3. Exibe botão "Login com Azure"
4. MSAL redireciona para Azure Entra ID
5. Usuário faz login no Azure
6. Azure retorna para aplicação com token
7. Frontend armazena token e faz chamadas para API
8. Backend valida token e consulta Graph API
9. Dados são exibidos na interface
```

### Dados Simulados Incluem:
- **Logins Recentes**: 3 tentativas (2 sucessos, 1 falha)

## 🔒 Configuração do Azure Entra ID (Para Uso Real)

### 1. Registrar Aplicação no Azure

1. Acesse [Azure Portal](https://portal.azure.com)
2. Vá para **Azure Active Directory** > **App registrations**
3. Clique **New registration**
4. Configure:
   - **Nome**: AzureBrasil
   - **Redirect URI**: `http://localhost:8080`
   - **Supported account types**: Single tenant

### 2. Configurar Permissões

No Azure Portal, configure as seguintes permissões:
- `User.Read` (Delegated)
- `AuditLog.Read.All` (Application) - Para logins recentes
- `User.Read.All` (Application) - Para listar usuários
- `Group.Read.All` (Application) - Para listar grupos

### 3. Gerar Client Secret

1. Em **Certificates & secrets**
2. Clique **New client secret**
3. Copie o valor e use como `AZURE_CLIENT_SECRET`

## 📄 Licença

Este projeto foi desenvolvido para fins de demonstração técnica.

---

*Desenvolvido para o desafio Azure Brasil*
