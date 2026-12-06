namespace Lekcja_16;

class Program
{
    static int ZnajdzKlucz(string odpowiedzUzytkownika)
    {
        for (int i = 0; i < slowaKluczowe.Length; i++)
        {
            foreach (string klucz in slowaKluczowe[i])
            {
                if (odpowiedzUzytkownika.Contains(klucz))
                {
                    return i;
                }
            }
        }
        return -1;
    }
    static void WyswietlOdpowiedz(int klucz)
    {
        Console.WriteLine("Dyskietkuś:" + odpowiedzi[klucz]);
    }
    static string[] odpowiedzi = new string[]
{
    // 0 — Koniec rozmowy
        @"Do zobaczenia, młody. Pamiętaj, by zawsze być przygotowanym na to, co
    niesie los.",

    // 0 — Procesor (CPU)
    @"Procesor, czyli CPU, to mózg komputera. Odpowiada za wykonywanie
instrukcji i przetwarzanie danych. Im wydajniejszy procesor, tym więcej
zadań może sprawnie wykonywać. Warto zwracać uwagę na liczbę rdzeni,
wątków oraz częstotliwość taktowania.",

    // 1 — Karta graficzna (GPU)
    @"Karta graficzna, czyli GPU, odpowiada za przetwarzanie grafiki
i wyświetlanie obrazu na monitorze. Jest szczególnie ważna w grach,
projektowaniu 3D i obróbce wideo. Przy wyborze GPU warto zwrócić uwagę
na ilość pamięci VRAM, wydajność oraz pobór energii.",

    // 2 — Peryferia komputerowe
    @"Peryferia to urządzenia podłączane do komputera, które rozszerzają
jego możliwości. Do najpopularniejszych należą klawiatura, mysz,
monitor, mikrofon, słuchawki i drukarka. Niektóre urządzenia służą
do wprowadzania danych, a inne do ich wyświetlania lub odtwarzania."
};
    static string[][] slowaKluczowe = new string[][]
    {
    new string[] { "do zobaczenia", "koniec", "kończymy", "żegnaj",
    "nara", "do widzenia", "dzięk", "wszystko" }, // 0 - Koniec rozmowy

    new string[] { "procesor", "cpu", "rdzeni", "wątk", "taktowanie",
    "intel", "amd", "ryzen", "core" }, // 1 - Procesor (CPU)

    new string[] { "karta graficzna", "gpu", "vram", "grafik",
    "nvidia", "radeon", "rtx", "gtx", "fps" }, // 2 - Karta graficzna (GPU)

    new string[] { "peryferi", "mysz", "klawiatur", "monitor",
    "słuchawki", "mikrofon", "drukark", "głośnik" }, // 3 - Peryferia komputerowe
    };
    static void Main(string[] args)
    {
        bool uruchomionoRozmowe = true;


        Console.WriteLine("Dyskietkuś: Witaj Borys. Jak Mogę ci dziś pomóc?");
        while (uruchomionoRozmowe)
        {
            Console.Write("Ty:");
            string wprowadzonyTekst = Console.ReadLine().ToLower() ?? "";
            int klucz = ZnajdzKlucz(wprowadzonyTekst);
            if (klucz < 0)
            {
                Console.WriteLine("Dyskietkuś: Sorki Ale Mój znajomy Procesoruś nie może znaleść tego czego szukasz");
            }
            else if (klucz == 0)
            {
                uruchomionoRozmowe = false;
                WyswietlOdpowiedz(klucz);
            }
            else
            {
                WyswietlOdpowiedz(klucz);
            }
        }
    }
}
