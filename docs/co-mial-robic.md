# Co miał robić minutnik

Specyfikacja spisana po fakcie na podstawie pamięci oraz uruchomionej aplikacji, bez zaglądania do treści lekcji o minutniku.

## Co robi

1. Program pokazuje główny zegar odliczający pozostały czas w formacie `mm:ss`, domyślnie ustawiony na `25:00`.
2. Program pokazuje etykietę aktualnego trybu działania („Tryb: Praca” albo „Tryb: Przerwa”).
3. Program pozwala zmieniać długość pracy (domyślnie `25` minut) i długość przerwy (domyślnie `5` minut) w dwóch polach tekstowych w oknie.
4. Program pozwala uruchamiać i zatrzymywać odliczanie jednym przyciskiem przełączającym napis między „Start” a „Pauza”.
5. Program pozwala zresetować bieżące odliczanie drugim przyciskiem „Reset”, który zatrzymuje zegar i przywraca pełny czas pracy.
6. Program pokazuje licznik skończonych cykli w ramce obok zegara, startujący od `0`.
7. Program pokazuje pod przyciskami listę „Historia skończonych cykli” z godziną zakończenia i numerem kolejnego cyklu.
8. Program automatycznie zwiększa licznik cykli, dopisuje wpis do historii i rozpoczyna odliczanie przerwy po zakończeniu czasu pracy.
9. Program pokazuje komunikat walidacji pod polami czasu, gdy wpisana wartość nie jest poprawną liczbą dodatnią, bez zamykania aplikacji.
10. Program pokazuje cały interfejs użytkownika po polsku.

## Czego nie robi

- Nie zapisuje liczby skończonych cykli, historii ani zmienionych długości pracy i przerwy do pliku — po zamknięciu okna stan wraca do wartości początkowych.
- Nie odtwarza dźwięku ani nie wysyła powiadomienia systemowego po zakończeniu pracy lub przerwy.
- Nie uruchamia automatycznie kolejnego cyklu pracy po zakończeniu przerwy.
- Nie pozwala ręcznie wyzerować licznika cykli ani wyczyścić listy historii bez ponownego uruchomienia programu.
- Nie obsługuje dłuższych przerw (np. co czwarty cykl) ani skrótów klawiszowych.

## Po czym poznam

1. Kiedy uruchomię aplikację, to zegar pokazuje `25:00`, etykieta trybu wyświetla „Tryb: Praca”, licznik skończonych cykli wynosi `0`, a w polach długości widnieją wartości `25` i `5`.
2. Kiedy kliknę „Start”, odczekam kilka sekund i kliknę „Pauza”, to odliczanie zatrzymuje się na bieżącym czasie, a po kliknięciu „Reset” zegar wraca do pełnego czasu pracy i przycisk ponownie pokazuje „Start”.
3. Kiedy wpiszę w pole „Praca (min)” lub „Przerwa (min)” niepoprawną wartość (np. `0`, liczbę ujemną albo tekst `abc`), to pod polami pojawia się komunikat błędu walidacji, aplikacja nie wyłącza się i zachowuje poprzednią poprawną wartość czasu.
4. Kiedy skończy się dwadzieścia pięć minut pracy, to licznik cykli zwiększa się o `1`, na liście historii pojawia się wpis z godziną, a przerwa zaczyna się sama bez klikania.
5. Kiedy skończy się pięć minut przerwy, to zegar zatrzymuje się w trybie „Tryb: Praca” z pełnym czasem pracy i czeka na ponowne kliknięcie „Start”.

## Do ustalenia

- Co ma się stać z licznikiem cykli i listą historii, kiedy użytkownik naciśnie „Reset” w środku przerwy (albo w trakcie pracy) — czy wynik ma zostać zachowany, czy wyzerowany?
- Czy po zakończeniu przerwy kolejny cykl pracy ma startować automatycznie, czy dopiero po kliknięciu „Start”?
- Czy zmiana długości pracy lub przerwy w trakcie aktywnego odliczania powinna natychmiast zmieniać bieżący zegar, czy obowiązywać dopiero od następnego cyklu?
- Czy pola czasu powinny przyjmować wyłącznie liczby całkowite, czy również ułamki minut, oraz czy akceptować zarówno kropkę (`25.5`), jak i przecinek (`25,5`) niezależnie od ustawień regionalnych systemu?
- Jaki powinien być maksymalny dopuszczalny czas w minutach i czy powyżej 59 minut zegar ma dalej wyświetlać `mm:ss` (np. `120:00`), czy przechodzić na format z godzinami?
- Czy historia cykli i własne ustawienia długości powinny być zapisywane pomiędzy uruchomieniami aplikacji?

## Porównanie z siedmioma zasadami z lekcji o minutniku

Po zajrzeniu do siedmiu zasad z lekcji 3a (Budowa 1) wynik odtworzenia z pamięci i z uruchomionej aplikacji wygląda następująco: **udało się odtworzyć 5 z 7 zasad w całości oraz połowę szóstej**.

### Które zasady udało się odtworzyć

1. **Praca 25 minut, przerwa 5 minut, obie wartości do zmiany w oknie** — odtworzone (widać od razu po uruchomieniu).
2. **Jeden przycisk start i pauza, drugi reset** — odtworzone.
3. **Widoczny licznik skończonych cykli** — odtworzone.
4. **Po skończonej pracy przerwa startuje sama** — odtworzone.
5. **Czas pokazywany jako `mm:ss`** — odtworzone.
6. **Interfejs po polsku** *(pierwsza część zasady 6)* — odtworzone.

### Czego nie udało się odtworzyć z samego programu

- **Nazwy w kodzie po angielsku** *(druga część zasady 6)* — tego nie widać w uruchomionym oknie, można to sprawdzić dopiero po otwarciu kodu źródłowego.
- **Żadnych dodatkowych bibliotek** *(zasada 7)* — również niewidoczne dla użytkownika uruchamiającego aplikację, wymaga zajrzenia do `minutnik.csproj`.
- *(Dodatkowa uwaga techniczna spoza siedmiu zasad z promptu: cała logika wprost w `MainWindow.axaml.cs`, bez osobnych klas pośredniczących — także widoczna dopiero w kodzie.)*

### Co program robi w sytuacjach, o których żadna z siedmiu zasad nie mówiła

Wszystkie poniższe zachowania są w kodzie, mimo że pierwotne siedem zasad o nich nie wspominało (poza listą historii dopisaną ręcznie w osobnym kroku):

1. **Naciśnięcie „Reset” w środku przerwy (i w trakcie pracy):** `OnResetClick` zatrzymuje zegar, przełącza tryb z powrotem na „Tryb: Praca” i ustawia pełny czas pracy, ale **zostawia licznik skończonych cykli (`_cycles`) oraz historię bez zmian** — nie zeruje ich ani nie cofa.
2. **Koniec przerwy:** po upływie przerwy zegar **zatrzymuje się** (`_timer.Stop()`), wraca do „Tryb: Praca” z pełnym czasem pracy i zmienia napis na „Start” — kolejny cykl pracy nie rusza sam.
3. **Moment naliczenia cyklu:** licznik `_cycles` rośnie natychmiast po zakończeniu samej fazy **pracy** (zanim zacznie się przerwa), a nie dopiero po ukończeniu pełnej pary praca + przerwa.
4. **Walidacja i zakres wpisywanych minut:** model sam dodał parsowanie ułamków przez `double.TryParse` zależne od `CultureInfo.CurrentCulture` (kropka vs przecinek), górny limit `999` minut, zaokrąglanie do pełnych sekund i czerwony komunikat błędu pod polami (`ValidationText`).
5. **Zmiana czasu podczas odliczania vs na pauzie:** edycja pola długości na zatrzymanym zegarze w aktywnej fazie od razu zmienia wyświetlany czas; podczas działającego zegara nowa wartość zapisuje się w tle i zadziała dopiero przy kolejnej fazie albo po resecie.
6. **Format czasu powyżej 59 minut:** `FormatTime` pokazuje łączną liczbę minut jako `mm:ss` (np. `120:00`), nie przechodzi na godziny.
7. **Lista historii skończonych cykli (`HistoryList`):** element dodany ręcznie po zbudowaniu podstawowej wersji (w commicie `wlasna reka: historia cykli`), przechowywany wyłącznie w pamięci do zamknięcia okna.

