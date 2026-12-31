# Walki z bossami: projekt

Stan na 31.12.2026, wersja 0.1.0, 43 walki.

## Jak to działa

1. Hornet siedzi na ławce i wybiera walkę z listy. Są na niej tylko bossowie, których ten zapis ma pokonanych.
2. Gra zapisuje postęp, a mod odkłada na bok pełny stan zapisu i blokuje dalsze zapisywanie oraz osiągnięcia.
3. W pamięci boss znowu jest „niepokonany”, a jego arena wygląda tak jak przed pierwszą wygraną.
4. Pod zasłoną mod stawia Hornet na arenie i przyspiesza wstęp. Zasłona schodzi, gdy boss ryczy albo gdy pojawia się jego tytuł.
5. Czas i trafienia liczą się od tej chwili. Przez pierwszą sekundę nic nie rani.
6. Po wygranej i po przegranej na arenie pojawia się podsumowanie: powtórz, inny boss, wyjdź. Nagrody i scenki po walce się nie uruchamiają.
7. Po wyjściu Hornet wraca na ławkę, a odłożony stan wraca w całości.

## Decyzje techniczne

- **Początek i koniec walki** pochodzą z areny (`BattleScene` albo automat PlayMaker), nie ze zdrowia bossa. Część bossów ma fazy, między którymi zdrowie spada do zera.
- **Większe zdrowie to mniejsze ciosy.** Progi faz są w grze zapisane w punktach zdrowia. Przy zmniejszonych ciosach proporcje zostają.
- **Walka bez trafienia** to osobny rodzaj walki. Pierwsza utrata zdrowia, także od lawy i kolców, zeruje życie, więc gra sama kończy walkę śmiercią. Niebieskie maski i Pęknięta Maska nie ratują.
- **Obrażenia bossa** to dodatek do ciosu (+1, +2, +3), nie mnożnik. Nie dotyczy lawy i kolców.
- **Końcowi bossowie** (`Final`) nie są skalowani.
- **Fale przed bossem** są częścią walki, jeśli idą na tej samej arenie (`AllWaves`): Crawfather, Lugoli, Broodmother, Swamp Shaman, Pirate Boss Kelp. Walk z samymi falami, bez bossa, na liście nie ma.
- **Dyrygent** ma pomocników wpisanych w przebieg walki, więc nic nie jest tam pomijane.

## Tabela bossów (`src/Boss.cs`)

| Pole | Do czego |
|---|---|
| `Start` | miejsce Hornet: za bramą, na ziemi, poza kolcami, lawą i samym bossem |
| `Defeated`, `DefeatedItem`, `Quest` | skąd wiadomo, że boss był pokonany |
| `Hiding`, `Items`, `Encountered` | co cofnąć albo ustawić, żeby arena była taka jak przed wygraną |
| `Kick` | popchnięcie automatu, który sam nie rusza, gdy Hornet od razu stoi na arenie |
| `Then` | odpowiedź za gracza tam, gdzie wstęp czeka na przycisk |
| `Herald` | obiekt, który ryczy w imieniu schowanego bossa |
| `NoRoar` | wejście bez ryku, zasłona schodzi razem ze startem areny |
| `LastBlow` | stan po ostatnim ciosie, w którym arena ma się zatrzymać |

Nowy boss: wpis w tabeli, próba w grze od wejścia do podsumowania, portret w `strona/img/bossowie/` i wiersz w `strona/bossowie.js`.

## Ustalone z właścicielem

- Lista jest w menu pauzy na ławce, wybór po ikonach, obok portret i wyniki. Dłuższa lista się przewija. Skrót F7 zostaje.
- Dwa rodzaje walki, zwykła i bez trafienia, przełączane na liście. Po wybraniu bossa wskaźnik stoi na „Walcz”, a nad nim są rodzaj walki, zdrowie i obrażenia (`SetupView.cs`). Rekord to najszybsza wygrana, osobno dla rodzaju i ustawień.
- Licznik jest mały, w prawym górnym rogu. Podsumowanie jest tylko na arenie.
- Start od razu na arenie, w jej zwykłym stanie, od wejścia bossa.
- Zwykły przeciwnik wymieniony przez grę w dzienniku nie jest bossem, jeśli nie ma własnej walki.

## Niesprawdzone

- Prawdziwy pad i przeciąganie paska listy myszą. W próbach naciśnięcia były symulowane.
- Zapis na dysk po walce. W próbach zapis blokował też viewer, więc porównany był stan w pamięci.
- Steam, Linux, tryb Stalowej Duszy, zapisy z wcześniejszych aktów. Próby szły na zapisie 107% w akcie 3.
