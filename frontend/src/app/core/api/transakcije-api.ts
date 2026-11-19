import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { StranicaTransakcija, TransakcijaDto, TransakcijaFilter, TransakcijaZahtev } from './modeli';
import { uParametre } from './parametri';

@Injectable({ providedIn: 'root' })
export class TransakcijeApi {
  private readonly http = inject(HttpClient);

  pretrazi(filter: TransakcijaFilter): Observable<StranicaTransakcija> {
    return this.http.get<StranicaTransakcija>('/api/transakcije', { params: uParametre(filter) });
  }

  kreiraj(zahtev: TransakcijaZahtev): Observable<TransakcijaDto> {
    return this.http.post<TransakcijaDto>('/api/transakcije', zahtev);
  }

  izmeni(id: string, zahtev: TransakcijaZahtev): Observable<TransakcijaDto> {
    return this.http.put<TransakcijaDto>(`/api/transakcije/${id}`, zahtev);
  }

  obrisi(id: string): Observable<void> {
    return this.http.delete<void>(`/api/transakcije/${id}`);
  }
}