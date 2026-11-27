import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { porukaGreske } from '../../../core/api/greske';
import { KategorijeApi } from '../../../core/api/kategorije-api';
import { KategorijaDto, KategorijaZahtev, TipKategorije } from '../../../core/api/modeli';
import { BOJE, IKONICE } from '../../../core/kategorije-izgled';

export interface KategorijaDijalogPodaci {
  kategorija?: KategorijaDto;
  tajna?: boolean;
  uSefu?: boolean;
}

@Component({
  selector: 'app-kategorija-dijalog',
  imports: [ReactiveFormsModule, MatDialogModule, MatButtonModule, MatButtonToggleModule, MatFormFieldModule, MatInputModule, MatIconModule],
  templateUrl: './kategorija-dijalog.html',
  styleUrl: './kategorija-dijalog.scss',
})
export class KategorijaDijalog {
  private readonly api = inject(KategorijeApi);
  private readonly ref = inject<MatDialogRef<KategorijaDijalog, boolean>>(MatDialogRef);
  private readonly podaci = inject<KategorijaDijalogPodaci>(MAT_DIALOG_DATA);
  private readonly postojeca = this.podaci.kategorija;
  protected readonly tajna = this.postojeca?.tajna ?? this.podaci.tajna ?? false;

  protected readonly izmena = !!this.postojeca;
  protected readonly ikonice = IKONICE;
  protected readonly boje = BOJE;

  protected readonly forma = inject(NonNullableFormBuilder).group({
    naziv: [this.postojeca?.naziv ?? '', [Validators.required, Validators.maxLength(60)]],
    tip: [this.postojeca?.tip ?? ('Rashod' as TipKategorije)],
    ikonica: [this.postojeca?.ikonica ?? IKONICE[0]],
    boja: [this.postojeca?.boja ?? BOJE[0]],
  });

  // Signali za pregled uzivo
  protected readonly naziv = toSignal(this.forma.controls.naziv.valueChanges, { initialValue: this.forma.controls.naziv.value });
  protected readonly ikonica = toSignal(this.forma.controls.ikonica.valueChanges, { initialValue: this.forma.controls.ikonica.value });
  protected readonly boja = toSignal(this.forma.controls.boja.valueChanges, { initialValue: this.forma.controls.boja.value });

  protected readonly ucitava = signal(false);
  protected readonly greska = signal<string | null>(null);

  protected sacuvaj(): void {
    if (this.forma.invalid) {
      this.forma.markAllAsTouched();
      return;
    }

    const v = this.forma.getRawValue();
    const zahtev: KategorijaZahtev = {
      naziv: v.naziv.trim(),
      tip: v.tip,
      ikonica: v.ikonica,
      boja: v.boja,
      tajna: this.tajna,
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