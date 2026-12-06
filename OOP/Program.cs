class Ksiazka
{
    public string Tytul;
    public string Autor;

    //konstruktor
    public Ksiazka(string tytul, string autor)
    {
        Tytul = tytul;
        Autor = autor;
    }
    public void Wyswietl()
    {
        Console.WriteLine($"Moja książka ma tytuł: {Tytul}, autorem jest: {Autor}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Ksiazka Felix_Net_i_Nika = new Ksiazka("Felix, Net i Nika", "Rafał Kosik");
        Ksiazka Pan_Tadeusz = new Ksiazka("Pan Tadeusz", "Adam Mickiewicz");

        Felix_Net_i_Nika.Wyswietl();
        Pan_Tadeusz.Wyswietl();
    }
}
