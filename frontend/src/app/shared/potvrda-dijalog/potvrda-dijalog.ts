import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';

export interface PotvrdaPodaci {
  naslov: string;
  poruka: string;
  dugme?: string;
}

@Component({
  selector: 'app-potvrda-dijalog',
  imports: [MatDialogModule, MatButtonModule],
  templateUrl: './potvrda-dijalog.html',
  styleUrl: './potvrda-dijalog.scss',
})
export class PotvrdaDijalog {
  protected readonly podaci = inject<PotvrdaPodaci>(MAT_DIALOG_DATA);
}