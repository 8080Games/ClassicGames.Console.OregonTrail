using ClassicGames.Console;
using ClassicGames.Engine;
using ClassicGames.Games;

namespace ClassicGames.Console.OregonTrail;

class Program
{
    static void Main(string[] args)
    {
        var runner = new OregonTrailRunner();
        runner.Run();
    }
}

class OregonTrailRunner : ConsoleGameRunner
{
    protected override GameEngine CreateGame()
    {
        return OregonTrailGame.CreateGame();
    }
}
