namespace SpilLogikMedAfhaengigheder;

public class RockPaperScissorsGame : IGameEngine
{
    public void Play()
    {
        Console.WriteLine($"Playing game: {GetType().Name}");
    }
}
