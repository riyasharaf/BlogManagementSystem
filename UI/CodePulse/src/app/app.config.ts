import {
  ApplicationConfig,
  provideBrowserGlobalErrorListeners,
  provideZonelessChangeDetection,
  APP_INITIALIZER,
  inject
} from '@angular/core';

import {
  provideRouter,
  withComponentInputBinding
} from '@angular/router';

import { provideHttpClient } from '@angular/common/http';
import { provideMarkdown } from 'ngx-markdown';

import { routes } from './app.routes';
import { AuthService } from './features/auth/services/auth-service';

function initializeAuthFactory() {

  const authService = inject(AuthService);

  return () => authService.initializeAuth();
}

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideZonelessChangeDetection(),

    provideRouter(routes, withComponentInputBinding()),

    provideHttpClient(),

    provideMarkdown(),

    {
      provide: APP_INITIALIZER,
      useFactory: initializeAuthFactory,
      multi: true
    }
  ],
};