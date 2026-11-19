import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { AuthOdgovor, PrijavaZahtev, RegistracijaZahtev } from '../api/modeli';

const KLJUC = 'finansije.sesija';

@Injectable({ providedIn: 'root' })
export class AuthServis {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  private readonly sesija = signal<AuthOdgovor | null>(ucitaj());

  readonly korisnik = computed(() => this.sesija()?.korisnik ?? null);

  get token(): string | null {
    return this.sesija()?.token ?? null;
  }

  prijavljen(): boolean {
    const s = this.sesija();
    return !!s && new Date(s.istice) > new Date();
  }

  prijava(zahtev: PrijavaZahtev): Observable<AuthOdgovor> {
    return this.http.post<AuthOdgovor>('/api/auth/prijava', zahtev).pipe(tap((o) => this.sacuvaj(o)));
  }

  registracija(zahtev: RegistracijaZahtev): Observable<AuthOdgovor> {
    return this.http.post<AuthOdgovor>('/api/auth/registracija', zahtev).pipe(tap((o) => this.sacuvaj(o)));
  }

  odjava(): void {
    try {
      localStorage.removeItem(KLJUC);
    } catch {
      /* skladiste nedostupno */
    }
    this.sesija.set(null);
    this.router.navigate(['/prijava']);
  }

  private sacuvaj(odgovor: AuthOdgovor): void {
    try {
      localStorage.setItem(KLJUC, JSON.stringify(odgovor));
    } catch {
      /* npr. privatni prozor; sesija ostaje samo u memoriji */
    }
    this.sesija.set(odgovor);
  }
}

function ucitaj(): AuthOdgovor | null {
  try {
    const tekst = localStorage.getItem(KLJUC);
    return tekst ? (JSON.parse(tekst) as AuthOdgovor) : null;
  } catch {
    return null;
  }
}