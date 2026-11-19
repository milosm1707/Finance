import { DatePipe, DecimalPipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { StranicaTransakcija } from '../../core/api/modeli';
import { AuthServis } from '../../core/auth/auth-servis';

@Component({
  selector: 'app-pocetna',
  imports: [DatePipe, DecimalPipe, MatCardModule, MatIconModule, MatListModule],
  templateUrl: './pocetna.html',
  styleUrl: './pocetna.scss',
})
export class Pocetna {
  protected readonly auth = inject(AuthServis);

  protected readonly podaci = toSignal(
    inject(HttpClient).get<StranicaTransakcija>('/api/transakcije', { params: { velicina: 5 } }),
  );
}