using MathGame.Models;
using MathGame.UI;

namespace MathGame.History;

public interface IHistoryService 
{
    void Add(GameModel gameModel);
    void ShowHistory(IUserInterface userInterface);

}
