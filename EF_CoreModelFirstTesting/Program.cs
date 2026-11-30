 // See https://aka.ms/new-console-template for more information
using EF_CoreModelFirstTesting;

Console.WriteLine("Hello, World!");
AppDbContext app = new AppDbContext();
//Create
Staff staff = new Staff
{
    StaffName = "Pyaesone Aung"

};
app.Staffs.Add(staff);
app.SaveChanges();

//Read
var items = app.Staffs.ToList();

foreach(var item in items)
{
    Console.WriteLine($"Staff Id: {item.StaffId}, Staff Name: {item.StaffName}");
}

//Update
var staff1 = app.Staffs.Where(x => x.StaffId == 1).FirstOrDefault();
if( staff1 != null)
{
    staff1.StaffName = "Foe la min";
    app.SaveChanges();
}
else 
{ 
    Console.WriteLine("Staff Not Found");
}

//Delete
var staff2 = app.Staffs.Where(x => x.StaffId == 4).FirstOrDefault();
if (staff2 != null)
{
    app.Staffs.Remove(staff2);
    app.SaveChanges();
}
else
{
    Console.WriteLine("Staff Not Found");
}
