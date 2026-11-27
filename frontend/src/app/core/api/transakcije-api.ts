import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { sefKontekst } from '../sef/sef-kontekst';
import { StranicaTransakcija, TransakcijaDto, TransakcijaFilter, TransakcijaZahtev } from './modeli';
import { uParametre } from './parametri';

@Injectable({ providedIn: 'root' })
export class TransakcijeApi {
  private readonly http = inject(HttpClient);

  pretrazi(filter: TransakcijaFilter, uSefu = false): Observable<StranicaTransakcija> {
    return this.http.get<StranicaTransakcija>('/api/transakcije', {
      params: uParametre(filter),
      context: sefKontekst(uSefu),
    });
  }

  kreiraj(zahtev: TransakcijaZahtev, uSefu = false): Observable<TransakcijaDto> {
    return this.http.post<TransakcijaDto>('/api/transakcije', zahtev, { context: sefKontekst(uSefu) });
  }

  izmeni(id: string, zahtev: TransakcijaZahtev, uSefu = false): Observable<TransakcijaDto> {
    return this.http.put<TransakcijaDto>(`/api/transakcije/${id}`, zahtev, { context: sefKontekst(uSefu) });
  }

  obrisi(id: string, uSefu = false): Observable<void> {
    return this.http.delete<void>(`/api/transakcije/${id}`, { context: sefKontekst(uSefu) });
  }
}