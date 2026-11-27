import { Component, inject } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { KategorijaDto } from '../../../core/api/modeli';

export interface PremestanjePodaci {
  kategorija: KategorijaDto;
  poruka: string;
  ciljevi: KategorijaDto[];
}

@Component({
  selector: 'app-premestanje-dijalog',
  imports: [ReactiveFormsModule, MatDialogModule, MatButtonModule, MatFormFieldModule, MatSelectModule, MatIconModule],
  templateUrl: './premestanje-dijalog.html',
  styleUrl: './premestanje-dijalog.scss',
})
export class PremestanjeDijalog {
  protected readonly podaci = inject<PremestanjePodaci>(MAT_DIALOG_DATA);
  protected readonly cilj = new FormControl<string | null>(null, Validators.required);
}