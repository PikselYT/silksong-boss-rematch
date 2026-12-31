# Walki z bossami

Mod do gry Hollow Knight: Silksong. Pozwala jeszcze raz stanąć do walki z bossem, którego już masz pokonanego. Liczy czas i pokazuje, czy obyło się bez trafienia. Po walce wracasz na ławkę z postępem sprzed walki.

**To prototyp z trzema bossami:** Splinter Queen, Broodmother i Cogwork Dancers. Lista pozostałych i plan są w [docs/projekt.md](docs/projekt.md).

## Jak walczyć

1. Usiądź na ławce i wybierz **Walki z bossami** w menu pauzy albo naciśnij **F7**.
2. Wybierz ikonę bossa, padem, klawiaturą albo myszą. Obok widać portret, opis i Twoje wyniki przy każdym ustawieniu trudności.
3. Zaczynasz tuż przed areną, z pełnym życiem. Czas rusza razem z walką.
4. Po walce jest podsumowanie: **Powtórz**, **Wybierz innego bossa** albo **Wyjdź**.

Rekordy (najlepszy czas, najlepszy czas bez trafienia, wygrane) są w osobnym pliku `BepInEx\config\pikselyt.silksong.bosses.rekordy.txt`, a nie w zapisie gry.

Wygrana, śmierć i wyjście z areny kończą powtórkę. Nie tracisz paciorków i nie dostajesz drugi raz nagród.

## Instalacja

1. Pobierz `SilksongBosses-setup-<wersja>.exe` i uruchom go przy zamkniętej grze. Sam znajdzie grę w wersji Steam albo GOG.
2. Windows pokaże niebieskie okno, bo plik nie ma płatnego podpisu: *Więcej informacji*, potem *Uruchom mimo to*.

Wolisz widzieć, co uruchamiasz? Pobierz `SilksongBosses-<wersja>.zip`, wypakuj i uruchom `Zainstaluj.bat`. To ten sam instalator jako zwykły skrypt.

Odinstalowanie: `Odinstaluj.bat` w folderze `BepInEx\plugins\SilksongBosses` w grze. Mod nie podmienia plików gry.

## Ustawienia

Klawisz **F2** otwiera w grze panel **Mody** z opcjami wszystkich zainstalowanych modów. Ten mod ma tam klawisz listy, zdrowie bossa (100, 150, 200 albo 300%) i jego obrażenia (x1, x2, x3).

## Z innymi modami

Działa obok innych modów na BepInEx 5. Funkcje gry, które zmienia też inny mod, są wypisane w `Player.log`.

Tylko w czasie powtórki mod zastępuje obsługę śmierci (`GameManager.PlayerDead`), żeby nie było kokonu i utraty paciorków. Przejmuje też wyjście z areny (`GameManager.BeginSceneTransition`) i blokuje zapis gry oraz osiągnięcia.

## Sprawdzone

Na wersji GOG, na jednym zapisie 107%. Wygrana, śmierć i wyjście z areny wracają na ławkę. Stan zapisu w pamięci porównano pole po polu: różni się tylko zegar, który tyka także bez walki. Lista rzeczy niesprawdzonych jest w [docs/projekt.md](docs/projekt.md).

## Budowanie

Potrzebne są .NET SDK i gra z BepInEx 5: `powershell -ExecutionPolicy Bypass -File build.ps1 -GameDir "folder gry"`.
