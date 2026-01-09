// See https://aka.ms/new-console-template for more information
using System.Text;
using AirportBookingApp.ConsoleApp;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Controller controller = new();

controller.FirstAction();
controller.Salute();
bool continueApp;
do
{
  continueApp = controller.AskForCmdAndExec();
} while (continueApp);