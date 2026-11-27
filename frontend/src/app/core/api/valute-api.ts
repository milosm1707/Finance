import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ValuteApi {
  private readonly http = inject(HttpClient);

  sve(): Observable<string[]> {
    return this.http.get<string[]>('/api/valute');
  }
}