using System.Collections.Generic;
using System.Linq;
using BepInEx.Bootstrap;
using TeamCherry.Localization;

namespace PikselytMod
{
    /// <summary>Wszystkie napisy moda we wszystkich językach gry.</summary>
    internal static class Texts
    {
        internal enum T { Mod, Keys, None, NoHit, Hits, Won, Lost, Left, List, ListInfo, Health, HealthInfo, Damage, DamageInfo, NoRecords, Scale, Best, Clean, Wins, Record, Again, Other, Leave }

        private static readonly Dictionary<string, string[]> all = new Dictionary<string, string[]>
        {
            ["pl"] = new[] { "Walki z bossami", "Strzałki lub gałka: wybór     Zatwierdź: walcz     Cofnij: zamknij", "Nie ma jeszcze bossa do powtórzenia", "bez trafienia", "trafienia: {0}", "Wygrana", "Przegrana", "Walka przerwana", "Lista walk", "Na ławce otwiera listę pokonanych bossów. Lista jest też w menu pauzy.", "Zdrowie bossa", "Ile zdrowia ma boss w powtórce. Fazy walki przesuwają się razem z nim. Nie dotyczy końcowych bossów.", "Obrażenia bossa", "Ile masek zabiera cios bossa w powtórce. Nie dotyczy końcowych bossów.", "Jeszcze bez wyniku", "Zdrowie i ciosy", "Najlepszy czas", "Bez trafienia", "Wygrane", "Nowy rekord", "Powtórz", "Wybierz innego bossa", "Wyjdź" },
            ["en"] = new[] { "Boss Rematch", "Arrows or stick: choose     Confirm: fight     Back: close", "No boss to rematch yet", "no hit", "hits taken: {0}", "Victory", "Defeat", "Fight abandoned", "Fight List", "At a bench, opens the list of beaten bosses. It is also in the pause menu.", "Boss Health", "How much health a boss has in a rematch. Fight phases scale with it. Final bosses are not affected.", "Boss Damage", "How many masks a boss hit takes in a rematch. Final bosses are not affected.", "No results yet", "Health and hits", "Best time", "No hit", "Wins", "New record", "Fight again", "Choose another boss", "Leave" },
            ["de"] = new[] { "Bosskämpfe", "Pfeile oder Stick: wählen     Bestätigen: kämpfen     Zurück: schließen", "Noch kein Boss für einen Rückkampf", "ohne Treffer", "Treffer kassiert: {0}", "Sieg", "Niederlage", "Kampf abgebrochen", "Kampfliste", "Öffnet auf einer Bank die Liste besiegter Bosse. Sie ist auch im Pausenmenü.", "Leben des Bosses", "Wie viel Leben ein Boss im Rückkampf hat. Die Kampfphasen passen sich an. Gilt nicht für Endbosse.", "Schaden des Bosses", "Wie viele Masken ein Treffer des Bosses im Rückkampf kostet. Gilt nicht für Endbosse.", "Noch keine Ergebnisse", "Leben, Schaden", "Bestzeit", "Ohne Treffer", "Siege", "Neuer Rekord", "Noch einmal", "Anderen Boss wählen", "Verlassen" },
            ["es"] = new[] { "Revancha de jefes", "Flechas o stick: elegir     Confirmar: luchar     Atrás: cerrar", "Aún no hay jefes para la revancha", "sin recibir golpes", "golpes recibidos: {0}", "Victoria", "Derrota", "Combate abandonado", "Lista de combates", "En un banco, abre la lista de jefes derrotados. También está en el menú de pausa.", "Salud del jefe", "Cuánta salud tiene el jefe en la revancha. Las fases se ajustan a ella. No afecta a los jefes finales.", "Daño del jefe", "Cuántas máscaras quita un golpe del jefe en la revancha. No afecta a los jefes finales.", "Aún sin resultados", "Salud y daño", "Mejor tiempo", "Sin golpes", "Victorias", "Nuevo récord", "Repetir", "Elegir otro jefe", "Salir" },
            ["fr"] = new[] { "Revanche des boss", "Flèches ou stick : choisir     Valider : combattre     Retour : fermer", "Aucun boss à affronter de nouveau", "sans être touché", "coups reçus : {0}", "Victoire", "Défaite", "Combat abandonné", "Liste des combats", "Sur un banc, ouvre la liste des boss vaincus. Elle est aussi dans le menu pause.", "Santé du boss", "La santé du boss pendant la revanche. Les phases du combat s'y adaptent. Sans effet sur les boss finaux.", "Dégâts du boss", "Combien de masques coûte un coup du boss pendant la revanche. Sans effet sur les boss finaux.", "Aucun résultat", "Santé, dégâts", "Meilleur temps", "Sans dégât", "Victoires", "Nouveau record", "Recommencer", "Choisir un autre boss", "Quitter" },
            ["it"] = new[] { "Rivincita con i boss", "Frecce o levetta: scegli     Conferma: combatti     Indietro: chiudi", "Ancora nessun boss da riaffrontare", "senza subire colpi", "colpi subiti: {0}", "Vittoria", "Sconfitta", "Scontro abbandonato", "Lista degli scontri", "Su una panchina apre la lista dei boss sconfitti. È anche nel menu di pausa.", "Salute del boss", "Quanta salute ha il boss nella rivincita. Le fasi dello scontro si adeguano. Non vale per i boss finali.", "Danni del boss", "Quante maschere toglie un colpo del boss nella rivincita. Non vale per i boss finali.", "Ancora nessun risultato", "Salute e danni", "Tempo migliore", "Senza colpi", "Vittorie", "Nuovo record", "Ripeti", "Scegli un altro boss", "Esci" },
            ["pt"] = new[] { "Revanche de chefes", "Setas ou analógico: escolher     Confirmar: lutar     Voltar: fechar", "Ainda não há chefes para a revanche", "sem levar golpes", "golpes recebidos: {0}", "Vitória", "Derrota", "Luta abandonada", "Lista de lutas", "Em um banco, abre a lista de chefes derrotados. Ela também está no menu de pausa.", "Vida do chefe", "Quanta vida o chefe tem na revanche. As fases da luta acompanham. Não vale para os chefes finais.", "Dano do chefe", "Quantas máscaras um golpe do chefe tira na revanche. Não vale para os chefes finais.", "Ainda sem resultados", "Vida e dano", "Melhor tempo", "Sem golpes", "Vitórias", "Novo recorde", "Repetir", "Escolher outro chefe", "Sair" },
            ["ru"] = new[] { "Реванш с боссами", "Стрелки или стик: выбор     Подтвердить: в бой     Назад: закрыть", "Пока нет боссов для реванша", "без урона", "получено ударов: {0}", "Победа", "Поражение", "Бой прерван", "Список боёв", "На скамье открывает список побеждённых боссов. Он есть и в меню паузы.", "Здоровье босса", "Сколько здоровья у босса в реванше. Фазы боя меняются вместе с ним. Не действует на финальных боссов.", "Урон босса", "Сколько масок отнимает удар босса в реванше. Не действует на финальных боссов.", "Пока нет результатов", "Здоровье, урон", "Лучшее время", "Без урона", "Победы", "Новый рекорд", "Ещё раз", "Выбрать другого босса", "Выйти" },
            ["ja"] = new[] { "ボス再戦", "矢印またはスティック：選択     決定：戦う     戻る：閉じる", "再戦できるボスはまだいない", "ノーダメージ", "被弾：{0}", "勝利", "敗北", "戦闘中断", "再戦リスト", "ベンチで、倒したボスのリストを開く。ポーズメニューからも開ける。", "ボスの体力", "再戦時のボスの体力。戦闘の段階も合わせて変わる。最終ボスには適用されない。", "ボスのダメージ", "再戦時にボスの攻撃で失う仮面の数。最終ボスには適用されない。", "まだ記録なし", "体力と攻撃", "ベストタイム", "ノーダメージ", "勝利数", "新記録", "もう一度戦う", "別のボスを選ぶ", "やめる" },
            ["ko"] = new[] { "보스 재대결", "방향키 또는 스틱: 선택     확인: 전투     뒤로: 닫기", "아직 재대결할 보스가 없습니다", "피격 없음", "피격: {0}", "승리", "패배", "전투 중단", "전투 목록", "벤치에서 처치한 보스 목록을 엽니다. 일시정지 메뉴에도 있습니다.", "보스 체력", "재대결에서 보스의 체력입니다. 전투 단계도 함께 조정됩니다. 최종 보스에는 적용되지 않습니다.", "보스 피해", "재대결에서 보스의 공격이 깎는 가면 수입니다. 최종 보스에는 적용되지 않습니다.", "아직 기록 없음", "체력과 피해", "최고 기록", "피격 없음", "승리 수", "신기록", "다시 싸우기", "다른 보스 선택", "나가기" },
            ["zh"] = new[] { "首领重战", "方向键或摇杆：选择     确认：战斗     返回：关闭", "还没有可以重战的首领", "无伤", "受击：{0}", "胜利", "失败", "战斗中止", "战斗列表", "在长椅上打开已击败首领的列表，也可从暂停菜单打开。", "首领生命", "重战时首领的生命值，战斗阶段会随之调整。对最终首领无效。", "首领伤害", "重战时首领每次攻击扣除的面具数。对最终首领无效。", "暂无成绩", "生命与伤害", "最佳时间", "无伤", "胜场", "新纪录", "再战一次", "选择其他首领", "离开" },
            ["zh_tw"] = new[] { "首領重戰", "方向鍵或搖桿：選擇     確認：戰鬥     返回：關閉", "還沒有可以重戰的首領", "無傷", "受擊：{0}", "勝利", "失敗", "戰鬥中止", "戰鬥列表", "在長椅上開啟已擊敗首領的列表，也可從暫停選單開啟。", "首領生命", "重戰時首領的生命值，戰鬥階段會隨之調整。對最終首領無效。", "首領傷害", "重戰時首領每次攻擊扣除的面具數。對最終首領無效。", "暫無成績", "生命與傷害", "最佳時間", "無傷", "勝場", "新紀錄", "再戰一次", "選擇其他首領", "離開" },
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

        public static object[] Tags(T name, T info, string values) => all.SelectMany(l =>
        {
            string dot = l.Key == "pl" ? "" : "." + l.Key;
            var tags = new List<string> { "nazwa" + dot + "=" + l.Value[(int)name] };
            if (values != null) tags.Add("wartosci" + dot + "=" + values);
            if (dot != "") { tags.Add("opis" + dot + "=" + l.Value[(int)info]); tags.Add("mod" + dot + "=" + l.Value[(int)T.Mod]); }
            return tags;
        }).Cast<object>().ToArray();

        private static bool PolishOn() => Chainloader.PluginInfos.TryGetValue("pikselyt.silksong.pl", out var info) && (object)info.Instance != null
            && info.Instance.Config.TryGetEntry<bool>("Spolszczenie", "Wlaczone", out var on) && on.Value;
    }
}
