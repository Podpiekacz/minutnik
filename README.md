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

---

## Zadanie 4.1 — Rozbiór promptu z pokazu (`Fiszki`, lekcja 2a)

Rozbiór wszystkich pozycji merytorycznych z pliku `prompt.txt` z lekcji „Na żywo: agent buduje aplikację” (z pominięciem trzech nagłówków sekcji: `Stack — fixed, do not change it:`, `Functional requirements:`, `Rules:`):

| # | Linia / punkt z promptu | Rodzaj | Uzasadnienie |
| :--- | :--- | :--- | :--- |
| 1 | `Build a desktop flashcard application called "Fiszki" for learning vocabulary.` | **CO** | Określa cel i nazwę aplikacji, która ma powstać. |
| 2 | `- C# on .NET 8, WPF, Windows.` | **JAK** | Narzuca język, platformę, bibliotekę UI i system. |
| 3 | `- Create the project in the current directory (it is already created and empty). The project name is Fiszki.` | **JAK** | Określa katalog i nazwę projektu. |
| 4 | `- No external NuGet packages unless you decide one is truly necessary. If you add one, record why in DECISIONS.md.` | **JAK** | Ogranicza zależności i wskazuje plik na opis decyzji. |
| 5 | `1. The user can create decks (for example "Angielski — unit 3") and delete them. In the Polish UI a deck is called "zestaw" (plural "zestawy") — do not use the word "talia".` | **CO** | Funkcja tworzenia i usuwania zestawów oraz nazewnictwo w interfejsie. |
| 6 | `2. Inside a deck the user can add, edit and delete cards. A card has a front (question) and a back (answer).` | **CO** | Funkcja zarządzania fiszkami (przód i tył) w zestawie. |
| 7 | `3. Review mode: the app shows the front of a card and a text box where the user types the answer. Next to it is a "Sprawdź" button, which is disabled until the user has typed something. After "Sprawdź" the app shows the correct back and says whether the typed answer matched. How strict the comparison is (letter case, spaces, diacritics) — you decide, and record it. Then the user marks the card "Umiem" or "Nie umiem". Cards marked "Nie umiem" must come back sooner than cards marked "Umiem". How much sooner — you decide.` | **CO** | Opisuje zachowanie trybu powtórek i harmonogramowania kart. |
| 8 | `4. Everything persists between runs of the application. Storage format and location — you decide.` | **CO** | Wymóg trwałości danych między uruchomieniami (sposób zapisu pozostawiony agentowi). |
| 9 | `5. The list of decks shows, for each deck, how many cards are due for review today.` | **CO** | Wymóg wyświetlania liczby kart do powtórki na dzisiaj przy każdym zestawie. |
| 10 | `6. On first run the app must not start empty: create three example decks, each pre-filled with a few sample cards, so there is something to try immediately. Seed them only when no saved data exists yet.` | **CO** | Wymóg przykładowych zestawów i kart przy pierwszym uruchomieniu. |
| 11 | `7. The app has an "Instrukcja" button. It shows, in Polish, a short guide: how to use the app and how the review scheduling logic works (when a card comes back after "Umiem" and after "Nie umiem").` | **CO** | Wymóg przycisku „Instrukcja” i treści krótkiego przewodnika. |
| 12 | `8. All UI text is in Polish, with correct diacritics (ą ć ę ł ń ó ś ź ż), wherever Polish spelling requires them.` | **CO** | Wymóg polskiego interfejsu z poprawnymi znakami diakrytycznymi. |
| 13 | `- Do not ask questions. When something is unspecified, decide yourself and record the decision in DECISIONS.md in the project directory — one line per decision, each naming the alternative you rejected.` | **JAK** | Sposób pracy agenta i format pliku `DECISIONS.md`. |
| 14 | `- The task is done when \`dotnet build\` finishes with no errors and \`dotnet run\` starts the application. Verify this yourself before you finish; you may close the window afterwards.` | **PO CZYM POZNAĆ** | Jedyne jawne kryterium zakończenia i weryfikacji zadania. |
| 15 | `- At the end, write README.md in Polish: how to run the application, and what you did not manage to do.` | **JAK** | Określa plik wyjściowy dokumentacji (`README.md`) i sposób opisania uruchomienia. |

### Podsumowanie rozbioru (trzy liczby)

- **CO ma powstać:** **9**
- **JAK (język, biblioteka, pliki, sposób pracy):** **5**
- **PO CZYM POZNAĆ, że skończone:** **1**

Najmniej jest linii z kategorii **„po czym poznać, że skończone”** (zaledwie **1** na 15 pozycji), ponieważ prompt sprawdza jedynie bezbłędne zbudowanie i uruchomienie programu (`dotnet build` oraz `dotnet run`), nie definiując żadnych konkretnych warunków weryfikacji dla ośmiu wymagań funkcjonalnych.

---

## Zadanie 4.1 — Reset w środku przerwy: co robi program i czyja to decyzja

- **Co program robi dzisiaj:** W momencie zakończenia fazy pracy metoda `OnTimerTick` w `MainWindow.axaml.cs` od razu zwiększa licznik `_cycles` o `1`, dopisuje wpis do listy historii i przełącza aplikację na przerwę. Gdy w środku przerwy klikniesz przycisk **Reset**, metoda `OnResetClick` zatrzymuje zegar, wraca do trybu „Tryb: Praca”, ustawia pełny czas pracy (`25:00`) i zmienia napis przycisku na „Start”, natomiast **licznik skończonych cykli (ani lista historii) nie zmienia się** — pozostaje na dotychczasowej wartości i nie jest zerowany ani cofany.
- **Czyja to decyzja:** **Modelu.** W siedmiu zasadach podanych agentowi w zadaniu 3.1 nie było ani słowa o tym, jak przycisk `Reset` ma wpływać na licznik cykli podczas przerwy, więc model sam wybrał takie zachowanie przy implementacji `OnResetClick`.
- **Moja decyzja (co powinno się dziać):** Licznik skończonych cykli **powinien pozostać bez zmian** (nie zerować się ani nie cofać o `1`), ponieważ pełna faza pracy została już ukończona — przerwanie samej przerwy oznacza wcześniejszy powrót do gotowości do pracy, a nie unieważnienie wykonanego cyklu (do zerowania licznika powinien służyć osobny przycisk lub ponowne uruchomienie aplikacji).

