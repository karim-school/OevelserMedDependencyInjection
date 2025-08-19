namespace SpilLogikMedAfhaengigheder;

public class GuessNumberGame : IGameEngine
{
    public void Play()
    {
        Console.WriteLine($"Playing game: {GetType().Name}");
    }
}
