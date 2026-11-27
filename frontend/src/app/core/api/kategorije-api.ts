import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { sefKontekst } from '../sef/sef-kontekst';
import { KategorijaDto, KategorijaZahtev } from './modeli';

@Injectable({ providedIn: 'root' })
export class KategorijeApi {
  private readonly http = inject(HttpClient);

  sve(ukljuciArhivirane = false, uSefu = false): Observable<KategorijaDto[]> {
    return this.http.get<KategorijaDto[]>('/api/kategorije', {
      params: { ukljuciArhivirane },
      context: sefKontekst(uSefu),
    });
  }

  kreiraj(zahtev: KategorijaZahtev, uSefu = false): Observable<KategorijaDto> {
    return this.http.post<KategorijaDto>('/api/kategorije', zahtev, { context: sefKontekst(uSefu) });
  }

  izmeni(id: string, zahtev: KategorijaZahtev, uSefu = false): Observable<KategorijaDto> {
    return this.http.put<KategorijaDto>(`/api/kategorije/${id}`, zahtev, { context: sefKontekst(uSefu) });
  }

  sakrij(id: string, uSefu = false): Observable<void> {
    return this.http.post<void>(`/api/kategorije/${id}/arhiviraj`, {}, { context: sefKontekst(uSefu) });
  }

  vrati(id: string, uSefu = false): Observable<void> {
    return this.http.post<void>(`/api/kategorije/${id}/vrati`, {}, { context: sefKontekst(uSefu) });
  }

  obrisi(id: string, premestiU?: string, uSefu = false): Observable<void> {
    const params: Record<string, string> = premestiU ? { premestiU } : {};
    return this.http.delete<void>(`/api/kategorije/${id}`, { params, context: sefKontekst(uSefu) });
  }
}