import { DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable, toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { catchError, debounceTime, filter, map, of, switchMap, tap } from 'rxjs';
import { porukaGreske } from '../../core/api/greske';
import { KategorijeApi } from '../../core/api/kategorije-api';
import { KategorijaDto, TipKategorije, TransakcijaDto, TransakcijaFilter } from '../../core/api/modeli';
import { TransakcijeApi } from '../../core/api/transakcije-api';
import { ValuteApi } from '../../core/api/valute-api';
import { uIsoDatum } from '../../core/datumi';
import { PotvrdaDijalog, PotvrdaPodaci } from '../../shared/potvrda-dijalog/potvrda-dijalog';
import { TransakcijaDijalog, TransakcijaDijalogPodaci } from './transakcija-dijalog/transakcija-dijalog';

@Component({
  selector: 'app-transakcije',
  imports: [
    DatePipe, DecimalPipe, ReactiveFormsModule, MatTableModule, MatPaginatorModule, MatFormFieldModule,
    MatInputModule, MatSelectModule, MatDatepickerModule, MatButtonModule, MatIconModule, MatProgressBarModule,
  ],
  templateUrl: './transakcije.html',
  styleUrl: './transakcije.scss',
})
export class Transakcije {
  private readonly api = inject(TransakcijeApi);
  private readonly dijalog = inject(MatDialog);
  private readonly snack = inject(MatSnackBar);

  protected readonly kolone = ['datum', 'opis', 'iznos', 'akcije'];

  // Sve kategorije (i sakrivene, zbog izmene starih transakcija) i valute ucitavaju se jednom
  protected readonly kategorije = toSignal(inject(KategorijeApi).sve(true), { initialValue: [] as KategorijaDto[] });
  private readonly valute = toSignal(inject(ValuteApi).sve(), { initialValue: ['RSD'] });

  protected readonly filterForma = inject(NonNullableFormBuilder).group({
    pretraga: [''],
    tip: [null as TipKategorije | null],
    kategorijaId: [null as string | null],
    od: [null as Date | null],
    do: [null as Date | null],
  });

  protected readonly strana = signal(1);
  protected readonly velicina = signal(20);
  protected readonly ucitava = signal(false);
  private readonly osvezavanje = signal(0);

  // Vrednosti filtera sa zakasnjenjem od 300 ms, da se ne salje zahtev za svako otkucano slovo
  private readonly vrednostiFiltera = toSignal(
    this.filterForma.valueChanges.pipe(debounceTime(300), map(() => this.filterForma.getRawValue())),
    { initialValue: this.filterForma.getRawValue() },
  );

  protected readonly kategorijeZaFilter = computed(() => {
    const tip = this.vrednostiFiltera().tip;
    return this.kategorije().filter((k) => !tip || k.tip === tip);
  });

  // Ceo upit za server; svaka promena (filter, strana, osvezavanje) pravi novi zahtev
  private readonly upit = computed<TransakcijaFilter>(() => {
    const f = this.vrednostiFiltera();
    this.osvezavanje();
    return {
      pretraga: f.pretraga.trim() || undefined,
      tip: f.tip ?? undefined,
      kategorijaId: f.kategorijaId ?? undefined,
      od: f.od ? uIsoDatum(f.od) : undefined,
      do: f.do ? uIsoDatum(f.do) : undefined,
      stranica: this.strana(),
      velicina: this.velicina(),
    };
  });

  protected readonly rezultat = toSignal(
    toObservable(this.upit).pipe(
      tap(() => this.ucitava.set(true)),
      // switchMap otkazuje prethodni zahtev ako stigne novi (npr. brzo kucanje u pretrazi)
      switchMap((u) =>
        this.api.pretrazi(u).pipe(
          catchError((e: HttpErrorResponse) => {
            this.poruka(porukaGreske(e));
            return of(null);
          }),
        ),
      ),
      tap(() => this.ucitava.set(false)),
    ),
  );

  constructor() {
    // Promena filtera vraca na prvu stranu
    this.filterForma.valueChanges.pipe(takeUntilDestroyed()).subscribe(() => this.strana.set(1));
  }

  protected promeniStranu(e: PageEvent): void {
    this.strana.set(e.pageIndex + 1);
    this.velicina.set(e.pageSize);
  }

  protected ocistiFiltere(): void {
    this.filterForma.reset();
  }

  protected otvori(transakcija?: TransakcijaDto): void {
    this.dijalog
      .open<TransakcijaDijalog, TransakcijaDijalogPodaci, boolean>(TransakcijaDijalog, {
        data: { transakcija, kategorije: this.kategorije(), valute: this.valute() },
        width: '480px',
        maxWidth: '95vw',
      })
      .afterClosed()
      .pipe(filter(Boolean))
      .subscribe(() => {
        this.osvezi();
        this.poruka(transakcija ? 'Transakcija je izmenjena.' : 'Transakcija je dodata.');
      });
  }

  protected obrisi(t: TransakcijaDto): void {
    this.dijalog
      .open<PotvrdaDijalog, PotvrdaPodaci, boolean>(PotvrdaDijalog, {
        data: {
          naslov: 'Brisanje transakcije',
          poruka: `Obrisati „${t.opis || t.kategorijaNaziv}" (${t.iznos} ${t.valuta})?`,
          dugme: 'Obriši',
        },
      })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(() => this.api.obrisi(t.id)),
      )
      .subscribe({
        next: () => {
          this.osvezi();
          this.poruka('Transakcija je obrisana.');
        },
        error: (e: HttpErrorResponse) => this.poruka(porukaGreske(e)),
      });
  }

  private osvezi(): void {
    this.osvezavanje.update((n) => n + 1);
  }

  private poruka(tekst: string): void {
    this.snack.open(tekst, 'U redu', { duration: 4000 });
  }
}