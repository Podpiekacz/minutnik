# Minutnik (Zadanie 3.1 — Budowa 1: co model naprawdę dostaje)

Aplikacja desktopowa w Avalonia (.NET 10) odmierza czas pracy i przerwy, zliczając skończone cykle i zapisując ich historię w oknie.

## Spełnione zasady

1. Domyślnie **25 minut pracy** i **5 minut przerwy**, obie długości edytowalne w oknie.
2. Jeden przycisk **Start / Pauza**, drugi **Reset**.
3. Widoczny **licznik skończonych cykli** obok zegara oraz lista **historii skończonych cykli** (`HistoryList`, dodana ręcznie w osobnym commicie `wlasna reka: historia cykli`).
4. Po skończonej pracy **przerwa startuje automatycznie**.
5. Czas wyświetlany w formacie `mm:ss`.
6. Interfejs po polsku, nazwy w kodzie po angielsku.
7. Brak dodatkowych bibliotek poza domyślnym szablonem Avalonia; cała logika w `MainWindow.axaml.cs` z użyciem `DispatcherTimer`.

## Uruchomienie

```bash
dotnet run
```

---

## Cztery liczby z lekcji

**Data sprawdzenia:** 2026-11-27  
**Narzędzie do zliczania tokenów:** `tiktoken` (kodowanie `o200k_base` — odpowiednik GPT-4o używany m.in. w [The Tokenizer Playground](https://huggingface.co/spaces/Xenova/the-tokenizer-playground); dla porównania podano również `cl100k_base` / GPT-4)  
**Model użyty podczas pracy:** Gemini 4 Neon (`gemini-4-neon`) w Google Antigravity

### Pierwsza wiadomość użyta do pomiaru tokenów

**Wersja polska (461 znaków):**
> Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.

**Wersja angielska (506 znaków):**
> Build a timer in this Avalonia project. It should count down 25 minutes of work, then 5 minutes of break, and count completed cycles. Both durations should be editable in the window. One start/pause button, a second reset button. Time displayed as mm:ss, cycle counter visible next to it. After work finishes, the break should start automatically. Interface in Polish, names in code in English, without additional libraries. All logic directly in MainWindow.axaml.cs, without separate intermediary classes.

### Zestawienie czterech liczb

| Wielkość | Wynik | Narzędzie / źródło | Data |
| :--- | :--- | :--- | :--- |
| Tokeny — pierwsza wiadomość **po polsku** (461 znaków) | **146 tokenów** (~3,16 znaku/token)<br>*(dla porównania `cl100k_base`: 163 tokeny, ~2,83 znaku/token)* | `tiktoken` (`o200k_base`, zgodny z GPT-4o w Tokenizer Playground) | 2026-11-27 |
| Tokeny — pierwsza wiadomość **po angielsku** (506 znaków) | **103 tokeny** (~4,91 znaku/token)<br>*(dla porównania `cl100k_base`: 102 tokeny, ~4,96 znaku/token)* | `tiktoken` (`o200k_base`, zgodny z GPT-4o w Tokenizer Playground) | 2026-11-27 |
| **Okno kontekstu** modelu (Gemini 4 Neon / `gemini-4-neon`) | **1 048 576 tokenów (1M)** *(wspólna pula: wejście + myślenie + wyjście)* | [Google AI Studio — Gemini 4 Neon](https://aistudio.google.com/docs/models/gemini-4-neon) / [Gemini API Models](https://ai.google.dev/gemini-api/docs/models) | 2026-11-27 |
| **Maksymalna długość odpowiedzi** modelu (Gemini 4 Neon / `gemini-4-neon`) | **65 536 tokenów (64K)** domyślnie / do **1 048 576 tokenów (1M)** w trybie long decode *(ograniczone wolnym miejscem w oknie 1M)* | [Google AI Studio — Gemini 4 Neon](https://aistudio.google.com/docs/models/gemini-4-neon) / [Gemini API Models](https://ai.google.dev/gemini-api/docs/models) | 2026-11-27 |

**Wniosek z pomiaru tokenów:** mimo że wersja angielska ma więcej znaków (506 wobec 461), rozpada się na znacznie mniej tokenów (103 wobec 146 w `o200k_base` — ok. 29% mniej), ponieważ polskie słowa i znaki diakrytyczne częściej dzielą się na mniejsze kawałki.

---

## Wynik próby wpisania `25,5` oraz `25.5`

Aplikacja parsuje wartości w polach długości metodą `double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out double minutes)`.

Próba została wykonana w środowisku Linux z ustawieniami `LANG=en_GB.UTF-8` i `LC_NUMERIC=pl_PL.UTF-8`, gdzie w .NET 10 właściwość `CultureInfo.CurrentCulture` przyjmuje wartość **`en-GB`** (separator dziesiętny to kropka `.`).

- **Wpisanie `25,5`:** wartość zostaje **odrzucona** (`TryParseMinutes` zwraca `false`), aplikacja nie wyłącza się i wyświetla komunikat walidacji (`Nieprawidłowy czas pracy (użyj liczby dodatniej).`), zachowując poprzednią poprawną wartość czasu. *(Uwaga: na systemie z `CultureInfo.CurrentCulture = pl-PL` zachowanie jest odwrotne — `25,5` zostaje zaakceptowane jako `25:30`.)*
- **Wpisanie `25.5`:** wartość zostaje **zaakceptowana** (`TryParseMinutes` zwraca `true`), przeliczona na `25` minut i `30` sekund (`TimeSpan` = `00:25:30`), a licznik w oknie natychmiast aktualizuje się na **`25:30`**. *(Na systemie z kulturą `pl-PL` wartość `25.5` zostaje odrzucona z komunikatem walidacji.)*
