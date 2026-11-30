// See https://aka.ms/new-console-template for more information



using Database_EFcore_DBFirst.AppDbContextModels;

Console.WriteLine("Hello, World!");
AppDbContext app = new AppDbContext();
var items=app.TblStaffs.ToList();

foreach(var item in items)
{
    Console.WriteLine($"ID   {item.Id} : Name    {item.Name}");

}

