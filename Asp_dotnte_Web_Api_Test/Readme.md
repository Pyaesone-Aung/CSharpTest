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

# 3_ methods from web api 

| Method | HTTP Status Code | Parameters | Return Type | ရိုးရှင်းသော ရှင်းလင်းချက် (Myanmar Explanation) |
| :--- | :--- | :--- | :--- | :--- |
| **`Ok()`** | `200 OK` | `Ok()`| `OkResult` | Response body အလွတ်ဖြင့် `200 OK` status ကို ပြန်ပို့ပါသည်။ လုပ်ဆောင်ချက် အောင်မြင်ပြီး data ပြန်ပို့ရန် မလိုသည့်အခါ သုံးပါသည်။ |
| **`Ok(object? value)`** | `200 OK` | **`object? value`** (DTO, entity, list, string, anonymous object ) | `OkObjectResult` | `200 OK` status နှင့်အတူ ထည့်ပေးလိုက်သော `value` ကို (အများအားဖြင့် JSON အဖြစ်) response body ထဲတွင် ပြန်ပို့ပေးပါသည်။ |
| **`BadRequest()`** | `400 Bad Request` | `BadRequest()` | `BadRequestResult` | Response body အလွတ်ဖြင့် `400 Bad Request` status ကို ပြန်ပို့ပြီး client ဘက်မှ ပို့လိုက်သော request မမှန်ကန်ကြောင်း ပြောကြားပါသည်။ |
| **`BadRequest(object? error)`** | `400 Bad Request` | **`object? error`** (error message string, custom error object, `ProblemDetails` ) | `BadRequestObjectResult` | `400 Bad Request` status နှင့်အတူ ဘာကြောင့် မှားယွင်းကြောင်း error အသေးစိတ်ကို response body ထဲတွင် ထည့်ပို့ပေးပါသည်။ |
| **`BadRequest(ModelStateDictionary modelState)`** | `400 Bad Request` | **`ModelStateDictionary modelState`**  `ModelState`) | `BadRequestObjectResult` | `ModelState` မှ automatic model validation error များပါဝင်သော `400 Bad Request` status ကို ပြန်ပို့ပေးပါသည်။ |
| **`NotFound()`** | `404 Not Found` | `NotFound()` | `NotFoundResult` | တောင်းဆိုထားသော resource သို့မဟုတ် record မရှိကြောင်း response body အလွတ်ဖြင့် `404 Not Found` status ပြန်ပို့ပါသည်။ |
| **`NotFound(object? value)`** | `404 Not Found` | **`object? value`** (message string, custom response model, `ProblemDetails` ) | `NotFoundObjectResult` | `404 Not Found` status နှင့်အတူ မည်သည့် resource ကို ရှာမတွေ့ကြောင်း ရှင်းပြထားသည့် message သို့မဟုတ် object ကို ပြန်ပို့ပေးပါသည်။ |



# What is DTO ?
+DTO (Data Transfer Object) ဆိုတာ Layer တွေ (ဥပမာ Controller, Service, Client/Frontend) အကြားမှာ data တွေကို သယ်ဆောင်ပို့ဆောင်ဖို့ သီးသန့်ဖန်တီးထားတဲ့ simple object / class တွေပါ။ Database entity တွေကို တိုက်ရိုက် အပြင်ကို မပို့ဘဲ လိုအပ်တဲ့ field တွေကိုပဲ သပ်သပ်ရပ်ရပ် ထည့်ပြီး ပို့ဖို့ အသုံးပြုကြပါတယ်။

+Security & Data Hiding: Database model/entity ထဲမှာ PasswordHash၊ CreatedBy၊ internal column တွေ ပါနေနိုင်ပါတယ်။ DTO သုံးရင် client/response မှာ ပြသင့်တဲ့ data ကိုပဲ ရွေးပို့နိုင်ပါတယ်။

+ecoupling (Layer တွေ ချိတ်ဆက်မှု လျှော့ချခြင်း): Database table schema ပြောင်းသွားတိုင်း API contract / frontend model တွေ ချက်ချင်း ကမောက်ကမ ဖြစ်မသွားအောင် ကြားခံအနေနဲ့ ထိန်းပေးပါတယ်။

+Clean Request & Response Shapes: Create လုပ်တဲ့အခါ Id မလိုတာ၊ Update/Patch လုပ်တဲ့အခါ လိုတဲ့ field တွေပဲ ပါတာ၊ Response မှာ IsSuccess နဲ့ Message ထည့်ပို့တာမျိုးတွေကို Request DTO / Response DTO ခွဲပြီး ရှင်းရှင်းလင်းလင်း စီမံနိုင်ပါတယ်။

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
