import { LogLevel } from "@azure/msal-browser";
import config from "./config/env";

export const msalConfig = {
  auth: {
    clientId: config.azure.clientId,
    authority: config.azure.authority,
    redirectUri: config.azure.redirectUri
  },
  cache: {
    cacheLocation: "sessionStorage",
    storeAuthStateInCookie: false,
  },
  system: {
    loggerOptions: {
      loggerCallback: (level: LogLevel, message: string, containsPii: boolean) => {
        if (containsPii) {
          return;
        }


        if (!config.app.debugMode) {
          return;
        }

        switch (level) {
          case LogLevel.Error:
            console.error('MSAL Error:', message);
            return;
          case LogLevel.Info:
            console.info('MSAL Info:', message);
            return;
          case LogLevel.Verbose:
            console.log('MSAL Verbose:', message);
            return;
          case LogLevel.Warning:
            console.warn('MSAL Warning:', message);
            return;
        }
      }
    }
  }
};

export const loginRequest = {
  scopes: config.azure.scopes
};

export const apiTokenRequest = {
  scopes: ["api://e92dc034-782e-4045-9e2f-6894f8b7a12e/User.Access"]
};