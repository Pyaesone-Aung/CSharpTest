# The keywords `async` and `await` 

## 1. Introduction to `async` and `await`

C# မှာ `async` နဲ့ `await` ဆိုတာ **Asynchronous Programming** ရေးသားဖို့ အသုံးပြုတဲ့ Keywords နှစ်ခုဖြစ်ပါတယ်။

အဓိကရည်ရွယ်ချက်က အလုပ်တစ်ခု ပြီးဆုံးဖို့ စောင့်နေတဲ့အချိန်မှာ Thread ကို မလိုအပ်ဘဲ ပိတ်ဆို့မထားဘဲ အခြားအလုပ်တွေအတွက် ပြန်အသုံးပြုနိုင်စေဖို့ ဖြစ်ပါတယ်။

## 2. Synchronous vs Asynchronous

### 2.1 Synchronous

အလုပ်တစ်ခု မပြီးမချင်း နောက်အလုပ်တစ်ခုကို ဆက်မလုပ်ဘဲ စောင့်ဆိုင်းတဲ့ပုံစံ ဖြစ်ပါတယ်။

ဥပမာ -

1. Database ကနေ User Data ယူတယ်။
2. Data ပြန်လာတဲ့အထိ Request ကို ကိုင်တွယ်နေတဲ့ Thread က စောင့်နေရတယ်။
3. Data ရလာမှ နောက်အလုပ်ကို ဆက်လုပ်တယ်။

```text
Task 1: Get User Data
        |
        v
Wait until Task 1 completes
        |
        v
Task 2: Continue
```

### 2.2 Asynchronous

အလုပ်တစ်ခုရဲ့ Result ကို စောင့်ဆိုင်းနေချိန်မှာ Thread ကို အခြား Request တွေအတွက် ပြန်အသုံးပြုနိုင်တဲ့ပုံစံ ဖြစ်ပါတယ်။

ဥပမာ -

- Web API က Database ကို Data တောင်းတယ်။
- Database က Result ပြန်ပေးဖို့ လုပ်ဆောင်နေတယ်။
- အဲဒီအချိန်မှာ ASP.NET Core က Thread ကို အခြား Request တွေ ကိုင်တွယ်ဖို့ ပြန်အသုံးပြုနိုင်တယ်။
- Result ရလာတဲ့အခါ မူလ API Method က ကျန်တဲ့အလုပ်ကို ဆက်လုပ်တယ်။

## 3. Understanding the `async` Keyword

`async` ဆိုတာ Method တစ်ခုအတွင်းမှာ `await` ကို အသုံးပြုနိုင်အောင် သတ်မှတ်ပေးတဲ့ Keyword ဖြစ်ပါတယ်။

```csharp
public async Task GetData()
{
    Console.WriteLine("Getting Data...");
}
```

ဒီ Code မှာ -

- `public` - Method ကို အခြား Class တွေက ခေါ်သုံးနိုင်တယ်။
- `async` - Method အတွင်းမှာ `await` ကို အသုံးပြုနိုင်စေတယ်။
- `Task` - Asynchronous operation တစ်ခုကို ကိုယ်စားပြုတယ်။
- `GetData()` - Method Name ဖြစ်တယ်။

> **သတိပြုရန်:** `async` ထည့်လိုက်ရုံနဲ့ Method က Background Thread အသစ်တစ်ခုမှာ အလုပ်လုပ်တာ မဟုတ်ပါဘူး။ `async` က `await` ကို အသုံးပြုနိုင်အောင် ကူညီပေးတာဖြစ်ပြီး၊ အလုပ်ကိုယ်တိုင် Asynchronous ဖြစ်/မဖြစ်က အသုံးပြုတဲ့ operation ပေါ် မူတည်ပါတယ်။

## 4. Understanding the `await` Keyword

`await` ဆိုတာ Asynchronous Operation တစ်ခု ပြီးဆုံးတဲ့အခါမှ Method ရဲ့ ကျန်တဲ့ Code ကို ဆက်လုပ်စေတဲ့ Keyword ဖြစ်ပါတယ်။

`await` လုပ်နေတဲ့အချိန်မှာ Thread ကို အလုပ်မလုပ်ဘဲ ပိတ်ဆို့ထားတာ မဟုတ်ပါဘူး။

### Example

```csharp
public async Task GetData()
{
    Console.WriteLine("Start");

    await Task.Delay(3000);

    Console.WriteLine("End");
}
```

Output:

```text
Start

(Wait 3 seconds)

End
```

လုပ်ဆောင်ပုံ -

1. `Start` ကို Print လုပ်တယ်။
2. `Task.Delay(3000)` က 3 seconds ကြာတဲ့ Asynchronous Delay တစ်ခုကို စတင်တယ်။
3. `await` ကြောင့် Method ရဲ့ ကျန်တဲ့အပိုင်းကို Delay ပြီးဆုံးတဲ့အထိ ခဏရပ်ထားတယ်။
4. စောင့်နေတဲ့အချိန်မှာ Thread ကို အခြားအလုပ်တွေအတွက် ပြန်အသုံးပြုနိုင်တယ်။
5. 3 seconds ပြည့်တဲ့အခါ `End` ကို Print လုပ်တယ်။

## 5. Does `async` Create a New Thread?

မဖန်တီးပေးပါဘူး။ ဒီအချက်ကို နားလည်ဖို့ `Thread` ဆိုတာကို သိထားဖို့ လိုပါတယ်။

### What is a Thread?

`Thread` ဆိုတာ Program တစ်ခုအတွင်းမှာ Instructions တွေကို Execute လုပ်ပေးတဲ့ Execution Path တစ်ခု ဖြစ်ပါတယ်။

ဥပမာ Thread တစ်ခုက -

1. User Data ယူတယ်။
2. Data ကို Process လုပ်တယ်။
3. Result ကို ပြန်ပေးတယ်။

## 6. Understanding Async in Your Web API

ဥပမာ Client က ဒီ API ကို Request ပို့တယ်ဆိုပါစို့။

```http
GET https://localhost:7176/api/user
```

အလုပ်လုပ်ပုံက -

1. Client က GET Request ပို့တယ်။
2. `UserController` က Request ကို လက်ခံတယ်။
3. Controller က `_db.Users` ကနေ User Data တောင်းတယ်။
4. EF Core က Database ကို Query လုပ်တယ်။
5. Data ပြန်ရလာတဲ့အခါ Controller က `Ok(users)` နဲ့ Response ပြန်ပေးတယ်။

## 7. Synchronous vs Asynchronous in Your API

### 7.1 Synchronous — `ToList()`

```csharp
[HttpGet]
public IActionResult GetUsers()
{
    var users = _db.Users.ToList();

    return Ok(users);
}
```

ဒီ Code မှာ -

- `_db.Users` က Users Table ကို ရည်ညွှန်းတယ်။
- `ToList()` က Database ကို Query လုပ်ပြီး User Data တွေကို List အဖြစ် ရယူတယ်။
- Database က Result ပြန်မပေးမချင်း ဒီ Request ကို ကိုင်တွယ်နေတဲ့ Thread က Block ဖြစ်နေနိုင်တယ်။
- `return Ok(users)` က Data ကို Client ဆီ ပြန်ပေးတယ်။

### 7.2 Asynchronous — `ToListAsync()`

```csharp
[HttpGet]
public async Task<IActionResult> GetUsers()
{
    var users = await _db.Users.ToListAsync();

    return Ok(users);
}
```

ဒီ Code ကလည်း အပေါ်က API နဲ့ ရည်ရွယ်ချက်တူပါတယ်။ User Data အားလုံးကို ပြန်ပေးတာပါ။ ကွာခြားချက်က Database Query ကို Asynchronous နည်းနဲ့ လုပ်ဆောင်တာ ဖြစ်ပါတယ်။

## 8. Understanding Each Part of the API Method

```csharp
public async Task<IActionResult> GetUsers()
{
    var users = await _db.Users.ToListAsync();

    return Ok(users);
}
```

| Code | မင်းရဲ့ API မှာ ဘာလုပ်သလဲ? |
|---|---|
| `public` | Controller အပြင်ဘက်က ခေါ်သုံးနိုင်တဲ့ Method ဖြစ်တယ်။ |
| `async` | ဒီ Method ထဲမှာ `await` ကို အသုံးပြုနိုင်စေတယ်။ |
| `Task<IActionResult>` | Method က Asynchronous အနေနဲ့ အလုပ်လုပ်ပြီး နောက်ဆုံးမှာ `IActionResult` တစ်ခုကို ပြန်ပေးမယ်။ |
| `GetUsers()` | API Action Method ရဲ့ အမည်ဖြစ်တယ်။ |
| `_db.Users` | Database ထဲက Users Table ကို ရည်ညွှန်းတယ်။ |
| `ToListAsync()` | Users Table ထဲက Data တွေကို Asynchronously ရယူတယ်။ |
| `await` | Query ပြီးဆုံးတဲ့အထိ ဒီ Method ရဲ့ ကျန်တဲ့အပိုင်းကို ဆက်မလုပ်သေးဘဲ စောင့်တယ်။ |
| `Ok(users)` | HTTP 200 OK Response နဲ့ User Data ကို ပြန်ပေးတယ်။ |

> **အရေးကြီးတဲ့အချက်:** `await` က Database Query ကို ပယ်ဖျက်တာ မဟုတ်ပါဘူး။ Query ပြီးဆုံးဖို့ စောင့်နေချိန်မှာ Request ရဲ့ Thread ကို မလိုအပ်ဘဲ Block မလုပ်ထားနိုင်အောင် ကူညီတာပါ။

## 9. What Happens When `await` Is Reached?

```csharp
[HttpGet]
public async Task<IActionResult> GetUsers()
{
    Console.WriteLine("1. Request received");

    var users = await _db.Users.ToListAsync();

    Console.WriteLine("2. Database result received");

    return Ok(users);
}
```

လုပ်ဆောင်ပုံ -

1. API က Request ကို လက်ခံတယ်။
2. `"1. Request received"` ကို ရေးထုတ်တယ်။
3. `ToListAsync()` က Database ကို Query လုပ်တယ်။
4. `await` ကြောင့် `GetUsers()` ရဲ့ ကျန်တဲ့အပိုင်းကို Query ပြီးတဲ့အထိ ခဏရပ်ထားတယ်။
5. အဲဒီစောင့်ဆိုင်းချိန်မှာ ASP.NET Core က အဲဒီ Thread ကို အခြား Request တွေအတွက် ပြန်အသုံးပြုနိုင်တယ်။
6. Database Result ရလာတဲ့အခါ Method က ဆက်လုပ်တယ်။
7. `"2. Database result received"` ကို ရေးထုတ်ပြီး `Ok(users)` ပြန်ပေးတယ်။

**သတိပြုရန်:** `await` ရောက်တိုင်း Thread အသစ်တစ်ခု ဖန်တီးတာ မဟုတ်ပါဘူး။ Database Query ပြီးသွားတဲ့အခါ Method ရဲ့ ကျန်တဲ့အလုပ်ကို ဆက်လုပ်တာပါ။ ဆက်လုပ်တဲ့ Thread က မူလ Thread နဲ့ တူချင်မှ တူပါမယ်။

## 10. Get a User by ID Asynchronously

`FirstOrDefaultAsync()` ကိုလည်း `await` နဲ့ တွဲသုံးနိုင်ပါတယ်။

```csharp
[HttpGet("{id}")]
public async Task<IActionResult> GetUserById(int id)
{
    var user = await _db.Users
        .FirstOrDefaultAsync(x => x.Id == id);

    if (user == null)
    {
        return NotFound();
    }

    return Ok(user);
}
```

ဒီမှာ -

- `[HttpGet("{id}")]` က URL ထဲက ID ကို လက်ခံတယ်။
- `int id` က Client ပို့လိုက်တဲ့ ID ဖြစ်တယ်။
- `FirstOrDefaultAsync(...)` က အဲဒီ ID နဲ့ ကိုက်ညီတဲ့ User ကို ရှာတယ်။
- `await` က Database ရဲ့ Result ကို စောင့်တယ်။
- `user == null` ဖြစ်ရင် 404 Not Found ပြန်ပေးတယ်။
- User တွေ့ရင် 200 OK နဲ့ Data ပြန်ပေးတယ်။

ဥပမာ Request:

```http
GET https://localhost:7176/api/user/1
```

## 11. `async` and `Task.Run()`

`async` က Background Thread အသစ် ဖန်တီးပေးတာ မဟုတ်ပါဘူး။

```csharp
var users = await _db.Users.ToListAsync();
```

ဒီ Code က Database Query လုပ်တဲ့အချိန်မှာ Thread အသစ်တစ်ခုကို ကိုယ်တိုင်ဖန်တီးတာ မဟုတ်ပါဘူး။ EF Core ရဲ့ Async Database API ကို အသုံးပြုထားတာ ဖြစ်ပါတယ်။

`Task.Run()` ကတော့ CPU အလုပ်များတဲ့ Calculation တွေကို Thread Pool မှာ Schedule လုပ်ဖို့ အသုံးပြုနိုင်ပါတယ်။ Database Query အတွက် ပုံမှန်အားဖြင့် `Task.Run()` မလိုပါဘူး။ `ToListAsync()` ကို တိုက်ရိုက်သုံးပါ။

## 12. When Should You Use Async in  Web API?

*database နဲ့ တိုက်ရိုက်အလုပ်လုပ်တဲ့ Methods တွေမှာ Async/Await သုံးသင့်ပါတယ်။*

| Method         | EF Core Method                                 | Async/Await |
| -------------- | ---------------------------------------------- | ----------- |
| Get All Users  | `ToListAsync()`                                | (Yes)       |
| Get User By ID | `FirstOrDefaultAsync()`                        | (Yes)       |
| Create User    | `SaveChangesAsync()`                           | (Yes)       |
| Update User    | `FirstOrDefaultAsync()` + `SaveChangesAsync()` | (Yes)       |
| Delete User    | `FirstOrDefaultAsync()` + `SaveChangesAsync()` | (Yes)       |

### Example: Create User API

```csharp
[HttpPost]
public async Task<IActionResult> CreateUser(User user)
{
    _db.Users.Add(user);

    await _db.SaveChangesAsync();

    return Ok(user);
}
```

ဒီမှာ `SaveChangesAsync()` က Database ထဲကို Data သိမ်းတဲ့အလုပ်ကို Asynchronously လုပ်ဆောင်ပေးတယ်။

## 13. Required Namespace

`ToListAsync()`, `FirstOrDefaultAsync()`, `AnyAsync()`, `CountAsync()` နဲ့ `SaveChangesAsync()` တို့ကို အသုံးပြုဖို့ အောက်ပါ Namespace ကို `using` လုပ်ထားဖို့ လိုပါတယ်။

```csharp
using Microsoft.EntityFrameworkCore;
```

## 14. Summary

မင်းရဲ့ Web API Code ကို အခြေခံပြီး မှတ်ထားပါ။

- `async` — Controller Method အတွင်းမှာ `await` ကို အသုံးပြုနိုင်စေတယ်။
- `await` — Asynchronous Operation ပြီးဆုံးတဲ့အခါ Method ရဲ့ ကျန်တဲ့ Code ကို ဆက်လုပ်စေတယ်။
- `ToListAsync()` — Users အားလုံးကို Database ကနေ Asynchronously ယူတယ်။
- `FirstOrDefaultAsync()` — ကိုက်ညီတဲ့ User တစ်ယောက်ကို Asynchronously ရှာတယ်။
- `SaveChangesAsync()` — Database ထဲကို Changes တွေကို Asynchronously သိမ်းတယ်။
- `Task<IActionResult>` — Web API Action က `IActionResult` ကို Asynchronously ပြန်ပေးနိုင်တဲ့ Return Type ဖြစ်တယ်။

**အဓိက မှတ်ထားရန်:** မင်းရဲ့ Web API မှာ Database ကို စောင့်ဆိုင်းရတဲ့အချိန် Thread ကို Block မလုပ်ထားနိုင်ဖို့ `async` နဲ့ `await` ကို အသုံးပြုတာ ဖြစ်ပါတယ်။ ဒါက Request အများကြီးကို Server က ပိုမိုထိရောက်စွာ ကိုင်တွယ်နိုင်ဖို့ ကူညီပေးပါတယ်။

---

**Important rule**

*The method that calls an async method(a) must use await in front of this methods(a)*


