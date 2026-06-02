namespace RainbowScientist.Core
{
    /// <summary>
    /// Represents the current overall state of the game flow.
    /// </summary>
    public enum GameState
    {
        Intro,             // Camera zoom and scene presentation
        InfoGuide,         // Sequential VIBGYOR highlighting to teach the order
        PrimaryColoring,   // Coloring Red, Yellow, and Blue directly
        SecondaryMixing,   // Color panel multiple-selection and mixing in bucket
        OutroVictory       // UI exit, scene coloring, and victory celebration
    }

    /// <summary>
    /// Represents the VIBGYOR colors of the rainbow.
    /// </summary>
    public enum VIBGYORColor
    {
        Violet,
        Indigo,
        Blue,
        Green,
        Yellow,
        Orange,
        Red,
        None
    }
}
