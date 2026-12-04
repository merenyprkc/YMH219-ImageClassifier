namespace YMH219_ImageClassifier;

internal static class Program
{
    /// <summary>
    /// Uygulamanın ana girdi noktası.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}
