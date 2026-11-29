/****************************************************************************** 
WDP C#, Zgadywanka
*******************************************************************************/
using System;
using System.Collections.Generic;
using System.Threading;

class HelloWorld
{
    static void Main()
    {
        List<string> rysunkiWisielca = UtworzRysunkiWisielca();
        List<string> listaHasel = UtworzListeHasel();
        string wylosowaneHaslo = WylosujHaslo(listaHasel);

        // Console.WriteLine(wylosowaneHaslo);



        (string hasloDoWyswietlenia, int liczbaNieLiter) = ZakryjHaslo(wylosowaneHaslo);

        OdgadujHaslo(wylosowaneHaslo, hasloDoWyswietlenia, liczbaNieLiter, rysunkiWisielca);
    }

    private static void OdgadujHaslo(string wylosowaneHaslo, string hasloDoWyswietlenia, int liczbaNieLiter, List<string> rysunkiWisielca)
    {
        int liczbaPomylek = 0;
        int liczbaOdslonietychLiter = 0;
        string uzyteLitery = "";

        while (liczbaOdslonietychLiter < wylosowaneHaslo.Length - liczbaNieLiter)
        {
            Console.Clear();
            Console.WriteLine(hasloDoWyswietlenia);
            Console.WriteLine(rysunkiWisielca[liczbaPomylek]);
            Console.WriteLine($"Użyte litery: {uzyteLitery}");
            Console.Write("Podaj literę: ");

            // Pobranie pierwszego znaku wpisanego przez użytkownika
            char wpisanaLitera = Console.ReadLine()[0];
            //->Tutaj pojawi się dalszy mechanizm gry
            if (!uzyteLitery.Contains(wpisanaLitera))
            {
                uzyteLitery += wpisanaLitera;

                if (wylosowaneHaslo.Contains(wpisanaLitera) && !hasloDoWyswietlenia.Contains(wpisanaLitera))
                {
                    //->Tutaj pojawi się dalszy mechanizm poprawnej litery
                    for (int i = 0; i < wylosowaneHaslo.Length; i++)
                    {
                        if (wpisanaLitera == wylosowaneHaslo[i])
                        {
                            hasloDoWyswietlenia = hasloDoWyswietlenia.Remove(i, 1);
                            hasloDoWyswietlenia = hasloDoWyswietlenia.Insert(i, wpisanaLitera.ToString());
                            liczbaOdslonietychLiter++;
                        }
                    }

                }
                else
                {
                    //->Tutaj pojawi się dalszy mechanizm błędnej liter
                    liczbaPomylek++;
                    if (liczbaPomylek == rysunkiWisielca.Count - 1)
                    {
                        Console.Clear();
                        Console.WriteLine(rysunkiWisielca[liczbaPomylek]);
                        Console.WriteLine($"Niestety przegrałeś. Hasłem było: '{wylosowaneHaslo}'");
                        Thread.Sleep(3000);
                        return;
                    }
                }
            }
            else
            {
                Console.WriteLine("Ta litera już została odkryta. Spróbuj ponownie");
                Thread.Sleep(1200);
            }

        }

        Console.Clear();
        Console.WriteLine(hasloDoWyswietlenia);
        Console.WriteLine($"Brawo! Wygrałeś. Hasło: '{wylosowaneHaslo}'");
        Console.ReadLine();

    }

    private static (string hasloDoWyswietlenia, int liczbaNieLiter) ZakryjHaslo(string wylosowaneHaslo)
    {
        int liczbaNieLiter = 0;
        char[] hasloDoWyswietlenia = new char[wylosowaneHaslo.Length];

        for (int i = 0; i < wylosowaneHaslo.Length; i++)
        {
            char znak = wylosowaneHaslo[i];

            if (char.IsLetter(znak))
            {
                hasloDoWyswietlenia[i] = '*';
            }
            else
            {
                hasloDoWyswietlenia[i] = znak;
                liczbaNieLiter++;

            }
        }
        string zakryteHaslo = new string(hasloDoWyswietlenia);
        return (zakryteHaslo, liczbaNieLiter);
    }

    private static string WylosujHaslo(List<string> listaHasel)
    {
        Random r = new Random();
        int numerHasla = r.Next(0, listaHasel.Count);
        return listaHasel[numerHasla];
    }

    private static List<string> UtworzListeHasel()
    {
        return new List<string>
        {
        // AI
    "ChatGPT",
    "Grok",
    "Gemini",
    "Ollama",
    "Qwen",
    "DeepSeek",
    "OpenAI",
    "Perplexity",
    "Copilot",
    "HuggingFace",
    "TensorFlow",
    "PyTorch",
    "Midjourney",
    "StableDiffusion",

    // Programowanie
    "Python",
    "Java",
    "CSharp",
    "JavaScript",
    "HTML",
    "CSS",
    "React",
    "Angular",
    "VueJS",
    "NodeJS",
    "DotNet",
    "ASPNet",
    "VisualStudio",
    "VSCode",
    "Jupyter",
    "Compiler",
    "Algorithm",
    "Programming",

    // Systemy operacyjne
    "Windows",
    "Linux",
    "Ubuntu",
    "Debian",
    "Fedora",
    "KaliLinux",
    "ArchLinux",
    "FreeBSD",
    "Android",
    "iOS",
    "macOS",

    // Oprogramowanie
    "Firefox",
    "Chrome",
    "Edge",
    "Opera",
    "Brave",
    "Docker",
    "VirtualBox",
    "VMware",
    "HyperV",
    "Proxmox",
    "Jellyfin",
    "TrueNAS",
    "Synology",

    // Bazy danych
    "SQLite",
    "MySQL",
    "PostgreSQL",
    "MongoDB",
    "Redis",
    "Database",

    // Sieci i serwery
    "Ethernet",
    "WiFi",
    "Bluetooth",
    "Cloudflare",
    "Apache",
    "Nginx",
    "Server",
    "Firewall",
    "PowerShell",
    "Terminal",

    // Sprzęt komputerowy
    "NVIDIA",
    "AMD",
    "Intel",
    "Ryzen",
    "GeForce",
    "Raspberry Pi",
    "Arduino",
    "ESP32",
    "SSD",
    "RAM",
    "BIOS",
    "UEFI",

    // Chmura i narzędzia
    "GitHub",
    "GitLab",
    "Bitbucket",
    "Git",
    "Jenkins",
    "OneDrive",
    "GoogleDrive",
    "SharePoint",

    // Inne
    "Roblox",
    "Minecraft",
    "WindowsServer",
    "Database",
    "OperatingSystem",
    "Cybersecurity",
    "Encryption",
    "Virtualization",
    "Networking",
    "Informatics"
        };
    }

    private static List<string> UtworzRysunkiWisielca()
    {
        return new List<string>
        {
            "",
            @"
            





___________
            ",
            @"
  +    
  |    
  |    
  |    
  |    
  |    
__|________
            ",
            @"
  +---+
  |   |
  |   |
  |   |
  |   |
  |   |
__|________ 
            ",
            @"
  +---+
  |   |
  |   O
  |    
  |    
  |    
__|________",

            @"
  +---+
  |   |
  |   O
  |   |
  |   |
  |    
__|________
    ",
    @"
  +---+ 
  |   |
  |   O
  |  /|\
  |   |
  |    
__|________
    ",
    @"
  +---+
  |   |
  |   O
  |  /|\
  |  / \
  |
__|________
    "

        };
    }
}