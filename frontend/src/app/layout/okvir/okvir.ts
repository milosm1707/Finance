import { BreakpointObserver } from '@angular/cdk/layout';
import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { map } from 'rxjs';
import { AuthServis } from '../../core/auth/auth-servis';

@Component({
  selector: 'app-okvir',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, MatSidenavModule, MatToolbarModule, MatListModule, MatIconModule, MatButtonModule],
  templateUrl: './okvir.html',
  styleUrl: './okvir.scss',
})
export class Okvir {
  protected readonly auth = inject(AuthServis);

  // Na uskom ekranu meni se otvara preko sadrzaja, na sirokom stoji sa strane
  protected readonly mobilni = toSignal(
    inject(BreakpointObserver).observe('(max-width: 768px)').pipe(map((r) => r.matches)),
    { initialValue: false },
  );

  protected readonly stavke = [
    { putanja: '/', naziv: 'Početna', ikonica: 'dashboard' },
    { putanja: '/transakcije', naziv: 'Transakcije', ikonica: 'receipt_long' },
    { putanja: '/kategorije', naziv: 'Kategorije', ikonica: 'category' },
    { putanja: '/sef', naziv: 'Sef', ikonica: 'lock' },
  ];
}