using MathGame.Models;
using MathGame.UI;

namespace MathGame.History;

public class HistoryService: IHistoryService
{
    private readonly List<GameModel> _games = [];

    public void Add(GameModel gameModel) {
        Console.WriteLine($"{gameModel.DateTime} {gameModel.MenuOptions} {gameModel.Score} added");
   _games.Add(gameModel);
    }
     


    public  void ShowHistory(IUserInterface userInterface)
    {
        if (_games.Count == 0) {
            userInterface.WriteOutput("No games played yet.");
            return;
        }
         
        foreach (var game in _games)
        {
            userInterface.WriteOutput($"Game name: {game.MenuOptions}, score: {game.Score}, date: {game.DateTime}");
        }
    }
}
