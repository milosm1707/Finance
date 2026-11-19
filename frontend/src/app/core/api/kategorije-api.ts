import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { KategorijaDto } from './modeli';

@Injectable({ providedIn: 'root' })
export class KategorijeApi {
  private readonly http = inject(HttpClient);

  sve(ukljuciArhivirane = false): Observable<KategorijaDto[]> {
    return this.http.get<KategorijaDto[]>('/api/kategorije', { params: { ukljuciArhivirane } });
  }
}