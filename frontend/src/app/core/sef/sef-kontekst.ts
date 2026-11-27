import { HttpContext, HttpContextToken } from '@angular/common/http';

// Oznaka na HTTP zahtevu: "ovaj zahtev dolazi iz sefa i treba da nosi sef token"
export const U_SEFU = new HttpContextToken<boolean>(() => false);

export function sefKontekst(uSefu: boolean): HttpContext {
  return new HttpContext().set(U_SEFU, uSefu);
}