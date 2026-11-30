# Software Architecture & N-Layer Architecture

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