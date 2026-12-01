import { bootstrapApplication } from '@angular/platform-browser';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { AppComponent } from './app/app.component';
import { routes } from './app/app.routes';

// Register routing and HTTP before mounting the root component.
bootstrapApplication(AppComponent, { providers: [provideRouter(routes), provideHttpClient()] })
  .catch((error: unknown) => console.error(error));
