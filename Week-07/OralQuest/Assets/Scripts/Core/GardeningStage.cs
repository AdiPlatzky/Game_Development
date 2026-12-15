/// <summary>
/// The jobs of the garden. Which mouth movement carries each one is a game design choice
/// (see <see cref="GardeningStageCatalog"/>), not a clinical claim. The numbers are saved, so a new job
/// goes at the end; the order of the bed steps is <see cref="GardenPlot.Steps"/>.
/// </summary>
public enum GardeningStage
{
    Soil,
    Holes,
    Sow,
    Water,
    Grow,
    Prune,
    Sweep,
    Design,
    Firm,
    TreeRight,
    TreeLeft,
    Whistle,
    FeedDuck,
}
