import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { KategorijaDto, KategorijaZahtev } from './modeli';

@Injectable({ providedIn: 'root' })
export class KategorijeApi {
  private readonly http = inject(HttpClient);

  sve(ukljuciArhivirane = false): Observable<KategorijaDto[]> {
    return this.http.get<KategorijaDto[]>('/api/kategorije', { params: { ukljuciArhivirane } });
  }

  kreiraj(zahtev: KategorijaZahtev): Observable<KategorijaDto> {
    return this.http.post<KategorijaDto>('/api/kategorije', zahtev);
  }

  izmeni(id: string, zahtev: KategorijaZahtev): Observable<KategorijaDto> {
    return this.http.put<KategorijaDto>(`/api/kategorije/${id}`, zahtev);
  }

  sakrij(id: string): Observable<void> {
    return this.http.post<void>(`/api/kategorije/${id}/arhiviraj`, {});
  }

  vrati(id: string): Observable<void> {
    return this.http.post<void>(`/api/kategorije/${id}/vrati`, {});
  }

  obrisi(id: string, premestiU?: string): Observable<void> {
    const params: Record<string, string> = premestiU ? { premestiU } : {};
    return this.http.delete<void>(`/api/kategorije/${id}`, { params });
  }
}