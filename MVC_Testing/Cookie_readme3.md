

## 1. What is Authentication?

**Authentication = သင်ဘယ်သူလဲဆိုတာ စစ်ဆေးခြင်း**

User တစ်ယောက်ရဲ့ Identity (ကိုယ်ရေးအချက်အလက်) ကို အတည်ပြုခြင်းပါ။

## 2. What is Authorization?

**Authorization = သင်ဘာလုပ်ခွင့်ရှိလဲဆိုတာ စစ်ဆေးခြင်း**

Authentication အောင်မြင်ပြီးတဲ့ User ကို ဘယ် Page တွေ ဝင်ခွင့်ရှိလဲ၊ ဘယ် Action တွေ လုပ်ခွင့်ရှိလဲဆိုတာ စစ်ဆေးတာပါ။

## 3. What is Cookie?

Cookie ဆိုတာ Website က User ရဲ့ Browser ထဲမှာ သိမ်းဆည်းပေးထားတဲ့ Data အသေးစားတစ်ခု ဖြစ်ပါတယ်။

ဥပမာ သင် Facebook ကို Login ဝင်လိုက်တယ်ဆိုပါစို့။

Browser ကို ပိတ်ပြီး ပြန်ဖွင့်တဲ့အခါ Login ထပ်မဝင်ရဘဲ Facebook ကို အသုံးပြုနိုင်တယ်။

**ဘာကြောင့်လဲ?**

အကြောင်းက Browser ထဲမှာ Login အတွက် အသုံးပြုတဲ့ Authentication Cookie ကို သိမ်းထားလို့ပါ။

## 4. Purpose of Cookie

အဓိက ရည်ရွယ်ချက်က Website က User ကို မှတ်မိနေဖို့ (Remember the User) ဖြစ်ပါတယ်။

ဥပမာ Cookie မရှိဘူးဆိုရင်—

1. User က Login ဝင်တယ်။
2. Home Page ကို ရောက်တယ်။
3. နောက်ထပ် Page တစ်ခုဖြစ်တဲ့ Profile ကို သွားတယ်။
4. Website က အရင် Login ဝင်ထားတဲ့ User ဆိုတာကို မသိနိုင်တော့ဘူး။
5. Login ပြန်ဝင်ခိုင်းရနိုင်တယ်။

ဘာကြောင့်လဲဆိုတော့ HTTP က Stateless Protocol ဖြစ်လို့ပါ။

**Stateless** ဆိုတာ Request တစ်ခုနဲ့ တစ်ခုကြားမှာ အရင် Request ရဲ့ အချက်အလက်တွေကို HTTP က အလိုအလျောက် မှတ်မထားတာကို ဆိုလိုပါတယ်။

ဒါကြောင့် Cookie ကို အသုံးပြုပြီး User ရဲ့ Login အခြေအနေကို ဆက်လက်မှတ်မိစေပါတယ်။

## 5. Cookie Using Examples

Cookie ကို Login အတွက်ပဲ အသုံးပြုတာ မဟုတ်ပါဘူး။

- **Authentication:** User Login ဝင်ထားကြောင်း မှတ်မိစေခြင်း။
- **Shopping Cart:** Shopping Cart အချက်အလက်အချို့ သိမ်းခြင်း။
- **Language:** User ရွေးထားတဲ့ Language ကို မှတ်ထားခြင်း။
- **Preferences:** Website Theme (Dark / Light) ကို မှတ်ထားခြင်း။

Security အတွက် Authentication Cookie တွေမှာ `HttpOnly`, `Secure`, `SameSite` စတဲ့ Settings တွေကို သေချာသတ်မှတ်ဖို့ လိုပါတယ်။
