# System rezerwacji biletów

## Opis projektu

Program konsolowy napisany obiektowo w języku **C# (.NET)**, służący do obsługi prostego systemu rezerwacji biletów na wydarzenia. Aplikacja komunikuje się z użytkownikiem poprzez czytelne menu tekstowe, waliduje wprowadzane dane (chroni m.in. przed wpisywaniem błędnych liczb, rezerwacją większej liczby miejsc niż dostępna czy anulowaniem nieistniejących rezerwacji) oraz obsługuje trwały zapis danych w pliku tekstowym.

### Główne funkcjonalności
- Dodawanie nowych wydarzeń (nazwa, data, łączna liczba miejsc).
- Wyświetlanie listy wszystkich wydarzeń wraz z aktualnym stanem miejsc (zarezerwowane i wolne).
- Wyszukiwanie wydarzeń po nazwie (bez rozróżniania wielkości liter).
- Rezerwowanie określonej liczby biletów.
- Anulowanie istniejących rezerwacji.
- Zapisywanie oraz wczytywanie listy wydarzeń z pliku tekstowego `wydarzenia.txt`.

---

## Struktura projektu

```text
SystemRezerwacjiBiletow/
├── Program.cs                  # Kod źródłowy aplikacji (klasy Wydarzenie, SystemRezerwacji, Program)
├── SystemRezerwacjiBiletow.csproj  # Plik konfiguracyjny projektu .NET
├── wydarzenia.txt              # Plik z zapisanymi danymi (tworzony automatycznie przy zapisie)
└── README.md                   # Dokumentacja projektu
```

---

## Instrukcja uruchomienia programu

### Wymagania wstępne
- Zainstalowane środowisko **.NET SDK** (wersja 6.0 lub nowsza).  
  Poprawność instalacji można sprawdzić w terminalu poleceniem:
  ```bash
  dotnet --version
  ```

### Pobranie, kompilacja i uruchomienie w konsoli

1. Sklonuj repozytorium z GitHuba i przejdź do folderu projektu:
   ```bash
   git clone <adres-twojego-repozytorium>
   cd <nazwa-folderu-projektu>
   ```
2. Skompiluj projekt:
   ```bash
   dotnet build
   ```
3. Uruchom aplikację:
   ```bash
   dotnet run
   ```

*(Alternatywnie projekt można otworzyć w Visual Studio poprzez plik `.csproj` lub `.sln` i uruchomić klawiszem `F5` / `Ctrl + F5`.)*

---

## Opis klas i metod

### 1. Klasa `Wydarzenie`
Reprezentuje pojedyncze wydarzenie i zarządza stanem jego miejsc.

**Właściwości:**
- `Nazwa` (`string`) – nazwa wydarzenia.
- `Data` (`string`) – data wydarzenia (np. `2026-05-20`).
- `LiczbaMiejsc` (`int`) – całkowita pula dostępnych miejsc.
- `Zarezerwowane` (`int`) – aktualna liczba zarezerwowanych miejsc (modyfikowana wyłącznie przez metody klasy).

**Konstruktor i metody:**
| Metoda | Parametry | Zwracany typ | Opis działania |
| :--- | :--- | :--- | :--- |
| `Wydarzenie(...)` | `string nazwa`, `string data`, `int liczbaMiejsc`, `int zarezerwowane = 0` | – | Tworzy obiekt wydarzenia z podanymi danymi. |
| `WolneMiejsca()` | brak | `int` | Oblicza i zwraca liczbę pozostałych wolnych miejsc (`LiczbaMiejsc - Zarezerwowane`). |
| `Rezerwuj(int ile)` | `int ile` – liczba biletów do rezerwacji | `bool` | Zwiększa liczbę zarezerwowanych miejsc, jeśli `ile > 0` i jest wystarczająca liczba wolnych miejsc. W przeciwnym razie wyświetla komunikat błędu i zwraca `false`. |
| `Anuluj(int ile)` | `int ile` – liczba biletów do anulowania | `bool` | Zmniejsza liczbę zarezerwowanych miejsc, jeśli `ile > 0` i nie przekracza liczby aktualnych rezerwacji. W przeciwnym razie wyświetla komunikat błędu i zwraca `false`. |
| `PobierzInfo()` | brak | `string` | Zwraca sformatowany opis wydarzenia z datą, liczbą zarezerwowanych i wolnych miejsc. |

---

### 2. Klasa `SystemRezerwacji`
Zarządza listą obiektów `Wydarzenie` (`private List<Wydarzenie> wydarzenia`) oraz odpowiada za operacje na pliku tekstowym.

**Metody:**
| Metoda | Parametry | Zwracany typ | Opis działania |
| :--- | :--- | :--- | :--- |
| `DodajWydarzenie(...)` | `string nazwa`, `string data`, `int miejsca` | `void` | Waliduje dane wejściowe i dodaje nowe wydarzenie do listy. |
| `WyswietlWydarzenia()` | brak | `void` | Wypisuje numerowaną listę wszystkich wydarzeń lub komunikat o pustej liście. |
| `Wyszukaj(string nazwa)` | `string nazwa` – szukana nazwa | `Wydarzenie` | Zwraca znaleziony obiekt `Wydarzenie` (ignorując wielkość liter) lub `null`, jeśli nie istnieje. |
| `ZapiszDoPliku(string sciezka)` | `string sciezka` – ścieżka do pliku | `void` | Zapisuje wszystkie wydarzenia do pliku w formacie `Nazwa;Data;LiczbaMiejsc;Zarezerwowane` z obsługą wyjątków. |
| `WczytajZPliku(string sciezka)` | `string sciezka` – ścieżka do pliku | `void` | Sprawdza istnienie pliku, czyści bieżącą listę i odtwarza obiekty wydarzeń z pliku tekstowego. |

---

### 3. Klasa `Program`
Stanowi punkt wejścia aplikacji oraz obsługuje interfejs użytkownika w konsoli.

**Metody:**
| Metoda | Parametry | Zwracany typ | Opis działania |
| :--- | :--- | :--- | :--- |
| `WczytajLiczbe()` | brak | `int` | Wczytuje dane z konsoli w pętli do momentu podania poprawnej liczby całkowitej (`int.TryParse`), zapobiegając błędom programu. |
| `Main()` | brak | `void` | Uruchamia główną pętlę menu (`do...while`) i przekazuje wybory użytkownika do obiektu `SystemRezerwacji`. |

---

## Przykładowe dane i użycie programu

### Przykładowa sesja w konsoli

```text
--- SYSTEM REZERWACJI BILETÓW ---
1. Dodaj wydarzenie
2. Wyświetl wydarzenia
3. Zarezerwuj bilety
4. Anuluj rezerwację
5. Zapisz do pliku
6. Wczytaj z pliku
0. Wyjście
Wybór: 1
Nazwa wydarzenia: Koncert Rockowy
Data (np. 2026-05-20): 2026-06-15
Liczba miejsc: 100
Dodano wydarzenie: Koncert Rockowy

Wybór: 3
Nazwa wydarzenia: Koncert Rockowy
Ile miejsc zarezerwować: 25
Zarezerwowano pomyślnie.

Wybór: 3
Nazwa wydarzenia: Koncert Rockowy
Ile miejsc zarezerwować: 90
Brak wystarczającej liczby miejsc

Wybór: 4
Nazwa wydarzenia: Koncert Rockowy
Ile miejsc anulować: 5
Anulowano rezerwację.

Wybór: 2
1. Koncert Rockowy | Data: 2026-06-15 | Zarezerwowane: 20/100 (Wolne: 80)

Wybór: 5
Zapisano dane do pliku: wydarzenia.txt
```

### Przykładowa zawartość pliku `wydarzenia.txt`

Każdy wiersz reprezentuje jedno wydarzenie w formacie pól oddzielonych średnikiem (`;`):

```text
Koncert Rockowy;2026-06-15;100;20
Spektakl Teatralny;2026-07-02;50;12
Stand-up Wieczór;2026-08-10;80;0
```

---

## Zakres przetestowanych scenariuszy

| Lp. | Scenariusz testowy | Oczekiwany i uzyskany rezultat |
| :-: | :--- | :--- |
| 1 | Dodanie wydarzenia | Wydarzenie zostaje dodane i pojawia się na liście. |
| 2 | Rezerwacja miejsc | Liczba zarezerwowanych miejsc wzrasta, a wolnych maleje. |
| 3 | Nadmierna rezerwacja | Wyświetla się komunikat: `Brak wystarczającej liczby miejsc`. |
| 4 | Anulowanie rezerwacji | Liczba zarezerwowanych miejsc spada, a wolnych rośnie. |
| 5 | Anulowanie zbyt wielu miejsc | Wyświetla się komunikat: `Nie można anulować więcej miejsc niż zarezerwowano`. |
| 6 | Zapis do pliku | Tworzony jest plik `wydarzenia.txt` z poprawnym formatem danych. |
| 7 | Wczytanie z pliku | Dane z pliku poprawnie odtwarzają listę wydarzeń w programie. |
| 8 | Wyświetlenie listy | Każde wydarzenie wyświetla aktualną liczbę zarezerwowanych i wolnych miejsc. |

---

## Informacje o autorze

- **Autor:** Bartosz Malik
- **Data wykonania zadania:** 02.12.2026
- **Technologia:** C# / .NET (aplikacja konsolowa)
