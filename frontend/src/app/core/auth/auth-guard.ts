import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthServis } from './auth-servis';

// Stranice aplikacije: samo za prijavljene
export const authGuard: CanActivateFn = () =>
  inject(AuthServis).prijavljen() ? true : inject(Router).createUrlTree(['/prijava']);

// Prijava i registracija: prijavljenog korisnika vodi na pocetnu
export const gostGuard: CanActivateFn = () =>
  inject(AuthServis).prijavljen() ? inject(Router).createUrlTree(['/']) : true;