// See https://aka.ms/new-console-template for more information
using DapperTesting;

Console.WriteLine("Hello, World!");
Service app= new Service();
StudentMap student = new StudentMap
{
    StudentName = "Foe La Min",
    FatherName = "U Aung",
    StudentNo = "S-001",
    Email = "foe@gamil.com",
    DateOfBirth = new DateTime(2000, 12, 1),
    MobileNo = "09428265"
};
app.Create(student);
app.Read();
