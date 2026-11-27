import { DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { AbstractControl, NonNullableFormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { MatMenuModule } from '@angular/material/menu';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSnackBar } from '@angular/material/snack-bar';
import { catchError, filter, forkJoin, interval, map, of, switchMap } from 'rxjs';
import { porukaGreske } from '../../core/api/greske';
import { KategorijeApi } from '../../core/api/kategorije-api';
import { KategorijaDto, SefStatusDto, TransakcijaDto } from '../../core/api/modeli';
import { TransakcijeApi } from '../../core/api/transakcije-api';
import { ValuteApi } from '../../core/api/valute-api';
import { SefServis } from '../../core/sef/sef-servis';
import { PotvrdaDijalog, PotvrdaPodaci } from '../../shared/potvrda-dijalog/potvrda-dijalog';
import { KategorijaDijalog, KategorijaDijalogPodaci } from '../kategorije/kategorija-dijalog/kategorija-dijalog';
import { PremestanjeDijalog, PremestanjePodaci } from '../kategorije/premestanje-dijalog/premestanje-dijalog';
import { TransakcijaDijalog, TransakcijaDijalogPodaci } from '../transakcije/transakcija-dijalog/transakcija-dijalog';

const PIN = [Validators.required, Validators.pattern(/^\d{4,8}$/)];

// Validator grupe: PIN i potvrda moraju biti isti
function pinoviSePoklapaju(grupa: AbstractControl): ValidationErrors | null {
  const { pin, potvrda } = grupa.value as { pin: string; potvrda: string };
  return pin && potvrda && pin !== potvrda ? { razliciti: true } : null;
}

@Component({
  selector: 'app-sef',
  imports: [
    DatePipe, DecimalPipe, ReactiveFormsModule, MatCardModule, MatFormFieldModule, MatInputModule,
    MatButtonModule, MatIconModule, MatListModule, MatMenuModule, MatProgressBarModule,
  ],
  templateUrl: './sef.html',
  styleUrl: './sef.scss',
})
export class Sef {
  protected readonly sef = inject(SefServis);
  private readonly kategorijeApi = inject(KategorijeApi);
  private readonly transakcijeApi = inject(TransakcijeApi);
  private readonly dijalog = inject(MatDialog);
  private readonly snack = inject(MatSnackBar);
  private readonly fb = inject(NonNullableFormBuilder);

  protected readonly status = signal<SefStatusDto | undefined>(undefined);
  protected readonly ucitava = signal(false);
  protected readonly greska = signal<string | null>(null);
  protected readonly prikaziReset = signal(false);
  private readonly osvezavanje = signal(0);
  private readonly valute = toSignal(inject(ValuteApi).sve(), { initialValue: ['RSD'] });

  protected readonly postaviForma = this.fb.group({ pin: ['', PIN], potvrda: ['', PIN] }, { validators: pinoviSePoklapaju });
  protected readonly otkljucajForma = this.fb.group({ pin: ['', Validators.required] });
  protected readonly resetForma = this.fb.group({ lozinka: ['', Validators.required], noviPin: ['', PIN] });

  // Odbrojavanje do automatskog zakljucavanja (osvezava se svake sekunde)
  private readonly sada = toSignal(interval(1000).pipe(map(() => Date.now())), { initialValue: Date.now() });
  protected readonly preostalo = computed(() => {
    const istice = this.sef.istice();
    if (!istice) return '';
    const ms = Math.max(0, new Date(istice).getTime() - this.sada());
    return `${Math.floor(ms / 60000)}:${String(Math.floor((ms % 60000) / 1000)).padStart(2, '0')}`;
  });

  // Podaci iz sefa: ucitavaju se samo dok je sef otkljucan
  private readonly upit = computed(() => ({ otkljucan: this.sef.otkljucan(), n: this.osvezavanje() }));
  protected readonly podaci = toSignal(
    toObservable(this.upit).pipe(
      switchMap(({ otkljucan }) =>
        !otkljucan
          ? of(null)
          : forkJoin({
              kategorije: this.kategorijeApi.sve(true, true),
              tajne: this.transakcijeApi.pretrazi({ samoTajne: true, stranica: 1, velicina: 100 }, true),
              sve: this.transakcijeApi.pretrazi({ stranica: 1, velicina: 1 }, true),
            }).pipe(
              catchError((e: HttpErrorResponse) => {
                this.poruka(porukaGreske(e));
                return of(null);
              }),
            ),
      ),
    ),
  );

  protected readonly tajneKategorije = computed(() => this.podaci()?.kategorije.filter((k) => k.tajna) ?? []);

  constructor() {
    this.ucitajStatus();
    // Napustanje stranice zakljucava sef
    inject(DestroyRef).onDestroy(() => this.sef.zakljucaj());
  }

  // ---------- PIN ----------

  protected postavi(): void {
    if (this.postaviForma.invalid) {
      this.postaviForma.markAllAsTouched();
      return;
    }
    const pin = this.postaviForma.getRawValue().pin;
    this.izvrsi(
      this.sef.postaviPin(pin).pipe(switchMap(() => this.sef.otkljucaj(pin))),
      () => {
        this.status.set({ postoji: true, zakljucanDo: null });
        this.poruka('PIN je postavljen, a sef otključan.');
      },
    );
  }

  protected otkljucaj(): void {
    if (this.otkljucajForma.invalid) {
      this.otkljucajForma.markAllAsTouched();
      return;
    }
    this.izvrsi(this.sef.otkljucaj(this.otkljucajForma.getRawValue().pin), () => this.otkljucajForma.reset(), true);
  }

  protected resetuj(): void {
    if (this.resetForma.invalid) {
      this.resetForma.markAllAsTouched();
      return;
    }
    const { lozinka, noviPin } = this.resetForma.getRawValue();
    this.izvrsi(this.sef.resetujPin(lozinka, noviPin), () => {
      this.resetForma.reset();
      this.prikaziReset.set(false);
      this.ucitajStatus();
      this.poruka('PIN je promenjen. Otključajte sef novim PIN-om.');
    });
  }

  protected zakljucaj(): void {
    this.sef.zakljucaj();
    this.poruka('Sef je zaključan.');
  }

  // ---------- Tajne kategorije ----------

  protected otvoriKategoriju(kategorija?: KategorijaDto): void {
    this.dijalog
      .open<KategorijaDijalog, KategorijaDijalogPodaci, boolean>(KategorijaDijalog, {
        data: { kategorija, tajna: true, uSefu: true },
        width: '460px',
        maxWidth: '95vw',
      })
      .afterClosed()
      .pipe(filter(Boolean))
      .subscribe(() => this.osvezi(kategorija ? 'Kategorija je izmenjena.' : 'Tajna kategorija je dodata.'));
  }

  protected obrisiKategoriju(k: KategorijaDto): void {
    this.potvrdi('Brisanje kategorije', `Obrisati tajnu kategoriju „${k.naziv}"?`)
      .pipe(switchMap(() => this.kategorijeApi.obrisi(k.id, undefined, true)))
      .subscribe({
        next: () => this.osvezi('Kategorija je obrisana.'),
        error: (e: HttpErrorResponse) => (e.status === 409 ? this.prebaciIObrisi(k, porukaGreske(e)) : this.poruka(porukaGreske(e))),
      });
  }

  private prebaciIObrisi(k: KategorijaDto, poruka: string): void {
    const ciljevi = (this.podaci()?.kategorije ?? []).filter((c) => c.tip === k.tip && c.id !== k.id && !c.arhivirana);
    this.dijalog
      .open<PremestanjeDijalog, PremestanjePodaci, string | null>(PremestanjeDijalog, {
        data: { kategorija: k, poruka, ciljevi },
        width: '460px',
        maxWidth: '95vw',
      })
      .afterClosed()
      .pipe(
        filter((cilj): cilj is string => !!cilj),
        switchMap((cilj) => this.kategorijeApi.obrisi(k.id, cilj, true)),
      )
      .subscribe({
        next: () => this.osvezi('Transakcije su prebačene, a kategorija obrisana.'),
        error: (e: HttpErrorResponse) => this.poruka(porukaGreske(e)),
      });
  }

  // ---------- Tajne transakcije ----------

  protected otvoriTransakciju(transakcija?: TransakcijaDto): void {
    this.dijalog
      .open<TransakcijaDijalog, TransakcijaDijalogPodaci, boolean>(TransakcijaDijalog, {
        data: { transakcija, kategorije: this.tajneKategorije(), valute: this.valute(), uSefu: true },
        width: '480px',
        maxWidth: '95vw',
      })
      .afterClosed()
      .pipe(filter(Boolean))
      .subscribe(() => this.osvezi(transakcija ? 'Transakcija je izmenjena.' : 'Tajna transakcija je dodata.'));
  }

  protected obrisiTransakciju(t: TransakcijaDto): void {
    this.potvrdi('Brisanje transakcije', `Obrisati „${t.opis || t.kategorijaNaziv}" (${t.iznos} ${t.valuta})?`)
      .pipe(switchMap(() => this.transakcijeApi.obrisi(t.id, true)))
      .subscribe({
        next: () => this.osvezi('Transakcija je obrisana.'),
        error: (e: HttpErrorResponse) => this.poruka(porukaGreske(e)),
      });
  }

  // ---------- Pomocne ----------

  private ucitajStatus(): void {
    this.sef.status().subscribe({
      next: (s) => this.status.set(s),
      error: (e: HttpErrorResponse) => this.poruka(porukaGreske(e)),
    });
  }

  // Zajednicko za PIN forme: traka napretka, poruka greske, osvezavanje statusa ako je sef blokiran
  private izvrsi<T>(poziv: import('rxjs').Observable<T>, uspeh: () => void, osveziStatusNaGresku = false): void {
    this.ucitava.set(true);
    this.greska.set(null);
    poziv.subscribe({
      next: () => {
        this.ucitava.set(false);
        uspeh();
      },
      error: (e: HttpErrorResponse) => {
        this.ucitava.set(false);
        this.greska.set(porukaGreske(e));
        if (osveziStatusNaGresku) this.ucitajStatus();
      },
    });
  }

  private potvrdi(naslov: string, poruka: string) {
    return this.dijalog
      .open<PotvrdaDijalog, PotvrdaPodaci, boolean>(PotvrdaDijalog, { data: { naslov, poruka, dugme: 'Obriši' } })
      .afterClosed()
      .pipe(filter(Boolean));
  }

  private osvezi(tekst: string): void {
    this.osvezavanje.update((n) => n + 1);
    this.poruka(tekst);
  }

  private poruka(tekst: string): void {
    this.snack.open(tekst, 'U redu', { duration: 4000 });
  }
}