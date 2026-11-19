import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { Router, RouterLink } from '@angular/router';
import { porukaGreske } from '../../../core/api/greske';
import { AuthServis } from '../../../core/auth/auth-servis';

@Component({
  selector: 'app-registracija',
  imports: [ReactiveFormsModule, RouterLink, MatCardModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatProgressBarModule],
  templateUrl: './registracija.html',
  styleUrl: './registracija.scss',
})
export class Registracija {
  private readonly auth = inject(AuthServis);
  private readonly router = inject(Router);

  protected readonly forma = inject(NonNullableFormBuilder).group({
    ime: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
    lozinka: ['', [Validators.required, Validators.minLength(8)]],
  });

  protected readonly ucitava = signal(false);
  protected readonly greska = signal<string | null>(null);

  protected posalji(): void {
    if (this.forma.invalid) {
      this.forma.markAllAsTouched();
      return;
    }

    this.ucitava.set(true);
    this.greska.set(null);

    this.auth.registracija(this.forma.getRawValue()).subscribe({
      next: () => this.router.navigateByUrl('/'),
      error: (e: HttpErrorResponse) => {
        this.greska.set(porukaGreske(e));
        this.ucitava.set(false);
      },
    });
  }
}