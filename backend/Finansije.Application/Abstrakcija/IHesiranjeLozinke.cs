namespace Finansije.Application.Abstrakcije;

public interface IHesiranjeLozinke
{
    string Hesiraj(string lozinka);
    bool Proveri(string lozinka, string hash);
}