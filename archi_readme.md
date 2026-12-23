# (1) Software Architecture & N-Layer Architecture

## What is Software Architecture?

Software architecture is the high-level blueprint of a software system. It defines the major components of an application, how those components are organized, how they communicate with each other, and the key technical decisions that govern the system's quality and growth.

---

## N-Layer Architecture

**N-Layer Architecture** ဆိုသည်မှာ Software စနစ်တစ်ခုကို သက်ဆိုင်ရာ တာဝန်အလိုက် အလွှာ (Layers) N ခု ခွဲခြားပြီး အပေါ်မှအောက်သို့ (သို့မဟုတ်) အလွှာလိုက် စနစ်တကျ တည်ဆောက်သော Architecture ပုံစံတစ်ခု ဖြစ်ပါသည်။ ("N" ဆိုသည်မှာ သင့် Project လိုအပ်ချက်အရ 3 layers၊ 4 layers စသဖြင့် အရေအတွက်ကို ဆိုလိုခြင်း ဖြစ်ပါသည်။)

### 1. Presentation / API Layer (`*.Api` or `*.Web`)
* Handles HTTP requests/responses, controllers/minimal APIs, routing, and status codes.
* Calls the service layer and returns results—avoids direct SQL queries or raw database entities in responses.

### 2. Domain / Service Layer (Business Logic)
* Contains core business rules, validations, workflows, and domain entities/models (e.g., checking account balance before transfer, calculating interest or eligibility).
* Defines interfaces/contracts (such as repository or gateway interfaces) so business logic stays clean and focused.

### 3. Data Access / Infrastructure Layer (`*.Data` / `*.Db` / `*.Infrastructure`)
* Manages database connections, ORM/data access code (Entity Framework Core, Dapper, ADO.NET), migrations, and implementations of data interfaces.
* Translates between database tables/rows and your application's models/entities.

# (2) Project structure

Web api <--reference-- Domain(class library) <--reference--Database

## Why we make  DI Register in web api ?

ဒီမှာ Web API က Application ကို စတင်အလုပ်လုပ်စေတဲ့ Startup Project ဖြစ်ပါတယ်။

ဒါကြောင့် Application တစ်ခုလုံးအတွက် လိုအပ်တဲ့ Object တွေကို ဘယ်လိုဖန်တီးပြီး ဘယ်လိုချိတ်ဆက်မလဲဆိုတာ Web API က စီမံပေးနိုင်ပါတယ်။

ဒီအယူအဆကို Composition Root လို့ခေါ်ပါတယ်။

ဆိုလိုတာက Application တစ်ခုမှာ လိုအပ်တဲ့ Object တွေကို ဘယ်လိုဖန်တီးမယ်၊ ဘယ်လိုချိတ်ဆက်မယ်ဆိုတာကို အဓိက Entry Point တစ်ခုမှာ စီမံခန့်ခွဲတာပါ။

မင်းရဲ့ Project မှာ Web API က Application ရဲ့ Entry Point ဖြစ်တဲ့အတွက် Program.cs မှာ Register လုပ်တာဖြစ်ပါ

## Dependency Injection Flow

```text
Program.cs
```

DI Container မှာ Services တွေ Register လုပ်တယ်

&#8595;

```text
UserController
```

UserServices ကို Inject လုပ်ယူတယ်]\

&#8595;

```text
UserServices
```

&#8595;

AppDbContext ကို Inject လုပ်ယူတယ်

&#8595;

```text
AppDbContext
```
## ဘာကြောင့် DB Project မှာ `appsettings.json` မရှိတာလဲ?

မင်းရဲ့ Project ၃ ခုကို ကြည့်ပါ။

| Project | တာဝန် |
|---|---|
| Web API | Application ကို Run လုပ်ပေးတယ်။ |
| Business Logic | Business Rules တွေကို လုပ်ဆောင်တယ်။ |
| Database | `DbContext`, Entity Models, EF Core တွေကို သတ်မှတ်တယ်။ |

`appsettings.json` က Application ရဲ့ Configuration တွေကို သိမ်းထားတဲ့ဖိုင်ပါ။

ဥပမာ -

- Database Connection String
- Logging Settings
- Application Settings
- API Settings

Web API က Application ကို Run လုပ်ပေးတဲ့ **Startup Project** ဖြစ်တဲ့အတွက် `appsettings.json` ကို အဲဒီမှာထားတာပါ။

### 2. Database Project က ဘာကြောင့် မလိုတာလဲ?

ဥပမာ မင်းမှာ Database Project တစ်ခုရှိတယ်။ အဲဒီ Database Project ကို Application မတူတဲ့ နှစ်ခုက အသုံးပြုနိုင်တယ်။

```text
                 Database Class Library
                    AppDbContext, Models
                           /  \
                          /    \
                         /      \
                    Web API    Console App
                 Connection A  Connection B
```

Database Project တစ်ခုတည်းကို Application အမျိုးမျိုးမှာ ပြန်သုံးနိုင်ဖို့ Connection String ကို Database Project ထဲမှာ မသတ်မှတ်ထားတာပါ။

Application တစ်ခုချင်းစီက ကိုယ့်ရဲ့ Connection String ကို ကိုယ်တိုင်သတ်မှတ်နိုင်ပါတယ်။

### 3. ဒါဆို Database Project က Connection String ကို ဘယ်လိုရလဲ?

ဒီ Code ကိုကြည့်ပါ။

#### Database Project – `AppDbContext.cs`

```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}
```

ဒီမှာ `DbContextOptions` ကနေ Configuration ကို လက်ခံပါတယ်။

#### Web API Project – `Program.cs`

```csharp
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);
```

ဒီမှာ Web API က Connection String ကို ဖတ်ပြီး `AppDbContext` အတွက် Configuration ပြုလုပ်ပေးတာပါ။

### အရေးကြီးဆုံး မှတ်ထားပါ

- `appsettings.json` = Application Configuration သိမ်းတဲ့နေရာ။
- `Program.cs` = DI Registration လုပ်တဲ့နေရာ။
- `AppDbContext` = EF Core နဲ့ Database ကို ဆက်သွယ်ပေးတဲ့ Class။
- `DbContextOptions` = Database Configuration ကို `AppDbContext` ဆီ ပို့ပေးတဲ့ Object။

**တစ်ချက်မှတ်ထားပါ။** `appsettings.json` ကို Web API မှာပဲထားရမယ်လို့ အတိအကျ ကန့်သတ်ထားတာမဟုတ်ပါဘူး။ Console App, Worker Service စတဲ့ Application တွေမှာလည်း ကိုယ့် Configuration ဖိုင်ကို ကိုယ်ထားနိုင်ပါတယ်။ ဒါပေမဲ့ မင်းရဲ့ လက်ရှိ Architecture အတွက် Web API မှာထားတာ မှန်ကန်တဲ့ Design ဖြစ်ပါတယ်။

# (3) Dependency Injection (DI) ဆိုတာဘာလဲ?

**Dependency Injection (DI)** ဆိုတာ Class တစ်ခုက လိုအပ်တဲ့ Object ကို ကိုယ်တိုင် `new` နဲ့ မဆောက်ဘဲ Constructor ကနေ လက်ခံအသုံးပြုတဲ့ နည်းလမ်းဖြစ်ပါတယ်။

လိုအပ်တဲ့ Object တွေကို ASP.NET Core ရဲ့ **DI Container** က ဖန်တီးပြီး ထည့်ပေးပါတယ်။

## Dependency ဆိုတာဘာလဲ?

Class တစ်ခု အလုပ်လုပ်ဖို့ လိုအပ်တဲ့ အခြား Object ကို Dependency လို့ခေါ်ပါတယ်။

ဥပမာ `ProductsController` က `ProductService` ကို လိုအပ်တဲ့အတွက် `ProductService` က သူ့ရဲ့ Dependency ဖြစ်ပါတယ်။

```text
ProductsController → ProductService → AppDbContext
```

## DI မသုံးရင်

```csharp
public class UsersController
{
    private readonly EmailService _emailService;

    public UsersController()
    {
        _emailService = new EmailService();
    }
}
```

Controller က `EmailService` ကို ဘယ်လိုဆောက်ရမလဲ သိနေရပါတယ်။ `EmailService` ရဲ့ Constructor ပြောင်းရင် Controller ကိုပါ ပြင်ရပါမယ်။ ဒါကို **Tight Coupling** လို့ခေါ်ပါတယ်။

## What is Tight Coupling ?

ဒီအကြောင်းကို နားလည်ဖို့ အရေးကြီးဆုံးက **Controller နဲ့ EmailService ဘယ်လိုချိတ်ဆက်နေသလဲ** ဆိုတာကို နားလည်ဖို့ပါ။

အဆင့်လိုက် ဥပမာနဲ့ရှင်းပြမယ်။

### 1. ပထမဆုံး Code ကို နားလည်ကြည့်မယ်

```csharp
public class EmailService
{
    public void SendEmail()
    {
        Console.WriteLine("Email Sent!");
    }
}

public class UsersController
{
    private readonly EmailService _emailService;

    public UsersController()
    {
        _emailService = new EmailService();
    }

    public void RegisterUser()
    {
        _emailService.SendEmail();
    }
}
```

ဒီ Code မှာ Class နှစ်ခုရှိတယ်။

#### EmailService

```csharp
public class EmailService
{
    public void SendEmail()
    {
        Console.WriteLine("Email Sent!");
    }
}
```

သူ့ရဲ့တာဝန်က Email ပို့ပေးဖို့ပါ။

#### UsersController

```csharp
public class UsersController
{
    private readonly EmailService _emailService;

    public UsersController()
    {
        _emailService = new EmailService();
    }
}
```

သူ့ရဲ့တာဝန်က User Request တွေကို လက်ခံပြီး Email ပို့ဖို့ EmailService ကို အသုံးပြုတာပါ။

ဒီမှာ အရေးကြီးတဲ့ Code က -

```csharp
_emailService = new EmailService();
```

ဘာကိုဆိုလိုတာလဲ?

`UsersController` က `EmailService` Object ကို ကိုယ်တိုင်ဖန်တီးလိုက်တာပါ။

ဒါကြောင့် Controller က အောက်ပါအချက်တွေကို သိထားရတယ်။

- ဘယ် Class ကို အသုံးပြုရမလဲ။
- ဘယ်လို Object ဆောက်ရမလဲ။
- ဘယ် Constructor ကို ခေါ်ရမလဲ။

ဒါကို **Tight Coupling** လို့ခေါ်ပါတယ်။

### 2. What things Tight Coupling cause ?

အခု EmailService မှာ ပြောင်းလဲမှုတစ်ခု လုပ်ကြည့်မယ်။

အရင်တုန်းက Constructor က ဒီလိုပါ။

```csharp
public class EmailService
{
    public EmailService()
    {
    }

    public void SendEmail()
    {
        Console.WriteLine("Email Sent!");
    }
}
```

အခုနောက်ပိုင်း Email Server ရဲ့ Address ကို Constructor မှာ ထည့်ပေးဖို့ လိုလာတယ်ဆိုပါစို့။

```csharp
public class EmailService
{
    private readonly string _server;

    public EmailService(string server)
    {
        _server = server;
    }

    public void SendEmail()
    {
        Console.WriteLine($"Sending email using {_server}");
    }
}
```

အခု `EmailService` ရဲ့ Constructor မှာ `string server` လိုအပ်သွားပြီ။

ဒါပေမဲ့ Controller မှာ ရှိနေတဲ့ Code က အရင်အတိုင်းပဲ။

```csharp
_emailService = new EmailService();
```

**Error** – ဒီ Code က အလုပ်မလုပ်တော့ဘူး။

ဘာကြောင့်လဲ?

`EmailService` က အခု `string server` ကို လိုအပ်နေပြီ။ ဒါပေမဲ့ Controller က ဘာမှမပေးထားဘူး။

ဒါကြောင့် Controller ကိုပါ ပြန်ပြင်ရမယ်။

```csharp
_emailService = new EmailService("smtp.gmail.com");
```

ဒီနေရာမှာ မြင်ရလား?

**EmailService တစ်ခု ပြောင်းလဲတာကြောင့် UsersController ကိုပါ လိုက်ပြင်ရတယ်။**

ဒါဟာ Tight Coupling ရဲ့ ပြဿနာပါ။

### 3. Dependency Injection သုံးလိုက်ရင် ဘာကွာသွားမလဲ?

အခု DI နဲ့ ပြန်ရေးကြည့်မယ်။

#### Step 1 – Interface တည်ဆောက်မယ်

```csharp
public interface IEmailService
{
    void SendEmail();
}
```

Interface ဆိုတာ ဘယ်လိုလုပ်ဆောင်ချက်တွေ ရှိရမယ်ဆိုတာ သတ်မှတ်ပေးတဲ့ Contract တစ်ခုပါ။

#### Step 2 – EmailService ကို Interface Implement လုပ်မယ်

```csharp
public class EmailService : IEmailService
{
    private readonly string _server;

    public EmailService(string server)
    {
        _server = server;
    }

    public void SendEmail()
    {
        Console.WriteLine($"Sending email using {_server}");
    }
}
```

#### Step 3 – Controller မှာ Interface ကို အသုံးပြုမယ်

```csharp
public class UsersController
{
    private readonly IEmailService _emailService;

    public UsersController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public void RegisterUser()
    {
        _emailService.SendEmail();
    }
}
```

အခု ဒီ Code ကို သေချာကြည့်ပါ။

```csharp
public UsersController(IEmailService emailService)
{
    _emailService = emailService;
}
```

အရင်က -

```csharp
_emailService = new EmailService();
```

အခု -

```csharp
_emailService = emailService;
```

ကွာခြားချက်က Controller ကိုယ်တိုင် Object ဆောက်စရာမလိုတော့ဘူး။

အပြင်ကနေ Object ကို လက်ခံလိုက်တာပါ။

### 4. EmailService ပြောင်းသွားရင် Controller ကို ပြင်ရဦးမလား?

မလိုတော့ပါဘူး။

ဥပမာ နောက်ပိုင်း `EmailService` အစား `GmailService` ကို အသုံးပြုချင်တယ်ဆိုပါစို့။

```csharp
public class GmailService : IEmailService
{
    public void SendEmail()
    {
        Console.WriteLine("Sending Gmail...");
    }
}
```

အခု Controller ကို လုံးဝပြင်စရာမလိုပါဘူး။

```csharp
public class UsersController
{
    private readonly IEmailService _emailService;

    public UsersController(IEmailService emailService)
    {
        _emailService = emailService;
    }
}
```

DI Registration ကိုပဲ ပြောင်းပေးပါ။

```csharp
builder.Services.AddScoped<IEmailService, GmailService>();
```

အရင်က -

```csharp
builder.Services.AddScoped<IEmailService, EmailService>();
```

အခု -

```csharp
builder.Services.AddScoped<IEmailService, GmailService>();
```

ဒါဆို Controller က `EmailService` သုံးနေသလား၊ `GmailService` သုံးနေသလားဆိုတာ သိစရာမလိုတော့ဘူး။

### 5. အဓိက ကွာခြားချက်ကို မှတ်ထားပါ

#### Without DI – Tight Coupling

```text
UsersController
      |
      |  new EmailService()
      v
 EmailService
```

Controller က EmailService ကို ဘယ်လိုဆောက်ရမလဲ သိထားရတယ်။

#### With DI – Loose Coupling

```text
UsersController
      |
      v
 IEmailService
      |
      v
EmailService / GmailService
```

Controller က Interface ကိုပဲ သိထားပြီး ဘယ် Service ကို အသုံးပြုမလဲဆိုတာ DI Container က စီမံပေးတယ်။

### အရေးကြီးဆုံး အချက် ၃ ချက်

1. **Tight Coupling** – Class တစ်ခုက တခြား Concrete Class တစ်ခုအပေါ် တိုက်ရိုက်မှီခိုနေခြင်း။
2. **Loose Coupling** – Class တွေကို တစ်ခုနဲ့တစ်ခု လွတ်လပ်စွာ ပြောင်းလဲနိုင်အောင် ချိတ်ဆက်ထားခြင်း။
3. **Dependency Injection** – လိုအပ်တဲ့ Object ကို ကိုယ်တိုင် `new` မလုပ်ဘဲ အပြင်ကနေ ထည့်ပေးခြင်း။


## Constructor Injection (Recommended)

```csharp
public class UsersController : ControllerBase
{
    private readonly EmailService _emailService;

    public UsersController(EmailService emailService)
    {
        _emailService = emailService;
    }
}
```

Controller က လိုအပ်တဲ့ `EmailService` ကို Constructor ကနေ တောင်းရုံပါပဲ။ ဒီနည်းကို **Constructor Injection** လို့ခေါ်ပါတယ်။

Class အလုပ်လုပ်ဖို့ Dependency မဖြစ်မနေလိုအပ်တဲ့အခါ သုံးပါတယ်။ Dependency ကို Constructor မှာ ရှင်းရှင်းလင်းလင်း မြင်ရပြီး Object ဆောက်ပြီးတာနဲ့ အသုံးပြုဖို့ အဆင်သင့်ဖြစ်ပါတယ်။

## Method Injection

Dependency ကို လိုအပ်တဲ့ Method ရဲ့ Parameter ကနေ ထည့်ပေးတာ ဖြစ်ပါတယ်။ ASP.NET Core Controller Action မှာ `[FromServices]` သုံးနိုင်ပါတယ်။

```csharp
public class UsersController : ControllerBase
{
    [HttpPost]
    public IActionResult Register(
        [FromServices] EmailService emailService)
    {
        emailService.Send("Welcome");
        return Ok();
    }
}
```

Dependency ကို Method တစ်ခုတည်းမှာပဲ လိုအပ်တဲ့အခါ သင့်တော်ပါတယ်။ Method အများကြီးမှာ လိုအပ်ရင် Constructor Injection သုံးပါ။

## Property Injection

Dependency ကို Public Property ကနေ ထည့်ပေးတာ ဖြစ်ပါတယ်။

```csharp
public class UserService
{
    public EmailService EmailService { get; set; }

    public void Register()
    {
        if (EmailService == null)
        {
            throw new InvalidOperationException(
                "EmailService is required.");
        }

        EmailService.Send("Welcome");
    }
}
```

Property ကို အပြင်ကနေ သတ်မှတ်မပေးရင် `null` ဖြစ်နိုင်ပြီး Object က မပြည့်စုံတဲ့အခြေအနေမှာ ရှိနိုင်ပါတယ်။ ASP.NET Core Built-in DI Container က ပုံမှန် Property Injection ကို အလိုအလျောက် မလုပ်ပေးပါဘူး။ ဒါကြောင့် အများအားဖြင့် Constructor Injection ကို သုံးသင့်ပါတယ်။

| နည်းလမ်း | ဘယ်အချိန်သုံးမလဲ |
|---|---|
| Constructor Injection | Class အတွက် Dependency မဖြစ်မနေလိုအပ်ရင် |
| Method Injection | Method တစ်ခုတည်းမှာသာ လိုအပ်ရင် |
| Property Injection | Optional Dependency ဖြစ်ပြီး Container က Support လုပ်ရင် |

# (4) What is Service Registration ?
## ASP.NET Core မှာ Service Registration ဘာကြောင့် လုပ်ရတာလဲ?

ASP.NET Core မှာ Built-in Dependency Injection (DI) Container ကို အသုံးပြုမယ်ဆိုရင် **Service Registration လုပ်ပေးဖို့ လိုပါတယ်။**

ဘာကြောင့်လဲဆိုတာ နားလည်အောင် ဥပမာနဲ့ ရှင်းပြမယ်။

## 1. Service Registration 

Service Registration ဆိုတာ DI Container ကို -

> "ဒီ Interface ကို တစ်ယောက်ယောက်က လိုအပ်လာရင် ဘယ် Class ကို အသုံးပြုပေးရမလဲ" ဆိုတာ ကြိုတင်ပြောပြထားခြင်းပါ။

ဥပမာ -

```csharp
public interface IEmailService
{
    void SendEmail();
}
```

```csharp
public class EmailService : IEmailService
{
    public void SendEmail()
    {
        Console.WriteLine("Email Sent!");
    }
}
```

အခု `IEmailService` ကို အသုံးပြုချင်တယ်။

ဒါပေမဲ့ DI Container က `IEmailService` ကို ဘယ် Class က Implement လုပ်ထားမှန်း ဘယ်လိုသိမလဲ?

အဲဒါကြောင့် Registration လုပ်ပေးရတာပါ။

## 2. Service Registration မလုပ်ထားရင် ဘာဖြစ်မလဲ?

Controller မှာ ဒီလိုရေးထားတယ်ဆိုပါစို့။

```csharp
public class UsersController : ControllerBase
{
    private readonly IEmailService _emailService;

    public UsersController(IEmailService emailService)
    {
        _emailService = emailService;
    }
}
```

ဒါပေမဲ့ `Program.cs` မှာ Registration မလုပ်ထားဘူး။

```csharp
// IEmailService ကို Register မလုပ်ထားဘူး
```

အဲဒီအခါ DI Container က `IEmailService` အတွက် ဘယ် Object ကို ထည့်ပေးရမလဲဆိုတာ မသိတဲ့အတွက် Controller ကို Create လုပ်တဲ့အချိန် Error ဖြစ်နိုင်ပါတယ်။

ဥပမာ Error Message:

```text
Unable to resolve service for type
'IEmailService' while attempting to activate
'UsersController'.
```

## 3. Service Registration လုပ်လိုက်ရင် ဘာဖြစ်သွားမလဲ?

`Program.cs` မှာ ဒီလိုရေးပါ။

```csharp
builder.Services.AddScoped<IEmailService, EmailService>();
```

ဒီ Statement ရဲ့ အဓိပ္ပာယ်က -

- `IEmailService` = လိုအပ်တဲ့ Interface
- `EmailService` = အသုံးပြုပေးရမယ့် Class
- `AddScoped` = Object ရဲ့ Lifetime ကို သတ်မှတ်ပေးတာ

အခု DI Container က `IEmailService` ကို Request လုပ်လာရင် `EmailService` Object ကို ဖန်တီးပြီး Inject လုပ်ပေးနိုင်ပါပြီ။

## 4. DI Container ဘယ်လိုအလုပ်လုပ်သလဲ?

```text
Program.cs
    |
    | AddScoped<IEmailService, EmailService>()
    v
Service Registration
    |
    v
DI Container
    |
    | IEmailService → EmailService
    v
UsersController
    |
    | UsersController(IEmailService emailService)
    v
Constructor Injection
```

- `Program.cs` မှာ Service ကို Register လုပ်တယ်။
- DI Container က `IEmailService` နဲ့ `EmailService` တို့ရဲ့ Mapping ကို သိမ်းထားတယ်။
- `UsersController` က `IEmailService` ကို Constructor မှာ တောင်းဆိုတဲ့အခါ Container က `EmailService` Object ကို Inject လုပ်ပေးတယ်။

## 5. မင်းရဲ့ Project ၃ ခုနဲ့ ဥပမာပြမယ်

မင်းရဲ့ Architecture က -

- Web API
- Business Logic
- Database (EF Core)

ဆိုတော့ `Program.cs` မှာ အောက်ပါအတိုင်း Register လုပ်ထားရမယ်။

```csharp
// Database Registration
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);

// Business Logic Registration
builder.Services.AddScoped<UserServices>();
```

ပြီးရင် `UserServices` မှာ -

```csharp
public class UserServices
{
    private readonly AppDbContext _db;

    public UserServices(AppDbContext db)
    {
        _db = db;
    }
}
```

Controller မှာ -

```csharp
public class UserController : ControllerBase
{
    private readonly UserServices _service;

    public UserController(UserServices service)
    {
        _service = service;
    }
}
```

ဒီမှာ DI Container က Dependency တွေကို အဆင့်ဆင့် ဖန်တီးပြီး Inject လုပ်ပေးနိုင်ပါတယ်။

## 6. AddScoped, AddTransient, AddSingleton ဘာကြောင့်ရှိတာလဲ?

Registration လုပ်တဲ့အခါ Object ရဲ့ Lifetime ကိုလည်း သတ်မှတ်ပေးရပါတယ်။

| Method | Lifetime |
|---|---|
| `AddTransient` | Resolve လုပ်တိုင်း Object အသစ် |
| `AddScoped` | HTTP Request တစ်ခုအတွင်း Scope တစ်ခုတည်း |
| `AddSingleton` | Application တစ်ခုလုံးအတွက် Instance တစ်ခုတည်း |

## အရေးကြီးဆုံး မှတ်ထားပါ

DI နဲ့ Service Registration က ဆက်စပ်နေပါတယ်။

- **Dependency Injection** = လိုအပ်တဲ့ Object ကို အပြင်ကနေ ထည့်ပေးခြင်း။
- **Service Registration** = ဘယ် Class ကို ဘယ် Interface အတွက် အသုံးပြုမယ်၊ ဘယ် Lifetime နဲ့ အသုံးပြုမယ်ဆိုတာ Container ကို ပြောပြခြင်း။
- **DI Container** = Register လုပ်ထားတဲ့ Service တွေကို ဖန်တီးပြီး လိုအပ်တဲ့နေရာတွေမှာ Inject လုပ်ပေးခြင်း။

တစ်ခုတော့ မှတ်ထားပါ။ `new` နဲ့ ကိုယ်တိုင် Object ဖန်တီးပြီး Constructor ထဲ ထည့်ပေးတာလည်း Manual Dependency Injection ဖြစ်နိုင်ပါတယ်။ ဒါပေမဲ့ ASP.NET Core ရဲ့ Built-in DI Container ကို အသုံးပြုမယ်ဆိုရင် Service Registration က အရေးကြီးပါတယ်။


# (4) Service Registration from ko lin

DI Container က ဘယ် Object ကို ဆောက်ပေးရမလဲ သိနိုင်ဖို့ `Program.cs` မှာ Register လုပ်ရပါတယ်။

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<DapperContext>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<ProductService>();
```

Request ဝင်လာရင် DI Container က Object တွေကို အောက်ပါအတိုင်း ဆောက်ပေးပါတယ်။

```text
ProductsController
       │
       ▼
ProductService
       │
       ├── AppDbContext
       └── DapperContext
```

Repository မလိုဘဲ Service က EF Core သို့မဟုတ် Dapper ကို တိုက်ရိုက်သုံးနိုင်ပါတယ်။

## Service Example

```csharp
public class ProductService
{
    private readonly AppDbContext _dbContext;
    private readonly DapperContext _dapperContext;

    public ProductService(
        AppDbContext dbContext,
        DapperContext dapperContext)
    {
        _dbContext = dbContext;
        _dapperContext = dapperContext;
    }

    public async Task<Product> GetByIdAsync(int id)
    {
        return await _dbContext.Products
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}
```

## Controller Example

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        Product product = await _productService.GetByIdAsync(id);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }
}
```

## Service Lifetime

Lifetime ဆိုတာ DI Container က Object တစ်ခုကို ဘယ်လောက်ကြာကြာ အသုံးပြုမလဲဆိုတာ ဖြစ်ပါတယ်။

| Lifetime | Instance အသစ်ဆောက်ချိန် | အသုံးများတဲ့နေရာ |
|---|---|---|
| Transient | တောင်းတိုင်း | ပေါ့ပါးပြီး State မရှိတဲ့ Service |
| Scoped | HTTP Request တစ်ခုလျှင် တစ်ခု | Business Service, `DbContext` |
| Singleton | Application တစ်ခုလုံး တစ်ခု | Thread-safe Shared Service |

```csharp
builder.Services.AddTransient<EmailFormatter>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddSingleton<ExchangeRateCache>();
```

Web API မှာ Business Service နဲ့ `DbContext` အတွက် `Scoped` ကို အများဆုံးသုံးပါတယ်။

> Singleton Service ထဲကို Scoped Service သို့မဟုတ် `DbContext` မထည့်ပါနဲ့။ Singleton က Scoped Object ကို Application တစ်လျှောက် ဖမ်းထားနိုင်ပါတယ်။

## Interface လိုသလား?

DI သုံးဖို့ Interface မဖြစ်မနေ မလိုပါဘူး။

```csharp
builder.Services.AddScoped<ProductService>();
```

Implementation အမျိုးမျိုးရှိတဲ့အခါ Interface သုံးနိုင်ပါတယ်။

```csharp
builder.Services.AddScoped<INotificationService, EmailService>();
```

Implementation တစ်ခုတည်းရှိရင် Concrete Class နဲ့ စတင်တာ ပိုရိုးရှင်းပါတယ်။

## သတိထားရန်

- Constructor မှာ Inject လုပ်ထားတဲ့ Service ကို `Program.cs` မှာ Register လုပ်ပါ
- Inject လုပ်ပေးထားတဲ့ `DbContext` ကို ကိုယ်တိုင် Dispose မလုပ်ပါနဲ့
- Class ထဲမှာ `IServiceProvider.GetRequiredService()` သုံးပြီး Dependency မဖျောက်ပါနဲ့
- Constructor Dependency အရမ်းများရင် Class ရဲ့ တာဝန်တွေကို ခွဲပါ

## အကျဉ်းချုပ်

Dependency Injection က Class တွေကို `new` နဲ့ တိုက်ရိုက်ချိတ်ဆက်မထားဘဲ လိုအပ်တဲ့ Object ကို Constructor ကနေ ထည့်ပေးပါတယ်။ ASP.NET Core မှာ Service တွေကို `Program.cs` မှာ Register လုပ်ပြီး Web Request နဲ့သက်ဆိုင်တဲ့ Service တွေအတွက် `Scoped` Lifetime ကို အသုံးများပါတယ်။

## ဆက်လက်လေ့လာရန်

- [Microsoft Learn - Dependency injection in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection)
- [Microsoft Learn - Service lifetimes](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection/service-lifetimes)
