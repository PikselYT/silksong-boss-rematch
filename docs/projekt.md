# Walki z bossami: projekt

Stan na 31.12.2026, wersja 0.1.0, prototyp na trzech bossach.

## Jak to działa

1. Hornet siedzi na ławce i wybiera walkę z listy. Są na niej tylko bossowie, których ten zapis ma pokonanych.
2. Gra zapisuje postęp, a mod odkłada na bok pełny stan zapisu i blokuje dalsze zapisywanie oraz osiągnięcia.
3. W pamięci boss znowu jest „niepokonany”. Zwykłe przejście między lokacjami prowadzi na jego arenę.
4. Czas i trafienia liczą się od chwili, w której gra sama uznaje walkę za rozpoczętą.
5. Trzy sekundy po wygranej, po śmierci albo po wyjściu z areny Hornet wraca na ławkę, a odłożony stan wraca w całości. Nagrody i scenki po walce się nie uruchamiają.

Wyjście do menu w trakcie walki ma zostawić na dysku stan sprzed walki, bo zapis jest wtedy zablokowany. Tego jeszcze nie sprawdzono w grze.

### Decyzje techniczne

- **Start i koniec walki** pochodzą z areny (`BattleScene` albo automat PlayMaker), nie ze zdrowia bossa. Zębaci Tancerze mają kilka faz i między nimi zdrowie spada do zera, choć walka trwa.
- **Większe zdrowie to mniejsze ciosy.** Progi faz są w grze zapisane w punktach zdrowia. Przy podniesionym zdrowiu fazy zmieniałyby się za późno, a przy zmniejszonych ciosach proporcje zostają.
- **Bez trafienia** znaczy: w czasie walki ani razu nie ubyło zdrowia.
- **Końcowi bossowie** mają w tabeli pole `Final`, które wyłącza skalowanie. Żaden nie jest jeszcze dodany.

## Bossowie

Sprawdzone w grze są tylko trzy pierwsze. **Reszta to ocena z plików gry**, bez uruchamiania walki. Nazwy są angielskie, częściowo robocze.

### Da się, sprawdzone

| Boss | Lokacja | Budowa |
|---|---|---|
| Splinter Queen | `Shellwood_18` | automat areny |
| Broodmother | `Slab_16b` | `BattleScene` z falą pomocników |
| Cogwork Dancers | `Cog_Dancers` | dogrywana scena, dwóch bossów, kilka faz |

### Powinno się dać tym samym sposobem

Mają jedno pole „pokonany” w zapisie i arenę w zwykłej lokacji.

- **`BattleScene`:** Roachkeeper Chef, Crawfather, Swamp Shaman, Coral Conch Driller, Kelp Pirate.
- **Automat albo sam boss:** Bone Flyer Giant, Skull King, Lace (pierwsza i druga walka), Ant Trapper, Widow, Zap Core, Coral Warrior Grey, Last Judge, Dock Foremen, Coral Drillers, Phantom, Seth, First Weaver, Song Knight, White Cloverstag, Blue Angel, Gull, Roof Crab, Moss Mother.
- **Dogrywana scena:** Bell Beast, Song Golem, Conductor, Sentries.

### Trudne

| Boss | Dlaczego |
|---|---|
| Vampire Gnat | dwa możliwe miejsca, zależne od kilku pól |
| Trobbio i Tormented Trobbio | dwie walki w jednej lokacji |
| Beastfly | ta sama lokacja co Song Golem |
| Pirate Boss, wieloryb z wyspy | część dłuższego wydarzenia |
| Ant Queen, Coral King, Flower Queen | wspomnienia, zmieniają zdolności i stan postaci |
| Clover Dancers | walka związana z zadaniem i rozmową |
| Pinstress, Garmond, Bell Centipede | nie znaleziono pewnego pola „pokonany” |

### Nie da się tym samym sposobem

Grand Mother Silk i Lost Lace. Zapis pamięta tylko, że gracz ich spotkał, a wygrana zmienia świat i uruchamia zakończenie. Potrzebują osobnego rozpoznania.

### Akt 3

Świat po zmianie w akcie 3 chowa niektóre areny. Tancerze wymagali wyłączenia pola `blackThreadWorld` na czas walki. Inni bossowie mogą mieć w tym akcie zmienioną wersję i trzeba to sprawdzać po kolei.

## Ustalone z właścicielem

- Lista jest w menu pauzy na ławce, wybór po ikonach, obok portret i wyniki. Skrót F7 zostaje.
- Po wygranej i przegranej jest podsumowanie: powtórz, inny boss, wyjdź. Po ucieczce z areny tylko krótki napis.
- Start tuż przed areną, z pełnym życiem. Rekordy w osobnym pliku, dla każdego miejsca zapisu i ustawienia trudności.
- „Podstawowy przeciwnik" to na razie zwykła wersja bossa.

## Niesprawdzone

- Prawdziwy pad i klawiatura. W teście naciśnięcia były symulowane.
- Mysz na liście i w podsumowaniu.
- Zapis na dysk po walce. W testach zapis blokował też viewer, więc porównany był stan w pamięci.
- Wyjście do menu i pauza w czasie walki, tryb stalowej duszy, osiągnięcia.
- Zapisy z wcześniejszych aktów. Testy szły na zapisie 107% w akcie 3.
- „Wróć na ławkę” z moda Wygoda użyte w czasie walki.
