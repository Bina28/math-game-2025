using MathGame.Game;
using MathGame.History;
using MathGame.UI;


var ui = new UserConsoleInterface();
var history =new  HistoryService();
var engine = new GameEngine(ui, history);
var controller = new GameController(ui, engine, history);

var name = controller.GetUserNameInput();
controller.ShowWelcomeMessage(ref name);
controller.Run();