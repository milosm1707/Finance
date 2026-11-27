import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { SefServis } from '../sef/sef-servis';
import { U_SEFU } from '../sef/sef-kontekst';
import { AuthServis } from './auth-servis';

// Svakom zahtevu ka /api dodaje glavni token; zahtevima iz sefa i sef token.
// Na 401 odjavljuje korisnika.
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  if (!req.url.startsWith('/api')) {
    return next(req);
  }

  const auth = inject(AuthServis);
  const sef = inject(SefServis);
  const token = auth.token;

  const zaglavlja: Record<string, string> = {};
  if (token) {
    zaglavlja['Authorization'] = `Bearer ${token}`;
  }
  if (req.context.get(U_SEFU) && sef.token) {
    zaglavlja['X-Sef-Token'] = sef.token;
  }

  return next(req.clone({ setHeaders: zaglavlja })).pipe(
    catchError((greska: HttpErrorResponse) => {
      if (greska.status === 401 && token) {
        auth.odjava();
      }
      return throwError(() => greska);
    }),
  );
};