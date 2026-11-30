# What is API ?
API ဆိုတာ Application Programming Interface ရဲ့ အတိုကောက်ဖြစ်ပြီး Software နှစ်ခု သို့မဟုတ် System နှစ်ခု တစ်ခုနဲ့တစ်ခု ချိတ်ဆက်ပြောဆိုနိုင်အောင် (Data ဖလှယ်နိုင်အောင်) လုပ်ဆောင်ပေးတဲ့ ကြားခံတံတား (Bridge) တစ်ခု ဖြစ်ပါတယ်။
# API making

API Making (သို့မဟုတ် API Development) ဆိုတာ Developer တစ်ယောက်အနေနဲ့ Software တစ်ခုရဲ့ Back-end ဘက်မှာ နေပြီး Client တွေ (Web App, Mobile App, Desktop App) ကနေ လှမ်းခေါ်လို့ရမယ့် လမ်းကြောင်းတွေ (Endpoints) နဲ့ စည်းမျဉ်းတွေကို ရေးသားဖန်တီးရတဲ့ လုပ်ငန်းစဉ် ဖြစ်ပါတယ်။

HTTP Methods တွေဖြစ်တဲ့ GET (ဒေတာလှမ်းတောင်းရန်)၊ POST (ဒေတာအသစ်ပို့ရန်/သိမ်းရန်)၊ PUT/PATCH (ဒေတာပြင်ဆင်ရန်)၊ DELETE (ဒေတာဖျက်ရန်) စတာတွေကို သတ်မှတ်ပေးရပါတယ်။

Database နဲ့ ချိတ်ဆက်ပြီး Business Logic တွေ (ဥပမာ - Login စစ်တာ၊ ငွေလွှဲတာ၊ ဒေတာရှာတာ) ကို တွက်ချက်ပေးပါတယ်။

ထွက်လာတဲ့ ရလဒ်တွေကို JSON သို့မဟုတ် XML ပုံစံနဲ့ ပြန်ထုတ်ပေးပါတယ်။

C# (.NET Core Web API), Java (Spring Boot), Python (Django/FastAPI) စတာတွေကို အသုံးချပြီး API တွေ တည်ဆောက်ကြပါတယ်။

# What is HTTP methods ?

| HTTP Method | CRUD Mapping | Purpose | Body Required? | Idempotent? |
| :--- | :--- | :--- | :--- | :--- |
| **GET** | Read | Retrieves data from the server without modifying state. | No | Yes |
| **POST** | Create | Submits data to create a new resource on the server. | Yes | No |
| **PUT** | Update | Replaces an existing resource entirely with the request payload. | Yes | Yes |
| **PATCH** | Update | Applies partial modifications to an existing resource. | Yes | No |
| **DELETE** | Delete | Removes the specified resource from the server. | No (Optional) | Yes |
| **HEAD** | Read | Retrieves only the HTTP headers of a resource (no response body). | No | Yes |
| **OPTIONS** | Read | Describes communication options and allowed methods for a resource. | No | Yes |
# HTTP status codes
2xx: Success   |   3xx: Redirection   |   4xx: Client Error   |   5xx: Server Error


# Note

+for api testing --> one endpoint - one request model class -one respone model class

--------------------------------------------------------------------------------------------------------------------

# keywrods from program  

# 1_ what is IActionResult	 ?
+ Interface ဖြစ်တယ်	Abstract Class ဖြစ်တယ်
+ HTTP Response အမျိုးမျိုး ပြန်ပေးနိုင်တယ်	HTTP Response အမျိုးမျိုး ပြန်ပေးနိုင်တယ်
+ Return Type အနေနဲ့ သုံးတယ်

# 2_ readonly key word 

+ readonly keyword သည် class သို့မဟုတ် struct ထဲရှိ variable (field) တစ်ခု၏ တန်ဖိုးကို တစ်ကြိမ်တည်းသာ သတ်မှတ်ခွင့်ပြုပြီး၊ နောက်ပိုင်းတွင် ပြောင်းလဲ၍မရအောင် (Immutable ဖြစ်အောင်) ထိန်းချုပ်ပေးသော modifier တစ်ခု ဖြစ်ပါသည်။

+ readonly field can assign only this two places -

  1_Declaration time

  2_in constructor of its class

# What is Domain?

Domain Name ဆိုတာ Website တစ်ခုရဲ့ IP Address ကို လူတွေမှတ်မိလွယ်အောင် ပေးထားတဲ့ အမည်ဖြစ်ပါတယ်။

Examples:
- google.com
- facebook.com
- youtube.com
- microsoft.com
ပုံမှန်အားဖြင့် Computer တွေက IP Address နဲ့ ဆက်သွယ်ကြပါတယ်။ Domain Name ကို IP Address နဲ့ ချိတ်ဆက်ပေးတဲ့ စနစ်ကို DNS (Domain Name System) လို့ခေါ်ပါတယ်။

# Example of domain and port

https://example.com:5001/api/students

Protocol
https       --ဘယ်လိုနည်းလမ်းနဲ့ ဆက်သွယ်မလဲ။

example.com       --Domain -- ဘယ် Server ကို ဆက်သွယ်မလဲ။

5001              --Port Number-- Server ပေါ်က ဘယ် Port ကို ဆက်သွယ်မလဲ။

Endpoint Route    -- /api/students-- ဘယ် API Endpoint ကို ခေါ်မလဲ။

-----------------------------------------------------------------------------------------------------------
# project structure

project(asp.net web api)->controller_folder-->>Controller-> api-->controller empty

# port location

properties_folder--> .json

# Requirements

+ 1_ EFcore db first project for reference



----------------------------------------------------------------------------------------------------------------
