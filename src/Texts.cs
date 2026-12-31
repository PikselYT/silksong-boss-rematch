using System.Collections.Generic;
using System.Linq;
using BepInEx.Bootstrap;
using TeamCherry.Localization;

namespace PikselytMod
{
    /// <summary>Wszystkie napisy moda we wszystkich językach gry.</summary>
    internal static class Texts
    {
        internal enum T { Mod, Keys, None, Hits, Won, Lost, Left, List, ListInfo, Health, HealthInfo, Damage, DamageInfo, NoRecords, Best, Clean, Wins, Record, Again, Other, Leave, Normal, Kind, KindInfo }

        private static readonly Dictionary<string, string[]> all = new Dictionary<string, string[]>
        {
            ["pl"] = new[] { "Walki z bossami", "Strzałki lub gałka: wybór     Tab / LB / L1: rodzaj walki     Zatwierdź: walcz     Cofnij: zamknij", "Nie ma jeszcze bossa do powtórzenia", "trafienia: {0}", "Wygrana", "Przegrana", "Walka przerwana", "Lista walk", "Na ławce otwiera listę pokonanych bossów. Lista jest też w menu pauzy.", "Zdrowie bossa", "Ile zdrowia ma boss w powtórce. Fazy walki przesuwają się razem z nim. Nie dotyczy końcowych bossów.", "Obrażenia bossa", "O ile masek więcej zabiera cios bossa w powtórce. W walce bez trafienia nie ma to znaczenia. Nie dotyczy końcowych bossów.", "Jeszcze bez wyniku", "Najlepszy czas", "Bez trafienia", "Wygrane", "Nowy rekord", "Powtórz", "Wybierz innego bossa", "Wyjdź", "Zwykła walka", "Rodzaj walki", "W walce bez trafienia pierwszy cios od razu kończy próbę. Rodzaj walki można też zmienić na liście." },
            ["en"] = new[] { "Boss Rematch", "Arrows or stick: choose     Tab / LB / L1: fight type     Confirm: fight     Back: close", "No boss to rematch yet", "hits taken: {0}", "Victory", "Defeat", "Fight abandoned", "Fight List", "At a bench, opens the list of beaten bosses. It is also in the pause menu.", "Boss Health", "How much health a boss has in a rematch. Fight phases scale with it. Final bosses are not affected.", "Boss Damage", "How many extra masks a boss hit takes in a rematch. It makes no difference in a no-hit fight. Final bosses are not affected.", "No results yet", "Best time", "No hit", "Wins", "New record", "Fight again", "Choose another boss", "Leave", "Normal fight", "Fight Type", "In a no-hit fight, the first hit ends the attempt at once. You can also switch the type on the list." },
            ["de"] = new[] { "Bosskämpfe", "Pfeile oder Stick: wählen     Tab / LB / L1: Kampfart     Bestätigen: kämpfen     Zurück: schließen", "Noch kein Boss für einen Rückkampf", "Treffer kassiert: {0}", "Sieg", "Niederlage", "Kampf abgebrochen", "Kampfliste", "Öffnet auf einer Bank die Liste besiegter Bosse. Sie ist auch im Pausenmenü.", "Leben des Bosses", "Wie viel Leben ein Boss im Rückkampf hat. Die Kampfphasen passen sich an. Gilt nicht für Endbosse.", "Schaden des Bosses", "Wie viele Masken ein Treffer des Bosses im Rückkampf zusätzlich kostet. Im Kampf ohne Treffer spielt das keine Rolle. Gilt nicht für Endbosse.", "Noch keine Ergebnisse", "Bestzeit", "Ohne Treffer", "Siege", "Neuer Rekord", "Noch einmal", "Anderen Boss wählen", "Verlassen", "Normaler Kampf", "Kampfart", "Im Kampf ohne Treffer beendet der erste Treffer den Versuch sofort. Die Kampfart lässt sich auch in der Liste ändern." },
            ["es"] = new[] { "Revancha de jefes", "Flechas o stick: elegir     Tab / LB / L1: tipo de combate     Confirmar: luchar     Atrás: cerrar", "Aún no hay jefes para la revancha", "golpes recibidos: {0}", "Victoria", "Derrota", "Combate abandonado", "Lista de combates", "En un banco, abre la lista de jefes derrotados. También está en el menú de pausa.", "Salud del jefe", "Cuánta salud tiene el jefe en la revancha. Las fases se ajustan a ella. No afecta a los jefes finales.", "Daño del jefe", "Cuántas máscaras de más quita un golpe del jefe en la revancha. En el combate sin golpes no influye. No afecta a los jefes finales.", "Aún sin resultados", "Mejor tiempo", "Sin golpes", "Victorias", "Nuevo récord", "Repetir", "Elegir otro jefe", "Salir", "Combate normal", "Tipo de combate", "En el combate sin golpes, el primer golpe recibido termina el intento. También se puede cambiar en la lista." },
            ["fr"] = new[] { "Revanche des boss", "Flèches ou stick : choisir     Tab / LB / L1 : type de combat     Valider : combattre     Retour : fermer", "Aucun boss à affronter de nouveau", "coups reçus : {0}", "Victoire", "Défaite", "Combat abandonné", "Liste des combats", "Sur un banc, ouvre la liste des boss vaincus. Elle est aussi dans le menu pause.", "Santé du boss", "La santé du boss pendant la revanche. Les phases du combat s'y adaptent. Sans effet sur les boss finaux.", "Dégâts du boss", "Combien de masques en plus coûte un coup du boss pendant la revanche. Sans importance dans un combat sans dégât. Sans effet sur les boss finaux.", "Aucun résultat", "Meilleur temps", "Sans dégât", "Victoires", "Nouveau record", "Recommencer", "Choisir un autre boss", "Quitter", "Combat normal", "Type de combat", "Dans un combat sans dégât, le premier coup reçu met fin à l'essai. Le type se change aussi dans la liste." },
            ["it"] = new[] { "Rivincita con i boss", "Frecce o levetta: scegli     Tab / LB / L1: tipo di scontro     Conferma: combatti     Indietro: chiudi", "Ancora nessun boss da riaffrontare", "colpi subiti: {0}", "Vittoria", "Sconfitta", "Scontro abbandonato", "Lista degli scontri", "Su una panchina apre la lista dei boss sconfitti. È anche nel menu di pausa.", "Salute del boss", "Quanta salute ha il boss nella rivincita. Le fasi dello scontro si adeguano. Non vale per i boss finali.", "Danni del boss", "Quante maschere in più toglie un colpo del boss nella rivincita. Nello scontro senza colpi non conta. Non vale per i boss finali.", "Ancora nessun risultato", "Tempo migliore", "Senza colpi", "Vittorie", "Nuovo record", "Ripeti", "Scegli un altro boss", "Esci", "Scontro normale", "Tipo di scontro", "Nello scontro senza colpi, il primo colpo subito chiude subito il tentativo. Si può cambiare anche nella lista." },
            ["pt"] = new[] { "Revanche de chefes", "Setas ou analógico: escolher     Tab / LB / L1: tipo de luta     Confirmar: lutar     Voltar: fechar", "Ainda não há chefes para a revanche", "golpes recebidos: {0}", "Vitória", "Derrota", "Luta abandonada", "Lista de lutas", "Em um banco, abre a lista de chefes derrotados. Ela também está no menu de pausa.", "Vida do chefe", "Quanta vida o chefe tem na revanche. As fases da luta acompanham. Não vale para os chefes finais.", "Dano do chefe", "Quantas máscaras a mais um golpe do chefe tira na revanche. Na luta sem golpes não faz diferença. Não vale para os chefes finais.", "Ainda sem resultados", "Melhor tempo", "Sem golpes", "Vitórias", "Novo recorde", "Repetir", "Escolher outro chefe", "Sair", "Luta normal", "Tipo de luta", "Na luta sem golpes, o primeiro golpe recebido encerra a tentativa. Também dá para trocar na lista." },
            ["ru"] = new[] { "Реванш с боссами", "Стрелки или стик: выбор     Tab / LB / L1: вид боя     Подтвердить: в бой     Назад: закрыть", "Пока нет боссов для реванша", "получено ударов: {0}", "Победа", "Поражение", "Бой прерван", "Список боёв", "На скамье открывает список побеждённых боссов. Он есть и в меню паузы.", "Здоровье босса", "Сколько здоровья у босса в реванше. Фазы боя меняются вместе с ним. Не действует на финальных боссов.", "Урон босса", "На сколько масок больше отнимает удар босса в реванше. В бою без урона это не важно. Не действует на финальных боссов.", "Пока нет результатов", "Лучшее время", "Без урона", "Победы", "Новый рекорд", "Ещё раз", "Выбрать другого босса", "Выйти", "Обычный бой", "Вид боя", "В бою без урона первый же удар сразу завершает попытку. Вид боя можно сменить и в списке." },
            ["ja"] = new[] { "ボス再戦", "矢印またはスティック：選択     Tab / LB / L1：戦闘の種類     決定：戦う     戻る：閉じる", "再戦できるボスはまだいない", "被弾：{0}", "勝利", "敗北", "戦闘中断", "再戦リスト", "ベンチで、倒したボスのリストを開く。ポーズメニューからも開ける。", "ボスの体力", "再戦時のボスの体力。戦闘の段階も合わせて変わる。最終ボスには適用されない。", "ボスのダメージ", "再戦時にボスの攻撃で追加で失う仮面の数。ノーダメージ戦では関係ない。最終ボスには適用されない。", "まだ記録なし", "ベストタイム", "ノーダメージ", "勝利数", "新記録", "もう一度戦う", "別のボスを選ぶ", "やめる", "通常戦", "戦闘の種類", "ノーダメージ戦では、一度でも攻撃を受けるとその場で終了する。リストでも切り替えられる。" },
            ["ko"] = new[] { "보스 재대결", "방향키 또는 스틱: 선택     Tab / LB / L1: 전투 종류     확인: 전투     뒤로: 닫기", "아직 재대결할 보스가 없습니다", "피격: {0}", "승리", "패배", "전투 중단", "전투 목록", "벤치에서 처치한 보스 목록을 엽니다. 일시정지 메뉴에도 있습니다.", "보스 체력", "재대결에서 보스의 체력입니다. 전투 단계도 함께 조정됩니다. 최종 보스에는 적용되지 않습니다.", "보스 피해", "재대결에서 보스의 공격이 추가로 깎는 가면 수입니다. 피격 없음 전투에서는 의미가 없습니다. 최종 보스에는 적용되지 않습니다.", "아직 기록 없음", "최고 기록", "피격 없음", "승리 수", "신기록", "다시 싸우기", "다른 보스 선택", "나가기", "일반 전투", "전투 종류", "피격 없음 전투에서는 한 번 맞으면 바로 끝납니다. 목록에서도 바꿀 수 있습니다." },
            ["zh"] = new[] { "首领重战", "方向键或摇杆：选择     Tab / LB / L1：战斗类型     确认：战斗     返回：关闭", "还没有可以重战的首领", "受击：{0}", "胜利", "失败", "战斗中止", "战斗列表", "在长椅上打开已击败首领的列表，也可从暂停菜单打开。", "首领生命", "重战时首领的生命值，战斗阶段会随之调整。对最终首领无效。", "首领伤害", "重战时首领每次攻击额外扣除的面具数。在无伤战中没有影响。对最终首领无效。", "暂无成绩", "最佳时间", "无伤", "胜场", "新纪录", "再战一次", "选择其他首领", "离开", "普通战", "战斗类型", "在无伤战中，第一次受击就会立即结束挑战。也可以在列表中切换。" },
            ["zh_tw"] = new[] { "首領重戰", "方向鍵或搖桿：選擇     Tab / LB / L1：戰鬥類型     確認：戰鬥     返回：關閉", "還沒有可以重戰的首領", "受擊：{0}", "勝利", "失敗", "戰鬥中止", "戰鬥列表", "在長椅上開啟已擊敗首領的列表，也可從暫停選單開啟。", "首領生命", "重戰時首領的生命值，戰鬥階段會隨之調整。對最終首領無效。", "首領傷害", "重戰時首領每次攻擊額外扣除的面具數。在無傷戰中沒有影響。對最終首領無效。", "暫無成績", "最佳時間", "無傷", "勝場", "新紀錄", "再戰一次", "選擇其他首領", "離開", "普通戰", "戰鬥類型", "在無傷戰中，第一次受擊就會立即結束挑戰。也可以在列表中切換。" },
        };

        /// <summary>Spolszczenie podmienia angielską wersję gry, więc polski jest wtedy, gdy gra jest ustawiona na angielski, a spolszczenie włączone.</summary>
        private static string Current
        {
            get
            {
                string code = Language.CurrentLanguage().ToString().ToLowerInvariant();
                if (code == "en") return PolishOn() ? "pl" : "en";
                return all.ContainsKey(code) ? code : "en";
            }
        }

        public static string Of(T text) => all[Current][(int)text];
        public static string Polish(T text) => all["pl"][(int)text];

        public static object[] Tags(T name, T info, string values, params T[] named) => all.SelectMany(l =>
        {
            string dot = l.Key == "pl" ? "" : "." + l.Key;
            var tags = new List<string> { "nazwa" + dot + "=" + l.Value[(int)name] };
            if (named.Length > 0) tags.Add("wartosci" + dot + "=" + string.Join("|", named.Select(t => l.Value[(int)t]).ToArray()));
            if (values != null) tags.Add("wartosci" + dot + "=" + values);
            if (dot != "") { tags.Add("opis" + dot + "=" + l.Value[(int)info]); tags.Add("mod" + dot + "=" + l.Value[(int)T.Mod]); }
            return tags;
        }).Cast<object>().ToArray();

        private static bool PolishOn() => Chainloader.PluginInfos.TryGetValue("pikselyt.silksong.pl", out var info) && (object)info.Instance != null
            && info.Instance.Config.TryGetEntry<bool>("Spolszczenie", "Wlaczone", out var on) && on.Value;
    }
}
