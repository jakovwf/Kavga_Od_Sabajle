using Game.Domain;

namespace Game.Tests.Domain;

public class RoundLimitTests
{
    [Theory]
    [InlineData(1, Stage.Evening)]
    [InlineData(3, Stage.Evening)]
    [InlineData(4, Stage.Midnight)]
    [InlineData(6, Stage.Midnight)]
    [InlineData(7, Stage.Dawn)]
    [InlineData(15, Stage.Dawn)]
    public void StageOf_vraca_etapu_po_rundi(int round, Stage expected) =>
        Assert.Equal(expected, RoundLimit.StageOf(round));

    [Theory]
    [InlineData(1, 4)]
    [InlineData(2, 4)]
    [InlineData(3, 4)]
    [InlineData(4, 7)]
    [InlineData(5, 7)]
    [InlineData(6, 7)]
    [InlineData(7, 10)]
    [InlineData(8, 12)]
    [InlineData(9, 14)]
    [InlineData(12, 20)]
    public void For_vraca_limit_iz_tabele(int round, int expected) =>
        Assert.Equal(expected, RoundLimit.For(round));

    [Theory]
    [InlineData(Stage.Evening, 4)]
    [InlineData(Stage.Midnight, 7)]
    [InlineData(Stage.Dawn, 10)]
    public void ForStage_vraca_osnovni_limit_etape(Stage stage, int expected) =>
        Assert.Equal(expected, RoundLimit.ForStage(stage));

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, false)]
    [InlineData(4, true)]
    [InlineData(6, false)]
    [InlineData(7, true)]
    [InlineData(8, false)]
    public void IsFirstRoundOfStage(int round, bool expected) =>
        Assert.Equal(expected, RoundLimit.IsFirstRoundOfStage(round));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Runda_manja_od_1_nije_dozvoljena(int round)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RoundLimit.For(round));
        Assert.Throws<ArgumentOutOfRangeException>(() => RoundLimit.StageOf(round));
    }

    [Fact]
    public void Nepoznata_etapa_nije_dozvoljena() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => RoundLimit.ForStage((Stage)99));

    [Theory]
    [InlineData(3, 1, 3)]    // ispod limita: cela steta
    [InlineData(4, 1, 4)]    // tacno limit
    [InlineData(9, 1, 4)]    // Vece: visak se ponistava
    [InlineData(9, 5, 7)]    // Ponoc
    [InlineData(30, 8, 12)]  // Sabajle, druga runda
    public void Clamp_sece_stetu_na_limit(int damage, int round, int expected) =>
        Assert.Equal(expected, RoundLimit.Clamp(damage, round));

    [Fact]
    public void Clamp_ne_prima_negativnu_stetu() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => RoundLimit.Clamp(-1, 1));

    [Fact]
    public void Garancija_prezivljavanja_iz_dizajna()
    {
        // AIPS, pogl. 3: u najgorem slucaju igrac kroz Vece i Ponoc primi 33 stete,
        // pa sa 35 zivaca sigurno stize do prve runde Sabajla.
        const int startingNerves = 35;
        var worstCase = Enumerable.Range(1, RoundLimit.FirstDawnRound - 1).Sum(RoundLimit.For);

        Assert.Equal(33, worstCase);
        Assert.True(worstCase < startingNerves);
    }
}
