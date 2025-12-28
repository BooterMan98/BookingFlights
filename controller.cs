
using System.Reflection;
using System.Collections.Generic;

using System.Linq;
using System.ComponentModel.DataAnnotations;

using AirportBookingApp.Domain;

class Controller
{
  private User? CurrentUser { get; set; }

  public void FirstAction()
  {
    while (CurrentUser == null)
    {    
      string firstName = AskforStringInput("Please enter your first name:");
      var users = Reposository.GetUsers();
      
      var usersWithName = users
        .Where(user => user.FirstName == firstName);
        // .Select(user => user);
      var count = usersWithName.Count();
      if (count == 1)
      {
        CurrentUser = usersWithName.First();
        return;
      }
      string lastName = AskforStringInput("Please enter your last name:");
      var usersWithNameAndLastName = users
        .Where(user => user.FirstName == firstName && user.LastName == lastName);
        // .Select(user => user);
      
      if (usersWithNameAndLastName.Count() == 1)
      {
        CurrentUser = usersWithNameAndLastName.First();
        return;
      }
      if (!usersWithName.Any() && !usersWithNameAndLastName.Any())
      {
        
        string answer = AskforStringInput($"""
        User not found. Do you want to create a new user with the folowing information?
        First Name : {firstName}
        Last Name: {lastName}
        Answer 'y' to create the new user.
        """);

        if ( answer == "y")
        {
          User newUser = new()
          {
            FirstName = firstName,
            LastName = lastName
          };
          CurrentUser = newUser;
          users.Add(newUser);
          Reposository.SaveData(users);
        }
      }
    }

  }

  public void DisplayCommands()
  {
    if (CurrentUser is null) return;
    switch (CurrentUser.Role) {
      case UserType.Client:
        {
          break;
        }
      case UserType.Admin:
        {
          break;
        }
    }
  }

  public void salute()
  {
    if (CurrentUser is null) return;
  
    Console.WriteLine($"Hello {CurrentUser.FirstName} {CurrentUser.LastName}!");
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