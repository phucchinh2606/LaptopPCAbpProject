import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

const oAuthConfig = {
  issuer: 'https://localhost:44339/',
  redirectUri: baseUrl,
  // after a sign‑out the identity server will redirect the
  // browser back here so the SPA can re‑initialise cleanly.
  postLogoutRedirectUri: baseUrl,
  // use our own API so we can guarantee the identity server
  // cookie is cleared even if the browser reloads early
  logoutUrl: 'https://localhost:44339/api/account/logout',
  clientId: 'LaptopPC_App',
  responseType: 'code',
  scope: 'offline_access LaptopPC',
  requireHttps: true,
};

export const environment = {
  production: false,
  application: {
    baseUrl,
    name: 'LaptopPC',
  },
  oAuthConfig,
  apis: {
    default: {
      url: 'https://localhost:44339',
      rootNamespace: 'LaptopPC',
    },
    AbpAccountPublic: {
      url: oAuthConfig.issuer,
      rootNamespace: 'AbpAccountPublic',
    },
  },
} as Environment;
