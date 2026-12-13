import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { ChartConfiguration } from 'chart.js';
import { catchError, of, switchMap } from 'rxjs';
import { IzvestajiApi } from '../../core/api/izvestaji-api';
import { TransakcijeApi } from '../../core/api/transakcije-api';
import { AuthServis } from '../../core/auth/auth-servis';
import { Grafikon } from '../../shared/grafikon/grafikon';

const RASHOD_BOJA = '#E57373';
const PRIHOD_BOJA = '#81C784';
const dinari = new Intl.NumberFormat('sr-Latn', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
const kratakMesec = new Intl.DateTimeFormat('sr-Latn', { month: 'short' });
const punMesec = new Intl.DateTimeFormat('sr-Latn', { month: 'long', year: 'numeric' });

@Component({
  selector: 'app-pocetna',
  imports: [DatePipe, DecimalPipe, MatCardModule, MatIconModule, MatListModule, MatButtonModule, Grafikon],
  templateUrl: './pocetna.html',
  styleUrl: './pocetna.scss',
})
export class Pocetna {
  protected readonly auth = inject(AuthServis);
  private readonly izvestaji = inject(IzvestajiApi);

  private readonly danas = new Date();
  protected readonly izabrani = signal({ godina: this.danas.getFullYear(), mesec: this.danas.getMonth() + 1 });

  protected readonly jeTekuciMesec = computed(
    () => this.izabrani().godina === this.danas.getFullYear() && this.izabrani().mesec === this.danas.getMonth() + 1,
  );

  protected readonly nazivMeseca = computed(() =>
    punMesec.format(new Date(this.izabrani().godina, this.izabrani().mesec - 1, 1)),
  );

  // undefined = ucitava se, null = greska
  protected readonly pregled = toSignal(
    toObservable(this.izabrani).pipe(
      switchMap((m) => this.izvestaji.pregled(m.godina, m.mesec).pipe(catchError(() => of(null)))),
    ),
  );

  protected readonly poslednje = toSignal(inject(TransakcijeApi).pretrazi({ stranica: 1, velicina: 5 }));

  // Promena rashoda u odnosu na prethodni mesec, u procentima
  protected readonly promena = computed(() => {
    const p = this.pregled();
    if (!p || p.rashodPrethodniRsd === 0) return null;
    return ((p.rashodRsd - p.rashodPrethodniRsd) / p.rashodPrethodniRsd) * 100;
  });

  // Legenda za krofnu: kategorija, iznos i udeo u ukupnim rashodima
  protected readonly legenda = computed(() => {
    const p = this.pregled();
    if (!p || p.rashodRsd === 0) return [];
    return p.rashodiPoKategorijama.map((k) => ({ ...k, udeo: (k.iznosRsd / p.rashodRsd) * 100 }));
  });

  protected readonly krofna = computed<ChartConfiguration | null>(() => {
    const p = this.pregled();
    if (!p || p.rashodiPoKategorijama.length === 0) return null;
    return {
      type: 'doughnut',
      data: {
        labels: p.rashodiPoKategorijama.map((k) => k.naziv),
        datasets: [
          {
            data: p.rashodiPoKategorijama.map((k) => k.iznosRsd),
            backgroundColor: p.rashodiPoKategorijama.map((k) => k.boja ?? '#90A4AE'),
            borderWidth: 2,
          },
        ],
      },
      options: {
        cutout: '62%',
        plugins: {
          legend: { display: false },
          tooltip: { callbacks: { label: (c) => ` ${c.label}: ${dinari.format(c.parsed as number)} RSD` } },
        },
      },
    };
  });

  protected readonly stubici = computed<ChartConfiguration | null>(() => {
    const p = this.pregled();
    if (!p) return null;
    return {
      type: 'bar',
      data: {
        labels: p.poslednjiMeseci.map((m) => kratakMesec.format(new Date(m.godina, m.mesec - 1, 1))),
        datasets: [
          { label: 'Rashodi', data: p.poslednjiMeseci.map((m) => m.rashodRsd), backgroundColor: RASHOD_BOJA, borderRadius: 4 },
          { label: 'Prihodi', data: p.poslednjiMeseci.map((m) => m.prihodRsd), backgroundColor: PRIHOD_BOJA, borderRadius: 4 },
        ],
      },
      options: {
        plugins: {
          legend: { position: 'bottom' },
          tooltip: { callbacks: { label: (c) => ` ${c.dataset.label}: ${dinari.format(c.parsed.y as number)} RSD` } },
        },
        scales: {
          y: { beginAtZero: true, ticks: { callback: (v) => dinari.format(Number(v)).replace(',00', '') } },
        },
      },
    };
  });

  protected promeniMesec(pomak: number): void {
    const { godina, mesec } = this.izabrani();
    const novi = new Date(godina, mesec - 1 + pomak, 1);
    this.izabrani.set({ godina: novi.getFullYear(), mesec: novi.getMonth() + 1 });
  }
}