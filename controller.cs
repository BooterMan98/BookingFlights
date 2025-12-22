
using System.Reflection;

class Controller
{
  private User? CurrentUser { get; set; }

  public void firstAction()
  {
    string firstName = AskforStringInput("Please enter your first name:");
    
  }


  private static string AskforStringInput(string prompt)
  {
    while (true) {
      Console.WriteLine(prompt);
      var input = Console.ReadLine();

      if (!String.IsNullOrWhiteSpace(input))
        return input;
      
      Console.WriteLine("Input not valid. Try again.");
    }
  }


}