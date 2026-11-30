// See https://aka.ms/new-console-template for more information
using ADOdotNetTesting;

Console.WriteLine("Hello, World!");

Service sc = new Service();

int result = sc.Create("Aung Aung", "U Aung", "S-001","aung@gmail.com", new DateTime(2000, 12, 1), "09428265");
if(result > 0)
{
    Console.WriteLine("Data Inserted Successfully");
}
else
{
    Console.WriteLine("Data Insertion Failed");
}
sc.Read();
