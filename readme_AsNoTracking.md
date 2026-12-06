# EF Core `AsNoTracking()` and Overhead

## 1. What is Overhead?

Programming မှာ **Overhead** ဆိုတာ အဓိကအလုပ်တစ်ခုကို လုပ်ဆောင်ဖို့အတွက် လိုအပ်တဲ့ အလုပ်အပြင် ထပ်ဆောင်းအသုံးပြုရတဲ့ Resources တွေကို ဆိုလိုပါတယ်။

ဥပမာ -

Web API က Database ထဲက User 1000 ကို ယူတယ်ဆိုပါစို့။

```csharp
var users = await _db.Users.ToListAsync();
```

EF Core က User Data တွေကို ယူရုံတင်မကဘဲ Tracking လုပ်ဖို့အတွက်လည်း အလုပ်ထပ်လုပ်ရပါတယ်။

- User Object တွေကို Change Tracker ထဲမှာ မှတ်ထားတယ်။
- Entity တွေရဲ့ Original Values တွေကို သိမ်းထားတယ်။
- ဘယ် Property တွေ ပြောင်းလဲသွားလဲ စစ်ဆေးနိုင်အောင် စီမံထားတယ်။
- `SaveChangesAsync()` ခေါ်တဲ့အခါ ဘယ် Data တွေ Update လုပ်ရမလဲ သိနိုင်အောင် ပြင်ဆင်ထားတယ်။

ဒီလို Tracking အတွက် ထပ်မံအသုံးပြုရတဲ့ CPU နဲ့ Memory စတဲ့ Resources တွေကို **Overhead** လို့ ခေါ်ပါတယ်။

### Tracking Query

- Database Data ရယူခြင်း — **Main Work**
- Change Tracking အတွက် ထပ်ဆောင်းအလုပ် — **Overhead**

ဒီခွဲခြားချက်က သဘောတရားကို နားလည်စေဖို့ ဖြစ်ပြီး တကယ့် Resource အသုံးပြုမှုအချိုးကို မဖော်ပြပါ။

## 2. What is the Main Purpose of `AsNoTracking()`?

`AsNoTracking()` ရဲ့ အဓိကရည်ရွယ်ချက်က **Read-only Query တွေမှာ မလိုအပ်တဲ့ Change Tracking အလုပ်ကို ရှောင်ရှားဖို့** ဖြစ်ပါတယ်။

တစ်နည်းအားဖြင့် -

> "ငါက ဒီ Data တွေကို ဖတ်ရုံပဲ ဖတ်မှာ။ Update လုပ်ဖို့ မလိုဘူး။ ဒါကြောင့် Change Tracker ထဲမှာ မှတ်မထားပါနဲ့။"

လို့ EF Core ကို ပြောလိုက်တာနဲ့ တူပါတယ်။

### Without `AsNoTracking()`

```csharp
[HttpGet]
public async Task<IActionResult> GetUsers()
{
    var users = await _db.Users.ToListAsync();

    return Ok(users);
}
```

ဒီမှာ EF Core က -

1. Database က User Data တွေယူတယ်။
2. User Objects တွေကို Change Tracker ထဲမှာ မှတ်ထားတယ်။
3. Client ဆီ Data ပြန်ပေးတယ်။

### With `AsNoTracking()`

```csharp
[HttpGet]
public async Task<IActionResult> GetUsers()
{
    var users = await _db.Users
        .AsNoTracking()
        .ToListAsync();

    return Ok(users);
}
```

ဒီမှာ EF Core က -

1. Database က User Data တွေယူတယ်။
2. Change Tracker ထဲမှာ မမှတ်ထားဘူး။
3. Client ဆီ Data ပြန်ပေးတယ်။

ဒါကြောင့် Read-only Query တွေမှာ Tracking Overhead ကို လျှော့ချနိုင်ပါတယ်။

## 3. Why Does It Improve Performance?

User Data အများကြီးကို ဖတ်တဲ့အခါ Change Tracking အတွက် Memory နဲ့ CPU အသုံးပြုမှု ရှိပါတယ်။

`AsNoTracking()` သုံးလိုက်ရင် အဲဒီ Tracking လုပ်ငန်းစဉ်ကို ရှောင်နိုင်တဲ့အတွက် -

- Memory အသုံးပြုမှု လျော့နိုင်တယ်။
- CPU အလုပ် လျော့နိုင်တယ်။
- Query Execution အတွက် Overhead လျော့နိုင်တယ်။

သို့သော် Query အားလုံးမှာ သိသာတဲ့ Performance Improvement ရမယ်လို့တော့ အာမမခံနိုင်ပါဘူး။ Data အရေအတွက်နဲ့ Query အမျိုးအစားပေါ် မူတည်ပါတယ်။

## 4. When Should You Use It in Your Web API?

| API Type | Recommended |
|---|---|
| GET All Users | `AsNoTracking()` |
| GET User By ID (Read only) | `AsNoTracking()` |
| POST Create User | ပုံမှန် Tracking |
| PUT Update User |`AsNoTracking()`+ `stateModified `|
| DELETE User |ပုံမှန် Tracking |

### Example: GET User By ID

```csharp
[HttpGet("{id}")]
public async Task<IActionResult> GetUserById(int id)
{
    var user = await _db.Users
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.Id == id);

    if (user == null)
    {
        return NotFound();
    }

    return Ok(user);
}
```

ဒီ API က User Data ကို ရှာပြီး Client ဆီ ပြန်ပေးရုံပဲ ဖြစ်တဲ့အတွက် `AsNoTracking()` သုံးနိုင်ပါတယ်။

## 5. Final Summary

ဒီနှစ်ခုကို သေချာမှတ်ထားပါ။

- **Overhead** = အဓိကအလုပ်အပြင် ထပ်ဆောင်းအသုံးပြုရတဲ့ Resources နဲ့ Processing ဖြစ်တယ်။
- **Tracking** = EF Core က Entity တွေရဲ့ ပြောင်းလဲမှုကို စောင့်ကြည့်မှတ်သားထားတာ ဖြစ်တယ်။
- **`AsNoTracking()`** = Change Tracking ကို ပိတ်ပြီး Read-only Query တွေမှာ မလိုအပ်တဲ့ Processing ကို လျှော့ချတာ ဖြစ်တယ်။

### Easy Way to Remember



**`AsNoTracking()` ရဲ့ Main Purpose က Read-only Query တွေကို ပိုမိုပေါ့ပါးပြီး ထိရောက်စေဖို့ ဖြစ်ပါတယ်။**

---

