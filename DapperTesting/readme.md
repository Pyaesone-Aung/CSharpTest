# What is Dapper ?
1_Dapper ဆိုတာ Stack Overflow အဖွဲ့က ထုတ်လုပ်ထားတဲ့ Micro-ORM (Object-Relational Mapper) လေး ဖြစ်ပြီး ADO.NET ရဲ့ အပေါ်မှာ Extension Method အဖြစ် ထပ်မံ အုပ်မိုးထားတာ (Wrapper) ဖြစ်ပါတယ်။

2_ADO.NET ရဲ့ လက်ဝင်တဲ့ Boilerplate Code တွေနဲ့ Manual Data Mapping တွေကို Dapper က အလိုအလျောက် (Automatic Mapping) လုပ်ပေးပါတယ်။

3_Dynamic Parameters တွေနဲ့ SQL Queries တွေကို Extension Method format 

Read --> conn.Query<MapClass>(sql_query)

CUD  --> conn.Execute(sql_query,MapClass_obj) နဲ့ လွယ်ကူတိုတောင်းစွာ ရေးနိုင်ပါတယ်။

4_ADO.NET ပေါ်မှာ တည်ဆောက်ထားတာ ဖြစ်လို့ ADO.NET နီးပါး Performance မြန်ဆန်ပါတယ် (95-99% speed)။

---------------------------------------------------------------------
# Requirement(package)

1. dapper
2. microsoft.data.sqlclient
3. mapping class

---------------------------------------------------------------------
Start

step_1 -Make SqlConnectionStringBuilder

step_2 -Create IDbConnection obj with SqlConnectionStringBulider

step_3 -Open connection

step_4 -Read -[IDbConnection_obj.Query(Sql Query)
        CUD  -[IDbConnection_obj.Execute(Sql Query,Map class ]

-----------------------------------------------------------------------------------------