import { Routes } from '@angular/router';
import { authGuard, gostGuard } from './core/auth/auth-guard';
import { Okvir } from './layout/okvir/okvir';

export const routes: Routes = [
  {
    path: 'prijava',
    canActivate: [gostGuard],
    loadComponent: () => import('./features/auth/prijava/prijava').then((m) => m.Prijava),
  },
  {
    path: 'registracija',
    canActivate: [gostGuard],
    loadComponent: () => import('./features/auth/registracija/registracija').then((m) => m.Registracija),
  },
  {
    path: '',
    component: Okvir,
    canActivate: [authGuard],
    children: [
        { path: '', loadComponent: () => import('./features/pocetna/pocetna').then((m) => m.Pocetna) },
        { path: 'transakcije', loadComponent: () => import('./features/transakcije/transakcije').then((m) => m.Transakcije) },
        { path: 'kategorije', loadComponent: () => import('./features/kategorije/kategorije').then((m) => m.Kategorije) },
        { path: 'sef', loadComponent: () => import('./features/sef/sef').then((m) => m.Sef) },
    ],
  },
  { path: '**', redirectTo: '' },

];