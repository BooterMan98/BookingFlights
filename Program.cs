// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
var list = Reposository.GetAllFlights();

var algo = Reposository.Read();
Reposository.Save(list);