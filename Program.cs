// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
var list = Reposository.GetAllFlights();

var oldUserList = Reposository.GetUsers();
var algo = Reposository.Read();
Reposository.SaveData(list);

List<User> users = [
  new()
    {
      FirstName = "Admin",
      LastName = "Admin",
      Role = UserType.Admin
    },
  new()
    {
      FirstName = "César",
      LastName = "Paulangelo",
    },
];

Reposository.SaveData(users);