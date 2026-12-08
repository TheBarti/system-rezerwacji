using System;
using System.Collections.Generic;
using System.IO;

class Wydarzenie
{
    public string Nazwa { get; }
    public string Data { get; }
    public int LiczbaMiejsc { get; }
    public int Zarezerwowane { get; private set; }

    public Wydarzenie(string nazwa, string data, int liczbaMiejsc, int zarezerwowane = 0)
    {
        Nazwa = nazwa;
        Data = data;
        LiczbaMiejsc = liczbaMiejsc;
        Zarezerwowane = zarezerwowane;
    }

    public int WolneMiejsca() => LiczbaMiejsc - Zarezerwowane;

    public bool Rezerwuj(int ile)
    {
        if (ile <= 0)
        {
            Console.WriteLine("Liczba miejsc musi być większa od zera.");
            return false;
        }
        if (ile > WolneMiejsca())
        {
            Console.WriteLine("Brak wystarczającej liczby miejsc");
            return false;
        }
        Zarezerwowane += ile;
        return true;
    }

    public bool Anuluj(int ile)
    {
        if (ile <= 0)
        {
            Console.WriteLine("Liczba miejsc musi być większa od zera.");
            return false;
        }
        if (ile > Zarezerwowane)
        {
            Console.WriteLine("Nie można anulować więcej miejsc niż zarezerwowano");
            return false;
        }
        Zarezerwowane -= ile;
        return true;
    }

    public string PobierzInfo() =>
        $"{Nazwa} | Data: {Data} | Zarezerwowane: {Zarezerwowane}/{LiczbaMiejsc} (Wolne: {WolneMiejsca()})";
}

class SystemRezerwacji
{
    private List<Wydarzenie> wydarzenia = new List<Wydarzenie>();

public void DodajWydarzenie(string nazwa, string data, int miejsca)
{
    if (string.IsNullOrWhiteSpace(nazwa) || string.IsNullOrWhiteSpace(data))
    {
        Console.WriteLine("Nazwa wydarzenia oraz data nie mogą być puste.");
        return;
    }
    if (nazwa.Contains(';') || data.Contains(';'))
    {
        Console.WriteLine("Nazwa oraz data nie mogą zawierać znaku średnika (;).");
        return;
    }
    if (Wyszukaj(nazwa) != null)
    {
        Console.WriteLine("Wydarzenie o tej nazwie już istnieje.");
        return;
    }
    if (miejsca <= 0)
    {
        Console.WriteLine("Liczba miejsc musi być dodatnia.");
        return;
    }

    wydarzenia.Add(new Wydarzenie(nazwa.Trim(), data.Trim(), miejsca));
    Console.WriteLine($"Dodano wydarzenie: {nazwa.Trim()}");
}

public Wydarzenie Wyszukaj(string nazwa)
{
    if (string.IsNullOrWhiteSpace(nazwa))
        return null;

    return wydarzenia.Find(w => w.Nazwa.Equals(nazwa.Trim(), StringComparison.OrdinalIgnoreCase));
}

    public void WyswietlWydarzenia()
    {
        if (wydarzenia.Count == 0)
        {
            Console.WriteLine("Brak wydarzeń na liście.");
            return;
        }
        for (int i = 0; i < wydarzenia.Count; i++)
            Console.WriteLine($"{i + 1}. {wydarzenia[i].PobierzInfo()}");
    }

    public Wydarzenie Wyszukaj(string nazwa) =>
        wydarzenia.Find(w => w.Nazwa.Equals(nazwa, StringComparison.OrdinalIgnoreCase));

    public void ZapiszDoPliku(string sciezka)
    {
        try
        {
            var linie = new List<string>();
            foreach (var w in wydarzenia)
                linie.Add($"{w.Nazwa};{w.Data};{w.LiczbaMiejsc};{w.Zarezerwowane}");

            File.WriteAllLines(sciezka, linie);
            Console.WriteLine($"Zapisano dane do pliku: {sciezka}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Błąd zapisu: {ex.Message}");
        }
    }

    public void WczytajZPliku(string sciezka)
    {
        if (!File.Exists(sciezka))
        {
            Console.WriteLine($"Nie znaleziono pliku: {sciezka}");
            return;
        }
        try
        {
            wydarzenia.Clear();
            foreach (var linia in File.ReadAllLines(sciezka))
            {
                var dane = linia.Split(';');
                if (dane.Length == 4)
                    wydarzenia.Add(new Wydarzenie(dane[0], dane[1], int.Parse(dane[2]), int.Parse(dane[3])));
            }
            Console.WriteLine($"Wczytano wydarzenia z pliku: {sciezka}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Błąd odczytu: {ex.Message}");
        }
    }
}

class Program
{
    static int WczytajLiczbe()
    {
        int wynik;
        while (!int.TryParse(Console.ReadLine(), out wynik))
            Console.Write("Podaj poprawną liczbę: ");
        return wynik;
    }

    static void Main()
    {
        var system = new SystemRezerwacji();
        const string plik = "wydarzenia.txt";
        int wybor;

        do
        {
            Console.WriteLine("\n--- SYSTEM REZERWACJI BILETÓW ---");
            Console.WriteLine("1. Dodaj wydarzenie");
            Console.WriteLine("2. Wyświetl wydarzenia");
            Console.WriteLine("3. Zarezerwuj bilety");
            Console.WriteLine("4. Anuluj rezerwację");
            Console.WriteLine("5. Zapisz do pliku");
            Console.WriteLine("6. Wczytaj z pliku");
            Console.WriteLine("0. Wyjście");
            Console.Write("Wybór: ");
            wybor = WczytajLiczbe();

            switch (wybor)
            {
                case 1:
                    Console.Write("Nazwa wydarzenia: ");
                    string nazwa = Console.ReadLine();
                    Console.Write("Data (np. 2026-05-20): ");
                    string data = Console.ReadLine();
                    Console.Write("Liczba miejsc: ");
                    int miejsca = WczytajLiczbe();
                    system.DodajWydarzenie(nazwa, data, miejsca);
                    break;
                case 2:
                    system.WyswietlWydarzenia();
                    break;
                case 3:
                    Console.Write("Nazwa wydarzenia: ");
                    var wRez = system.Wyszukaj(Console.ReadLine());
                    if (wRez != null)
                    {
                        Console.Write("Ile miejsc zarezerwować: ");
                        if (wRez.Rezerwuj(WczytajLiczbe()))
                            Console.WriteLine("Zarezerwowano pomyślnie.");
                    }
                    else Console.WriteLine("Nie znaleziono wydarzenia.");
                    break;
                case 4:
                    Console.Write("Nazwa wydarzenia: ");
                    var wAnul = system.Wyszukaj(Console.ReadLine());
                    if (wAnul != null)
                    {
                        Console.Write("Ile miejsc anulować: ");
                        if (wAnul.Anuluj(WczytajLiczbe()))
                            Console.WriteLine("Anulowano rezerwację.");
                    }
                    else Console.WriteLine("Nie znaleziono wydarzenia.");
                    break;
                case 5:
                    system.ZapiszDoPliku(plik);
                    break;
                case 6:
                    system.WczytajZPliku(plik);
                    break;
                case 0:
                    Console.WriteLine("Zamykanie programu.");
                    break;
                default:
                    Console.WriteLine("Nieznana opcja.");
                    break;
            }
        } while (wybor != 0);
    }
}
