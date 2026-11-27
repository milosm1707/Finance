import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { SefStatusDto, SefTokenDto } from '../api/modeli';

@Injectable({ providedIn: 'root' })
export class SefServis {
  private readonly http = inject(HttpClient);

  // Sef token zivi SAMO u memoriji: osvezavanje stranice zakljucava sef
  private readonly sesija = signal<SefTokenDto | null>(null);
  private tajmer?: ReturnType<typeof setTimeout>;

  readonly otkljucan = computed(() => this.sesija() !== null);
  readonly istice = computed(() => this.sesija()?.istice ?? null);

  get token(): string | null {
    return this.sesija()?.token ?? null;
  }

  status(): Observable<SefStatusDto> {
    return this.http.get<SefStatusDto>('/api/sef/status');
  }

  postaviPin(pin: string): Observable<void> {
    return this.http.post<void>('/api/sef/pin', { pin });
  }

  resetujPin(lozinka: string, noviPin: string): Observable<void> {
    return this.http.post<void>('/api/sef/resetuj-pin', { lozinka, noviPin });
  }

  otkljucaj(pin: string): Observable<SefTokenDto> {
    return this.http.post<SefTokenDto>('/api/sef/otkljucaj', { pin }).pipe(tap((o) => this.postavi(o)));
  }

  zakljucaj(): void {
    clearTimeout(this.tajmer);
    this.sesija.set(null);
  }

  private postavi(odgovor: SefTokenDto): void {
    this.sesija.set(odgovor);
    clearTimeout(this.tajmer);
    // Automatsko zakljucavanje u trenutku isteka tokena
    const doIsteka = new Date(odgovor.istice).getTime() - Date.now();
    this.tajmer = setTimeout(() => this.zakljucaj(), Math.max(doIsteka, 0));
  }
}