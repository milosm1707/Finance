// Oblici podataka koje vraca backend (isti kao C# DTO-i, ali u camelCase)

export type TipKategorije = 'Rashod' | 'Prihod';

export interface KorisnikDto {
  id: string;
  email: string;
  ime: string;
  valuta: string;
  uloga: string;
}

export interface AuthOdgovor {
  token: string;
  istice: string;
  korisnik: KorisnikDto;
}

export interface PrijavaZahtev {
  email: string;
  lozinka: string;
}

export interface RegistracijaZahtev {
  email: string;
  ime: string;
  lozinka: string;
}

export interface TransakcijaDto {
  id: string;
  kategorijaId: string;
  kategorijaNaziv: string;
  tip: TipKategorije;
  ikonica: string | null;
  boja: string | null;
  iznos: number;
  valuta: string;
  kursRsd: number;
  iznosRsd: number;
  datum: string;
  opis: string | null;
}

export interface StranicaTransakcija {
  stavke: TransakcijaDto[];
  ukupno: number;
  stranica: number;
  velicina: number;
  ukupnoRashodRsd: number;
  ukupnoPrihodRsd: number;
}