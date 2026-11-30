# What is ClassLibrary ?

+Class Library တစ်ခုထဲမှာ Class များ၊ Interface များ၊ Methods များနှင့် Business Logic  များကို ရေးသားသိမ်းဆည်းထားနိုင်ပါတယ်။

+၎င်းကို သီးသန့် run လို့မရပါ (No Main method entry point for direct execution)။

+သို့သော် အခြားသော project များ (ဥပမာ- ASP.NET Core Web API, Console Application, Windows Forms, MAUI စသည်ဖြင့်) က ဤ Class Library ကို Reference ချိတ်ဆက်ခေါ်ယူပြီး အသုံးပြုရပါတယ်။

------------------------------------------------------------------------------------------
# Requirement

1. microsot.EntityframeworkCore           
2. ------- -----             ---.Design    
3. -------------             ---.Tool      
5. -------------             ---.Sql Server

note: _this is  ClassLibrary

------------------------------------------------------------------------------------------
# CMD & start


step_1 +dotnet tool install --global dotnet-ef

step_2 +Rebuild ClassLibrary

step_3 +dotnet ef dbcontext scaffold "Server=.\SQL;Database=CSharpDb;User ID=sa;Password=pyae;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -o AppDbContextModels -c AppDbContext -f
[this cmd is to generate models for database table :if having  a db change ,run cmd another]

step_4 +Add this library to AppProgram with project reference

step_5 +use linq for CRUD in program that reference this library

------------------------------------------------------------------------------------------
