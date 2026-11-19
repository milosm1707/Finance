// Date -> "2026-11-19" po LOKALNOM vremenu (ne toISOString, koji pretvara u UTC)
export function uIsoDatum(datum: Date): string {
  const g = datum.getFullYear();
  const m = String(datum.getMonth() + 1).padStart(2, '0');
  const d = String(datum.getDate()).padStart(2, '0');
  return `${g}-${m}-${d}`;
}

// "2026-11-19" -> Date u ponoc po lokalnom vremenu
export function izIsoDatuma(tekst: string): Date {
  const [g, m, d] = tekst.split('-').map(Number);
  return new Date(g, m - 1, d);
}