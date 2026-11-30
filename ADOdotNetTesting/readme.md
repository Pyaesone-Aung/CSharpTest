# What is ado.net ?

ADO.NET ဟာ .NET Framework / .NET Core မှာ Built-in ပါဝင်တဲ့ Low-level Data Access Technology (Foundation Base) ဖြစ်ပါတယ်။

1_ Database နဲ့ Connection ဖွင့်တာ၊ Command ပို့တာနဲ့ Reader ဖတ်ပြီး C# Object / Property တွေထဲ တစ်ကြောင်းချင်းစီ Manual Mapping လုပ်ပေးရပါတယ်။

2_ Code ရေးရတာ ပိုရှည်ပြီး Boilerplate Code (မဖြစ်မနေ ထပ်ခါထပ်ခါ ရေးရတဲ့ Code) များပါတယ်။

3_ Database ရဲ့ အောက်ခြေ Layer ကို တိုက်ရိုက် ကိုင်တွယ်တာ ဖြစ်လို့ Speed absolute အမြန်ဆုံး ဖြစ်ပါတယ်။

---------------------------------------------------------
# requirement(nuget package)

1.Microsoft.Data.Client

---------------------------------------------------------

Start

step_1 -Make SqlConnectionStringBuilder 

step_2 -Make SqlConnection obj with SqlConnectionBuilder 

step_3 -Make SqlCommmand obj with query and SqlConnection

step_4 -Open connection 

[step_query -Create SqlDataAdapter(မတူညီတဲ့ ပစ္စည်းနှစ်ခုကို ကြားကနေ ချိတ်ဆက်ပေးတဲ့ ပေါင်းကူးပစ္စည်:) and flow this command to this adapter
-Create dataTable or Dataset to input this adapter only for read]


----------------------------------------------------------
# Code Explatation


.ConnectionString

SqlConnectionStringBuilder Class တွင် ပါဝင်သည့် Property တစ်ခု ဖြစ်ပါတယ်။ 
၎င်းသည် builder ထဲသို့ ထည့်သွင်းထားသော အချက်အလက် အသီးသီးကို
C# နှင့် SQL Server တိုက်ရိုက် နားလည်သည့် စနစ်တကျ စာသား (Connection String) အဖြစ် အလိုအလျောက် ပေါင်းစပ် ပြောင်းလဲပေးပါတယ်။


# using  statement

using ကို အသုံးပြုခြင်းဖြင့် Database Connection များကို ပြန်ပိတ်ရန် မေ့သွားခြင်းမှ 
ကာကွယ်ပေးပြီး Memory/System Resource များကို အလိုအလျောက် သန့်ရှင်းပေးခြင်း ကို ဆိုလိုတာဖြစ်ပါတယ်။
Method ပြီးသည်နှင့် Memory/Resource များကို ချက်ချင်း အလိုအလျောက် သန့်ရှင်းပေးပါသည်။
SqlDataAdapter က Connection ပိတ်နေသေးပါက သူ့ဖာသာသူ အလိုအလျောက် (Automatically) Open လုပ်ပေးပါတယ်။

# Date of Birth

row["DateOfBirth"] != DBNull.Value
ဘာကြောင့် သုံးတာလဲ==> SQL Database ထဲမှ Column တစ်ခုတွင် NULL ဖြစ်နေပါက C# DataTable သည် ၎င်းကို
C# ရဲ့ null အဖြစ် မသိမ်းဆည်းဘဲ System.DBNull.Value ဆိုသည့် Special Object အဖြစ် သိမ်းဆည်းပါတယ်။

မစစ်ပါက ဘာဖြစ်မည်နည်း==> DBNull.Value ကို Convert.ToDateTime() သို့မဟုတ် (DateTime) ဖြင့် တိုက်ရိုက် Data Type ပြောင်းပါက
C# က InvalidCastException Error တက်ပြီး Program Crash ဖြစ်သွားပါမည်။

# using @ sign

SQL Query ထဲမှ @StudentName, @FatherName (SQL Parameters)
Query စာသား၏ အတွင်းပိုင်း Variable များရှေ့တွင် ပါဝင်သော @ (ဥပမာ - @StudentName, @FatherName, @StudentNo) ဖြစ်ပါတယ်။
ဘာကြောင့် သုံးတာလဲ: ၎င်းတို့သည် ADO.NET / SQL Server တွင် Parameter Placeholders (အစားထိုးနေရာများ) ဖြစ်ကြပါတယ်။
SQL Injection Attack ကာကွယ်ခြင်း (Security):
User ထည့်သွင်းလိုက်သည့် Data များကို SQL Query စာသားထဲသို့ တိုက်ရိုက် မပေါင်းစပ်ဘဲ
Parameter အဖြစ် သီးသန့် ပေးပို့သည့်အတွက် Hacker များ SQL Query အား ဖျက်ဆီးမွှေနှောက်ခြင်းမှ ရာနှုန်းပြည့် ကာကွယ်ပေးပါတယ်။


