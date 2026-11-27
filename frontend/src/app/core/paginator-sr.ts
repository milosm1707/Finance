import { Injectable } from '@angular/core';
import { MatPaginatorIntl } from '@angular/material/paginator';

// Tekstovi paginatora na srpskom (podrazumevano su na engleskom)
@Injectable()
export class PaginatorSr extends MatPaginatorIntl {
  override itemsPerPageLabel = 'Po strani:';
  override nextPageLabel = 'Sledeća strana';
  override previousPageLabel = 'Prethodna strana';
  override firstPageLabel = 'Prva strana';
  override lastPageLabel = 'Poslednja strana';

  override getRangeLabel = (strana: number, velicina: number, ukupno: number): string => {
    if (ukupno === 0) return '0 od 0';
    const od = strana * velicina + 1;
    const doKraja = Math.min((strana + 1) * velicina, ukupno);
    return `${od}–${doKraja} od ${ukupno}`;
  };
}