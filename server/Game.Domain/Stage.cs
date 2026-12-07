namespace Game.Domain
{
    /// <summary>
    /// Etapa partije (AIPS, pogl. 4). Na pocetku svake etape igraci biraju merak.
    /// </summary>
    public enum Stage
    {
        /// <summary>Vece: runde 1–3.</summary>
        Evening = 1,

        /// <summary>Ponoc: runde 4–6.</summary>
        Midnight = 2,

        /// <summary>Sabajle: runda 7 i dalje (sudden death).</summary>
        Dawn = 3,
    }
}
