# ViewData, ViewBag & TempData

## 1. ViewData ဆိုတာဘာလဲ?

ViewData ဆိုတာ Controller ကနေ View ဆီကို Data ပို့ပေးနိုင်တဲ့ Dictionary Object
တစ်ခုဖြစ်ပါတယ်။

-   Key နဲ့ Value ပုံစံ အသုံးပြုတယ်။
-   Key က `string` ဖြစ်တယ်။
-   Value က `object` ဖြစ်တယ်။
-   လက်ရှိ Request တစ်ခုအတွင်းမှာပဲ အသုံးပြုနိုင်တယ်။

### Controller

``` csharp
public IActionResult Index()
{
    ViewData["Title"] = "User List";
    ViewData["Message"] = "Welcome to User Management";

    return View();
}
```

### View (Index.cshtml)

``` html
<h1>@ViewData["Title"]</h1>

<p>@ViewData["Message"]</p>
```

### Output

``` text
User List
Welcome to User Management
```

### ViewData ကို ဘယ်အချိန်မှာ အသုံးပြုမလဲ?

View ဆီ Data ပို့ချင်တဲ့အခါ အသုံးပြုနိုင်ပါတယ်။

ဥပမာ -

-   Page Title
-   Category List
-   Dropdown Data

## 2. TempData ဆိုတာဘာလဲ?

TempData ဆိုတာ Request တစ်ခုကနေ နောက် Request တစ်ခုဆီ Data ကို ခဏသိမ်းထားပြီး ပို့ပေးနိုင်တဲ့
Feature ဖြစ်ပါတယ်။

အထူးသဖြင့် `RedirectToAction()` အသုံးပြုတဲ့အခါ အလွန်အသုံးဝင်ပါတယ်။

### Controller

``` csharp
public IActionResult Index()
{
    TempData["Name"] = "Mg Mg";

    return RedirectToAction("Create");
}

public IActionResult Create()
{
    return View();
}
```

### View (Create.cshtml)

``` html
<h1>@TempData["Name"]</h1>
```

### Output

``` text
Mg Mg
```

Redirect ပြီးနောက် Data ရရှိပါတယ်။

ဥပမာ User တစ်ယောက် Create လုပ်ပြီးတဲ့အခါ Success Message ပြချင်တယ်ဆိုပါစို့။

အသုံးပြုနိုင်တဲ့ ဥပမာများ -

-   Create Success
-   Update Success
-   Delete Success

## 3. Request ဆိုတာဘာလဲ?

User က Browser မှာ URL တစ်ခုကို ဝင်လိုက်တဲ့အခါ Browser က Server ဆီ Request ပို့ပါတယ်။

ဥပမာ -

``` text
https://localhost:7000/User/Index
```

ဒီ URL ကို ဝင်လိုက်ရင် -

1.  Browser က Controller ဆီ Request ပို့တယ်။
2.  Controller က အလုပ်လုပ်တယ်။
3.  Controller က View ကို ပြန်ပို့တယ်။
4.  Browser မှာ View ကို ပြသတယ်။

ဒီလုပ်ငန်းစဉ်တစ်ခုကို Request တစ်ခုလို့ နားလည်ထားပါ။

## 4. ViewData & TempData ကွာခြားချက်

-   **ViewData** = လက်ရှိ Request အတွက် Data ပို့တယ်။
-   **TempData** = နောက် Request တစ်ခုအထိ Data ကို သယ်သွားနိုင်တယ်။

  


