# AJAX ဆိုတာဘာလဲ?

**AJAX** ရဲ့ အရှည်ကောက်က **Asynchronous JavaScript and XML** ဖြစ်ပါတယ်။

AJAX ဆိုတာ Web Application တစ်ခုမှာ **Page တစ်ခုလုံးကို Reload မလုပ်ဘဲ Server
(Controller) ဆီ Data ပို့ခြင်း၊ Server ကနေ Data ပြန်လည်ရယူခြင်း** လုပ်နိုင်တဲ့ နည်းပညာတစ်ခု
ဖြစ်ပါတယ်။

ယနေ့ခေတ်မှာ XML အစား JSON ကို ပိုမိုအသုံးပြုကြပါတယ်။

*jQuery မှာ AJAX Request ပို့ဖို့ $.ajax() ဆိုတဲ့ Method ပါဝင်ပါတယ်။*

## 1. AJAX မသုံးဘဲဆိုရင် ဘာဖြစ်မလဲ?

ဥပမာ User List Page မှာ Delete လုပ်မယ်ဆိုပါစို့။

1.  Delete Button နှိပ်မယ်။
2.  Controller ဆီ Request ပို့မယ်။
3.  Controller က Delete လုပ်မယ်။
4.  Page တစ်ခုလုံး ပြန် Load ဖြစ်မယ်။

## 2. AJAX သုံးရင် ဘာဖြစ်မလဲ?

1.  Delete Button နှိပ်မယ်။
2.  AJAX က Controller ဆီ Request ပို့မယ်။
3.  Controller က Delete လုပ်မယ်။
4.  Controller က JSON Response ပြန်ပို့မယ်။
5.  JavaScript က Response ကို လက်ခံမယ်။
6.  User List Table ကိုပဲ Update လုပ်မယ်။

------------------------------------------------------------------------

# AJAX နဲ့ Normal Submit ဘာကွာလဲ?

ASP.NET Core MVC မှာ `AJAX` နဲ့ `Form Submit` နှစ်မျိုးလုံးက Controller ဆီကို Data
ပို့ဖို့ အသုံးပြုပါတယ်။

အဓိက ကွာခြားချက်က **Page တစ်ခုလုံး ပြန် Load လုပ်ဖို့ လို၊ မလို** ဆိုတာပါ။

## 1. Normal Form Submit ဆိုတာ

ဥပမာ User တစ်ယောက်ကို Delete လုပ်ဖို့ Form ရေးမယ်ဆိုပါစို့။

``` html
<form method="post" action="/User/Delete">
    <input type="hidden" name="id" value="1007" />

    <button type="submit">Delete</button>
</form>
```

Controller မှာ -

``` csharp
[HttpPost]
public async Task<IActionResult> Delete(int id)
{
    var model = await service.DeleteUser(
        new UserDeleteRequestModel { Id = id }
    );

    return RedirectToAction("Index");
}
```

**အလုပ်လုပ်ပုံ**

1.  User က Delete Button ကို နှိပ်တယ်။
2.  Form က `id = 1007` ကို Controller ဆီ ပို့တယ်။
3.  Controller က Delete လုပ်တယ်။
4.  `RedirectToAction("Index")` နဲ့ User List Page ကို ပြန်သွားတယ်။
5.  Browser က Page ကို ပြန် Load လုပ်တယ်။

Normal Submit မှာ Page တစ်ခုလုံး ပြန် Load ဖြစ်လေ့ရှိပါတယ်။

## 2. AJAX ဆိုတာ

AJAX ကတော့ Page တစ်ခုလုံးကို ပြန် Load မလုပ်ဘဲ Controller ဆီ Data ပို့နိုင်တဲ့
နည်းလမ်းဖြစ်ပါတယ်။

သင့် Project ထဲက Delete Function ကို ကြည့်ပါ။

``` javascript
function deleteUser(id) {

    const confirmResult = confirm("Are you sure?");

    if (!confirmResult) return;

    $.ajax({
        type: "POST",
        url: "/User/Delete",
        data: { id: id },

        success: function(response) {

            alert(response.Message);

            if (!response.IsSuccess) {
                return;
            }

            loadData();
        },

        error: function(xhr) {
            alert(xhr.responseText);
        }
    });
}
```

Controller ကတော့ -

``` csharp
[HttpPost]
public async Task<IActionResult> Delete(int id)
{
    var model = await service.DeleteUser(
        new UserDeleteRequestModel { Id = id }
    );

    return Json(model);
}
```

**အလုပ်လုပ်ပုံ**

1.  User က Delete Button ကို နှိပ်တယ်။
2.  AJAX က `id` ကို Controller ဆီ ပို့တယ်။
3.  Controller က Delete လုပ်တယ်။
4.  Controller က JSON Response ပြန်ပို့တယ်။
5.  JavaScript ရဲ့ `success` ထဲမှာ Response ကို လက်ခံတယ်။
6.  `loadData()` ကို ပြန်ခေါ်ပြီး User List ကို Update လုပ်တယ်။

အရေးကြီးတာက Page တစ်ခုလုံး ပြန် Load လုပ်စရာ မလိုပါဘူး။

## 3. နှစ်မျိုးကို နှိုင်းယှဉ်ကြည့်မယ်

  အချက်                    Form Submit     AJAX
  ----------------------- --------------- ----------------------
  Data ပို့နိုင်လား             ရတယ်             ရတယ်
  Controller ကို ခေါ်နိုင်လား   ရတယ်             ရတယ်
  Page ပြန် Load           ပုံမှန်အားဖြင့် ရှိတယ်   မလိုဘူး
  JSON Response           လက်ခံနိုင်တယ်         လက်ခံပြီး JS နဲ့ ကိုင်တွယ်နိုင်တယ်
  Table Update            Page ပြန် Load   JS နဲ့ Update

## 4. ဘယ်အချိန်မှာ ဘယ်ဟာသုံးသင့်လဲ?

**Normal Form Submit သုံးသင့်တဲ့နေရာများ**

-   Create User
-   Edit User
-   Login
-   Form တစ်ခုလုံး Submit လုပ်ပြီး Page ပြောင်းချင်တဲ့အခါ

**AJAX သုံးသင့်တဲ့နေရာများ**

-   Delete User
-   Search User
-   User List ကို Load လုပ်ခြင်း
-   Page မပြောင်းဘဲ Table Update လုပ်ခြင်း
