import { Routes } from '@angular/router';
import { HealthStatus } from './core/components/health-status/health-status';

export const routes: Routes = [
  { path: 'health', component: HealthStatus },
];
