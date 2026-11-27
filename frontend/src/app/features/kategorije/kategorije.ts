import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatMenuModule } from '@angular/material/menu';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBar } from '@angular/material/snack-bar';
import { catchError, filter, of, switchMap, tap } from 'rxjs';
import { porukaGreske } from '../../core/api/greske';
import { KategorijeApi } from '../../core/api/kategorije-api';
import { KategorijaDto } from '../../core/api/modeli';
import { PotvrdaDijalog, PotvrdaPodaci } from '../../shared/potvrda-dijalog/potvrda-dijalog';
import { KategorijaDijalog, KategorijaDijalogPodaci } from './kategorija-dijalog/kategorija-dijalog';
import { PremestanjeDijalog, PremestanjePodaci } from './premestanje-dijalog/premestanje-dijalog';

@Component({
  selector: 'app-kategorije',
  imports: [MatCardModule, MatListModule, MatIconModule, MatButtonModule, MatMenuModule, MatSlideToggleModule, MatProgressBarModule],
  templateUrl: './kategorije.html',
  styleUrl: './kategorije.scss',
})
export class Kategorije {
  private readonly api = inject(KategorijeApi);
  private readonly dijalog = inject(MatDialog);
  private readonly snack = inject(MatSnackBar);

  protected readonly prikaziSakrivene = signal(false);
  protected readonly ucitava = signal(false);
  private readonly osvezavanje = signal(0);

  private readonly upit = computed(() => ({ sakrivene: this.prikaziSakrivene(), n: this.osvezavanje() }));

  protected readonly kategorije = toSignal(
    toObservable(this.upit).pipe(
      tap(() => this.ucitava.set(true)),
      switchMap(({ sakrivene }) =>
        this.api.sve(sakrivene).pipe(
          catchError((e: HttpErrorResponse) => {
            this.poruka(porukaGreske(e));
            return of([] as KategorijaDto[]);
          }),
        ),
      ),
      tap(() => this.ucitava.set(false)),
    ),
    { initialValue: [] as KategorijaDto[] },
  );

  protected readonly grupe = computed(() => [
    { naslov: 'Rashodi', stavke: this.kategorije().filter((k) => k.tip === 'Rashod') },
    { naslov: 'Prihodi', stavke: this.kategorije().filter((k) => k.tip === 'Prihod') },
  ]);

  protected otvori(kategorija?: KategorijaDto): void {
    this.dijalog
      .open<KategorijaDijalog, KategorijaDijalogPodaci, boolean>(KategorijaDijalog, {
        data: { kategorija },
        width: '460px',
        maxWidth: '95vw',
      })
      .afterClosed()
      .pipe(filter(Boolean))
      .subscribe(() => {
        this.osvezi();
        this.poruka(kategorija ? 'Kategorija je izmenjena.' : 'Kategorija je dodata.');
      });
  }

  protected promeniSakrivanje(k: KategorijaDto): void {
    const poziv = k.arhivirana ? this.api.vrati(k.id) : this.api.sakrij(k.id);
    poziv.subscribe({
      next: () => {
        this.osvezi();
        this.poruka(k.arhivirana ? `„${k.naziv}" je ponovo vidljiva.` : `„${k.naziv}" je sakrivena.`);
      },
      error: (e: HttpErrorResponse) => this.poruka(porukaGreske(e)),
    });
  }

  protected obrisi(k: KategorijaDto): void {
    this.dijalog
      .open<PotvrdaDijalog, PotvrdaPodaci, boolean>(PotvrdaDijalog, {
        data: { naslov: 'Brisanje kategorije', poruka: `Obrisati kategoriju „${k.naziv}"?`, dugme: 'Obriši' },
      })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(() => this.api.obrisi(k.id)),
      )
      .subscribe({
        next: () => {
          this.osvezi();
          this.poruka('Kategorija je obrisana.');
        },
        // 409 = kategorija ima transakcije; nudimo prebacivanje
        error: (e: HttpErrorResponse) => (e.status === 409 ? this.prebaciIObrisi(k, porukaGreske(e)) : this.poruka(porukaGreske(e))),
      });
  }

  private prebaciIObrisi(k: KategorijaDto, poruka: string): void {
    const ciljevi = this.kategorije().filter((c) => c.tip === k.tip && c.id !== k.id && !c.arhivirana);

    this.dijalog
      .open<PremestanjeDijalog, PremestanjePodaci, string | null>(PremestanjeDijalog, {
        data: { kategorija: k, poruka, ciljevi },
        width: '460px',
        maxWidth: '95vw',
      })
      .afterClosed()
      .pipe(
        filter((cilj): cilj is string => !!cilj),
        switchMap((cilj) => this.api.obrisi(k.id, cilj)),
      )
      .subscribe({
        next: () => {
          this.osvezi();
          this.poruka('Transakcije su prebačene, a kategorija obrisana.');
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