// Iz objekta filtera izbacuje prazne vrednosti, da ne bi isle u URL kao "?pretraga=&tip="
export function uParametre(objekat: object): Record<string, string | number | boolean> {
  return Object.fromEntries(
    Object.entries(objekat).filter(([, v]) => v !== undefined && v !== null && v !== ''),
  ) as Record<string, string | number | boolean>;
}