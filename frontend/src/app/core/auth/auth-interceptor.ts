import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AuthServis } from './auth-servis';

// Svakom zahtevu ka /api dodaje token; na 401 odjavljuje korisnika
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthServis);
  const token = auth.token;

  const zahtev =
    token && req.url.startsWith('/api')
      ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
      : req;

  return next(zahtev).pipe(
    catchError((greska: HttpErrorResponse) => {
      if (greska.status === 401 && token) {
        auth.odjava();
      }
      return throwError(() => greska);
    }),
  );
};