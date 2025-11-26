using MathGame.History;
using MathGame.Models;
using MathGame.UI;
namespace MathGame.Game;

public class GameEngine
{
    private readonly Random random = new();
    private readonly IHistoryService _history;
    public readonly IUserInterface _userInterface;

    public GameEngine(IUserInterface userInterface, IHistoryService historyService)
    {

        _userInterface = userInterface;
        _history = historyService;
    }

    public int GetNumber() => random.Next(1, 9);

    public (int, int) GetDivisibleNumber()
    {
        int a, b;
        do
        {
            a = GetNumber();
            b = GetNumber();

        } while (b == 0 || a % b != 0);
        return (a, b);
    } 


    public void PlayGame(Func<int, int, int> operation, char opSymbol, MenuOptions menu
        )
    {
        int firstNumber, secondNumber;

        if (operation == MathOperations.divide)
        {
            (firstNumber, secondNumber) = GetDivisibleNumber();
        }else
        {
            firstNumber = GetNumber();
            secondNumber = GetNumber();
        }       


        int rightAnswer = operation(firstNumber, secondNumber);
        string? userInput;
        int userNumber;
        int score = 0;

        do
        {
            _userInterface.WriteOutput($"Enter the result {firstNumber} {opSymbol} {secondNumber}");
            userInput = _userInterface.ReadInput();

        } while (!int.TryParse(userInput, out userNumber) || string.IsNullOrEmpty(userInput));

        if (userNumber== rightAnswer)
        {
            ResultMessage(GameResult.RightAnswer);
            score++;
        }
        else
        {
            ResultMessage(GameResult.WrongAnswer);
        }

        _history.Add(new GameModel
        {
            DateTime = DateTime.Now,
            Score = score,
            MenuOptions = menu,
        });

        _userInterface.WriteOutput("Press any key to go back to main menu");
        _userInterface.ReadKey();

    }

    public  void ResultMessage(GameResult result)
    {
        string message = result == GameResult.RightAnswer ?
                "Congratulations! Your answer is correct!"
                : "You're answer is wrong";
        _userInterface.WriteOutput(message);
    }


}
