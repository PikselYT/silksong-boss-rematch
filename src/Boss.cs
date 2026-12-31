using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace PikselytMod
{
    /// <summary>Jedna walka do powtórzenia: gdzie jest arena i co gra musi „zapomnieć", żeby boss znów tam stał.</summary>
    internal class Boss
    {
        /// <summary>Nazwa wpisu w dzienniku łowcy, z niego bierze się imię w języku gry.</summary>
        public string Journal, Scene, Gate;
        /// <summary>Przełącznik, który gra ustawia po wygranej. Po nim widać, że gracz już tego bossa pokonał.</summary>
        public string Defeated;
        /// <summary>Przełączniki „już spotkany": ustawione skracają wejście bossa.</summary>
        public string[] Encountered = new string[0];
        /// <summary>Przełączniki świata, które chowają bossa, np. wydarzenia trzeciego aktu.</summary>
        public string[] Hiding = new string[0];
        /// <summary>Obiekty bossa, których dotyczy skalowanie.</summary>
        public string[] Enemies;
        /// <summary>Automat areny „obiekt/nazwa", jego stany przed walką i po wygranej. Null, gdy arena to zwykły BattleScene.</summary>
        public string Control;
        public string[] Idle, Over;
        /// <summary>Sceny, których zapamiętany stan trzeba wyczyścić.</summary>
        public string[] Rooms;
        /// <summary>Końcowych bossów nie skalujemy.</summary>
        public bool Final;
        /// <summary>Miejsce tuż przed areną, w którym Hornet zaczyna. Wchodząc dalej, sama uruchamia walkę.</summary>
        public Vector2 Start;

        /// <summary>Mniej więcej w kolejności, w jakiej spotyka się ich w grze.</summary>
        public static readonly Boss[] All =
        {
            new Boss { Checked = true, Journal = "Mossbone Mother", Scene = "Tut_03", Gate = "top1", Start = new Vector2(38, 17.5f), Defeated = "defeatedMossMother",
                Encountered = new[] { "encounteredMossMother" }, Hiding = new[] { "blackThreadWorld" }, Enemies = new[] { "Mossbone Mother" },
                Control = "Mossbone Mother/Control", Idle = new[] { "Init", "Dormant", "Check Hero in Room", "Return Ready" }, Over = new[] { "End" }, Rooms = new[] { "Tut_03" } },
            new Boss { Journal = "Bone Beast", Scene = "Bone_05", Gate = "left1", Start = new Vector2(75, 3.5f), Defeated = "defeatedBellBeast",
                Encountered = new[] { "encounteredBellBeast" }, Hiding = new[] { "blackThreadWorld", "bellCentipedeAppeared" }, Enemies = new[] { "Bone Beast" },
                Control = "Bone Beast/Control", Idle = new[] { "Init", "Dormant" }, Over = new[] { "Death Broadcast" }, Rooms = new[] { "Bone_05", "Bone_05_boss" } },
            new Boss { Journal = "Skull King", Scene = "Bone_15", Gate = "left1", Start = new Vector2(70, 14.5f), Defeated = "skullKingDefeated",
                Encountered = new[] { "skullKingAwake" }, Hiding = new[] { "skullKingInvaded", "skullKingWillInvade", "blackThreadWorld" }, Enemies = new[] { "Skull King" },
                Control = "Skull King/Behaviour", Idle = new[] { "Init", "State Check", "In Roof" }, Over = new[] { "Die" }, Rooms = new[] { "Bone_15" } },
            new Boss { Journal = "Lace", Scene = "Bone_East_12", Gate = "left1", Start = new Vector2(83.5f, 7.5f), Defeated = "defeatedLace1",
                Encountered = new[] { "encounteredLace1" }, Hiding = new[] { "laceLeftDocks", "visitedCitadel", "encounteredLace1Grotto" }, Enemies = new[] { "Lace Boss1" },
                Control = "Lace Boss1/Control", Idle = new[] { "Pause", "Init", "Use Wall Range?", "Grotto Refight Setup", "Dormant", "Block Voice", "Dormant Block", "Dormant Blocked Idle" }, Over = new string[0], Rooms = new[] { "Bone_East_12" } },
            new Boss { Journal = "Dock Guard Thrower", Scene = "Dock_09", Gate = "left1", Start = new Vector2(9, 7.5f), Defeated = "defeatedDockForemen",
                Encountered = new[] { "encounteredDockForemen" }, Enemies = new[] { "Dock Guard Slasher", "Dock Guard Thrower" },
                Control = "Boss Scene/Control", Idle = new[] { "Pause", "Init", "Battle Ready", "Wait until Hero In Arena" }, Over = new[] { "End Pause", "Lava End", "Finish" }, Rooms = new[] { "Dock_09" } },
            new Boss { Checked = true, Journal = "Bone Hunter Trapper", Scene = "Bone_East_18b", Gate = "left1", Start = new Vector2(150, 5.5f), Defeated = "defeatedAntTrapper",
                Encountered = new[] { "encounteredAntTrapper" }, Enemies = new[] { "Bone Hunter Trapper" },
                Control = "Boss Scene/Control", Idle = new[] { "Pause", "Init", "Encountered", "Unencountered", "Idle 2", "Idle", "Wait For Bench Break" }, Over = new[] { "End Pause", "End Battle" }, Rooms = new[] { "Bone_East_18b" } },
            new Boss { Checked = true, Journal = "Bone Flyer Giant", Scene = "Ant_19", Gate = "left1", Start = new Vector2(72, 34.5f), Defeated = "defeatedBoneFlyerGiant",
                Hiding = new[] { "blackThreadWorld" }, Enemies = new[] { "Bone Flyer Giant" },
                Control = "Boss Scene/Control", Idle = new[] { "Init", "Idle", "Early Start Range" }, Over = new[] { "Defeated Pause", "End" }, Rooms = new[] { "Ant_19" } },
            new Boss { Checked = true, Journal = "Splinter Queen", Scene = "Shellwood_18", Gate = "left1", Start = new Vector2(38, 9), Defeated = "defeatedSplinterQueen",
                Encountered = new[] { "encounteredSplinterQueen" }, Enemies = new[] { "Splinter Queen" },
                Control = "Boss Scene/Battle Control", Idle = new[] { "Pause", "Init", "Idle", "Start Tension" }, Over = new[] { "Defeat Pause", "End" }, Rooms = new[] { "Shellwood_18" } },
            new Boss { Journal = "Vampire Gnat", Scene = "Greymoor_08", Gate = "left2", Start = new Vector2(14, 4.5f), Defeated = "defeatedVampireGnatBoss",
                Encountered = new[] { "encounteredVampireGnatBoss" }, Hiding = new[] { "visitedBellhart", "visitedCitadel", "vampireGnatRequestedAid" }, Enemies = new[] { "Vampire Gnat" },
                Control = "Vampire Gnat Scene/Control", Idle = new[] { "Init", "Garmond Aid?", "Idle" }, Over = new[] { "Killed Gnat" }, Rooms = new[] { "Greymoor_08", "Greymoor_08_boss" } },
            new Boss { Journal = "Spinner Boss", Scene = "Belltown_Shrine", Gate = "top1", Start = new Vector2(42, 27.5f), Defeated = "spinnerDefeated",
                Encountered = new[] { "encounteredSpinner" }, Hiding = new[] { "blackThreadWorld" }, Enemies = new[] { "Spinner Boss" },
                Control = "Boss Scene/Control", Idle = new[] { "Init", "Pause", "Check State", "State 1", "State 2", "Encountered", "Unencountered", "Speak Pause", "Speak Ready" }, Over = new[] { "Defeat", "Sequence End", "Set Sequence Completed" }, Rooms = new[] { "Belltown_Shrine" } },
            new Boss { Journal = "Roachkeeper Chef", Scene = "Dust_Chef", Gate = "left1", Start = new Vector2(34, 35.5f), Defeated = "defeatedRoachkeeperChef",
                Hiding = new[] { "blackThreadWorld" }, Enemies = new[] { "Roachkeeper Chef (1)" },
                Rooms = new[] { "Dust_Chef" } },
            new Boss { Journal = "Phantom", Scene = "Organ_01", Gate = "left1", Start = new Vector2(66, 104.5f), Defeated = "defeatedPhantom",
                Enemies = new[] { "Phantom" },
                Control = "Phantom/Control", Idle = new[] { "Pause", "Init", "Dormant" }, Over = new[] { "Clash Cutscene", "Blood Stream", "Death Steam", "Death Explode", "Fade To Black", "UI Msg", "Set Data" }, Rooms = new[] { "Organ_01" } },
            new Boss { Journal = "Last Judge", Scene = "Coral_Judge_Arena", Gate = "left1", Start = new Vector2(24, 24.5f), Defeated = "defeatedLastJudge",
                Encountered = new[] { "encounteredLastJudge" }, Hiding = new[] { "blackThreadWorld" }, Enemies = new[] { "Last Judge" },
                Control = "Boss Scene/Control", Idle = new[] { "Pause", "Init", "Encountered", "Music", "Out of Range", "In Range" }, Over = new[] { "Defeated Pause" }, Rooms = new[] { "Coral_Judge_Arena" } },
            new Boss { Journal = "Song Knight", Scene = "Hang_17b", Gate = "left1", Start = new Vector2(30, 4.5f), Defeated = "defeatedSongChevalierBoss",
                Encountered = new[] { "encounteredSongChevalierBoss" }, Enemies = new[] { "Song Knight" },
                Control = "Song Knight/Control", Idle = new[] { "Pause", "Get Ref", "Init", "Encountered", "Enc Dormant", "Sleeping", "Hornet Call", "Call End" }, Over = new string[0], Rooms = new[] { "Hang_17b" } },
            new Boss { Journal = "Song Heavy Sentry", Scene = "Hang_04", Gate = "left1", Start = new Vector2(7.5f, 4.5f), Defeated = "hang04Battle",
                Hiding = new[] { "blackThreadWorld" }, Enemies = new[] { "Song Heavy Sentry", "Song Heavy Sentry (2)", "Song Heavy Sentry (3)" },
                Rooms = new[] { "Hang_04", "Hang_04_boss" } },
            new Boss { Journal = "Conductor Boss", Scene = "Ward_02", Gate = "bot1", Start = new Vector2(72, 9.5f), Defeated = "wardBossDefeated",
                Encountered = new[] { "wardBossEncountered", "wardBossHatchOpened" }, Enemies = new[] { "Conductor Boss" },
                Control = "Boss Scene/Control", Idle = new[] { "Init", "Idle" }, Over = new[] { "Death Steam", "Death Explode", "Silk Heart", "Battle End", "Open Gate" }, Rooms = new[] { "Ward_02", "Ward_02_boss" } },
            new Boss { Checked = true, Journal = "Clockwork Dancer", Scene = "Cog_Dancers", Gate = "right1", Start = new Vector2(52, 9), Defeated = "defeatedCogworkDancers",
                Encountered = new[] { "encounteredCogworkDancers" }, Hiding = new[] { "blackThreadWorld" }, Enemies = new[] { "Dancer A", "Dancer B" },
                Control = "Dancer Control/Control", Idle = new[] { "Init", "Deactivate Positions", "Encountered?", "Dormant" }, Over = new[] { "Final Kill", "End" }, Rooms = new[] { "Cog_Dancers", "Cog_Dancers_boss" } },
            new Boss { Journal = "Trobbio", Scene = "Library_13", Gate = "left1", Start = new Vector2(52, 14.5f), Defeated = "defeatedTrobbio",
                Encountered = new[] { "encounteredTrobbio" }, Hiding = new[] { "blackThreadWorld" }, Enemies = new[] { "Trobbio" },
                Control = "Trobbio/Control", Idle = new[] { "Init", "State", "Wait", "Wait Refight" }, Over = new[] { "Death Hit", "Death Fling", "Death Air", "Death Land" }, Rooms = new[] { "Library_13" } },
            new Boss { Checked = true, Journal = "Slab Fly Broodmother", Scene = "Slab_16b", Gate = "left1", Start = new Vector2(65.6f, 10.2f), Defeated = "defeatedBroodMother",
                Enemies = new[] { "Slab Fly Broodmother" }, Rooms = new[] { "Slab_16b" } },
            new Boss { Journal = "Swamp Shaman", Scene = "Shadow_18", Gate = "right1", Start = new Vector2(82, 7.5f), Defeated = "DefeatedSwampShaman",
                Enemies = new[] { "Swamp Shaman" },
                Rooms = new[] { "Shadow_18" } },
            new Boss { Journal = "Crawfather", Scene = "Room_CrowCourt_02", Gate = "top1", Start = new Vector2(42, 75.5f), Defeated = "defeatedCrowCourt",
                Encountered = new[] { "encounteredCrowCourt" }, Enemies = new[] { "Crawfather" },
                Rooms = new[] { "Room_CrowCourt_02" } },
            new Boss { Journal = "Roof Crab", Scene = "Crawl_04", Gate = "right1", Start = new Vector2(145, 3.5f), Defeated = "roofCrabDefeated",
                Encountered = new[] { "roofCrabEncountered" }, Hiding = new[] { "blackThreadWorld" }, Enemies = new[] { "Roof Crab" },
                Control = "Roof Crab/Control", Idle = new[] { "Init", "Dormant", "To Dormant" }, Over = new[] { "Death" }, Rooms = new[] { "Crawl_04" } },
            new Boss { Journal = "Coral Conch Driller Giant", Scene = "Coral_27", Gate = "left1", Start = new Vector2(30, 33.5f), Defeated = "defeatedCoralDrillerSolo",
                Encountered = new[] { "encounteredCoralDrillerSolo" }, Enemies = new[] { "Coral Conch Driller Giant Solo" },
                Rooms = new[] { "Coral_27" } },
            new Boss { Id = "Coral Drillers", Pair = true, Journal = "Coral Conch Driller Giant", Scene = "Coral_11", Gate = "left1", Start = new Vector2(48, 14.5f), Defeated = "defeatedCoralDrillers",
                Encountered = new[] { "encounteredCoralDrillers" }, Hiding = new[] { "blackThreadWorld", "coralDrillerSoloReady" }, Enemies = new[] { "Driller A", "Driller B" },
                Control = "Boss Scene/Control", Idle = new[] { "Pause", "State", "Restart Ready", "Ready" }, Over = new[] { "Kill Final Driller", "Send Mourn Driller", "End Pause", "Battle End" }, Rooms = new[] { "Coral_11" } },
            new Boss { Journal = "Zap Core Enemy", Scene = "Coral_29", Gate = "left1", Start = new Vector2(186, 24.5f), Defeated = "defeatedZapCoreEnemy",
                Enemies = new[] { "Zap Core Enemy" },
                Control = "Zap Core Enemy/Control", Idle = new[] { "Init", "Dormant" }, Over = new[] { "Death Hit", "Steam", "Blow", "Open Arena" }, Rooms = new[] { "Coral_29" } },
            new Boss { Journal = "Coral Warrior Grey", Scene = "Coral_39", Gate = "right1", Start = new Vector2(156, 7.5f), Defeated = "defeatedGreyWarrior",
                Encountered = new[] { "wokeGreyWarrior" }, Enemies = new[] { "Coral Warrior Grey" },
                Control = "Coral Warrior Grey/Control", Idle = new[] { "Init", "Start State", "Sleep", "Refight Ready" }, Over = new[] { "Die" }, Rooms = new[] { "Coral_39" } },
            new Boss { Journal = "Cloverstag White", Scene = "Clover_19", Gate = "left1", Start = new Vector2(10, 12.5f), Defeated = "defeatedWhiteCloverstag",
                Encountered = new[] { "encounteredWhiteCloverstag" }, Enemies = new[] { "Cloverstag White Boss" },
                Control = "Cloverstag White Boss/Control", Idle = new[] { "Init", "Start Rest", "Rest", "Breathe" }, Over = new string[0], Rooms = new[] { "Clover_19" } },
            new Boss { Journal = "Seth", Scene = "Shellwood_22", Gate = "door1", Start = new Vector2(80, 6.5f), Defeated = "defeatedSeth",
                Encountered = new[] { "encounteredSeth" }, Enemies = new[] { "Seth" },
                Control = "Seth/Control", Idle = new[] { "Pause", "Init", "Dormant", "Set Refight", "Rest Idle", "Convo Check", "Convo 1", "Convo Repeat", "Taunt Check 2", "Sing", "Sing End" }, Over = new[] { "Death" }, Rooms = new[] { "Shellwood_22" } },
            new Boss { Journal = "Pirate Boss Kelp", Scene = "Bay_Cave_11", Gate = "left1", Start = new Vector2(160, 52.5f), Defeated = "defeatedKelpPirateCrew",
                Encountered = new[] { "encounteredKelpPirateCrew" }, Enemies = new[] { "Bay Pirate Hulk Kelp Variant" },
                Rooms = new[] { "Bay_Cave_11" } },
            new Boss { Journal = "Blueblood Angel", Scene = "Bay_Cave_10", Gate = "right1", Start = new Vector2(62, 12.5f), Defeated = "defeatedBlueAngel",
                Encountered = new[] { "encounteredBlueAngel" }, Enemies = new[] { "Blue Angel" },
                Control = "Boss Scene/Intro Sequence", Idle = new[] { "Init", "Unencountered", "Encountered" }, Over = new[] { "Fade Arena Out" }, Rooms = new[] { "Bay_Cave_10" } },
            new Boss { Journal = "Gull Boss", Scene = "Bay_Island_Pillars", Gate = "door_fastTravelExit", Start = new Vector2(99.8f, 175.5f), Defeated = "defeatedBayGull",
                Enemies = new[] { "Bay Gull Huge" },
                Control = "Bay Gull Huge/Control", Idle = new[] { "Init", "Rest" }, Over = new string[0], Rooms = new[] { "Bay_Island_Pillars" } }
        };

        /// <summary>Tylko do prób: pokazuje też walki, których jeszcze nikt nie przeszedł w grze.</summary>
        public static bool ShowAll;

        public static IEnumerable<Boss> Beaten() => All.Where(b => (b.Checked || ShowAll) && b.IsDefeated);

        /// <summary>Wpis w dzienniku łowcy: ikona, portret, imię i opis w języku gry.</summary>
        public EnemyJournalRecord Entry => EnemyJournalManager.GetRecord(Journal);

        /// <summary>Walka przeszła próbę w grze. Pozostałych nie ma na liście.</summary>
        public bool Checked;

        /// <summary>Walka z dwoma takimi samymi bossami, gdy z jednym jest osobna.</summary>
        public bool Pair;

        /// <summary>Pod tą nazwą leżą rekordy. Własna tylko tam, gdzie dwie walki mają ten sam wpis w dzienniku.</summary>
        public string Id;
        public string Key => Id ?? Journal;

        public string Name => (Entry ? Entry.DisplayName.ToString() : Journal) + (Pair ? " x2" : "");

        public bool IsDefeated
        {
            get => (bool)Field(Defeated).GetValue(PlayerData.instance);
        }

        /// <summary>Działa tylko w pamięci. Wołać dopiero, gdy zapis jest zablokowany, a stan sprzed walki odłożony.</summary>
        public void Forget()
        {
            Field(Defeated).SetValue(PlayerData.instance, false);
            foreach (string h in Hiding) Field(h).SetValue(PlayerData.instance, false);
            foreach (string e in Encountered) Field(e).SetValue(PlayerData.instance, true);
            SceneData.instance.PersistentBools.Mutate(d =>
            {
                if (Rooms.Any(r => string.Equals(r, d.SceneName, StringComparison.OrdinalIgnoreCase)) && d.ID.StartsWith("Battle", StringComparison.OrdinalIgnoreCase)) d.Value = false;
            });
        }

        private static FieldInfo Field(string name) =>
            typeof(PlayerData).GetField(name) ?? throw new MissingFieldException("PlayerData." + name);
    }
}
