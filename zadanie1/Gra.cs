namespace gra;

public class Gra
{
    private string Nazwa;
    private decimal Cena;

    public Gra(string nazwa, decimal cena)
    {
        this.Nazwa = nazwa;
        this.Cena = cena;
    }

    public override string ToString()
    {
        return $"Gra {Nazwa} kosztuje {Cena} zł.";
    }
}