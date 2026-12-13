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

export interface KategorijaDto {
  id: string;
  naziv: string;
  tip: TipKategorije;
  ikonica: string | null;
  boja: string | null;
  podrazumevana: boolean;
  tajna: boolean;
  arhivirana: boolean;
}

export interface TransakcijaZahtev {
  kategorijaId: string;
  iznos: number;
  valuta: string;
  datum: string;
  opis: string | null;
}

export interface TransakcijaFilter {
  pretraga?: string;
  tip?: TipKategorije;
  kategorijaId?: string;
  od?: string;
  do?: string;
  stranica: number;
  velicina: number;
  samoTajne?: boolean;
}

export interface KategorijaZahtev {
  naziv: string;
  tip: TipKategorije;
  ikonica: string | null;
  boja: string | null;
  tajna: boolean;
}

export interface SefStatusDto {
  postoji: boolean;
  zakljucanDo: string | null;
}

export interface SefTokenDto {
  token: string;
  istice: string;
}
export interface KategorijaZbirDto {
  kategorijaId: string;
  naziv: string;
  boja: string | null;
  ikonica: string | null;
  iznosRsd: number;
}

export interface MesecZbirDto {
  godina: number;
  mesec: number;
  rashodRsd: number;
  prihodRsd: number;
}

export interface PregledDto {
  godina: number;
  mesec: number;
  rashodRsd: number;
  prihodRsd: number;
  rashodPrethodniRsd: number;
  brojTransakcija: number;
  rashodiPoKategorijama: KategorijaZbirDto[];
  poslednjiMeseci: MesecZbirDto[];
}