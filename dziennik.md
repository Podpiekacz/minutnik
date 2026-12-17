# Dziennik weryfikacji

## 2026-11-27 — wpis wsteczny (Budowa 1: minutnik)

- Sprawdzone: `dotnet build` oraz uruchomienie podstawowej wersji minutnika z siedmioma zasadami i ręcznie dopisaną historią cykli (`HistoryList`), a także próba wpisania `25,5` i `25.5` (wynik w `README.md`).
- Nie wiadomo: przyjęto bez sprawdzenia zachowanie w sytuacjach brzegowych nieopisanych w prompcie — m.in. co robi przycisk „Reset” w środku przerwy, co dzieje się po zakończeniu przerwy oraz jak aplikacja zachowuje się przy pełnym 25-minutowym odliczaniu.

## 2026-12-17 — weryfikacja specyfikacji wstecznej (Zadanie 4.1)

- Sprawdzone: `dotnet build` → 0 błędów, 0 ostrzeżeń (`net10.0`).
- Sprawdzone: porównanie pięciu zdań „Kiedy …, to …” z pliku `docs/co-mial-robic.md` z uruchomioną aplikacją i kodem `MainWindow.axaml.cs`.
- Wniosek ze sprawdzenia pięciu zdań „Kiedy …, to …”: Z pięciu zdań „Kiedy …, to …” od razu przez uruchomienie programu dało się sprawdzić 3 (stan początkowy po starcie, działanie przycisków Start/Pauza/Reset oraz komunikat walidacji po wpisaniu błędnej wartości), natomiast 2 ostatnich (koniec dwudziestu pięciu minut pracy oraz koniec pięciu minut przerwy) nie dało się sprawdzić od razu w dosłownym brzmieniu, ponieważ wymagają odczekania łącznie 30 minut — bez sztucznego skrócenia długości faz w polach wejściowych przejścia nie widać natychmiast.
- Nie wiadomo: czy podczas pełnego 25-minutowego odliczania `DispatcherTimer` wprowadza odczuwalny dryf względem zegara systemowego.
