## 1. Razor Syntax ဆိုတာဘာလဲ?

Razor ဆိုတာ `.cshtml` ဖိုင်ထဲမှာ HTML နဲ့ C# ကို ပေါင်းစပ်ရေးသားနိုင်အောင် လုပ်ပေးတဲ့ Syntax ဖြစ်ပါတယ်။

အဓိကမှတ်ရမှာက `@` ဖြစ်ပါတယ်။ `@` ကို အသုံးပြုပြီး HTML ထဲမှာ C# Code ကို ရေးသားနိုင်ပါတယ်။

## 2. Razor Syntax အမျိုးအစား ၃ မျိုး

### A. Implicit Expression — `@variable`

Variable ရဲ့ Value ကို HTML မှာ ထုတ်ပြဖို့ အသုံးပြုပါတယ်။

```cshtml
@{
    string username = "Mg Mg";
    int age = 20;
}

<h1>@username</h1>
<p>@age</p>
```

**Output:**

```text
Mg Mg
20
```

### B. Explicit Expression — `@(expression)`

C# Expression တွေကို ရေးသားပြီး Result ထုတ်ပြဖို့ အသုံးပြုပါတယ်။

```cshtml
@{
    int a = 10;
    int b = 20;
}

<p>Total: @(a + b)</p>
<p>Multiply: @(a * b)</p>
```

**Output:**

```text
Total: 30
Multiply: 200
```

### C. Code Block — `@{ }`

C# Statement တွေကို ရေးသားဖို့ အသုံးပြုပါတယ်။

```cshtml
@{
    int count = 0;
    string name = "User";
    count++;
}
```

ဒီ Code Block ထဲမှာ Variable ကြေညာခြင်း၊ Condition စစ်ခြင်း၊ Calculation လုပ်ခြင်းတွေ ပြုလုပ်နိုင်ပါတယ်။

---

## 3. What is MVC ? What is the Purpose of MVC?

MVC ဆိုတာ **Model – View – Controller** ရဲ့ အတိုကောက်ဖြစ်ပါတယ်။

MVC က Software Development မှာ အသုံးပြုတဲ့ **Architectural Pattern** တစ်ခုဖြစ်ပြီး Application တစ်ခုရဲ့ Code တွေကို တာဝန်အလိုက် အပိုင်း ၃ ပိုင်း ခွဲခြားထားပါတယ်။

အဓိကရည်ရွယ်ချက်က Application တစ်ခုကို စနစ်တကျ တည်ဆောက်နိုင်ဖို့၊ Code တွေကို ထိန်းသိမ်းရလွယ်ကူဖို့နဲ့ တစ်ပိုင်းချင်းစီကို သီးခြားပြင်ဆင်နိုင်ဖို့ ဖြစ်ပါတယ်။

### MVC ရဲ့ အပိုင်း ၃ ပိုင်း

#### 1. Controller

Request ကို လက်ခံပြီး ဘာလုပ်ရမလဲ ဆုံးဖြတ်ပေးတယ်။ Model နဲ့ View တို့ကို ချိတ်ဆက်ပေးတဲ့ အဓိကအပိုင်း ဖြစ်ပါတယ်။

#### 2. Model

Data နဲ့ Business Logic ကို ကိုင်တွယ်တယ်။

#### 3. View

User ကို ပြသမယ့် UI ကို တည်ဆောက်တယ်။

### ASP.NET Core MVC ကို ဘယ်နေရာတွေမှာ သုံးလဲ?

*Note: ASP.NET Core MVC က Web Development အတွက် ရည်ရွယ်ထားတဲ့ Framework ဖြစ်ပါတယ်။*
- Business Websites
- E-commerce Websites
- Admin Dashboards
- User Management Systems
- Online Booking Systems
- Web-based Management Systems 

*In my project,model is in Domain.ServiceLayer from LayerArchitecture folder*


