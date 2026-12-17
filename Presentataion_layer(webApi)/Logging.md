# C# / ASP.NET Core Logging

C# / ASP.NET Core မှာ Logging ဆိုတာ Application ထဲမှာ ဘာတွေဖြစ်နေသလဲ၊ ဘယ်သူက ဘာလုပ်နေသလဲ၊ Error ဘယ်နေရာမှာ ဖြစ်နေသလဲ စတာတွေကို မှတ်တမ်းတင်ထားတဲ့ လုပ်ဆောင်ချက်တစ်ခု ဖြစ်ပါတယ်။

ရိုးရိုးရှင်းရှင်းပြောရရင် Logging = Application ရဲ့ လုပ်ဆောင်မှုတွေကို မှတ်တမ်းတင်ခြင်း (Record Keeping) ဖြစ်ပါတယ်။

ဥပမာ သင့်ရဲ့ ASP.NET Core WebApi User Management Project မှာ User တစ်ယောက် Login ဝင်တယ်၊ User အသစ် Add လုပ်တယ်၊ User Delete လုပ်တယ်ဆိုရင် အဲဒီလုပ်ဆောင်မှုတွေကို Log အဖြစ် မှတ်တမ်းတင်ထားနိုင်ပါတယ်။

## 1. Logging ကို ဘာကြောင့်အသုံးပြုတာလဲ?

ဥပမာ သင့် Website မှာ User တစ်ယောက်က Delete User ကို နှိပ်လိုက်တယ်။ ဒါပေမဲ့ Error တက်သွားတယ်ဆိုပါစို့။

Logging မရှိရင် -
- Error ဘယ်အချိန်မှာ ဖြစ်တာလဲ?
- ဘယ် Controller မှာ ဖြစ်တာလဲ?
- ဘယ် Method မှာ ဖြစ်တာလဲ?
- ဘာကြောင့် Error ဖြစ်တာလဲ?

ဆိုတာတွေကို ရှာဖွေရခက်ပါတယ်။

Logging ရှိရင် အဲဒီအချက်အလက်တွေကို ပြန်ကြည့်ပြီး Error ကို ရှာဖွေဖြေရှင်းနိုင်ပါတယ်။

## 2. Logging ရဲ့ အဓိက Purpose (ရည်ရွယ်ချက်)

| Purpose | ရှင်းလင်းချက် |
|---|---|
| Debugging | Code ထဲက Error တွေကို ရှာဖွေဖို့ |
| Error Tracking | Error ဘယ်နေရာမှာ ဖြစ်လဲ သိဖို့ |
| Monitoring | Application အခြေအနေကို စောင့်ကြည့်ဖို့ |
| User Activity | User တွေရဲ့ လုပ်ဆောင်မှုတွေကို မှတ်တမ်းတင်ဖို့ |
| Security | သံသယဖြစ်ဖွယ် လုပ်ဆောင်မှုတွေကို စောင့်ကြည့်ဖို့ |
| Performance | Application နှေးကွေးမှုတွေကို ရှာဖွေဖို့ |

## 3. C# မှာ Logging ဘယ်လိုရေးမလဲ?

ASP.NET Core မှာ Built-in Logging System ပါဝင်ပြီးသား ဖြစ်ပါတယ်။

`ILogger` Interface ကို အသုံးပြုပါတယ်။

ဥပမာ -

```csharp
public class UserController : Controller
{
    private readonly ILogger<UserController> _logger;

    public UserController(ILogger<UserController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        _logger.LogInformation("User visited Index page");

        return View();
    }
}
```

အခု တစ်ခုချင်း ရှင်းပြပါမယ်။

### 1. ILogger<UserController>

```csharp
private readonly ILogger<UserController> _logger;
```

- ILogger က Logging လုပ်ဖို့ အသုံးပြုတဲ့ Interface ဖြစ်ပါတယ်။
- UserController က Log ထုတ်တဲ့အခါ ဘယ် Class က Log ထုတ်တာလဲဆိုတာ ခွဲခြားပေးပါတယ်။
- `_logger` က Log ရေးဖို့ အသုံးပြုမယ့် Object ဖြစ်ပါတယ်။

### 2. Constructor Injection

```csharp
public UserController(ILogger<UserController> logger)
{
    _logger = logger;
}
```

ASP.NET Core ရဲ့ Dependency Injection (DI) ကနေ ILogger ကို အလိုအလျောက် ထည့်ပေးတာဖြစ်ပါတယ်။

### 3. LogInformation()

```csharp
_logger.LogInformation("User visited Index page");
```

ဒီ Code က User က Index Page ကို ဝင်လာကြောင်း Log မှတ်တမ်းတင်တာဖြစ်ပါတယ်။

## 4. Logging Level တွေက ဘာတွေလဲ?

C# Logging မှာ Level အမျိုးမျိုးရှိပါတယ်။

| Logging Method | အသုံးပြုပုံ |
|---|---|
| LogTrace() | အသေးစိတ်ဆုံး Debug Information |
| LogDebug() | Development အတွက် Debug Information |
| LogInformation() | ပုံမှန် Application လုပ်ဆောင်မှု |
| LogWarning() | သတိထားသင့်တဲ့ အခြေအနေ |
| LogError() | Error ဖြစ်တဲ့အခါ |
| LogCritical() | အလွန်ပြင်းထန်တဲ့ Error |

ဥပမာ -

```csharp
_logger.LogTrace("Trace message");

_logger.LogDebug("Debug message");

_logger.LogInformation("User login successfully");

_logger.LogWarning("Login attempt failed");

_logger.LogError("Database connection failed");

_logger.LogCritical("Application cannot continue");
```

မှတ်ထားရန် -
- Information = ပုံမှန်အခြေအနေ
- Warning = သတိထားရန်
- Error = ပြဿနာဖြစ်နေပြီ
- Critical = အလွန်ပြင်းထန်တဲ့ ပြဿနာ

## 5. Try-Catch နဲ့ Logging တွဲသုံးခြင်း

ဒါက လက်တွေ့ Project တွေမှာ အရေးကြီးပါတယ်။

ဥပမာ User Delete လုပ်တဲ့အခါ Error ဖြစ်လာတယ်ဆိုပါစို့။

```csharp
public IActionResult DeleteUser(int id)
{
    try
    {
        // Delete user logic

        _logger.LogInformation(
            "User deleted successfully. UserId: {UserId}", id
        );

        return Ok();
    }
    catch (Exception ex)
    {
        _logger.LogError(
            ex,
            "Error deleting user. UserId: {UserId}", id
        );

        return BadRequest();
    }
}
```

ဒီမှာ -
- try ထဲမှာ ပုံမှန်လုပ်ဆောင်မှုကို ရေးတယ်။
- အောင်မြင်ရင် LogInformation() နဲ့ မှတ်တမ်းတင်တယ်။
- Error ဖြစ်ရင် catch ထဲကို ဝင်တယ်။
- LogError() နဲ့ Error အသေးစိတ်ကို မှတ်တမ်းတင်တယ်။

`{UserId}` က Structured Logging ရဲ့ Placeholder ဖြစ်ပါတယ်။ Log ထဲမှာ User ID ကို သီးခြားဖော်ပြနိုင်ပါတယ်။

## 6. Logging Data တွေကို ဘယ်မှာသိမ်းထားလဲ?

ASP.NET Core မှာ Logging Provider အမျိုးမျိုးကို အသုံးပြုနိုင်ပါတယ်။

### Application Logging Flow

```text
ASP.NET Core MVC Application
             |
           ILogger
             |
   -----------------------
   |          |          |
 Console     File     Database
   |          |          |
Terminal   Log File   Database
မှာပြခြင်း   ထဲသိမ်းခြင်း  ထဲသိမ်းခြင်း
             |
        Cloud Services
             |
       Cloud မှာ စောင့်ကြည့်ခြင်း
```

ASP.NET Core ရဲ့ Default Logging Provider တွေထဲမှာ Console, Debug, EventSource စတာတွေ ပါဝင်ပါတယ်။

File & Database ထဲသိမ်းချင်ရင် Serilog လို Third-party Logging Library တွေကိုလည်း အသုံးပြုနိုင်ပါတယ်။

## 7. Breakpoint ရှိပြီးသားဆိုရင် Logging ကို ဘာကြောင့် ထပ်သုံးရတာလဲ?

### 1. Breakpoint ဆိုတာဘာလဲ?

Breakpoint က Visual Studio မှာ Code ရဲ့ သတ်မှတ်ထားတဲ့နေရာမှာ Application ကို ခဏရပ်ထားပြီး Code ကို စစ်ဆေးနိုင်တဲ့ Feature ဖြစ်ပါတယ်။

ဥပမာ -

```csharp
public IActionResult GetUser(int id)
{
    int userId = id;  // Breakpoint here

    var user = _context.Tbl_Users
        .Find(userId);

    return View(user);
}
```

Breakpoint ထားပြီး Debug လုပ်ရင် -
- Variable ထဲမှာ ဘာ Value ရှိလဲ ကြည့်နိုင်တယ်။
- Code တစ်ကြောင်းချင်းစီ Execute လုပ်နိုင်တယ်။
- ဘယ်နေရာမှာ Error ဖြစ်လဲ စစ်နိုင်တယ်။
- Call Stack ကို ကြည့်နိုင်တယ်။


ဒါပေမဲ့ Breakpoint မှာ အားနည်းချက်တစ်ခုရှိပါတယ်။

Application ကို Debug Mode နဲ့ Run ထားပြီး Debugger ချိတ်ဆက်ထားဖို့ လိုပါတယ်။ Breakpoint ရောက်တဲ့အခါ Application က ခဏရပ်သွားပါတယ်။

### 2. Logging ဆိုတာဘာလဲ?

Logging က Application အလုပ်လုပ်နေစဉ် ဖြစ်ပျက်သမျှ အရေးကြီးတဲ့အချက်အလက်တွေကို မှတ်တမ်းတင်ထားတာပါ။

ဥပမာ -

```csharp
public class UserController : Controller
{
    private readonly ILogger<UserController> _logger;

    public UserController(
        ILogger<UserController> logger)
    {
        _logger = logger;
    }

    public IActionResult GetUser(int id)
    {
        _logger.LogInformation(
            "GetUser started. UserId: {UserId}", id);

        var user = _context.Tbl_Users.Find(id);

        if (user == null)
        {
            _logger.LogWarning(
                "User not found. UserId: {UserId}", id);

            return NotFound();
        }

        _logger.LogInformation(
            "User found successfully. UserId: {UserId}", id);

        return View(user);
    }
}
```

ဒီမှာ Breakpoint မထည့်ထားလည်း Application က Log တွေကို မှတ်တမ်းတင်ပေးနိုင်ပါတယ်။

### 3. Breakpoint vs Logging

ဒီနှစ်ခုရဲ့ ကွာခြားချက်ကို ကြည့်ပါ။

| Breakpoint | Logging |
|---|---|
| Code ကို ခဏရပ်ထားတယ် | Code ကို မရပ်ဘဲ မှတ်တမ်းတင်တယ် |
| Developer က စစ်ဆေးတယ် | Log ကို နောက်မှ ပြန်ကြည့်နိုင်တယ် |
| Visual Studio Debugger လိုတယ် | Debugger မလိုဘဲ အလုပ်လုပ်နိုင်တယ် |
| Debug Mode မှာ အဓိကအသုံးပြုတယ် | Development နဲ့ Production နှစ်ခုလုံးမှာ သုံးနိုင်တယ် |
| လက်ရှိအခြေအနေကို စစ်တယ် | အရင်က ဖြစ်ခဲ့တာတွေကို ပြန်စစ်နိုင်တယ် |

### 4. Real-world Example နဲ့ နားလည်အောင်ကြည့်မယ်

ဥပမာ သင့် MVC Project ကို Server ပေါ်တင်ပြီး User တွေ အသုံးပြုနေပြီဆိုပါစို့။

ည ၁၂ နာရီမှာ User တစ်ယောက်က Delete User လုပ်တဲ့အခါ Error ဖြစ်သွားတယ်။

**Breakpoint သုံးလို့ရလား?**

ပုံမှန် Production Server မှာ Visual Studio Debugger နဲ့ ချိတ်ပြီး Breakpoint ထားတာက လက်တွေ့မှာ မသင့်တော်ပါဘူး။

ပြီးတော့ Breakpoint ရောက်တာနဲ့ Application ရပ်သွားနိုင်လို့ တခြား User တွေအတွက်ပါ အနှောင့်အယှက်ဖြစ်နိုင်ပါတယ်။

**Logging သုံးလို့ရလား?**

ရပါတယ်။ Application က Error ဖြစ်တဲ့အချိန်မှာ Log ကို အလိုအလျောက် မှတ်တမ်းတင်ထားနိုင်ပါတယ်။

ဥပမာ Log File ထဲမှာ -

```text
2026-12-16 12:00:01
INFO: DeleteUser started. UserId: 1007

2026-12-16 12:00:02
ERROR: Database update failed.
UserId: 1007
Exception: Database connection error
```

နောက်နေ့ Developer က Log File ကို ပြန်ဖတ်ပြီး ဘာကြောင့် Error ဖြစ်ခဲ့လဲ စစ်ဆေးနိုင်ပါတယ်။

ဒါကြောင့် Production မှာ Logging က အရမ်းအရေးကြီးပါတယ်။

### 5. ဘယ်အချိန်မှာ ဘာသုံးသင့်လဲ?

**Breakpoint ကို အသုံးပြုသင့်တဲ့အချိန်**

- Code တစ်ကြောင်းချင်းစီ ဘယ်လိုအလုပ်လုပ်လဲ သိချင်တဲ့အခါ။
- Variable Value တွေ မှန်၊ မမှန် စစ်ချင်တဲ့အခါ။
- Logic Error ကို ရှာဖွေချင်တဲ့အခါ။

**Logging ကို အသုံးပြုသင့်တဲ့အချိန်**

- Application မှာ ဖြစ်ခဲ့တဲ့ Error တွေကို ပြန်ကြည့်ချင်တဲ့အခါ။
- Production မှာ Error ဖြစ်တဲ့အခါ။
- User Activity တွေကို မှတ်တမ်းတင်ချင်တဲ့အခါ။
- Application Performance ကို စောင့်ကြည့်ချင်တဲ့အခါ။

### 6. အရေးကြီးဆုံး မှတ်ထားရမယ့်အချက်

Breakpoint = လက်ရှိ Code ဘယ်လိုအလုပ်လုပ်နေသလဲ စစ်ဆေးခြင်း။

Logging = Application မှာ ဘာတွေဖြစ်ခဲ့သလဲ မှတ်တမ်းတင်ခြင်း။

## 8. Serilog မသုံးဘဲ Logging လုပ်နိုင်သလား?

ASP.NET Core (.NET 8) already has a built-in Logging System called ILogger.

ဒါကြောင့် Serilog ကို မဖြစ်မနေ Install လုပ်စရာမလိုပါဘူး။

ASP.NET Core မှာ Built-in Logging ရှိပြီးသားဖြစ်ပြီး အပေါ်က `ILogger<UserController>` ဥပမာနဲ့ `LogTrace()`, `LogDebug()`, `LogInformation()`, `LogWarning()`, `LogError()`, `LogCritical()` တို့ကို အသုံးပြုနိုင်ပါတယ်။

### Log တွေကို ဘယ်မှာကြည့်နိုင်လဲ?

Default အနေနဲ့ ASP.NET Core ရဲ့ Logging Configuration ပေါ်မူတည်ပြီး Console နဲ့ Debug Output စတဲ့နေရာတွေမှာ ကြည့်နိုင်ပါတယ်။

Visual Studio မှာ -
1. Project ကို Run ပါ။
2. Visual Studio မှာ View ကိုနှိပ်ပါ။
3. Output ကိုရွေးပါ။
4. Show output from မှာ Debug သို့မဟုတ် ASP.NET Core Web Server ကိုရွေးပြီး Log တွေကြည့်နိုင်ပါတယ်။

### Built-in Logging vs Serilog

| Feature | Built-in ILogger | Serilog |
|---|---|---|
| Logging | Yes | Yes |
| Information / Error | Yes | Yes |
| Console Logging | Yes | Yes |
| File Logging | Additional provider လို | File sink လို |
| Structured Logging | Yes | Yes |
| Database Logging | Additional provider လို | Additional sink လို |
| Install Package | မလို | လို |

### ဘယ်ဟာကို အသုံးပြုသင့်လဲ?

ကျွန်တော့်အကြံပြုချက်ကတော့ -
- Beginner ဖြစ်ပြီး Logging ကို စလေ့လာနေတယ်ဆိုရင် ILogger ကို အရင်သုံးပါ။
- Log တွေကို File ထဲသိမ်းချင်တယ်၊ Log Management ကို ပိုပြီး စိတ်ကြိုက်ပြင်ဆင်ချင်တယ်ဆိုရင် Serilog ကို အသုံးပြုနိုင်ပါတယ်။

အရေးကြီးဆုံး: ILogger က Logging Interface ဖြစ်ပြီး Serilog က Logging Provider/Library တစ်ခုဖြစ်ပါတယ်။ Serilog သုံးတဲ့အခါမှာလည်း ILogger ကိုပဲ အသုံးပြုနိုင်ပါတယ်။
