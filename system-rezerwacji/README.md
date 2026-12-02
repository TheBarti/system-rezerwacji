# System rezerwacji biletów

## Opis projektu
Program konsolowy napisany obiektowo w języku C#, umożliwiający obsługę prostego systemu rezerwacji biletów na wydarzenia. Aplikacja pozwala na dodawanie nowych wydarzeń, rezerwowanie i anulowanie biletów, wyświetlanie aktualnej listy wydarzeń wraz z liczbą wolnych miejsc oraz zapis i odczyt danych z pliku tekstowego `wydarzenia.txt`. Program waliduje dane wejściowe i chroni przed błędami (np. rezerwacją większej liczby miejsc niż dostępna).

## Struktura projektu
- `Program.cs` – główny plik z kodem źródłowym (zawiera klasy `Wydarzenie`, `SystemRezerwacji` oraz `Program`).
- `wydarzenia.txt` – plik tekstowy tworzony automatycznie przy zapisywaniu danych.
- `README.md` – dokumentacja projektu.

## Informacje o autorze i wykonaniu
- Bartosz Malik
- 02.12.2026
- 
## Instrukcja uruchomienia
### W konsoli (wymagany .NET SDK):
```bash
dotnet run
