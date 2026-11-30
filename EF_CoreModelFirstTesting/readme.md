# What is EFCore ?

+_EF Core (Entity Framework Core) ဆိုတာ Microsoft က ထုတ်လုပ်ထားတဲ့ Open-source, Lightweight နဲ့ Cross-platform သုံးလို့ရတဲ့ ORM (Object-Relational Mapper) Framework တစ်ခု ဖြစ်ပါတယ်.

# What is ORM  (Entity Framework Core working) ?

+_ပုံမှန်အားဖြင့် Database နဲ့ အလုပ်လုပ်တဲ့အခါ SELECT, INSERT, UPDATE, DELETE စတဲ့ SQL Queries တွေကို တိုက်ရိုက် ရေးသားရပါတယ်။

+_EF Core သုံးလိုက်တဲ့အခါ C# ရဲ့ Classes/Objects တွေကို Database ထဲက Tables/Columns တွေနဲ့ တိုက်ရိုက် ချိတ်ဆက် (Map) ပေးသွားတာကြောင့် SQL စာကြောင်းတွေ အများကြီး လိုက်ရေးစရာ မလိုတော့ဘဲ C# Code (LINQ) နဲ့ပဲ Data တွေကို CRUD (Create, Read, Update, Delete) လုပ်နိုင်သွားပါတယ်။

# What is LINQ ?
can learn ==> https://sannlynnhtun.gitbook.io/dotnet-developer/front-end-development


----------------------------------------------------------------------------------
# Requirement

1 microsot.EntityframeworkCore<br>
2        -----             ---.Design <br>
3        -----             ---.Tool <br>
4        -----             ---.Sql Server <br>
5 mapping class[Entity class]

-----------------------------------------------------------------------------------
step_1 -Make SqlConnectionStringBuilder in DbContext class <br>  
step_2 -map with class                                     <br>
step_3 -use linq for CRUD

-----------------------------------------------------------------------------------
# Note
1_what is first or default ?

FirstOrDefault() ဆိုသည်မှာ LINQ (Language Integrated Query) method တစ်ခုဖြစ်ပြီး၊ collection သို့မဟုတ် list တစ်ခုအတွင်းမှ ပထမဆုံး element သို့မဟုတ် သတ်မှတ်ထားသော condition နှင့် ကိုက်ညီသည့် ပထမဆုံး element ကို ရှာဖွေထုတ်ယူရန် အသုံးပြုပါသည်။

data (element) တွေ့ရှိပါက: အဆိုပါ ပထမဆုံး element ကို ပြန်ပေးသည်။

data မတွေ့ရှိပါက (သို့မဟုတ်) list က အလွတ် (empty) ဖြစ်နေပါက: Error တက်မသွားဘဲ သက်ဆိုင်ရာ data type ရဲ့ Default Value ကို ပြန်ပေးသည်။

   +Reference types (ဥပမာ- string, class object) တွေအတွက်ဆိုရင် null ကို ပြန်ပေးသည်။

   +Value types (ဥပမာ- int, long) တွေအတွက်ဆိုရင် 0 (သို့မဟုတ် သက်ဆိုင်ရာ default value) ကို ပြန်ပေးသည်။

2_why we use ?

  +Prevent Exceptions:
အကယ်၍ First() ကိုပဲ သုံးပြီး ရှာတဲ့အခါ data မရှိခဲ့ရင် InvalidOperationException ဆိုတဲ့ error တက်ပြီး program ရပ်သွားနိုင်ပါတယ်။
ဒါပေမဲ့ FirstOrDefault() ကို သုံးရင်တော့ error မတက်ဘဲ null သို့မဟုတ် 0 ကိုသာ ငြိမ်သက်စွာ ပြန်ပေးတဲ့အတွက် code ပိုလုံခြုံသွားပါတယ်။ (Safe navigation)

  +Safe & Concise:
Collection တစ်ခုထဲမှာ ကိုယ်လိုချင်တဲ့ အချက်အလက် ရှိမရှိ အရင် စစ်ဆေးစရာမလိုဘဲ တခါတည်း ရှာဖွေနိုင်ပြီး ရလာတဲ့တန်ဖိုးက null ဟုတ်မဟုတ် စစ်ဆေးရုံပါပဲ။