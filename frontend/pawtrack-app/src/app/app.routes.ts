import { Routes } from '@angular/router';
import { HealthStatus } from './core/components/health-status/health-status';
import { CatList } from './components/cat-list/cat-list';
import { CatEdit } from './components/cat-edit/cat-edit';

export const routes: Routes = [
  { path: 'health', component: HealthStatus },
  { path: 'cats/:id/edit', component: CatEdit },
  {
    path: '',
    component: CatList,
  },
];
