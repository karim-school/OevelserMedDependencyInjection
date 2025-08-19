namespace SpilLogikMedAfhaengigheder;

class Program
{
    static void Main(string[] args)
    {
        var gameRunner = new GameRunner(new GuessNumberGame());
        gameRunner.Engine.Play();
        gameRunner.Engine = new RockPaperScissorsGame();
        gameRunner.Engine.Play();
    }
}
