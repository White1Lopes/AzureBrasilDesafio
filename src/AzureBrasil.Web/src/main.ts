import { createApp } from 'vue'
import { createPinia } from 'pinia'

import App from './App.vue'
import router from './router'
import { msalConfig } from './authConfig';
import { PublicClientApplication } from '@azure/msal-browser';
import { validateConfig, logConfig } from './config/env'
import './style.css'

validateConfig()

const msalInstance = new PublicClientApplication(msalConfig);

msalInstance.initialize().then(() => {
    const app = createApp(App);
    app.use(createPinia())
    app.use(router)
    app.config.globalProperties.$msal = msalInstance;


    // logConfig()

    app.mount('#app');
});
