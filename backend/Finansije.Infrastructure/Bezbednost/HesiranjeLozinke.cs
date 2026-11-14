using Finansije.Application.Abstrakcije;

namespace Finansije.Infrastructure.Bezbednost;

public class HesiranjeLozinke : IHesiranjeLozinke
{
    private const int Faktor = 12;   // 2^12 iteracija; sporo za napadaca, dovoljno brzo za prijavu

    public string Hesiraj(string lozinka) => BCrypt.Net.BCrypt.HashPassword(lozinka, Faktor);

    public bool Proveri(string lozinka, string hash) => BCrypt.Net.BCrypt.Verify(lozinka, hash);
}