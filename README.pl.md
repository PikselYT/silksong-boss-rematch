# Walki z bossami

[English](README.md) | [Strona moda](https://pikselyt.github.io/silksong-boss-rematch/pl/)

Mod do gry Hollow Knight: Silksong. Pozwala jeszcze raz stanąć do walki z bossem, którego już masz pokonanego. Mierzy czas i pokazuje, czy obyło się bez trafienia. Potem wracasz na swoją ławkę z postępem sprzed walki.

![Hornet walczy z Siostrą Drzazgą, w prawym górnym rogu czas walki i napis bez trafienia](strona/img/walka-pl.jpg)

| Lista bossów (przykładowe wyniki) | Po walce |
|---|---|
| ![Po lewej ikony bossów, po prawej portret, opis i wyniki](strona/img/lista-pl.jpg) | ![Podsumowanie z możliwościami Powtórz, Wybierz innego bossa i Wyjdź](strona/img/wynik-pl.jpg) |

## Bossowie

- Siostra Drzazga
- Matka Lęgu
- Zębaci Tancerze

Mod jest prototypem. Plan dla pozostałych bossów jest w [docs/projekt.md](docs/projekt.md).

## Jak walczyć

1. Usiądź na ławce i wybierz **Walki z bossami** w menu pauzy albo naciśnij **F7**.
2. Wybierz bossa po ikonie z dziennika łowcy, padem, klawiaturą albo myszą. Obok widać portret, opis i Twoje wyniki przy każdym ustawieniu. Na liście są tylko bossowie pokonani na tym zapisie.
3. Zaczynasz od razu na arenie, z pełnym życiem, w chwili wejścia bossa. Mod pomija dobieganie i długie wstępy. Przez pierwszą sekundę nic Cię nie zrani. Czas rusza razem z walką i staje, gdy zatrzymasz grę.
4. Po wygranej i po przegranej podsumowanie pojawia się jeszcze na arenie. **Powtórz** i **Wybierz innego bossa** działają prosto stamtąd, a **Wyjdź** sadza Hornet z powrotem na ławce. Zwykłe wyjście z areny też kończy powtórkę.

Nie tracisz paciorków, nie zostawiasz kokonu i nie dostajesz drugi raz nagród.

## Ustawienia

W menu głównym gry: **Mody > Walki z bossami**. Pierwsza opcja, **Cały mod**, wyłącza go bez odinstalowywania: gra zachowuje się wtedy tak, jakby moda nie było, a pozostałe ustawienia zostają zapamiętane.

| Ustawienie | Wartości | Co robi |
|---|---|---|
| **Zdrowie bossa** | 100%, 150%, 200%, 300% | Ile zdrowia ma boss w powtórce. Fazy walki przesuwają się razem z nim. |
| **Obrażenia bossa** | x1, x2, x3 | Ile razy więcej masek zabiera cios bossa. |

Każdy boss ma dwa rekordy przy każdym z 12 połączeń ustawień: najszybszą wygraną i najszybszą wygraną bez trafienia. Lista pokazuje wszystkie naraz. Rekordy są osobne dla każdego miejsca zapisu. Leżą w pliku `BepInEx\config\pikselyt.silksong.bosses.rekordy.txt`, a nie w zapisie gry.

Klawisz listy zmienisz w `BepInEx\config\pikselyt.silksong.bosses.cfg` (`KlawiszListy` w sekcji `Walki`), potem uruchom grę od nowa.

Mod dopasowuje się do języka gry, a po polsku działa razem ze [spolszczeniem](https://github.com/PikselYT/silksong-po-polsku).

## Instalacja

Działa na Windowsie, z grą w wersji GOG albo Steam. Najpierw zamknij grę.

1. Pobierz [SilksongMody.exe](https://github.com/PikselYT/silksong-mody/releases/latest/download/SilksongMody.exe), wspólny instalator wszystkich [modów PikselYT](https://pikselyt.github.io/silksong-mody/pl/), i uruchom go. Sam znajdzie grę.
2. Windows pokaże niebieskie okno, bo plik nie ma płatnego podpisu: *Więcej informacji*, potem *Uruchom mimo to*.
3. Zaznacz pozycję **Walki z bossami** i kliknij przycisk.

Tylko ten mod: pobierz `SilksongBosses-setup-<wersja>.exe` ze [strony wydania](https://github.com/PikselYT/silksong-boss-rematch/releases) i uruchom go. Wolisz widzieć, co uruchamiasz? Pobierz `SilksongBosses-<wersja>.zip`, wypakuj i uruchom `Zainstaluj.bat`. To ten sam instalator jako zwykły skrypt.

## Aktualizacja

Otwórz wspólny instalator jeszcze raz. Ustawienia i rekordy zostają.

## Usuwanie

Odznacz mod we wspólnym instalatorze. Znikają też jego ustawienia i rekordy. Możesz też uruchomić `Odinstaluj.bat` w folderze `BepInEx\plugins\SilksongBosses` w grze. Mod nie podmienia plików gry.

## Inne mody

Działa obok innych modów na BepInEx 5. Funkcje gry, które zmienia też inny mod, są wypisane w `Player.log`.

W czasie powtórki mod zastępuje obsługę śmierci (`GameManager.PlayerDead`), żeby nie było kokonu i utraty paciorków. Przejmuje też wyjście z areny (`GameManager.BeginSceneTransition`) i blokuje zapis gry oraz osiągnięcia. Poza powtórką ich nie rusza.

## Sprawdzone

GOG 1.1.33502, na jednym zapisie 107% w akcie 3. Wygrana, śmierć i wyjście z areny wracają na ławkę. Stan zapisu w pamięci porównano pole po polu: różni się tylko zegar gry, który tyka także bez walki.

Niesprawdzone: prawdziwy pad, Steam, Linux, tryb Stalowej Duszy i zapisy z wcześniejszych aktów. Pełna lista jest w [docs/projekt.md](docs/projekt.md).

## Budowanie

Potrzebne są .NET SDK i gra z BepInEx 5: `powershell -ExecutionPolicy Bypass -File build.ps1 -GameDir "folder gry"`. Strona moda jest w `strona/`, a jej lista bossów w `strona/bossowie.js`.

## Licencja

Kod jest na [licencji MIT](LICENSE). Składniki innych autorów: [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). Projekt fanowski, niezwiązany z Team Cherry. Hollow Knight: Silksong jest własnością Team Cherry.
