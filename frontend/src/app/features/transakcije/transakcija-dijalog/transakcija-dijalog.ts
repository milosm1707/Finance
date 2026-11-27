import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { porukaGreske } from '../../../core/api/greske';
import { KategorijaDto, TipKategorije, TransakcijaDto, TransakcijaZahtev } from '../../../core/api/modeli';
import { TransakcijeApi } from '../../../core/api/transakcije-api';
import { izIsoDatuma, uIsoDatum } from '../../../core/datumi';

export interface TransakcijaDijalogPodaci {
  transakcija?: TransakcijaDto;
  kategorije: KategorijaDto[];
  valute: string[];
  uSefu?: boolean;
}

@Component({
  selector: 'app-transakcija-dijalog',
  imports: [
    ReactiveFormsModule, MatDialogModule, MatButtonModule, MatButtonToggleModule, MatFormFieldModule,
    MatInputModule, MatSelectModule, MatDatepickerModule, MatIconModule,
  ],
  templateUrl: './transakcija-dijalog.html',
  styleUrl: './transakcija-dijalog.scss',
})
export class TransakcijaDijalog {
  private readonly api = inject(TransakcijeApi);
  private readonly ref = inject<MatDialogRef<TransakcijaDijalog, boolean>>(MatDialogRef);
  protected readonly podaci = inject<TransakcijaDijalogPodaci>(MAT_DIALOG_DATA);

  private readonly postojeca = this.podaci.transakcija;
  protected readonly izmena = !!this.postojeca;
  protected readonly danas = new Date();

  protected readonly forma = inject(NonNullableFormBuilder).group({
    tip: [this.postojeca?.tip ?? ('Rashod' as TipKategorije)],
    kategorijaId: [this.postojeca?.kategorijaId ?? '', Validators.required],
    iznos: [this.postojeca?.iznos ?? (null as number | null), [Validators.required, Validators.min(0.01), Validators.max(99999999.99)]],
    valuta: [this.postojeca?.valuta ?? 'RSD', Validators.required],
    datum: [this.postojeca ? izIsoDatuma(this.postojeca.datum) : new Date(), Validators.required],
    opis: [this.postojeca?.opis ?? '', Validators.maxLength(500)],
  });

  private readonly tip = toSignal(this.forma.controls.tip.valueChanges, { initialValue: this.forma.controls.tip.value });
  protected readonly valuta = toSignal(this.forma.controls.valuta.valueChanges, { initialValue: this.forma.controls.valuta.value });

  // Kategorije izabranog tipa; sakrivena se nudi samo ako je vec koristi transakcija koja se menja
  protected readonly kategorije = computed(() =>
    this.podaci.kategorije.filter(
      (k) => k.tip === this.tip() && (!k.arhivirana || k.id === this.postojeca?.kategorijaId),
    ),
  );

  protected readonly ucitava = signal(false);
  protected readonly greska = signal<string | null>(null);

  constructor() {
    // Promena tipa ponistava izabranu kategoriju (pripadala je drugom tipu)
    this.forma.controls.tip.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.forma.controls.kategorijaId.setValue(''));
  }

  protected sacuvaj(): void {
    if (this.forma.invalid) {
      this.forma.markAllAsTouched();
      return;
    }

    const v = this.forma.getRawValue();
    const zahtev: TransakcijaZahtev = {
      kategorijaId: v.kategorijaId,
      iznos: v.iznos!,
      valuta: v.valuta,
      datum: uIsoDatum(v.datum),
      opis: v.opis.trim() || null,
    };

    this.ucitava.set(true);
    this.greska.set(null);

    const uSefu = this.podaci.uSefu ?? false;
    const poziv = this.postojeca
      ? this.api.izmeni(this.postojeca.id, zahtev, uSefu)
      : this.api.kreiraj(zahtev, uSefu);

    poziv.subscribe({
      next: () => this.ref.close(true),
      error: (e: HttpErrorResponse) => {
        this.greska.set(porukaGreske(e));
        this.ucitava.set(false);
      },
    });
  }
}