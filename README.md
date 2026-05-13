<div align="center">

<img src="Logo.png" alt="Prompt Notes Manager" width="140" />

# مدير البرومبتات
### Prompt Notes Manager

تطبيق سطح مكتب صغير وسريع لإدارة وتنظيم برومبتات الذكاء الاصطناعي،
مستوحى من Windows Sticky Notes، يعمل بالكامل بدون اتصال بالإنترنت.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)]()
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D6?logo=windows)]()
[![License](https://img.shields.io/badge/License-MIT-green.svg)]()
[![Open Source](https://img.shields.io/badge/Open%20Source-%E2%9D%A4-red.svg)]()

</div>

---

## 📖 نظرة عامة

**مدير البرومبتات (Prompt Notes Manager)** هو تطبيق ويندوز مفتوح المصدر يُساعدك على
حفظ وتنظيم برومبتات الذكاء الاصطناعي التي تستخدمها يومياً مع ChatGPT و Claude
و Gemini و غيرها من النماذج. التطبيق يحاكي تجربة الـ Sticky Notes في ويندوز،
لكن مع قاعدة بيانات محلية، بحث فوري، تصنيفات، وسوم، ومفضلة.

> 🎓 هذا المشروع هو أحد مشاريع **دورة تطوير برامج الكمبيوتر باستخدام الذكاء الاصطناعي**،
> ويُقدَّم كمشروع **مفتوح المصدر** للاستفادة منه وتطويره.

---

## ✨ المزايا الرئيسية

### 📝 إدارة البرومبتات
- إضافة وتعديل وحذف البرومبتات (CRUD كامل).
- ست ألوان pastel للملاحظات: أصفر، أخضر، بنفسجي، أزرق، وردي، برتقالي.
- **حذف مرن (Soft Delete)** يحفظ البرومبتات في قاعدة البيانات ويسمح باستعادتها لاحقاً.
- تحريك أفقي على البطاقة (Swipe-to-delete) لحذف سريع.

### 🔍 البحث والتصفية
- بحث فوري في العنوان والنص والوسوم والتصنيف.
- فلاتر جاهزة: **الكل / المثبتة / المفضلة / حسب الوسم / آخر استخدام**.
- ترتيب ذكي حسب التثبيت ثم آخر استخدام.

### 🏷️ التنظيم
- **تصنيفات (Categories)** ثابتة جاهزة مع إمكانية التوسعة.
- **وسوم (Tags)** ديناميكية تُنشأ تلقائياً.
- **مفضلة (Favorite)** و **تثبيت أعلى القائمة (Pin to top)**.

### 📋 النسخ السريع
- زر نسخ كبير وزر نسخ مصغّر على كل بطاقة.
- **إشعار Toast** يؤكّد عملية النسخ.
- تحديث تلقائي لحقول `LastUsedAt` و `UseCount` عند كل نسخة.

### 🌐 دعم لغوي كامل
- **العربية / English** مع تبديل فوري داخل التطبيق.
- تبديل **FlowDirection** بين **RTL / LTR** تلقائياً.
- خط **Tajawal** من Google Fonts مضمَّن داخل التطبيق (لا يحتاج تثبيت على النظام).

### 🎨 الواجهة والتجربة
- نافذة بحجم تطبيق هاتف: **420×780** افتراضياً، قابلة للتغيير ضمن حدود معقولة.
- **الوضع الفاتح والداكن (Light/Dark Theme)**.
- تصميم مستوحى من Sticky Notes: كروت بحواف دائرية، ظلال ناعمة، ألوان pastel.
- مربعات حوار داخل التطبيق (In-app dialogs) بدلاً من نوافذ ويندوز التقليدية.

### 💾 الإعدادات والبيانات
- **تصدير / استيراد JSON** لجميع البرومبتات.
- **نسخ احتياطي** لقاعدة البيانات بنقرة واحدة.
- خيارات: **التشغيل مع ويندوز**، **دائماً في الأعلى**، **التصغير إلى علبة النظام**.

### 🚀 التحديث التلقائي
- يدمج **Velopack** للتحديث التلقائي مباشرة من **GitHub Releases**.
- يتحقّق من الإصدارات الجديدة عند بدء التشغيل ويُنزّلها بصمت.

---

## 🏗️ المعمارية والتقنيات

| الطبقة | التقنية |
|--------|---------|
| واجهة المستخدم | **WPF** (.NET 8 LTS — `net8.0-windows`) |
| نمط التصميم | **MVVM** (Model–View–ViewModel) |
| قاعدة البيانات | **SQLite** محلية في مجلد المستخدم (`%AppData%`) |
| الخط | **Tajawal** (Google Fonts) مضمَّن كـ Resource |
| Dependency Injection | `Microsoft.Extensions.DependencyInjection` |
| التحزيم والتحديث | **Velopack** + **GitHub Releases** |

### هيكل الـ Solution

```
PromptNotesManager/
├── PromptNotesManager.App/          ← تطبيق WPF (Views, ViewModels, Services, Resources)
├── PromptNotesManager.Core/         ← Models, Interfaces, Enums, Helpers (POCOs نقية)
├── PromptNotesManager.Data/         ← SQLite Repositories, Migrations, Seed
├── PromptNotesManager.Packager/     ← أداة WPF لبناء ونشر الإصدار بنقرة واحدة
├── UI/                              ← التصاميم المرجعية الأصلية (PNG)
├── Logo.png                         ← أيقونة المشروع
└── PromptNotesManager.slnx          ← ملف الـ Solution
```

#### `PromptNotesManager.Core`
يحتوي على نماذج البيانات (`Prompt`, `Category`, `Tag`, `PromptTag`, `PromptTemplate`, `AppSetting`)،
الـ Enums (`NoteColor`, `AppTheme`, `AppLanguage`, `PromptFilterMode`)،
وواجهات الـ Repositories والخدمات. مشروع Class Library نقي بلا تبعيات على WPF.

#### `PromptNotesManager.Data`
تنفيذ الـ Repositories باستخدام `Microsoft.Data.Sqlite`، مع `DatabaseInitializer`
ينشئ الجداول الست عند أول تشغيل، ويُغذّيها بالتصنيفات والقوالب الافتراضية (Seed).

#### `PromptNotesManager.App`
الواجهات (XAML)، الـ ViewModels، خدمات التنقّل والـ Theme والـ Localization،
الـ Resource Dictionaries للموارد المُترجَمة، وملف `App.xaml.cs` الذي يبني حاوية DI.

#### `PromptNotesManager.Packager`
تطبيق مستقل يُتيح **بناء + تحزيم + نشر** الإصدار إلى GitHub Releases بنقرة واحدة
عبر `dotnet publish` ثم Velopack ثم `gh release`.

---

## ⚙️ متطلبات التشغيل

- **نظام التشغيل**: Windows 10 / 11 (64-bit).
- **عند البناء من المصدر**:
  - [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
  - Visual Studio 2022 أو أحدث (اختياري — يكفي SDK + محرّر).
  - [GitHub CLI](https://cli.github.com/) إذا أردت استخدام الـ Packager للنشر.

---

## 🚀 التثبيت والتشغيل

### تنزيل النسخة الجاهزة
يمكنك تنزيل أحدث إصدار مباشرة من صفحة [**Releases**](../../releases) على GitHub.
بعد التثبيت سيتولّى التطبيق تحديث نفسه تلقائياً عند صدور إصدارات جديدة.

### البناء من المصدر

```powershell
# 1) استنساخ المستودع
git clone https://github.com/<owner>/PromptNotesManager.git
cd PromptNotesManager

# 2) استرجاع الحزم
dotnet restore .\PromptNotesManager.slnx

# 3) البناء
dotnet build .\PromptNotesManager.slnx -c Debug

# 4) التشغيل
dotnet run --project .\PromptNotesManager.App
```

ستجد قاعدة البيانات (`prompt_notes.db`) داخل:
```
%AppData%\PromptNotesManager\
```

---

## 📦 إصدار نسخة جديدة (للمطوّرين)

استخدم مشروع `PromptNotesManager.Packager` للحصول على عملية نشر بنقرة واحدة:

```powershell
dotnet run --project .\PromptNotesManager.Packager
```

تتضمّن النافذة:
1. **Bump Version** — يزيد رقم الإصدار في `PromptNotesManager.App.csproj`.
2. **Build** — يستدعي `dotnet publish` على `win-x64`.
3. **Pack** — يستخدم Velopack لإنتاج `.nupkg` و `Setup.exe` داخل `artifacts/`.
4. **Publish to GitHub** — يرفع الـ Release ويصبح متاحاً لجميع المستخدمين.

---

## 🗂️ نموذج البيانات

```text
┌────────────┐       ┌────────────┐       ┌────────────┐
│  Category  │◄──────│   Prompt   │──────►│ PromptTag  │──────►│   Tag    │
└────────────┘       └────────────┘       └────────────┘       └──────────┘
                            │
                            ▼
                     ┌──────────────┐
                     │ AppSetting   │
                     └──────────────┘
                     ┌──────────────────┐
                     │ PromptTemplate   │
                     └──────────────────┘
```

| الحقل المهم في `Prompt` | الوصف |
|-------------------------|-------|
| `Title`, `Body` | عنوان البرومبت ونصّه |
| `Color` | لون الملاحظة (Yellow / Green / Purple / Blue / Pink / Orange) |
| `IsFavorite`, `IsPinned` | مفضلة وتثبيت |
| `IsDeleted` | علم الحذف المرن |
| `LastUsedAt`, `UseCount` | إحصائيات الاستخدام |
| `CreatedAt`, `UpdatedAt` | تواريخ ISO 8601 |

---

## 🎨 لوحة الألوان

| الاسم | القيمة |
|------|--------|
| Primary Blue | `#2563EB` |
| Yellow Note | `#FFF6D8` |
| Green Note | `#DCFCE7` |
| Purple Note | `#F3E8FF` |
| Blue Note | `#DBEAFE` |
| Pink Note | `#FCE7F3` |
| Orange Note | `#FFEDD5` |
| Background | `#F8FAFC` |
| Surface | `#FFFFFF` |
| Text | `#111827` |
| Muted Text | `#6B7280` |
| Border | `#E5E7EB` |

---

## 🛣️ مراحل التطوير

بُني المشروع تدريجياً على **11 مرحلة** (Stage 0 → Stage 10):

| المرحلة | المحتوى |
|--------|---------|
| **0** | هيكلة الـ Solution إلى ثلاثة مشاريع (App / Core / Data) |
| **1** | Models, Interfaces, MVVM Infrastructure, DI bootstrap |
| **2** | SQLite Schema, Repositories, Seed |
| **3** | تعريب AR / EN، خط Tajawal، تبديل FlowDirection |
| **4** | نافذة بحجم الهاتف، Themes، MainView، Empty State |
| **5** | واجهات CRUD للبرومبتات (Editor + Details) |
| **6** | بحث، فلترة، نسخ، Toast، Favorite، Pin |
| **7** | شاشة الإعدادات، الوضع الداكن، Export/Import JSON، Backup |
| **8** | أيقونة Multi-Resolution، Tray، تدقيق RTL، تنظيف |
| **9** | تكامل Velopack للتحديث التلقائي من GitHub Releases |
| **10** | مشروع Packager — نشر بنقرة واحدة |
| **11** | تحسينات الواجهة: مربعات حوار داخلية، Swipe-to-delete، تصميم بطاقات محسّن |

تفاصيل كل مرحلة موثّقة بالكامل في ملف [`agent.md`](agent.md).

---

## 🤝 المساهمة (Contributing)

المشروع مفتوح المصدر ويُرحَّب بكل مساهمة:

1. **Fork** للمستودع.
2. أنشئ فرعاً جديداً: `git checkout -b feature/my-feature`.
3. اكتب تعديلاتك مع الالتزام بنمط الكود الموجود (MVVM، Async/Await، CancellationToken).
4. شغّل البناء: `dotnet build` للتأكد من عدم وجود تحذيرات.
5. ارسل **Pull Request** مع وصف واضح للتغيير.

### إرشادات المساهمة
- اتبع نمط MVVM ولا تضع منطقاً في الـ Code-behind.
- جميع الـ Repository Methods يجب أن تكون `async` مع `CancellationToken`.
- التعريب: أي نص ظاهر للمستخدم يجب أن يُضاف إلى ملفات الموارد العربية والإنجليزية.
- لا تستخدم MessageBox من ويندوز — استخدم Dialog Service داخل التطبيق.

---

## 📜 الترخيص

هذا المشروع **مفتوح المصدر** ومُرخَّص تحت **رخصة MIT**.
بإمكانك استخدامه وتعديله ونشره بحرية مع الإبقاء على ذكر المصدر.

---

## 🎓 عن الدورة

هذا المشروع جزء من **دورة تطوير برامج الكمبيوتر باستخدام الذكاء الاصطناعي**،
ويهدف إلى عرض كيفية:
- بناء تطبيق سطح مكتب كامل بـ C# / WPF / SQLite.
- اتّباع أنماط هندسية احترافية (MVVM + DI + Repository).
- تصميم واجهة عربية أنيقة تدعم RTL بشكل صحيح.
- التحزيم والتوزيع والتحديث التلقائي عبر GitHub Releases.
- العمل مع وكلاء الذكاء الاصطناعي تدريجياً عبر مراحل موثّقة (`agent.md`).

---

## 🙏 شكر وتقدير

- **Google Fonts** على خط Tajawal.
- **Velopack** لتسهيل توزيع تطبيقات .NET.
- جميع الأدوات مفتوحة المصدر التي اعتمد عليها المشروع.

---

<div align="center">

**صُنع بـ ❤️ كجزء من رحلة التعلّم في تطوير البرامج بمساعدة الذكاء الاصطناعي.**

</div>
