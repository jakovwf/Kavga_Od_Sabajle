using System;

namespace Game.Domain
{
    /// <summary>
    /// Limit runde: najveca ukupna steta koju igrac moze da primi u jednoj rundi,
    /// iz bilo kog izvora (AIPS, pogl. 6). Vece 4 · Ponoc 7 · Sabajle 10, pa +2 svake sledece runde.
    /// </summary>
    public static class RoundLimit
    {
        public const int FirstMidnightRound = 4;
        public const int FirstDawnRound = 7;

        public const int EveningLimit = 4;
        public const int MidnightLimit = 7;
        public const int DawnLimit = 10;

        /// <summary>Za koliko limit raste u svakoj rundi Sabajla posle prve.</summary>
        public const int DawnIncreasePerRound = 2;

        /// <summary>Etapa kojoj pripada runda (runde se broje od 1).</summary>
        public static Stage StageOf(int round)
        {
            EnsureValid(round);

            if (round < FirstMidnightRound) return Stage.Evening;
            if (round < FirstDawnRound) return Stage.Midnight;
            return Stage.Dawn;
        }

        /// <summary>Da li je runda prva u svojoj etapi (biranje meraka, vucenje 2 karte).</summary>
        public static bool IsFirstRoundOfStage(int round)
        {
            EnsureValid(round);
            return round == 1 || round == FirstMidnightRound || round == FirstDawnRound;
        }

        /// <summary>Limit runde za datu rundu (runde se broje od 1).</summary>
        public static int For(int round)
        {
            switch (StageOf(round))
            {
                case Stage.Evening:
                    return EveningLimit;
                case Stage.Midnight:
                    return MidnightLimit;
                default:
                    return DawnLimit + (round - FirstDawnRound) * DawnIncreasePerRound;
            }
        }

        /// <summary>
        /// Osnovni limit etape (bez rasta u Sabajlu). Koristi se npr. kao gornja granica za Ceh.
        /// </summary>
        public static int ForStage(Stage stage)
        {
            switch (stage)
            {
                case Stage.Evening: return EveningLimit;
                case Stage.Midnight: return MidnightLimit;
                case Stage.Dawn: return DawnLimit;
                default: throw new ArgumentOutOfRangeException(nameof(stage), stage, "Nepoznata etapa.");
            }
        }

        /// <summary>Primenjuje limit na ukupnu stetu u rundi; visak se ponistava.</summary>
        public static int Clamp(int damageTakenThisRound, int round)
        {
            if (damageTakenThisRound < 0)
                throw new ArgumentOutOfRangeException(nameof(damageTakenThisRound), damageTakenThisRound, "Steta ne moze biti negativna.");

            return Math.Min(damageTakenThisRound, For(round));
        }

        private static void EnsureValid(int round)
        {
            if (round < 1)
                throw new ArgumentOutOfRangeException(nameof(round), round, "Runde se broje od 1.");
        }
    }
}
