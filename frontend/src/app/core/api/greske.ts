import { HttpErrorResponse } from '@angular/common/http';

// Pretvara gresku sa servera (Problem Details) u poruku za korisnika
export function porukaGreske(greska: HttpErrorResponse): string {
  if (greska.status === 0) {
    return 'Server nije dostupan. Proverite da li je API pokrenut.';
  }

  const telo = greska.error as { title?: string; errors?: Record<string, string[]> } | null;

  // Greske validacije (400): spisak poruka po poljima
  if (telo?.errors) {
    return Object.values(telo.errors).flat().join(' ');
  }

  return telo?.title ?? 'Došlo je do greške. Pokušajte ponovo.';
}