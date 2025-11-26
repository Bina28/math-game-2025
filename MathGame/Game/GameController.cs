using MathGame.History;
using MathGame.Models;
using MathGame.UI;

namespace MathGame.Game;

public class GameController
{
    private readonly IUserInterface _userInterface;
    private readonly GameEngine _engine;
    private readonly IHistoryService _history;

    public GameController(IUserInterface ui, GameEngine engine, IHistoryService history)
    {
        _userInterface = ui;
        _engine = engine;
        _history = history;
    }

  
    public  string GetUserNameInput()
    {
        string? name;
        do
        {
            _userInterface.WriteOutput("Please enter your name");
           
            name = _userInterface.ReadInput();
        }
        while (string.IsNullOrEmpty(name));
        return name;
    }

    public void ShowWelcomeMessage(ref string name)
    {
        DateTime dateTime = DateTime.UtcNow;
        _userInterface.WriteOutput($"Hello {name.ToUpper()} today is {dateTime}. Welcome to the Math game!");
    }

    public void Run()
    {
        while (true)
        {
            _userInterface.WriteOutput(@$"Choose a game you want to play:
             h-{MenuOptions.History}
             m-{MenuOptions.Multiplication}
             d-{MenuOptions.Division}
             a-{MenuOptions.Addition}
             s-{MenuOptions.Subtraction}
             q-{MenuOptions.Quit}
           "
    );

            string? gameInput =_userInterface.ReadInput();

            switch (gameInput?.Trim().ToLower())
            {
                case "h":
                  _history.ShowHistory(_userInterface);
                    _userInterface.ReadKey();
                    break;
                case "m":
                    _engine.PlayGame(MathOperations.multiply, '*', MenuOptions.Multiplication);
                    break;
                case "d":
                    _engine.PlayGame(MathOperations.divide, '/', MenuOptions.Division);
                    break;
                case "a":
                    _engine.PlayGame(MathOperations.add, '+', MenuOptions.Addition);
                    break;
                case "s":
                      _engine.PlayGame(MathOperations.subtract, '-', MenuOptions.Subtraction);
                    break;
                case "q":
                    _userInterface.WriteOutput("Exiting...");
                    Environment.Exit(0);
                    break;
                default:
                    _userInterface.WriteOutput("Invlaid input");
                    break;
            }
            _userInterface.Clear();
 
        }
    }
   

}
