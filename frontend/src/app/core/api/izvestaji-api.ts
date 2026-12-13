import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PregledDto } from './modeli';

@Injectable({ providedIn: 'root' })
export class IzvestajiApi {
  private readonly http = inject(HttpClient);

  pregled(godina: number, mesec: number): Observable<PregledDto> {
    return this.http.get<PregledDto>('/api/izvestaji/pregled', { params: { godina, mesec } });
  }
}