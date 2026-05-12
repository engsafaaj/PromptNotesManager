# agent.md — Prompt Notes Manager (مدير البرومبتات)

> ذاكرة المشروع الدائمة. **يجب على الوكيل قراءة هذا الملف قبل أي مرحلة جديدة وتحديثه بعد انتهاء المرحلة.**

---

## 1. Project Overview

- **اسم المشروع**: Prompt Notes Manager
- **الاسم العربي داخل الواجهة**: مدير البرومبتات
- **الهدف**: تطبيق سطح مكتب صغير وسريع لإدارة وتنظيم برومبتات الذكاء الاصطناعي، مستوحى من Windows Sticky Notes. يعمل بالكامل Offline.
- **التقنية المستخدمة**: C# + WPF + MVVM، .NET 8 LTS (`net8.0-windows`).
- **قاعدة البيانات**: SQLite محلي داخل مجلد AppData للمستخدم (`prompt_notes.db`).
- **التحزيم النهائي**: Velopack + GitHub Releases (يُضاف في Stage 9/10 فقط — ليس قبل ذلك).
- **المنصات المستهدفة**: Windows 10/11 desktop, runtime `win-x64`.

---

## 2. Core Requirements

- WPF + C# + MVVM Pattern.
- SQLite كقاعدة بيانات محلية خفيفة.
- تعريب كامل: العربية / English.
- تبديل سريع للـ FlowDirection بين RTL / LTR من داخل التطبيق.
- خط Google Font **Tajawal** مضمَّن داخل التطبيق (لا يعتمد على تثبيت النظام).
- تصميم مستوحى من Windows Sticky Notes (كروت بألوان pastel، حواف دائرية، ظل ناعم).
- نافذة بحجم تطبيق هاتف:
  - Default: 420×780
  - Min: 390×680
  - Max: 520×900
- بدون Dashboard، بدون Sidebar.
- إدارة البرومبتات CRUD كاملة.
- بحث فوري داخل العنوان/النص/الوسوم/التصنيف.
- تصنيفات (Categories) ثابتة مع seed أولي.
- وسوم (Tags) ديناميكية.
- مفضلة (Favorite).
- تثبيت أعلى القائمة (Pin to top).
- نسخ سريع إلى Clipboard مع Toast.
- استيراد/تصدير JSON.
- نسخ احتياطي لقاعدة البيانات.
- إعدادات: ثيم (فاتح/داكن)، لغة، Always on top، Start with Windows، Minimize to tray.
- Soft delete (`IsDeleted = 1` بدلاً من الحذف الفعلي).
- تحديث `LastUsedAt` و `UseCount` عند كل نسخ.
- Velopack auto-update عبر GitHub Releases — **مرحلة أخيرة فقط**.

---

## 3. UI Design Reference

التصاميم الثمانية المرجعية موجودة في مجلد `UI/` (تم فحصها جميعاً):

| الملف | الشاشة | المحتوى الرئيسي |
|------|--------|------------------|
| `ChatGPT Image May 11, 2026, 08_47_11 PM (1).png` | **Main Prompt List** | عنوان "مدير البرومبتات"، شريط بحث، Chips للتصنيفات، كروت ملاحظات بألوان pastel، زر + عائم. |
| `ChatGPT Image May 11, 2026, 08_47_12 PM (2).png` | **Add New Prompt** | فورم إضافة برومبت، اختيار التصنيف، الوسوم، نص البرومبت، اختيار لون الملاحظة، Templates سريعة، زر "حفظ البرومبت". |
| `ChatGPT Image May 11, 2026, 08_47_12 PM (3).png` | **Prompt Details** | زر رجوع، عنوان البرومبت، أيقونات Favorite/Pin، كرت كبير بلون الملاحظة، التصنيف، الوسوم، التواريخ، زر نسخ كبير، أزرار تعديل/حذف. |
| `ChatGPT Image May 11, 2026, 08_47_15 PM (4).png` | **Edit Prompt** | نفس فورم الإضافة مع تعبئة الحقول، Toggle switches للمفضلة والتثبيت، زر "تحديث البرومبت" وزر "تجاهل التغييرات". |
| `ChatGPT Image May 11, 2026, 08_47_16 PM (5).png` | **Search & Filter** | بحث متقدم، فلاتر (الكل/المثبتة/المفضلة/الوسوم/آخر استخدام)، عدد النتائج، كروت النتائج. |
| `ChatGPT Image May 11, 2026, 08_47_16 PM (6).png` | **Settings** | المظهر (فاتح/داكن/لون التمييز)، البيانات (Export/Import/Backup)، السلوك (Start with Windows / Always on top / Minimize to tray)، حول التطبيق. |
| `ChatGPT Image May 11, 2026, 08_47_17 PM (7).png` | **Empty State** | placeholder ورسوم بسيطة، "لا توجد برومبتات بعد"، زر "إضافة برومبت". |
| `ChatGPT Image May 11, 2026, 08_47_17 PM (8).png` | **Main List (variant)** | لقطة بديلة من القائمة الرئيسية تظهر حالة مختلفة من الكروت. |

أيقونة التطبيق: `Logo.png` في جذر المستودع (نسخة عاملة داخل `PromptNotesManager.App/Assets/Logo.png`).

### لوحة الألوان المعتمدة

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
| Error | `#DC2626` |
| Success | `#16A34A` |

---

## 4. Development Plan

يبنى المشروع على 11 مرحلة مرقمة (0..10). **لا يُسمح بالقفز** — يجب التوقف بعد كل مرحلة وعرض ما تم وكيفية الفحص قبل الانتقال.

| Stage | الاسم | المحتوى المختصر |
|-------|-------|-----------------|
| **0** | Project Planning & Skeleton | إنشاء `agent.md`، Solution، 3 مشاريع (App/Core/Data)، هيكل المجلدات الفارغ. |
| **1** | Core Architecture | Models، Interfaces، BaseViewModel، RelayCommand، Navigation/Theme/Localization service skeletons. |
| **2** | SQLite Database | DatabaseInitializer، الجداول الست، Repositories، Seed للتصنيفات والقوالب، اختبار CRUD. |
| **3** | Localization | موارد AR/EN، FlowDirection switching، حفظ اللغة في Settings، تطبيق خط Tajawal. |
| **4** | Main UI Shell | النافذة الرئيسية بحجم الهاتف، Theme/Styles، MainView (static)، Category chips، Search box، Empty state. |
| **5** | Prompt CRUD UI | Add/Edit/Details/Delete مربوطة بـ SQLite. |
| **6** | Search, Filter, Copy | البحث، الفلاتر، Favorite، Pin، Copy to clipboard، Toast، تحديث LastUsedAt/UseCount. |
| **7** | Settings & Data Tools | Settings screen، Theme/Language switching، Export/Import JSON، Backup DB، Always on top، Tray، Start with Windows. |
| **8** | Polish & QA | تحسين التصميم، إصلاح RTL، تباعد، أداء، تنظيف الكود. |
| **9** | Velopack Integration | Velopack داخل App startup، GitHub Releases كمصدر، بدون Tokens داخل الكود. |
| **10** | Packager Project | `PromptNotesManager.Packager` كتطبيق WPF مستقل: Build + Pack + Publish بنقرة. |

---

## 5. Progress Log

> **Format**: التاريخ + الإنجاز + الملفات + المشاكل + المرحلة التالية.

### 2026-05-11 — Stage 0 — Completed ✅

**ما تم إنجازه:**
- إنشاء `agent.md` بكل الأقسام السبعة (Overview / Requirements / UI / Plan / Progress / Decisions / Known Issues).
- إعادة هيكلة المشروع الأصلي: مجلد `PromptNotesManager/` → `PromptNotesManager.App/`، و `PromptNotesManager.csproj` → `PromptNotesManager.App.csproj`.
- إنشاء مشروعَي Class Library: `PromptNotesManager.Core` و `PromptNotesManager.Data` (كلاهما على `net8.0`).
- ربط ProjectReferences: `App → Core, Data` ؛ `Data → Core`.
- إعداد `<RootNamespace>PromptNotesManager</RootNamespace>` و `<AssemblyName>PromptNotesManager.App</AssemblyName>` و `<Version>0.1.0</Version>` و `<ProduceReferenceAssembly>false</ProduceReferenceAssembly>` (السبب في Known Issues K-002).
- إنشاء كامل هيكل المجلدات في المشاريع الثلاثة (Views/ViewModels/Services/Resources/Themes/Localization/Controls/Behaviors/Converters/Assets/Assets/Fonts ، Models/Interfaces/Enums/Helpers ، Repositories/SQLite/Migrations/Seed).
- نسخ `Logo.png` إلى `PromptNotesManager.App/Assets/Logo.png` وتسجيله كـ `<Resource>` داخل الـ csproj.
- إنشاء ملفات `.gitkeep` (18 ملفاً) في جميع المجلدات الفارغة لضمان تتبّع Git.
- تحديث `PromptNotesManager.slnx` ليشمل المشاريع الثلاثة.
- ✅ **Build ناجح**: 3 مشاريع، 0 warnings، 0 errors. `PromptNotesManager.App.exe` (152 KB) و `PromptNotesManager.App.dll` تم إنتاجهما.

**الملفات المنشأة (جديدة):**
- `agent.md` (الجذر)
- `PromptNotesManager.Core/PromptNotesManager.Core.csproj`
- `PromptNotesManager.Data/PromptNotesManager.Data.csproj`
- `PromptNotesManager.App/Assets/Logo.png` (نسخة)
- 18 ملف `.gitkeep` في المجلدات الفارغة
- جميع المجلدات الفارغة المذكورة في الـ Approach.

**الملفات المعدَّلة:**
- `PromptNotesManager.App/PromptNotesManager.App.csproj` (المعاد تسميته من `PromptNotesManager.csproj`):
  - أضيف `<RootNamespace>`، `<AssemblyName>`، `<Version>`، `<ProduceReferenceAssembly>`.
  - أضيف `<Resource Include="Assets\Logo.png" />`.
  - أضيف ProjectReferences إلى Core و Data.
- `PromptNotesManager.slnx` — يشير الآن للمشاريع الثلاثة.

**الملفات المحذوفة (build artifacts):**
- `PromptNotesManager/bin/`, `PromptNotesManager/obj/`، `PromptNotesManager/PromptNotesManager.csproj.user`.

**الملفات التي بقيت دون تعديل (للمراحل اللاحقة):**
- `App.xaml`, `App.xaml.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`, `AssemblyInfo.cs` (محتوى افتراضي).

**المشاكل التي واجهتها وتم حلها:**
- ⚠️ Build فشل أول مرة بخطأ `MSB3883 / CopyRefAssembly: refint DLL not found` بسبب أن .NET 10 SDK (10.0.203) يولّد reference assembly لمشروع WinExe لكن لا ينتجها بشكل صحيح لمشاريع WPF بـ TargetFramework=net8.0-windows. **الحل**: إضافة `<ProduceReferenceAssembly>false</ProduceReferenceAssembly>` (مقبول للتنفيذيات إذ لا أحد يشير لها كمرجع). ← مسجَّل في Known Issues K-002.

**كيفية الفحص اليدوي:**
1. من جذر المستودع شغّل: `dotnet restore .\PromptNotesManager.slnx` — يجب أن تنجح الثلاث مشاريع.
2. شغّل: `dotnet build .\PromptNotesManager.slnx -c Debug` — يجب أن ينتج `Build succeeded. 0 Warning(s) 0 Error(s)`.
3. شغّل: `dotnet run --project .\PromptNotesManager.App` — يجب أن تُفتح نافذة `MainWindow` الافتراضية الفارغة (800×450 من القالب — سيُغيَّر إلى 420×780 في Stage 4).
4. تحقّق من وجود `PromptNotesManager.App\bin\Debug\net8.0-windows\PromptNotesManager.App.exe` (152 KB تقريباً).
5. افتح `agent.md` وتأكد من الأقسام السبعة.
6. افتح Solution في Visual Studio (`PromptNotesManager.slnx`) للتأكد من ظهور المشاريع الثلاثة في Solution Explorer.

**المرحلة التالية:** Stage 1 — Core Architecture (Models / Interfaces / BaseViewModel / RelayCommand / Navigation/Theme/Localization service skeletons).

---

### 2026-05-11 — Stage 1 — Completed ✅

**ما تم إنجازه:**

**في `PromptNotesManager.Core`:**
- **Models** (6 ملفات تطابق سكيما SQLite في Stage 2): `Prompt`, `Category`, `Tag`, `PromptTag`, `AppSetting`, `PromptTemplate`. كلها `sealed class` بـ properties فقط (POCOs نقية بلا منطق). `Prompt` يحوي خصائص ملاحية (`Tags`, `Category`) لإثرائها من الـ Repository.
- **Enums**: `NoteColor` + Extensions (Yellow/Green/Purple/Blue/Pink/Orange مع تحويل `ToKey/FromKey`)، `AppTheme` (Light/Dark)، `AppLanguage` + Extensions (Arabic/English مع `ToCultureCode/FromCultureCode`)، `PromptFilterMode` (All/Pinned/Favorite/Tag/RecentlyUsed).
- **Interfaces** (5 Repository + 3 Service):
  - Repository: `IPromptRepository` (GetAll/GetById/Search/Add/Update/SoftDelete/SetFavorite/SetPinned/RegisterUsage)، `ICategoryRepository`، `ITagRepository`، `ISettingsRepository`، `IPromptTemplateRepository`. كلها async + `CancellationToken`.
  - Services: `INavigationService` (CurrentView + Navigate/Back + CurrentViewChanged event)، `IThemeService` (CurrentTheme + SetTheme + ThemeChanged)، `ILocalizationService` (CurrentLanguage + IsRightToLeft + SetLanguage + Get + LanguageChanged).
- **Helpers**: `AppClock` (UtcNow + ISO 8601 round-trip parse).

**في `PromptNotesManager.App`:**
- **ViewModels MVVM infrastructure**:
  - `ObservableObject` — `INotifyPropertyChanged` مع `SetProperty<T>` و `OnPropertyChanged([CallerMemberName])`.
  - `ViewModelBase` — يرث `ObservableObject`، يضيف `IsBusy`/`Title`/`InitializeAsync(parameter)`.
  - `RelayCommand` و `RelayCommand<T>` — `ICommand` متزامن مع `RaiseCanExecuteChanged()`.
  - `AsyncRelayCommand` — `ICommand` غير متزامن مع منع التنفيذ المتزامن.
- **Service skeletons**:
  - `NavigationService` — Stack-based history، `NavigateTo<TViewModel>` يستخدم `IServiceProvider` لحل الـ VM، يستدعي `InitializeAsync` تلقائياً.
  - `ThemeService` — يحمل ويحفظ في `ISettingsRepository` (اختياري حالياً، يصبح مطلوباً بعد Stage 2).
  - `LocalizationService` — مشابه؛ `Get(key)` حالياً يُعيد المفتاح حرفياً، Stage 3 يربطه بـ ResX/Resource Dictionaries.
- **DI bootstrap**: `App.xaml.cs` يبني `ServiceCollection`، يسجّل الخدمات الثلاث كـ Singletons، ويعرض `App.Services` كـ static accessor.
- **حزمة NuGet**: أُضيفت `Microsoft.Extensions.DependencyInjection 8.0.1` إلى `PromptNotesManager.App.csproj`.

**الملفات المنشأة (24 جديدة):**

```
PromptNotesManager.Core/
├── Models/
│   ├── Prompt.cs
│   ├── Category.cs
│   ├── Tag.cs
│   ├── PromptTag.cs
│   ├── AppSetting.cs
│   └── PromptTemplate.cs
├── Enums/
│   ├── NoteColor.cs
│   ├── AppTheme.cs
│   ├── AppLanguage.cs
│   └── PromptFilterMode.cs
├── Interfaces/
│   ├── IPromptRepository.cs
│   ├── ICategoryRepository.cs
│   ├── ITagRepository.cs
│   ├── ISettingsRepository.cs
│   ├── IPromptTemplateRepository.cs
│   ├── INavigationService.cs
│   ├── IThemeService.cs
│   └── ILocalizationService.cs
└── Helpers/
    └── AppClock.cs

PromptNotesManager.App/
├── ViewModels/
│   ├── ObservableObject.cs
│   ├── ViewModelBase.cs
│   ├── RelayCommand.cs
│   └── AsyncRelayCommand.cs
└── Services/
    ├── NavigationService.cs
    ├── ThemeService.cs
    └── LocalizationService.cs
```

**الملفات المعدَّلة:**
- `PromptNotesManager.App/PromptNotesManager.App.csproj` — أضيف `<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.1" />`.
- `PromptNotesManager.App/App.xaml.cs` — DI bootstrap في `OnStartup`، static `Services` property.

**الملفات المحذوفة:**
- `.gitkeep` من المجلدات التي تحتوي ملفات الآن: Core/Models, Core/Enums, Core/Interfaces, Core/Helpers, App/ViewModels, App/Services (6 ملفات).

**كيفية الفحص اليدوي:**
1. `dotnet build .\PromptNotesManager.slnx -c Debug` — يجب أن ينجح بـ **0 warnings, 0 errors** (تم التحقق ✅).
2. `dotnet run --project .\PromptNotesManager.App` — يجب أن تُفتح نافذة `MainWindow` الافتراضية الفارغة كما في Stage 0 (DI يُبنى لكنه لا يُستخدم بصرياً بعد).
3. افحص بصرياً ملفات `Core` و `App/ViewModels` و `App/Services` للتأكد من تطابقها مع الشجرة أعلاه.
4. في `App.xaml.cs` يجب رؤية `IServiceProvider Services` كـ static.

**المرحلة التالية:** Stage 2 — SQLite Database (DatabaseInitializer، الجداول الست، Repositories تحت `PromptNotesManager.Data`، Seed للتصنيفات والقوالب).

---

### 2026-05-11 — Stage 2 — Completed ✅

**ما تم إنجازه:**

**في `PromptNotesManager.Data`:**
- **SQLite Infrastructure**:
  - `AppDataPaths.cs` — مسار قاعدة البيانات: `%APPDATA%\PromptNotesManager\prompt_notes.db` + ضمان وجود المجلد.
  - `SqliteConnectionFactory.cs` (مع interface `ISqliteConnectionFactory`) — يبني connection string موحّد (`ForeignKeys=true`, `Pooling=true`, `Mode=ReadWriteCreate`) ويُنشئ `SqliteConnection` جديد عند الطلب.
- **DatabaseInitializer** (`Migrations/`): يُنشئ الجداول الست (Categories, Prompts, Tags, PromptTags, Settings, PromptTemplates) + 4 indexes داخل transaction واحدة. متعدّد التشغيل (`IF NOT EXISTS`). يحدد Foreign Keys مع `ON DELETE CASCADE/SET NULL` المناسبة.
- **DefaultDataSeeder** (`Seed/`): seed مرة واحدة بشرط `COUNT(*) = 0` لكل جدول. يُدخل:
  - **8 تصنيفات**: الكل/All، المفضلة/Favorites، البرمجة/Coding، الكتابة/Writing، التصميم/Design، البحث/Research، التسويق/Marketing، الترجمة/Translation — كل واحد بـ IconKey و SortOrder.
  - **7 قوالب**: مراجعة كود/Code Review، مقال SEO/SEO Article، إيميل/Email، صورة/Image Prompt، بحث/Research، تلخيص/Summarization، ترجمة/Translation — بمحتوى عربي وإنكليزي.
- **Repositories** (5 ملفات تنفذ Interfaces من Stage 1):
  - `PromptRepository` — أكثرها تعقيداً: `BaseSelect` ثابت يستخدم `LEFT JOIN` على Categories + PromptTags + Tags مع `GROUP_CONCAT` على Unit Separator (``) لتعبئة `Prompt.Category` و `Prompt.Tags` في قراءة واحدة. `SearchAsync` يبني WHERE ديناميكياً (filter + categoryId + LIKE على Title/Body + EXISTS لمطابقة Tag). `RegisterUsageAsync` يزيد UseCount ويضبط LastUsedAt. `ReplaceTagsAsync` private helper يحذف الروابط الحالية ويعيد إنشاء/ربط Tags بـ `INSERT OR IGNORE`.
  - `CategoryRepository`، `TagRepository` (مع `GetOrCreateAsync` يستخدم `COLLATE NOCASE`)، `SettingsRepository` (`UPSERT` عبر `ON CONFLICT DO UPDATE`)، `PromptTemplateRepository` (للقراءة فقط).
- **`ServiceCollectionExtensions.AddPromptNotesData()`** — extension method يُسجّل الحزمة كاملة كـ Singletons (`ISqliteConnectionFactory`, `DatabaseInitializer`, `DefaultDataSeeder`, 5 repositories).

**في `PromptNotesManager.App`:**
- **App.xaml.cs**: استدعى `AddPromptNotesData()`، عدّل `OnStartup` إلى `async void`، يشغّل `EnsureCreatedAsync` ثم `SeedAsync` ثم smoke-test.
- **`EmitSmokeTestAsync()`**: اختبار CRUD round-trip كامل (Add → Get → Update → SetFavorite/Pin → RegisterUsage → Search → SoftDelete) يكتب نتيجة OK/FAIL إلى `%APPDATA%\PromptNotesManager\prompt_notes.smoke.log`. يُحذف في Stage 4 بعد أن يستهلك الـ UI نفس المسارات.

**حزم NuGet جديدة:**
- `Microsoft.Data.Sqlite` 8.0.10 (في `PromptNotesManager.Data`)
- `Microsoft.Extensions.DependencyInjection.Abstractions` 8.0.2 (في `PromptNotesManager.Data` لـ `ServiceCollectionExtensions`)

**الملفات المنشأة (10 جديدة):**

```
PromptNotesManager.Data/
├── SQLite/
│   ├── AppDataPaths.cs
│   └── SqliteConnectionFactory.cs
├── Migrations/
│   └── DatabaseInitializer.cs
├── Seed/
│   └── DefaultDataSeeder.cs
├── Repositories/
│   ├── SettingsRepository.cs
│   ├── CategoryRepository.cs
│   ├── TagRepository.cs
│   ├── PromptTemplateRepository.cs
│   └── PromptRepository.cs
└── ServiceCollectionExtensions.cs
```

**الملفات المعدَّلة:**
- `PromptNotesManager.Data/PromptNotesManager.Data.csproj` — أضيفت حزمتا NuGet.
- `PromptNotesManager.App/App.xaml.cs` — استبدِل ببناء كامل: تسجيل Data + تنفيذ Init/Seed + smoke-test.
- `agent.md` — تم تحديث D-010 وإضافة قيد Stage 2.

**الملفات المحذوفة:**
- `.gitkeep` من المجلدات الأربع في `PromptNotesManager.Data` (SQLite, Migrations, Seed, Repositories).

**نتيجة Smoke-Test (`%APPDATA%\PromptNotesManager\prompt_notes.smoke.log`):**

```
=== Stage 2 smoke-test @ 2026-05-11T... ===
result: OK

DB path        : C:\Users\safaj\AppData\Roaming\PromptNotesManager\prompt_notes.db
Categories     : 8
Templates      : 7
Add prompt     : id=1
Get prompt     : title='[smoke] CRUD round-trip', tags=[smoke,stage2], color=green
Update prompt  : title='[smoke] CRUD round-trip (updated)', fav=True, pin=True, use=1
Search 'smoke' : 1 hit(s)
Soft-delete    : visible after delete = 0 (expected 0)
```

**كيفية الفحص اليدوي:**
1. احذف قاعدة البيانات القديمة (لاختبار First-Run):
   ```powershell
   Remove-Item "$env:APPDATA\PromptNotesManager\prompt_notes.db" -ErrorAction SilentlyContinue
   ```
2. `dotnet build .\PromptNotesManager.slnx -c Debug` — يجب أن ينجح بـ 0 warnings / 0 errors.
3. شغّل التطبيق: `dotnet run --project .\PromptNotesManager.App` أو من Visual Studio. النافذة الفارغة تظهر، وفي الخلفية يحدث Init + Seed + Smoke-test.
4. أغلق التطبيق وافتح:
   - `%APPDATA%\PromptNotesManager\prompt_notes.db` (موجود، ~60 KB).
   - `%APPDATA%\PromptNotesManager\prompt_notes.smoke.log` — يجب أن يبدأ بـ `result: OK` ويُظهر النتائج أعلاه.
5. (اختياري) افتح ملف `.db` في DB Browser for SQLite للتحقق البصري من الجداول والبيانات.

**ملاحظات:**
- **Smoke-test ملوّث Prompts قليلاً**: عند كل تشغيل يُضاف برومبت `[smoke] CRUD round-trip` ويُسوفت-ديليت في نفس المرة. UseCount لقاعدة البيانات سيتراكم. لا أثر على Stage 4 لأن `IsDeleted=1` يستثنيها من الواجهات.
- **OnStartup أصبح `async void`**: قياسي في WPF، وعمليات DB تجري بعد `base.OnStartup(e)` فلا تُؤخّر فتح النافذة.
- **Foreign Keys مُفعَّلة**: `ON DELETE CASCADE` لـ PromptTags، و `ON DELETE SET NULL` لـ Prompts.CategoryId — تحمي من البيانات اليتيمة عند الحذف الفيزيائي المستقبلي.
- **GROUP_CONCAT delimiter**: `` (Unit Separator) — لا يظهر في إدخال المستخدم.

**المرحلة التالية:** Stage 3 — Localization (موارد AR/EN، تبديل FlowDirection، حفظ اللغة في Settings، تطبيق خط Tajawal المضمَّن).

---

### 2026-05-12 — Stage 3 — Completed ✅

**ما تم إنجازه:**

**الخط Tajawal (مضمَّن):**
- تنزيل **7 أوزان TTF** من المستودع الرسمي لـ Google Fonts (`google/fonts` على GitHub، ترخيص OFL): ExtraLight, Light, Regular, Medium, Bold, ExtraBold, Black + ملف الترخيص `OFL.txt`.
- المسار: `PromptNotesManager.App/Assets/Fonts/Tajawal/`.
- تسجيل كل ملفات الـ TTF كـ `<Resource>` داخل `PromptNotesManager.App.csproj` ليُدمج محتواها داخل الـ assembly (لا يعتمد على تثبيت Windows).
- `OFL.txt` يُنسخ كملف `<None>` مع `CopyToOutputDirectory=PreserveNewest` ليظهر بجانب الـ exe كمرجع قانوني.
- مرجع XAML: `<FontFamily x:Key="AppFontFamily">pack://application:,,,/Assets/Fonts/Tajawal/#Tajawal</FontFamily>` داخل `App.xaml`. اسم العائلة `Tajawal` يأتي من بيانات الـ TTF نفسها وليس من اسم الملف.

**ResourceDictionaries:**
- `PromptNotesManager.App/Localization/Strings.ar.xaml` (66 مفتاحاً).
- `PromptNotesManager.App/Localization/Strings.en.xaml` (66 مفتاحاً، نفس الـ keys).
- التغطية: App shell، Common actions، Main list، Category chips، Editor، Details، Search/Filter، Settings، Empty state، Toast، Quick-start templates. كل النصوص العربية في XAML بصيغة UTF-8 وموجَّهة RTL طبيعياً.

**LocalizationService (تنفيذ حقيقي):**
- `SetLanguage(AppLanguage)`:
  - يُزيل القاموس المدمج السابق من `Application.Resources.MergedDictionaries`.
  - يُدمج القاموس الجديد (`pack://application:,,,/Localization/Strings.ar.xaml` أو `Strings.en.xaml`).
  - يُحدّث `FlowDirection` على كل نوافذ التطبيق (`RightToLeft` للعربية، `LeftToRight` للإنكليزية).
  - يُطلق حدث `LanguageChanged`.
  - يحفظ الاختيار في `Settings.language` (fire-and-forget).
- `LoadAsync()`: يقرأ `Settings.language` من DB ويطبّق اللغة المحفوظة (افتراضياً Arabic إذا لم يُعدّل أحد).
- `Get(key)`: يقرأ القيمة من القاموس النشط، ومع fallback إلى `Application.Resources` ثم إلى الـ key نفسه إن لم يُوجد.
- ينفّذ Marshal إلى Dispatcher تلقائياً عند الحاجة (الـ Load يُستدعى أحياناً من خيط غير الـ UI).

**App.xaml.cs (تحديث):**
- ترتيب startup الجديد:
  1. `BuildServiceProvider` (نفس Stage 2).
  2. `EnsureDatabaseAsync` — Init + Seed (بدون smoke-test).
  3. `ApplyUserPreferencesAsync` — يُحمّل theme + language من Settings ويطبّق RTL/LTR.
  4. `EmitSmokeTestAsync` — تنفيذ CRUD round-trip + Localization round-trip (سيُحذف في Stage 4).
- smoke-test يشمل الآن قسماً جديداً: تبديل اللغة AR ↔ EN، طباعة قيمة `App.Title` و `Settings.Title` بكل لغة، التحقق من عدد typefaces لخط Tajawal.

**الملفات المنشأة (10 جديدة):**

```
PromptNotesManager.App/Localization/
├── Strings.ar.xaml          (66 string entries)
└── Strings.en.xaml          (66 string entries)

PromptNotesManager.App/Assets/Fonts/Tajawal/
├── Tajawal-ExtraLight.ttf   (55,784 bytes)
├── Tajawal-Light.ttf        (61,864 bytes)
├── Tajawal-Regular.ttf      (60,364 bytes)
├── Tajawal-Medium.ttf       (62,280 bytes)
├── Tajawal-Bold.ttf         (59,988 bytes)
├── Tajawal-ExtraBold.ttf    (59,648 bytes)
├── Tajawal-Black.ttf        (59,028 bytes)
└── OFL.txt                  (4,464 bytes)
```

**الملفات المعدَّلة:**
- `PromptNotesManager.App/PromptNotesManager.App.csproj` — أضيفت 7 `<Resource>` لـ TTF + `<None CopyToOutputDirectory>` لـ `OFL.txt`.
- `PromptNotesManager.App/App.xaml` — `AppFontFamily` كـ resource عالمي.
- `PromptNotesManager.App/Services/LocalizationService.cs` — استبدال كامل من stub إلى تنفيذ حقيقي (~80 سطر).
- `PromptNotesManager.App/App.xaml.cs` — `ApplyUserPreferencesAsync`، تنظيم startup، إضافة Localization round-trip في smoke-test.
- `agent.md` — Progress Log + Decisions جديدة.

**الملفات المحذوفة:**
- `PromptNotesManager.App/Localization/.gitkeep`
- `PromptNotesManager.App/Assets/Fonts/.gitkeep`

**نتيجة Smoke-Test الجديدة:**

```
=== Smoke-test @ 2026-05-12T10:43:16 ===
result: OK

DB path        : C:\Users\safaj\AppData\Roaming\PromptNotesManager\prompt_notes.db
Categories     : 8
Templates      : 7
... (CRUD checks pass) ...

--- Stage 3: localization ---
Initial       : lang=Arabic, rtl=True, App.Title='مدير البرومبتات'
AR set        : lang=Arabic, rtl=True, App.Title='مدير البرومبتات', Settings.Title='الإعدادات'
EN set        : lang=English, rtl=False, App.Title='Prompt Notes', Settings.Title='Settings'
Tajawal font  : source='pack://application:,,,/Assets/Fonts/Tajawal/#Tajawal', typefaces=14
```

**كيفية الفحص اليدوي:**
1. `dotnet build .\PromptNotesManager.slnx -c Debug` — يجب أن ينجح بـ 0 warnings / 0 errors.
2. شغّل التطبيق، أغلقه، ثم افحص `%APPDATA%\PromptNotesManager\prompt_notes.smoke.log` — يجب أن يحتوي قسم `Stage 3: localization` ويُظهر:
   - Initial: lang=Arabic, RTL=True مع عنوان عربي صحيح (يقرأ بالعربية في أي محرر UTF-8).
   - AR set/EN set: تتغير اللغة وعنوان `App.Title` يبدّل بين "مدير البرومبتات" و "Prompt Notes".
   - Tajawal font: `typefaces=14` (7 أوزان × 2 styles).
3. افحص `%APPDATA%\PromptNotesManager\prompt_notes.db` بـ DB Browser → جدول `Settings`، يجب أن يحتوي صفاً `language` بقيمة `ar` (أو `en` بعد التبديل).
4. (اختياري) افتح أي ملف TTF من `bin\Debug\net8.0-windows\Assets\Fonts\Tajawal\` — يجب أن يكون موجوداً ضمن مخرجات البناء.

**ملاحظات:**
- **AUTOINCREMENT يتراكم** عبر تشغيلات smoke-test — معروف، يختفي تلقائياً عند حذف smoke-test في Stage 4.
- **UI لم يُربط بعد** بـ Resource Dictionary — `MainWindow.xaml` لم يُعدَّل في هذه المرحلة (لا يزال هيكلاً افتراضياً). كل البنية التحتية جاهزة لـ Stage 4 ليستهلكها عبر `{DynamicResource App.Title}` و `FontFamily="{DynamicResource AppFontFamily}"`.
- **PowerShell `Get-Content`** يعرض النصوص العربية كـ mojibake بسبب codepage 1252 الافتراضي. ملف الـ log سليم UTF-8 — يُقرأ بـ `[System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)` أو في أي محرر يدعم UTF-8.
- **dialect**: استُخدم `ar` (وليس `ar-IQ` أو `ar-EG`) لأن المحتوى فصيح ومحايد لهجياً.

**المرحلة التالية:** Stage 4 — Main UI Shell (نافذة بحجم الهاتف 420×780، Themes/Styles، MainView مع Category chips + Search box + Empty state، حذف smoke-test بعد ربط الواجهة).

---

### 2026-05-12 — Stage 4 — Completed ✅

**ما تم إنجازه:**

**Themes (4 ResourceDictionaries):**
- `Themes/Colors.xaml` — كامل لوحة الألوان كـ `Color` و `SolidColorBrush`: Primary (+Hover/Pressed)، Background، Surface، Border (+Strong)، Text (+Muted/OnPrimary)، Note×6 بنسخة Fill+Border+Icon لكل لون، Error، Success. الاستهلاك دائماً عبر `{DynamicResource ...Brush}` لتمكين Theme switching في Stage 7.
- `Themes/Typography.xaml` — أحجام (Caption=11..Display=22) كـ `sys:Double`، وستايلات `Text.Body / Muted / Caption / CardTitle / WindowTitle / SectionTitle`. كل ستايل يربط `FontFamily="{DynamicResource AppFontFamily}"`.
- `Themes/Icons.xaml` — 13 أيقونة Lucide-style كـ `<Geometry>` (Search/Settings/Plus/Star/Pin/Copy/Edit/Trash/Back/Tag/Code/Image/Document) داخل viewbox 24×24، ومستهلكة عبر ستايل `IconPath` (Stroke + Stretch=Uniform) و `IconPath.Filled`. الأيقونات لها `FlowDirection=LeftToRight` صريح لمنع انعكاسها في وضع RTL.
- `Themes/Controls.xaml` — Tokens (`Radius.Sm/Md/Lg/Pill`, `SoftShadow` كـ DropShadowEffect)، وستايلات Buttons (`Button.Primary / .Secondary / .Icon / .Fab`)، RadioButton `Chip` (IsChecked → Primary fill)، TextBox `TextBox.Default` (مع Focus border)، Border `PromptCard` (Style.Triggers تختار Fill والـ Border حسب قيمة `Tag = ColorKey`)، و `TagPill`.

**Converters:**
- `Converters/BoolToVisibilityConverter.cs` مع TrueValue/FalseValue قابلين للإعداد. مُسجَّل في `App.xaml` بمفتاحَين: `BoolToVisible` و `BoolToCollapsed`.

**ViewModels:**
- `ViewModels/CategoryChipViewModel.cs` — يمثّل chip واحدة. `ChipKind` enum (AllCategory / FavoriteCategory / Category). `DisplayName` يعتمد على اللغة الحالية ويُحدَّث تلقائياً عند تغييرها. `ToFilterMode()` يحوّل النوع إلى `PromptFilterMode`.
- `ViewModels/MainViewModel.cs` — `Chips` و `Prompts` كـ `ObservableCollection`، `SelectedChip` و `SearchQuery` يطلقان `ReloadPromptsAsync` تلقائياً، `IsEmpty` يتحكّم في إظهار Empty state. `InitializeAsync` يحمّل التصنيفات من DB ويضيف chips "الكل"/"المفضلة" (filter-only) + chips التصنيفات الحقيقية.

**Views:**
- `Views/MainView.xaml` — UserControl هو الواجهة الرئيسية بأربعة صفوف:
  - Row 0: Header — Settings icon + عنوان التطبيق المركزي.
  - Row 1: Search TextBox مع أيقونة بحث + watermark placeholder (DataTrigger).
  - Row 2: Category chips داخل `ScrollViewer` أفقي.
  - Row 3: Z-stack: Empty state (وسط) + ScrollViewer للبطاقات + FAB. كل عنصر يُظهر/يُخفى عبر `IsEmpty` converter.
- البطاقات تستهلك `PromptCard` ستايل مع `Tag="{Binding ColorKey}"` فالـ Triggers تختار اللون تلقائياً. كل بطاقة تعرض Title + (Star/Pin إن مفعّل) + Body (3-line clamp) + Tags كـ WrapPanel من `TagPill`.

**MainWindow (أُعيد كتابتها):**
- `MainWindow.xaml` — **420×780 افتراضي**، **Min 390×680**، **Max 520×900**. `WindowStartupLocation=CenterScreen`. `Title="{DynamicResource App.Title}"`، `Icon="pack://application:,,,/Assets/Logo.png"` (يحل K-001 جزئياً). تستضيف `Views.MainView` داخل `ContentHost` Grid مهيَّأ للـ NavigationService لاحقاً.
- `MainWindow.xaml.cs` — على `Loaded`: تضبط `FlowDirection` من `ILocalizationService`، تحلّ `MainViewModel` من DI، تسنده إلى DataContext، تستدعي `InitializeAsync`.

**App.xaml.cs (تنظيف Stage 4):**
- **حذف smoke-test بالكامل** — الواجهة هي التي تستهلك repositories الآن، فالتحقق بصري.
- إضافة تسجيل `MainViewModel` كـ Transient في DI.
- ترتيب startup: BuildServiceProvider → EnsureDatabaseAsync (Init + Seed) → ApplyUserPreferencesAsync.

**التحقق البصري (Screenshots):**
- Empty State (DB فارغ): لوغو + "لا توجد برومبتات بعد" + الـ CTA "إضافة برومبت".
- مع 3 برومبتات تجريبية: البطاقات تظهر بألوان مختلفة (Yellow/Green/Purple)، Pinned أولاً، Star/Pin icons، WrapPanel للوسوم، FAB في الزاوية، Empty state يختفي.
- AR + RTL: Settings icon على اليمين، النص ينساب من اليمين، الكروت محاذاة لليمين.

**الملفات المنشأة (10 جديدة):**

```
PromptNotesManager.App/
├── Themes/{Colors.xaml, Typography.xaml, Icons.xaml, Controls.xaml}
├── Converters/BoolToVisibilityConverter.cs
├── ViewModels/{CategoryChipViewModel.cs, MainViewModel.cs}
└── Views/{MainView.xaml, MainView.xaml.cs}
```

**الملفات المعدَّلة:**
- `App.xaml` — merged dictionaries + converters.
- `App.xaml.cs` — حذف smoke-test، تسجيل MainViewModel.
- `MainWindow.xaml` — أُعيد كتابتها (host بحجم هاتف + MainView).
- `MainWindow.xaml.cs` — DI resolve + DataContext + FlowDirection.
- `agent.md` — Progress Log + Decisions.

**الملفات المحذوفة:**
- `.gitkeep` من Themes/Views/Converters (3 ملفات).

**كيفية الفحص اليدوي:**
1. (اختياري) لاختبار empty state امسح DB:
   ```powershell
   Remove-Item "$env:APPDATA\PromptNotesManager\prompt_notes.db" -ErrorAction SilentlyContinue
   ```
2. `dotnet build .\PromptNotesManager.slnx -c Debug` — 0 warnings / 0 errors ✅.
3. شغّل التطبيق (`PromptNotesManager.App.exe` أو F5):
   - نافذة بحجم الهاتف 420×780 في وسط الشاشة.
   - عنوان: "مدير البرومبتات" بخط Tajawal.
   - RTL: عنوان مركزي، Settings icon على اليمين.
   - Search box بـ watermark "ابحث عن برومبت..." يختفي عند الكتابة.
   - Category chips أفقية: الكل (مختارة، Primary fill)، المفضلة، البرمجة، الكتابة، التصميم، البحث، التسويق، الترجمة.
   - Empty state معروض إذا DB فارغ.
4. جرّب Resize النافذة — يجب ألا تنزل تحت 390×680 ولا تتجاوز 520×900.
5. التحقق من البطاقات يتم في Stage 5 عند إضافة برومبت من الواجهة.

**المرحلة التالية:** Stage 5 — Prompt CRUD UI (PromptEditorView بحالتي Add/Edit، PromptDetailsView، Delete confirmation، NavigationService يبدأ العمل بين الواجهات).

---

### 2026-05-12 — Stage 5 — Completed ✅

**ما تم إنجازه:**

**NavigationService — تنفيذ كامل:**
- `Services/NavigationService.cs` — يضيف `INotifyPropertyChanged` لـ `CurrentView` كي يربط معه `ContentControl` بـ DataBinding مباشر. `NavigateTo<TVM>(parameter)` يحلّ الـ VM من DI، يدفع الـ Current للـ history stack، يستدعي `InitializeAsync(parameter)`. `NavigateBack` يستخرج من stack ويُعيد الـ View السابق.

**ViewModels جديدة:**
- `ViewModels/PromptEditorViewModel.cs` (+ `EditorMode` enum: Add/Edit):
  - وضع Add: نموذج فارغ، Yellow كلون افتراضي، التصنيف الأول كافتراضي.
  - وضع Edit: يقبل `Prompt` كـ parameter ويُعبّئ كل الحقول (Title/Body/Category/Tags/ColorKey/IsFavorite/IsPinned).
  - `SaveCommand` async مع validation (Title و Body غير فارغين)، يربط بـ `RaiseCanExecuteChanged` لتغييرات الحقول.
  - `CancelCommand` يستدعي `NavigateBack` (نص الزر يتغيّر بين "إلغاء" و "تجاهل التغييرات" حسب الوضع).
  - `PickColorCommand` يحدّث `ColorKey` ويعكس على المعاينة.
  - `CharCount` خاصية محسوبة من `Body.Length` للعداد.
  - يفصل Tags المُدخَلة على `,` و `،` العربية.
- `ViewModels/PromptDetailsViewModel.cs`:
  - يحمّل الـ `Prompt` كاملاً (مع Category + Tags) عبر `GetByIdAsync`.
  - `BackCommand`, `CopyCommand` (يستدعي `Clipboard.SetText` + `RegisterUsageAsync`)، `EditCommand` (يحوّل إلى Editor بوضع Edit ويمرّر الـ Prompt)، `DeleteCommand` (يعرض MessageBox تأكيد ثم `SoftDeleteAsync` + `NavigateBack`)، `FavoriteCommand` و `PinCommand` كـ toggle مع تحديث DB فوراً.
  - `CategoryName` متلوكل بحسب اللغة الحالية.

**MainViewModel — تحديثات:**
- يستهلك `INavigationService` كتبعية جديدة.
- `AddPromptCommand` يستدعي `NavigateTo<PromptEditorViewModel>()` بلا parameter (= Add mode).
- `OpenPromptCommand` جديد للبطاقات: يستدعي `NavigateTo<PromptDetailsViewModel>(prompt)`.
- اشترك في `NavigationService.CurrentViewChanged`: عندما يصبح Main هو current view مرة أخرى (بعد NavigateBack من Editor/Details)، يستدعي `ReloadPromptsAsync` كي يُحدّث القائمة (يحفظ Chips والـ Search Query دون إعادة بنائهما).
- `InitializeAsync` يتجنب إعادة تحميل Chips إذا كانت محمّلة سابقاً.

**Views جديدة:**
- `Views/PromptEditorView.xaml` (+ `.cs`):
  - Header: Back arrow + عنوان ديناميكي (Add/Edit حسب `IsEditMode`) + معاينة لون مصغّرة 22×22 تستخدم `PromptCard.Style` نفسه.
  - Form (ScrollViewer): Title TextBox، Category ComboBox، Tags TextBox، Body multi-line TextBox مع character count.
  - Color picker: 6 دوائر pastel كأزرار، الإطار يتلوّن بـ Primary عند المختار.
  - Edit-mode-only: Favorite + Pin checkbox.
  - Footer: Cancel/Discard (Secondary) + Save/Update (Primary)، نصوص الأزرار تتغيّر حسب الوضع عبر `DataTrigger` على `IsEditMode`.
- `Views/PromptDetailsView.xaml` (+ `.cs`):
  - Header: Back + Title + Star toggle + Pin toggle (الأيقونات تتلوّن Primary عند التفعيل).
  - Body: بطاقة كبيرة بلون الـ Prompt تعرض النص كاملاً.
  - Meta grid: Category, Tags (WrapPanel pills), Created, Updated, UseCount.
  - Footer: Copy (Primary، تأخذ المساحة) + Edit (Icon) + Delete (Icon أحمر).

**DataTemplate-based navigation:**
- `App.xaml` يحتوي 3 `<DataTemplate DataType="...VM" >` لكل VM تربطه بـ UserControl المناسب. ContentControl في MainWindow يستهلكها تلقائياً.

**MainWindow (إعادة هيكلة):**
- `MainWindow.xaml` يصبح shell نظيف: `<ContentControl Content="{Binding CurrentView}" />` فقط.
- `MainWindow.xaml.cs` على `Loaded`: يضبط `FlowDirection` من `ILocalizationService`، يضع `DataContext = INavigationService` (الذي يطلق INPC على `CurrentView`)، ثم يستدعي `NavigateTo<MainViewModel>()` لبداية الـ shell.

**App.xaml.cs — تحديثات DI:**
- `MainViewModel` كـ **Singleton** (يحافظ على Chips/SelectedChip/SearchQuery عبر التنقّل).
- `PromptEditorViewModel` و `PromptDetailsViewModel` كـ **Transient** (كل زيارة Add/Edit/Details تبدأ نظيفة).

**التحقق البصري (UIA Automation):**
- Empty state → Click "إضافة برومبت" → Editor (Add) فارغ يظهر ✅.
- Fill Title/Tags/Body → Click "حفظ البرومبت" → NavigateBack → بطاقة جديدة Yellow تظهر في القائمة، FAB ظاهر ✅.
- Click البطاقة → Details view مع كل metadata (Category=الكتابة، Tags، CreatedAt، UpdatedAt، UseCount=0) وأزرار Copy/Edit/Delete ✅.
- Star/Pin toggles على Details تعمل (يتلوّنان Primary). Edit → ينتقل إلى Editor بوضع Edit. Delete → MessageBox تأكيد → soft-delete → NavigateBack إلى Main (الكرت يختفي).

**الملفات المنشأة (4 جديدة):**

```
PromptNotesManager.App/
├── ViewModels/
│   ├── PromptEditorViewModel.cs   (210 سطر)
│   └── PromptDetailsViewModel.cs  (140 سطر)
└── Views/
    ├── PromptEditorView.xaml (+ .xaml.cs)
    └── PromptDetailsView.xaml (+ .xaml.cs)
```

**الملفات المعدَّلة:**
- `App.xaml` — 3 DataTemplates للـ VM↔View mapping.
- `App.xaml.cs` — تسجيل Editor/Details VMs، MainViewModel أصبح Singleton.
- `MainWindow.xaml` — استبدال `<views:MainView/>` بـ `<ContentControl Content="{Binding CurrentView}"/>`.
- `MainWindow.xaml.cs` — DataContext = INavigationService، استدعاء NavigateTo<MainViewModel>.
- `Services/NavigationService.cs` — إضافة INotifyPropertyChanged + استبدال event-based بـ data-binding.
- `ViewModels/MainViewModel.cs` — INavigationService كحقن، AddPromptCommand + OpenPromptCommand، اشتراك في CurrentViewChanged.
- `Views/MainView.xaml` — البطاقات صارت أزرار قابلة للنقر (chrome-less Button wrapping للـ Border) مع OpenPromptCommand.
- `agent.md` — Progress Log + Decisions.

**كيفية الفحص اليدوي:**
1. (اختياري) امسح DB لاختبار التدفق الكامل من الفراغ:
   ```powershell
   Remove-Item "$env:APPDATA\PromptNotesManager\prompt_notes.db" -ErrorAction SilentlyContinue
   ```
2. `dotnet build .\PromptNotesManager.slnx -c Debug` — 0 warnings / 0 errors ✅.
3. شغّل التطبيق:
   - يظهر **Empty State**. اضغط **"إضافة برومبت"** أو الـ **FAB**.
   - يفتح **Editor (Add mode)**: عنوان "برومبت جديد"، حقول فارغة، لون Yellow افتراضي.
   - املأ العنوان والوسوم والنص. اختر لوناً مختلفاً (يتغيّر مربع المعاينة).
   - اضغط **"حفظ البرومبت"** ⇒ يرجع لـ Main وتظهر بطاقة جديدة باللون المختار، FAB يظهر.
   - اضغط البطاقة ⇒ تفتح **Details view**: العنوان + Star + Pin في الـ Header، البطاقة الكبيرة بالنص، Category/Tags/التواريخ/UseCount.
   - اضغط **Star** أو **Pin** ⇒ الأيقونة تتلوّن Primary، التحديث يُحفظ في DB.
   - اضغط **Copy** ⇒ النص يُنسخ للـ Clipboard، UseCount يزيد (سيظهر Toast في Stage 6).
   - اضغط **Edit** (قلم رصاص) ⇒ يفتح **Editor (Edit mode)**: عنوان "تعديل البرومبت"، الحقول مملوءة، Favorite/Pin toggles ظاهرة. اضغط **"تحديث البرومبت"** أو **"تجاهل التغييرات"**.
   - اضغط **Delete** (سلة أحمر) ⇒ MessageBox تأكيد "هل أنت متأكد...". OK ⇒ soft-delete + رجوع لـ Main + الكرت يختفي.
4. في DB Browser تأكّد من جدول `Prompts`: الصفوف المحذوفة `IsDeleted=1` لكن ما زالت موجودة (soft delete).

**ملاحظات:**
- **MainViewModel Singleton** — متعمَّد: يحافظ على Chips والـ SearchQuery والـ SelectedChip بعد العودة من Editor/Details. لو كان Transient لخسر كل state عند كل navigation.
- **Editor/Details Transient** — كل دخول إلى Editor (Add أو Edit) يبدأ بنموذج نظيف؛ كل دخول إلى Details يجلب البيانات من DB.
- **CurrentViewChanged في MainViewModel** هو آلية auto-refresh: لا يحتاج أي طرف الإشارة إلى MainViewModel، يكفي أن يُغيّر NavigationService الـ CurrentView، فمتى أصبح Main current ثانية يُعيد تحميل القائمة.
- **`Window.Title` خاصية WPF UIA** لا تظهر بشكل صحيح في UIA Tree عند ربطها بـ DynamicResource (تظهر أحياناً ToString لـ DataContext). لا تأثير على المستخدم — العنوان في chrome النظام صحيح؛ فقط UIA Tree يقرأها بشكل غير دقيق. لا حاجة للإصلاح.
- **Card click عبر `Button + ControlTemplate><ContentPresenter/></ControlTemplate>`** يحافظ على الـ PromptCard كما هو (الظل، الحواف، اللون) لكن يجعل الـ Border قابلاً للنقر دون إضافة chrome على الزر.
- **Delete confirmation = MessageBox** — مقبول لـ Stage 5؛ في Stage 8 (Polish) يُستبدل بـ Custom Dialog إذا لزم تحسين بصري.

**المرحلة التالية:** Stage 6 — Search, Filter, Copy: ربط البحث الحقيقي (TextBox يُرسل لـ MainViewModel.SearchQuery)، فعّل فلاتر Chips بدل عرض كل القائمة، Toast Notification بصرية بعد النسخ، أيقونات Star/Pin على البطاقات يمكن toggleها مباشرة من القائمة، تتبّع LastUsedAt/UseCount عند النسخ.

---

### 2026-05-12 — Stage 6 — Completed ✅

**ما تم إنجازه:**

**Toast Notification:**
- `Core/Interfaces/IToastService.cs` — Interface مع `Show(message, duration?)` و `event ToastRequested` و `record ToastMessage(string Message, TimeSpan Duration)`.
- `App/Services/ToastService.cs` — تنفيذ خفيف: يطلق الحدث؛ المستهلك (UI) هو من يعرض.
- `App/Controls/ToastHost.xaml` (+ `.cs`) — UserControl يستمع لحدث `ToastRequested`، يعرض pill داكن (`#111827` / أبيض، حواف 999 px) مع `SoftShadow`. الـ animation: fade-in + slide-up خلال 160ms، انتظار حسب الـ duration (افتراضي 2s)، ثم fade-out + slide-down خلال 220ms. CubicEase لانسيابية أنعم. `IsHitTestVisible=False` كي لا يحجب المحتوى تحته.
- `MainWindow.xaml` — يضع `<controls:ToastHost />` كطبقة overlay فوق الـ `ContentControl` داخل Grid.
- `App.xaml.cs` — تسجيل `IToastService` كـ Singleton.

**Per-card commands في MainViewModel:**
- `CopyPromptCommand` — يأخذ `Prompt`، يستدعي `Clipboard.SetText(Body)`، ثم `IPromptRepository.RegisterUsageAsync(id)` (يبصم LastUsedAt + يزيد UseCount)، ثم `IToastService.Show(localized "Toast.Copied")`. التعامل مع استثناءات Clipboard (أحياناً قفل من تطبيق آخر).
- `ToggleFavoriteCommand` — يقلب `IsFavorite`، يحفظ DB، إذا كان الـ Favorite chip مختاراً يُعيد تحميل القائمة كاملةً (الصف قد يغادرها). وإلا يستبدل العنصر في `Prompts` لتجنّب التحريك البصري.
- `TogglePinCommand` — يقلب `IsPinned`، يحفظ، يعيد تحميل القائمة كاملةً (ORDER BY p.IsPinned DESC يحرّك الكرت).
- `Clipboard.SetText` كنداء مباشر — لا حاجة لـ `IClipboardService` (D-042 من Stage 5).

**Details Copy → Toast:**
- `PromptDetailsViewModel.CopyAsync` يستدعي الآن `_toast.Show("Toast.Copied")` ويحدّث UseCount محلياً (يطلق `Prompt` change).

**Card UI updates:**
- Star icon → الآن داخل `Button.Icon` مع `ToggleFavoriteCommand` و `CommandParameter={Binding}`. حواف Path تتبدّل بين خطي (افتراضي) و filled Primary حسب `IsFavorite` عبر `DataTrigger`.
- Pin icon → نفس النمط مع `TogglePinCommand`.
- Per-card **Copy button** جديد في Row 2 (نفس صف الـ Tags). pill صغير بـ icon Copy + نص "نسخ" / "Copy"، يُحجَّز في الزاوية المتعقّبة (Trailing-edge). نقره يفعّل `CopyPromptCommand`.
- WPF يتعامل تلقائياً مع تداخل الأزرار: نقر على Star/Pin/Copy داخل البطاقة لا ينقل للحدث الخارجي (`OpenPromptCommand`)، لأن WPF Button يستهلك الحدث.

**البحث والفلاتر:**
- البحث: `MainViewModel.SearchQuery` مربوط بـ `TextBox.Text` (TwoWay + UpdateSourceTrigger=PropertyChanged) منذ Stage 4 — تم التحقق منه يعمل (يستدعي `ReloadPromptsAsync` على كل تغيير). البحث يطابق `Title` أو `Body` أو أي وسم (`PromptRepository.SearchInternalAsync`).
- الفلاتر: Chips تختار `PromptFilterMode` (All/Favorite) عبر `SelectedChip` — تم التحقق منه يعمل، يستدعي إعادة تحميل القائمة.
- LastUsedAt + UseCount: يُحدَّثان مع كل نسخة (`RegisterUsageAsync` في repo، يُستدعى من MainViewModel و PromptDetailsViewModel).

**التحقق البصري (UIA):**
- إنشاء برومبت، عودة للقائمة ⇒ الكرت يظهر مع Star + Pin (status) + Copy button.
- نقر **Copy** ⇒ يظهر Toast دكنّ في أسفل النافذة: **"تم نسخ البرومبت إلى الحافظة"** ⇒ يختفي تلقائياً بعد ~2 ثانية.
- نقر **Star**/**Pin** على البطاقة ⇒ الأيقونة تتلوّن Primary، البطاقة قد تتحرّك للأعلى (Pin) أو تخرج من الفلتر (Favorite chip مختار).

**الملفات المنشأة (4):**
```
PromptNotesManager.Core/
└── Interfaces/IToastService.cs

PromptNotesManager.App/
├── Services/ToastService.cs
└── Controls/
    ├── ToastHost.xaml
    └── ToastHost.xaml.cs
```

**الملفات المعدَّلة:**
- `App.xaml.cs` — تسجيل `IToastService` كـ Singleton.
- `MainWindow.xaml` — Grid مع `ContentControl` + `ToastHost` overlay.
- `ViewModels/MainViewModel.cs` — `IToastService` كحقن، 3 commands جديدة، منطق refresh للـ Favorite/Pin toggles.
- `ViewModels/PromptDetailsViewModel.cs` — `IToastService` كحقن، Toast بعد Copy.
- `Views/MainView.xaml` — Star/Pin أزرار toggle، Copy button جديد في صف الـ Tags.
- `agent.md` — Progress Log + Decisions.

**الملفات المحذوفة:**
- `PromptNotesManager.App/Controls/.gitkeep`

**كيفية الفحص اليدوي:**
1. (اختياري) امسح DB: `Remove-Item "$env:APPDATA\PromptNotesManager\prompt_notes.db" -EA SilentlyContinue`.
2. `dotnet build .\PromptNotesManager.slnx -c Debug` — 0 warnings / 0 errors ✅.
3. شغّل التطبيق:
   - أضف 2-3 برومبتات (للتجربة).
   - **البحث**: اكتب في حقل البحث كلمة من Title/Body/Tag ⇒ القائمة تتحدّث فورياً.
   - **الفلاتر**: اضغط **المفضلة** chip ⇒ تظهر فقط البرومبتات `IsFavorite=1` (افتح Details لكرت وفعّل النجمة، عُد، اضغط المفضلة).
   - **Star على الكرت**: اضغطها ⇒ تتلوّن أزرق (Primary)؛ اضغطها ثانية لإلغاء التفضيل.
   - **Pin على الكرت**: اضغطها ⇒ الكرت يقفز لأعلى القائمة، الأيقونة Primary.
   - **Copy على الكرت**: اضغطها ⇒ Toast يظهر في أسفل النافذة "تم نسخ البرومبت إلى الحافظة"، يختفي بعد ثانيتين. UseCount يزيد في الـ DB (تأكد عبر DB Browser).
   - **Details view → Copy**: Toast يظهر هناك أيضاً.

**ملاحظات:**
- **`IsHitTestVisible=False` على ToastHost** كي لا يحجب نقرات المستخدم تحته (الـ FAB في الزاوية مثلاً).
- **Toast Pill داكن** (#111827) وليس Primary blue — قراره: لون محايد لا يتعارض مع باقي الأزرار، ومتسق مع Material/Fluent Snackbar styles.
- **Animation: 160ms in / 220ms out** — قياسي UX (250ms كحد أقصى يبدو طبيعياً).
- **Toast Singleton** يتعامل مع أي ViewModel يحقنه؛ ToastHost (UserControl Singleton لأنه instance واحد في MainWindow) يستمع للحدث.
- **Auto-refresh الـ Favorite filter**: إذا كان الـ Favorite chip مختاراً وألغى المستخدم تفضيل عنصر، الصف يجب أن يختفي. لذلك نعيد التحميل بدل الـ in-place update.
- **Pin toggle دائماً يعيد التحميل**: لأن ORDER BY p.IsPinned DESC يحرّك الترتيب.

**المرحلة التالية:** Stage 7 — Settings & Data Tools: SettingsView (الثيم Light/Dark، اللغة AR/EN، تصدير/استيراد JSON، Backup DB، Always on top، Start with Windows، Minimize to tray حسب الإمكان).

---

### 2026-05-12 — Stage 7 — Completed ✅

**ما تم إنجازه:**

**Dark Theme:**
- إعادة تسمية `Themes/Colors.xaml` إلى `Themes/Colors.Light.xaml`.
- إضافة `Themes/Colors.Dark.xaml` بـ slate palette: Background `#0F172A`، Surface `#1E293B`، Border `#334155`، Text `#F1F5F9`، MutedText `#94A3B8`. Primary أُبقي أزرق فاتح قليلاً (`#3B82F6`) للتباين الأفضل على الداكن. Error/Success أُفتحا (`#F87171`/`#4ADE80`).
- **Note pastels تبقى فاتحة** في كلا الثيمين (هوية بصرية). أُضيفت brushes ثابتة لنصوص داخل البطاقات: `OnNoteFgBrush`/`OnNoteMutedFgBrush`/`OnNoteSurfaceBrush`/`OnNoteBorderBrush`.
- ستايلات `Text.OnNote` / `Text.OnNote.Title` / `Text.OnNote.Muted` / `Text.OnNote.Caption` في `Controls.xaml`.
- MainView card title/body + PromptDetails body card + TagPills تستخدم Text.OnNote الآن — قراءة سليمة في الثيمين.
- `TagPill.Background` ربط بـ `OnNoteSurfaceBrush` (أبيض ثابت)، الحدود بـ `OnNoteBorderBrush`.

**ThemeService — تنفيذ كامل:**
- يقرأ الـ setting من DB، يستدعي `ApplyThemeInternal` على Dispatcher.
- `ApplyThemeInternal` يحذف dictionary القديم ويُدخل الجديد في `Application.Resources.MergedDictionaries.Insert(0, ...)`. الـ Insert في الفهرس 0 ضروري لأن `Typography.xaml` و `Controls.xaml` تستهلك Colors عبر `DynamicResource` — يجب أن تكون Colors قبلها في الترتيب.
- يحفظ الـ setting إلى DB عبر `ISettingsRepository`.
- يُطلق `ThemeChanged`.

**App.xaml — إعادة هيكلة:**
- حذف `StartupUri="MainWindow.xaml"`. النافذة تُنشأ يدوياً في `App.xaml.cs` بعد تحميل التفضيلات. يضمن أن الثيم/اللغة/RTL مطبَّقة قبل ظهور أي بكسل.
- لم تعد Colors.xaml ضمن `MergedDictionaries` — `ThemeService` يدخلها وقت التشغيل (Light افتراضياً، Dark إن مُحفَّظ).
- إضافة `<DataTemplate DataType="vm:SettingsViewModel" />` يربط بـ `SettingsView`.

**App.xaml.cs — تنظيم startup:**
1. `BuildServiceProvider`
2. `EnsureDatabaseAsync` (Init + Seed)
3. `ApplyUserPreferencesAsync` (Theme + Language)
4. إنشاء `new MainWindow()` وإسناده إلى `Application.MainWindow` ثم `Show()`.

**IDataExchangeService + DataExchangeService:**
- `ExportPromptsAsync(filePath)` — يقرأ كل البرومبتات غير المحذوفة، يبني `ExportPayload { Version=1, ExportedAt, Prompts[] }` ويسرّله إلى JSON بـ `JavaScriptEncoder.UnsafeRelaxedJsonEscaping` (للعربية بدون `\uXXXX` escape). يعيد عدد العناصر المُصدَّرة.
- `ImportPromptsAsync(filePath)` — يقرأ JSON، deserialize، يحدّد التكرارات عبر مفتاح `Title+Body` بعد trim (محايد الحالة). يحاول مطابقة Category عبر `NameEn` ثم `NameAr`. يستدعي `AddAsync` لكل عنصر جديد + tags. يُعيد عدد المُستورَدة.
- `BackupDatabaseAsync(targetPath)` — `File.Copy` من `AppDataPaths.DatabaseFile` إلى الهدف، يُنشئ المجلد الأب إن غير موجود.
- `using System.IO;` صريح لتجنّب تعارض `Path` مع `System.Windows.Shapes.Path` (WPF ImplicitUsings).

**IStartupService + StartupService:**
- يتعامل مع `HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run` فقط (لا يحتاج elevation).
- `IsRegistered()`/`Register(exePath)`/`Unregister()`. القيمة تُحفظ بين علامتي اقتباس لاحتواء المسار بشكل صحيح.

**SettingsViewModel:**
- خصائص Two-Way: `IsLightTheme`/`IsDarkTheme`, `IsArabic`/`IsEnglish` (radio groups، يضمنان exclusivity برمجياً)، `AlwaysOnTop` (يطبّق `MainWindow.Topmost` فوراً + يحفظ)، `MinimizeToTray` (يحفظ فقط حالياً — انظر الملاحظات)، `StartWithWindows` (يستخدم `IStartupService` ويعيد للحالة السابقة عند فشل).
- خصائص للعرض: `AppName`، `AppVersion` (من `Assembly.GetEntryAssembly()`)، `DatabasePath` (من `AppDataPaths.DatabaseFile`).
- Commands: `BackCommand`, `ExportCommand`, `ImportCommand`, `BackupCommand`. كل أمر يستخدم `Microsoft.Win32.{Save|Open}FileDialog` ويظهر Toast بعد النجاح أو الفشل.
- `InitializeAsync` يقرأ الحالة الحالية من `IThemeService`/`ILocalizationService`/`ISettingsRepository`/`IStartupService` ويبعث property notifications.

**Settings cog في MainView:**
- `MainViewModel.OpenSettingsCommand` يستدعي `NavigateTo<SettingsViewModel>()`.
- زر الترس في header MainView مربوط الآن.

**MainWindow — تطبيق AlwaysOnTop المحفوظ:**
- `OnLoaded` يقرأ `always-on-top` من Settings ويضبط `Topmost = true` إن كانت `"1"`.

**التحقق البصري (UIA):**
- AR + Light: Settings مع كل الأقسام، نص عربي، خلفية فاتحة، Cards بحدود رمادية ✅.
- AR + Dark: نفس الشاشة، خلفية slate-900، Cards بـ slate-800 و borders slate-700، نص فاتح ✅.
- EN + Dark: تبديل اللغة فوراً، FlowDirection ⇒ LTR، عناوين English ("Appearance/Language/Data/Behavior/About")، أزرار Export/Import/Backup بالإنكليزية ✅.

**الملفات المنشأة (8):**

```
PromptNotesManager.Core/Interfaces/
├── IDataExchangeService.cs
└── IStartupService.cs

PromptNotesManager.App/
├── Themes/Colors.Dark.xaml
├── Services/
│   ├── DataExchangeService.cs
│   └── StartupService.cs
├── ViewModels/SettingsViewModel.cs
└── Views/
    ├── SettingsView.xaml
    └── SettingsView.xaml.cs
```

**الملفات المعدَّلة:**
- `Themes/Colors.xaml` → `Themes/Colors.Light.xaml` (إعادة تسمية + إضافة OnNote brushes).
- `Themes/Controls.xaml` — TagPill + Text.OnNote* styles.
- `App.xaml` — حذف StartupUri، حذف مرجع Colors، إضافة SettingsViewModel template.
- `App.xaml.cs` — manual MainWindow creation، تسجيل خدمات/VM جديدة.
- `Services/ThemeService.cs` — تنفيذ كامل لتبديل الـ dictionary.
- `MainWindow.xaml.cs` — تطبيق AlwaysOnTop persisted.
- `ViewModels/MainViewModel.cs` — `OpenSettingsCommand`.
- `Views/MainView.xaml` — زر الترس مربوط بالأمر، البطاقات تستخدم Text.OnNote.
- `Views/PromptDetailsView.xaml` — بطاقة النص الكبيرة + TagPills تستخدم Text.OnNote.

**كيفية الفحص اليدوي:**
1. (اختياري) امسح DB لبداية نظيفة: `Remove-Item "$env:APPDATA\PromptNotesManager\prompt_notes.db" -EA SilentlyContinue`.
2. `dotnet build .\PromptNotesManager.slnx -c Debug` — 0 warnings / 0 errors ✅.
3. شغّل التطبيق ⇒ نافذة AR + Light كالعادة.
4. اضغط أيقونة **الترس** في header MainView ⇒ تفتح **Settings**.
5. **Theme**: اختر "الوضع الداكن" ⇒ كل الواجهة تتحول فوراً للداكن (الخلفية، النص، Cards، Borders) — الـ Note cards تبقى pastel.
6. **Language**: اختر "English" ⇒ FlowDirection LTR، كل النصوص الإنكليزية، التطبيق يتذكر الاختيار.
7. **Export prompts**: ⇒ Save dialog، اختر مكاناً، Toast يظهر "5 ✓".
8. **Backup database**: ⇒ Save dialog `.db`، يُنسخ ملف SQLite كاملاً.
9. **Import prompts**: ⇒ Open dialog، اختر ملف JSON مُصدَّر، Toast يُظهر العدد المُستورَد.
10. **Always on top**: ⇒ النافذة تبقى فوق كل التطبيقات. أعد تشغيل التطبيق ⇒ الخيار يبقى.
11. **Start with Windows**: ⇒ يكتب في `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\PromptNotesManager`. تحقّق عبر `regedit`.
12. **رجوع**: زر back في Settings ⇒ يرجع للقائمة الرئيسية مع التغييرات مطبَّقة.
13. أغلق التطبيق وأعد تشغيله ⇒ كل التفضيلات محفوظة في DB Settings table.

**ملاحظات:**
- **Minimize to tray مؤجَّل لـ Stage 8** — الـ checkbox يحفظ القيمة لكن السلوك (إخفاء النافذة عند Minimize + NotifyIcon في tray) لم يُنفَّذ بعد. يحتاج `<UseWindowsForms>true</UseWindowsForms>` + WinForms `NotifyIcon`. تم تأجيله لتجنّب خلط WPF/WinForms في Stage 7. (راجع K-003.)
- **JSON Encoding**: `UnsafeRelaxedJsonEscaping` يحفظ العربية كنص قابل للقراءة (`"مدير البرومبتات"`) بدل escape codes (`"مد..."`). أمن (UTF-8) ومقروء.
- **Import dedup**: مفتاح `Title+Body` بعد trim. عناصر بنفس العنوان لكن نص مختلف تُستورَد كصفوف منفصلة (سلوك معقول للنسخ الاحتياطي + الدمج).
- **AlwaysOnTop تطبيق فوري**: `MainWindow.Topmost = true` عند تفعيل الـ toggle، وعند startup إن كانت محفوظة.
- **Start with Windows = HKCU فقط**: يعمل بدون admin. يخدم المستخدم الحالي فقط.
- **ThemeService.Insert(0,...)**: المفتاح لـ DynamicResource lookup. الديكشنريز الأخرى (Typography/Controls) تأتي بعد Colors في الترتيب.

**المرحلة التالية:** Stage 8 — Polish & QA: تحسين التصميم، إصلاح أي مشاكل RTL، تباعد، أداء، تنفيذ Minimize to tray عبر WinForms NotifyIcon، تنظيف الكود.

---

### 2026-05-12 — Stage 8 — Completed ✅

**ما تم إنجازه:**

**Logo.ico متعدّد الدقّات (يحسم K-001):**
- توليد ملف `.ico` من `Logo.png` ببرنامج PowerShell صغير. يستخدم PNG-compressed entries (Vista+ ICO format) بدقّات 16/32/48/64/128/256 px (177 KB إجمالي). كل دقّة مُولَّدة بـ `HighQualityBicubic` interpolation.
- المسار: `PromptNotesManager.App/Assets/Logo.ico`.
- مُربَط في csproj عبر `<ApplicationIcon>Assets\Logo.ico</ApplicationIcon>` — يصبح أيقونة الـ exe (قبل التشغيل، في Windows Explorer، Taskbar، Alt+Tab).

**Minimize to Tray (يحسم K-003):**
- `<UseWindowsForms>true</UseWindowsForms>` أُضيف إلى csproj لاستخدام `System.Windows.Forms.NotifyIcon`.
- `<Using Remove="System.Windows.Forms" />` + `<Using Remove="System.Drawing" />` يُلغيان الـ ImplicitUsings الجديدة لتفادي تعارض `UserControl`/`Application`/`Path` مع WPF.
- `Services/TrayIconHost.cs` — تنفيذ كامل:
  - Singleton في DI، يأخذ `ISettingsRepository` + `ILocalizationService`.
  - `Attach(Window)` يُربَط مرّة واحدة من MainWindow.OnLoaded ⇒ ينشئ NotifyIcon + ContextMenuStrip (عناصر: العنوان، Show، Exit) + يستمع لـ `StateChanged` و `Closing`.
  - `RefreshAsync()` يُعاد قراءة `minimize-to-tray` من DB.
  - عند Minimize + tray مفعَّل: يُخفي النافذة + يُظهر NotifyIcon + يعرض BalloonTip بـ App.Tagline.
  - عند Closing + tray مفعَّل: يُلغي الإغلاق ويُصغّر بدلاً عنه (سلوك Sticky Notes).
  - Double-click على NotifyIcon أو "Show" من القائمة ⇒ يستعيد النافذة. "Exit" يخرج فعلياً.
  - يستخرج Icon من الـ exe عبر `Icon.ExtractAssociatedIcon` (يستفيد من ApplicationIcon المُضمَّن). Fallback إلى `SystemIcons.Application`.
- `MainWindow.xaml.cs` — على Loaded يستدعي `tray.Attach(this)` ثم `RefreshAsync()`. على Closed يستدعي `Dispose()`.
- `SettingsViewModel.MinimizeToTray` setter ⇒ يحفظ في DB ثم يستدعي `_tray.RefreshAsync()` فوراً، فالمستخدم يرى الأثر بدون إعادة تشغيل.

**RTL Audit:**
- جميع الـ Icons في `IconPath` style لديها `FlowDirection=LeftToRight` صريح ⇒ لا تنعكس في RTL (Star/Pin/Settings/Copy/Search/Edit/Trash/Back/Plus/Tag/Code/Image/Document).
- `MainWindow.FlowDirection` يُحدَّث من `LocalizationService` على كل تبديل لغة وعلى Loaded.
- TextBlock.TextAlignment يعتمد على FlowDirection بشكل طبيعي ⇒ العناوين والنصوص ينسابون من الجهة الصحيحة.
- Date strings `StringFormat="yyyy-MM-dd HH:mm"` غير معكوسة (الـ MainWindow FlowDirection لا تعكس الأرقام، يعكس فقط ترتيب العناصر).
- Margin/Padding تستخدم Thickness بـ Left/Top/Right/Bottom ⇒ WPF يعكسها تلقائياً مع FlowDirection.

**Code Cleanup:**
- لا TODO/FIXME متبقّية في الكود (تأكدت بـ grep).
- لا smoke-test متبقٍّ.
- جميع الـ services في DI كـ Singletons (TrayIconHost + IDataExchangeService + IStartupService) باستثناء الـ Editor/Details VMs (Transient).
- TrayIconHost يطبّق `IDisposable` ويُستدعى Dispose في MainWindow.OnClosed.

**الملفات المنشأة:**
- `PromptNotesManager.App/Assets/Logo.ico` (177 KB، 6 entries).
- `PromptNotesManager.App/Services/TrayIconHost.cs`.

**الملفات المعدَّلة:**
- `PromptNotesManager.App.csproj` — `ApplicationIcon`، `UseWindowsForms`، `Using Remove` لـ WinForms/Drawing.
- `App.xaml.cs` — تسجيل `TrayIconHost` كـ Singleton.
- `MainWindow.xaml.cs` — Attach + RefreshAsync + Dispose.
- `ViewModels/SettingsViewModel.cs` — يحقن TrayIconHost؛ MinimizeToTray يستدعي RefreshAsync بعد الحفظ.

**كيفية الفحص اليدوي:**
1. `dotnet build .\PromptNotesManager.slnx -c Debug` — 0 warnings / 0 errors ✅.
2. أيقونة الـ exe في Windows Explorer: تظهر أيقونة Logo بصيغة `.ico` (انتقل إلى `PromptNotesManager.App\bin\Debug\net8.0-windows\PromptNotesManager.App.exe`).
3. شغّل التطبيق ⇒ Taskbar + Alt+Tab تُظهر الأيقونة الصحيحة.
4. **Minimize to tray flow**:
   - افتح Settings → فعّل "التصغير إلى شريط النظام".
   - اضغط زر Minimize في الـ titlebar ⇒ النافذة تختفي، NotifyIcon يظهر في system tray، BalloonTip "برومبتاتك، منظَّمة وقريبة منك" يظهر مؤقتاً.
   - Double-click على NotifyIcon ⇒ النافذة تعود.
   - Right-click على NotifyIcon ⇒ قائمة: العنوان، Show، Exit.
   - مع التفعيل أيضاً: إغلاق النافذة بـ X ⇒ تذهب للـ tray (لا تخرج التطبيق).
   - من القائمة → Exit ⇒ خروج فعلي.
5. **Disable** in Settings ⇒ Minimize يعود لسلوك Windows القياسي.

**Known Issues — مغلقة في Stage 8:**
- **K-001 ✅ مغلقة**: ApplicationIcon `.ico` مُولَّد ومُضمَّن.
- **K-003 ✅ مغلقة**: Minimize to tray يعمل عبر WinForms NotifyIcon.

**ملاحظات:**
- **K-002 (ProduceReferenceAssembly)** تبقى مفتوحة — قرار التصميم، ليست عيباً (.NET 10 SDK + WPF + net8.0-windows refint bug).
- **System.Windows.Forms** مفعَّل لكن مُحاط بحدود: استخدام واحد فقط في TrayIconHost، أسماء كاملة (`System.Windows.Forms.NotifyIcon`). لا تسرّب لباقي الكود.
- **`Using Remove`** يحول دون تعارض الأسماء عند WPF + WinForms المختلَطَين، مع إبقاء الأسماء الكاملة قابلة للاستخدام.
- **NotifyIcon double-click** يستعيد النافذة. Right-click يفتح قائمة ContextMenu (3 عناصر).
- **Closing behavior**: عندما tray مفعَّل، الإغلاق بـ X يُحوَّل إلى Minimize ثم يختفي للـ tray. هذا match لـ Sticky Notes و Slack/Teams. للخروج النهائي: Exit من قائمة tray.

**المرحلة التالية:** Stage 9 — Velopack Integration (auto-update عبر GitHub Releases، بدون tokens في الكود).

---

### 2026-05-12 — Stage 9 — Completed ✅

**ما تم إنجازه:**

- **Velopack 0.0.942** أُضيف إلى `PromptNotesManager.App.csproj`.
- `App.OnStartup` يستدعي `VelopackApp.Build().Run()` **كأول سطر** قبل `base.OnStartup(e)` — لمعالجة أحداث squirrel-style (`--squirrel-install`/`-firstrun`/`-obsolete`/`-uninstall`). الـ builder يُنهي العملية عند معالجة الحدث، فالـ launches العادية تمر بدون تأثير.
- **`IUpdateService` في Core** + state machine صغيرة: Idle/Checking/UpToDate/Available/Downloading/Ready/Failed/Unsupported، مع `UpdateStatus` و `StatusChanged` event.
- **`UpdateService` في App** يغلّف `Velopack.UpdateManager` مع `GithubSource("https://github.com/engsafaaj/PromptNotesManager", accessToken: null, prerelease: false)`. مستودع عام ⇒ لا token مطلوب من المستخدم النهائي. `IsInstalled` يحرس الميزة فترجع `Unsupported` في dev builds بدلاً من الرمي.
- **التحديث التلقائي على Startup**: بعد إنشاء النافذة، Task في الخلفية يستدعي `CheckForUpdatesAsync` بعد 3 ثوانٍ ⇒ المستخدم يرى بياناته أولاً.
- **Toast إشعار**: MainWindow يشترك في `StatusChanged`، عند `Available` يعرض Toast: **"يتوفّر تحديث جديد — افتح الإعدادات لتثبيته"** / "A new update is available — open Settings to install".
- **Updates section في SettingsView** (فوق About): سطر حالة (محلَّن locale-aware)، زر "فحص التحديثات" Secondary، زر "تنزيل التحديث وتثبيته" Primary يظهر فقط عند توفّر تحديث.
- **مفاتيح الترجمة**: `Strings.{ar,en}.xaml` أُضيفت 12 مفتاحاً جديداً في القسم Updates (عنوان القسم، نصوص الأزرار، 7 رسائل حالة، رسالة Toast).

**Files Added:** `Core/Interfaces/IUpdateService.cs`، `App/Services/UpdateService.cs`.

**Files Modified:** `App.csproj` (Velopack)، `App.xaml.cs` (VelopackApp.Build().Run + DI + auto-check)، `MainWindow.xaml.cs` (Toast subscription)، `SettingsViewModel.cs` (IUpdateService + UpdateStatusLabel + commands)، `SettingsView.xaml` (Updates section)، `Strings.ar.xaml` + `Strings.en.xaml`.

**كيفية الفحص:**
1. `dotnet build .\PromptNotesManager.slnx -c Debug` — 0 warnings / 0 errors ✅.
2. شغّل التطبيق ⇒ بعد 3 ثوانٍ يجري فحص التحديث في الخلفية. في dev build (F5 أو `dotnet run`)، الـ Status = "Unsupported" — هذا متعمَّد.
3. افتح Settings → "التحديثات" ⇒ يظهر السطر "أنت تستخدم أحدث إصدار." أو رسالة "Unsupported" حسب نوع البناء.
4. التحديث الفعلي يعمل فقط في النسخة المثبَّتة عبر Velopack (راجع Stage 10 Packager).

**Decisions (D-064..D-066):**
- **D-064**: GitHub Source بـ `accessToken: null` + `prerelease: false` — مستودع عام، لا token مطلوب، فقط إصدارات stable يتم اكتشافها.
- **D-065**: `UpdateManager.IsInstalled` يحرس الميزة — في dev builds نُعيد "Unsupported" بدون رمي.
- **D-066**: Auto-check بعد 3 ثوانٍ من فتح النافذة (الواجهة تظهر أولاً، ثم الفحص).

---

### 2026-05-12 — Stage 10 — Completed ✅

**ما تم إنجازه:**

**مشروع منفصل: `PromptNotesManager.Packager`** — WPF تطبيق مستقل، مضاف إلى `PromptNotesManager.slnx`. لا يعتمد على App أو Core أو Data — يعمل على المستودع نفسه عبر مسارات file system.

**واجهة بسيطة بنقرة واحدة (`MainWindow.xaml`):**
- **Form**: App name (read-only) / Package id / Current version (read-only من csproj) / New version (يبدأ بـ patch+1) / GitHub owner / Repository / Runtime (win-x64/win-arm64) / Channel (stable/beta).
- **Release notes**: TextBox Markdown متعدّد الأسطر.
- **Live log**: ScrollViewer داكن (Cascadia Mono) يبثّ `stdout/stderr` لكل خطوة من الـ pipeline.
- **Release files panel**: ListBox على اليمين يُظهر الملفات في `artifacts/releases/` بأحجامها (لتعاينها قبل الرفع).
- **Action bar**:
  - **Apply version to csproj** — يحدِّث `<Version>` في `PromptNotesManager.App.csproj`.
  - **Check tools** — يتحقق من توفر `dotnet` + `vpk` + `gh` في PATH.
  - **Open releases folder** — يفتح `artifacts/releases/` في Explorer.
  - **Open GitHub release** — يفتح `https://github.com/owner/repo/releases/tag/vX.Y.Z` في المتصفح.
  - **Build + Pack + Publish** (Primary) — ينفّذ الـ pipeline الكامل.

**Pipeline (`Pipeline.cs`):**
1. **`WriteVersion(newVersion)`** — يحدّث `<Version>` في App csproj عبر `XDocument`.
2. **`RunPublishAsync`** — `dotnet publish PromptNotesManager.App -c Release -r win-x64 --self-contained true -o ./artifacts/publish`.
3. **`RunPackAsync`** — `vpk pack -u PromptNotesManager -v {ver} -p ./artifacts/publish -e PromptNotesManager.App.exe -o ./artifacts/releases --channel stable`.
4. **`RunGhReleaseAsync`** — يكتب release notes إلى ملف، ثم `gh release create vX.Y.Z ./artifacts/releases/* --repo owner/repo --title "..." --notes-file ...`.
5. **`CheckToolsAsync`** — يُشغّل `dotnet --version` و `vpk --help` و `gh --version` ويُبلّغ المستخدم بما ينقص.

**`PackagerSettings.cs`** — POCO يُحفظ كـ `packager-settings.json` بجانب exe الـ Packager:
- Owner: `engsafaaj`
- Repository: `PromptNotesManager`
- Runtime: `win-x64`
- Configuration: `Release`
- Channel: `stable`
- PackageId: `PromptNotesManager`

**لا Tokens في الكود:**
- `gh` يستخدم تسجيل دخول المطوّر السابق (`gh auth login`).
- إذا `gh` غير متوفّر ⇒ "Check tools" يُبلّغ بكلمة "MISSING — install GitHub CLI from https://cli.github.com/".
- إذا الإصدار v{X} موجود سابقاً ⇒ `gh release create` يفشل بخطأ واضح في الـ log، الملفات تبقى في `artifacts/releases/` ليرفعها المستخدم يدوياً.

**FindRepoRoot()**: يصعد من `AppContext.BaseDirectory` يبحث عن `.slnx`/`.sln`. يضمن أن الـ Packager يعمل على المستودع الأم سواء كان يعمل من Debug bin أو من مسار منشور.

**Process Streaming**: كل خطوة تُشغّل عبر `Process.Start` مع `RedirectStandardOutput/Error` + `OutputDataReceived` event؛ كل سطر يظهر في الـ log فوراً (real-time).

**`.gitignore` تحديث**: `artifacts/` مضافة لتجاهل مخرجات Packager.

**الملفات المنشأة:**

```
PromptNotesManager.Packager/
├── PromptNotesManager.Packager.csproj
├── App.xaml + .xaml.cs                (theme + styles محلية، لا dependency على App)
├── MainWindow.xaml + .xaml.cs         (نموذج 780x640 + action bar)
├── PackagerSettings.cs                (load/save JSON)
└── Pipeline.cs                        (XDocument + Process orchestration)
```

**Files Modified:**
- `PromptNotesManager.slnx` — أضيف مشروع Packager.
- `.gitignore` — `artifacts/`.

**كيفية الاستخدام (سيناريو كامل):**
1. **مرة واحدة فقط** (إعداد المطوّر):
   - `dotnet tool install -g vpk`
   - تثبيت GitHub CLI من https://cli.github.com/
   - `gh auth login` ⇒ متابعة المعالج (المستودع العام).
2. **لكل إصدار**:
   - افتح Visual Studio → اختر `PromptNotesManager.Packager` كـ Startup Project → F5.
   - (أو) `dotnet run --project PromptNotesManager.Packager`.
   - عدّل "New version" (مثل `0.1.1`).
   - اكتب Release notes (Markdown مدعوم).
   - اضغط **Build + Pack + Publish**.
   - Log يبثّ تقدّم كل خطوة. عند الانتهاء، Release Files panel يُظهر `*.nupkg`، `Setup.exe`، `RELEASES`، إلخ.
   - تصفح إلى GitHub لرؤية الإصدار الجديد، أو اضغط **Open GitHub release**.
3. **بعد الإصدار**:
   - المستخدمون الذين لديهم نسخة قديمة مثبَّتة ⇒ التطبيق يكتشف التحديث تلقائياً بعد 3 ثوانٍ من التشغيل ⇒ Toast ⇒ Settings → "تنزيل التحديث وتثبيته" ⇒ يُعاد التشغيل على الإصدار الجديد.

**Decisions (D-067..D-070):**
- **D-067**: **Packager مشروع WPF مستقل** (لا يعتمد على App/Core/Data) — يبقى نظيفاً ولا يلوّث الحزمة المنشورة. يحوي styles خاصة به.
- **D-068**: **بدون secrets داخل الكود ولا في الإعدادات** — `gh` يستخدم credentials المطوّر السابقة. إن لم تكن متوفرة، "Check tools" يُبلّغ بوضوح.
- **D-069**: **Process Streaming**: stdout/stderr في الـ log الحيّ بدل تجميعهم في النهاية — للشفافية أثناء build طويل (~30s لـ dotnet publish + vpk pack).
- **D-070**: **`FindRepoRoot()`** يصعد لـ `.slnx` — يعمل بغضّ النظر عن المسار الذي شُغّل منه exe الـ Packager (Debug bin، Release bin، أو منشور).

**ملاحظات:**
- **Velopack auto-update** (Stage 9) و **Packager** (Stage 10) متكاملان بشكل كامل: Packager ينشر إصدار GitHub، التطبيق المُثبَّت يكتشفه ويُحدّث نفسه.
- **K-002 (ProduceReferenceAssembly = false)** لا تزال مفتوحة — قرار تصميمي، ليست عيباً.
- **`vpk` و `gh` خارج repo** — يجب أن يُثبتهما المطور مرة واحدة. الـ Packager يكتشفهما تلقائياً.

🎉 **المشروع مكتمل!** كل المراحل الـ 11 (Stage 0..10) أُنجزت.

---

## 6. Decisions

### Stage 0 Decisions (2026-05-11)

- **D-001**: **.NET 8 LTS** هو الإصدار المعتمد لطول دعمه ولكونه أحدث LTS متاح لـ WPF (`net8.0-windows`).
- **D-002**: **الإبقاء على تنسيق `.slnx`** الجديد للحل بدل التحول إلى `.sln` التقليدي — أبسط وقابل للقراءة.
- **D-003**: **هيكل ثلاثي للحل**: `App` (WPF) + `Core` (Models/Interfaces/Helpers — net8.0) + `Data` (SQLite/Repositories — net8.0). مشروع `Packager` يُضاف منفصلاً في Stage 10 فقط.
- **D-004**: **إعادة تسمية المشروع الافتراضي الموجود** (`PromptNotesManager`) إلى `PromptNotesManager.App` بدل إعادة إنشائه من الصفر — لا يحتوي على كود فعلي يستحق ذلك.
- **D-005**: **`RootNamespace = PromptNotesManager`** و **`AssemblyName = PromptNotesManager.App`** — namespace قصير في الكود مع اسم exe صريح (`PromptNotesManager.App.exe`) كما تتوقعه أوامر Packager.
- **D-006**: **خط Tajawal يُضمَّن داخل التطبيق** (لا يعتمد على تثبيت Windows). المسار: `PromptNotesManager.App/Assets/Fonts/Tajawal/`. (Stage 3)
- **D-007**: **Soft delete** عبر `IsDeleted = 1` بدلاً من الحذف الفيزيائي — لإتاحة استرجاع أو نسخ احتياطي. (Stage 2/5)
- **D-008**: **بدون Tokens داخل الكود**. النشر إلى GitHub Releases عبر `gh` CLI أو Git Credential Manager الموجود في جهاز المطور. (Stage 10)
- **D-009**: **Dependency Injection خفيف** عبر `Microsoft.Extensions.DependencyInjection` (يُقرر نهائياً في Stage 1).
- **D-010**: **حزمة SQLite = `Microsoft.Data.Sqlite` 8.0.10** ✅ (مُعتمد في Stage 2). الأسباب: ADO.NET API قياسي، صيانة فعّالة من Microsoft، يدعم Foreign Keys + Pooling natively، ولا يحتاج source generators. (سُجِّلت أيضاً `Microsoft.Extensions.DependencyInjection.Abstractions` 8.0.2 كتبعية لأن `Data` يعرّف `ServiceCollectionExtensions`.)

### Stage 1 Decisions (2026-05-11)

- **D-011**: **MVVM يدوي بدون CommunityToolkit.Mvvm** — نستخدم `ObservableObject` + `RelayCommand` مكتوبة يدوياً (≈100 سطر إجمالاً) بدل CommunityToolkit. السبب: تبسيط المشروع، تقليل التبعيات، تجنّب source generators التي قد تتعارض مع .NET 10 SDK + WPF (راجع K-002). إن احتجنا لاحقاً `[ObservableProperty]` نضيف الحزمة في مرحلة Polish (Stage 8).
- **D-012**: **DI Container = `Microsoft.Extensions.DependencyInjection` 8.0.1**. تأكيد لـ D-009. يُبنى ويُعرَض كـ `App.Services` static لتمكين أي مكان من الحصول على خدمة (يُفضَّل لاحقاً constructor injection فقط).
- **D-013**: **`namespace = PromptNotesManager.ViewModels` و `PromptNotesManager.Services`** داخل مشروع App بدل `PromptNotesManager.App.ViewModels`. السبب: `<RootNamespace>` ضُبط على `PromptNotesManager`، فالـ namespace يأخذ شكل `PromptNotesManager.<folder>` تلقائياً ويصبح اسم الـ assembly (`PromptNotesManager.App`) مستقلاً عن namespaces الكود.
- **D-014**: **جميع Repository interfaces async + CancellationToken** منذ البداية — لتفادي إعادة كتابة التواقيع عند إضافة عمليات طويلة (import/export/backup) في Stage 7.
- **D-015**: **`Prompt.Tags` و `Prompt.Category` خصائص ملاحية** على الـ POCO — repositoryالـ SQLite في Stage 2 سيُعبّئها بـ JOIN واحدة بدل استدعاءات منفصلة.
- **D-016**: **`ThemeService` و `LocalizationService` يقبلان `ISettingsRepository?` اختيارياً** (nullable). السبب: لا يوجد تنفيذ لـ ISettingsRepository بعد (Stage 2)، فالخدمات تعمل بدون persistence حالياً ثم تُحقن تلقائياً بعد ظهور الـ repo.

### Stage 2 Decisions (2026-05-11)

- **D-017**: **مسار DB ثابت**: `%APPDATA%\PromptNotesManager\prompt_notes.db` (Roaming) — يتنقل مع ملف تعريف المستخدم على شبكات Active Directory. غير Local لتجنّب فقدان البرومبتات عند تغيير الجهاز.
- **D-018**: **Connection لكل عملية بدل Connection طويل العمر** — كل repository يستدعي `_factory.Create()` لكل عملية ويفتحها ضمن `await using`. مع تفعيل Pooling في الـ connection string، الأداء عملياً غير متأثر، والشفرة أكثر أمناً تجاه الـ thread-safety والـ disposal.
- **D-019**: **GROUP_CONCAT + Unit Separator (``)** للحصول على Tags ضمن استعلام البرومبتات الواحد بدل round-trip ثانٍ. الـ delimiter غير قابل للإدخال من المستخدم (control character)، فلا تعارض.
- **D-020**: **`ReplaceTagsAsync` يحذف ثم يعيد الإدراج** (بدل diff). أبسط، صحيح دائماً، والبيانات بأحجام صغيرة (عشرات الـ tags لكل prompt كحد أقصى).
- **D-021**: **Smoke-test يكتب ملف log في AppData بدل التعليق في الـ UI** — يُتيح فحصاً بشرياً للـ CRUD round-trip دون لمس الواجهة. سيُحذف الكود في Stage 4 عند توفّر UI حقيقي يستهلك نفس الـ repositories.

### Stage 3 Decisions (2026-05-12)

- **D-022**: **خط Tajawal مُضمَّن داخل الـ assembly كـ Resources** (وليس كملف ينسخ للتثبيت). الأسباب: التطبيق يعمل دون تثبيت الخط على Windows؛ تجنّب اعتماد التنفيذ الافتراضي على نسخة قديمة من النظام؛ ترخيص OFL يسمح بذلك صراحة. الـ exe النهائي يحمل كل أوزان الخط (~440 KB إجمالاً).
- **D-023**: **ResourceDictionary XAML بدلاً من RESX** للسلاسل النصية. الأسباب: WPF يدمج الـ MergedDictionaries ديناميكياً (لا يحتاج إعادة تشغيل)، والـ ResourceDictionary يدعم أي قيمة XAML وليس فقط strings (سيُفيد لاحقاً للأيقونات/الألوان لكل ثيم).
- **D-024**: **`pack://application:,,,/...` URIs** لكل من القاموس والخط — Application-scoped resources بدلاً من content-files. يضمن العمل في exe المُغلَّف لاحقاً عبر Velopack دون مفاجآت paths.
- **D-025**: **`FlowDirection` يُحدَّث على كل نوافذ التطبيق فور تغيير اللغة** عبر التكرار على `Application.Windows`. لا حاجة لإعادة تشغيل التطبيق (الموصى به في المواصفة).
- **D-026**: **اللغة الافتراضية = العربية** (لأنه تطبيق عربي بالدرجة الأولى). إذا لم يُسجَّل أي `language` في Settings، يُحمَّل القاموس العربي و RTL.
- **D-027**: **culture code = `ar` و `en`** (بدون توطين قُطْري `ar-IQ`/`en-US`). المحتوى محايد لهجياً، وكلا الـ code يتعامل معه `AppLanguageExtensions.FromCultureCode` بشكل forward-compatible (يبدأ بـ `ar`).

### Stage 4 Decisions (2026-05-12)

- **D-028**: **DynamicResource لا StaticResource** للألوان والـ Brushes والـ FontFamily. السبب: في Stage 7 سيُبدّل المستخدم Theme (light↔dark) في وقت التشغيل. `DynamicResource` يُعيد التطبيق على المرجع تلقائياً عند تغيير القاموس المدمج، بينما `StaticResource` يحرّر القيمة عند التحميل. الـ FontFamily أيضاً `DynamicResource` لأنه قد يتبدّل لاحقاً مع لغة جديدة (مثلاً Latin-only فولكلور إنكليزي صرف).
- **D-029**: **PromptCard يستخدم `Tag={Binding ColorKey}` + Style.Triggers** بدل Converter من ColorKey→Brush. أبسط (لا code-behind إضافي)، XAML-only، ومعروف الأداء.
- **D-030**: **الأيقونات صريحة `FlowDirection=LeftToRight`** على ستايل `IconPath`. الأشكال الهندسية (مغناطيس، سهم، كوب) لا يجب أن تنعكس عند RTL — أيقونات Settings/Search/Star/Pin/Plus محايدة بصرياً وعكسها قبيح.
- **D-031**: **MainView كـ UserControl منفصل** عن MainWindow (وليس كل XAML داخل MainWindow). يدعم النموذج المعماري لـ NavigationService في Stage 5: ContentHost في الـ Window يحتوي على View واحد، يُبدَّل بين MainView/EditorView/DetailsView/SearchView/SettingsView بدون إنشاء نوافذ منفصلة.
- **D-032**: **DI-resolve لـ MainViewModel من Code-Behind في `Loaded`** بدلاً من `d:DataContext` أو `DataContext={Binding ...}`. أبسط، عملي، ولا يحتاج DataContextProxy أو ViewModelLocator. Stage 5 سيبقي هذا الـ pattern وسيُضيف `INavigationService.NavigateTo<TViewModel>` كنقطة الدخول الموحّدة.
- **D-033**: **`Window.Icon` فقط (ليس `<ApplicationIcon>`)** — يكفي لظهور أيقونة في title bar + taskbar أثناء التشغيل. أيقونة الـ exe النهائي (.ico) تُولَّد في Stage 10 Packager. K-001 يبقى مفتوحاً جزئياً.
- **D-034**: **Logo.png كـ Empty State Image** بدل إنشاء svg/placeholder منفصل — يستخدم الأصل الموجود في Assets، يُكمّل branding، ولا يكلّف ملفات إضافية.

### Stage 5 Decisions (2026-05-12)

- **D-035**: **DataTemplate-based navigation** — `<DataTemplate DataType="...VM">` لكل ViewModel في `App.xaml`، و `ContentControl.Content` يرتبط بـ `NavigationService.CurrentView`. لا حاجة لـ Frame أو NavigationWindow. WPF يلتقط الـ DataTemplate تلقائياً عند تغيير الـ Content.
- **D-036**: **`NavigationService` يطبّق `INotifyPropertyChanged`** — لتمكين WPF DataBinding المباشر مع `CurrentView`. سهّل كثيراً مقارنة بـ event-only API.
- **D-037**: **MainViewModel = Singleton؛ Editor/Details = Transient** — Main يحافظ على حالة القائمة (Chips/Search/SelectedChip) عبر التنقّل (UX سيء لو ضاعت). Editor/Details يبدآن نظيفَين عند كل زيارة (لتجنّب التسرّب من جلسة سابقة).
- **D-038**: **Auto-refresh عبر `CurrentViewChanged`** — MainViewModel يشترك في الحدث ويعيد تحميل القائمة عندما يصبح current view ثانية (بعد NavigateBack من Editor/Details). بسيط وموحَّد بدل تمرير "Saved" callbacks بين الـ VMs.
- **D-039**: **Tag separators = `,` و `،` العربية** — يُقبل كلاهما عند إدخال الوسوم (StringSplit مع `TrimEntries` و `RemoveEmptyEntries`)، ثم Distinct بـ `OrdinalIgnoreCase`.
- **D-040**: **Delete confirmation = MessageBox** قياسي. سهل، يدعم AR/EN، لا يحتاج Custom Dialog. سيُعاد تقييم في Stage 8 إن أردنا تنسيقاً موحَّداً مع البقية.
- **D-041**: **Card click = chrome-less `Button` يحتوي الـ Border** — يحافظ على المظهر (ظل/لون/حواف) ويُكسبه behavior الـ Button (Hover/Press/Cursor/Focus/Keyboard) بدون ملف خاص.
- **D-042**: **`Clipboard.SetText` في Details.CopyCommand** — استدعاء مباشر بدون Service abstraction لأنه نداء سطر واحد. عند الحاجة لـ Toast/Logging موحَّد في Stage 6 يُغلَّف بـ `IClipboardService`.

### Stage 6 Decisions (2026-05-12)

- **D-043**: **Toast = Pull-based event** — `IToastService` يطلق `ToastRequested`، و `ToastHost` UserControl يستمع ويعرض. الـ Service بسيط (4 سطور) و الـ Host يختار طريقة العرض/الـ animation. لا حاجة لـ MVVM intermediary. (راجع `ToastHost.xaml.cs`.)
- **D-044**: **Toast UserControl singleton على مستوى MainWindow** — لا overlay لكل View؛ بل overlay واحد يعرض رسائل من أي مصدر. `IsHitTestVisible=False` كي لا يمتص نقرات المستخدم.
- **D-045**: **Toast Pill داكن** (`#111827` / White) بدل Primary blue. قرار بصري: محايد عبر الأوضاع، متسق مع Material Snackbar و Fluent Toast.
- **D-046**: **Animation durations: 160ms in / 220ms out + 2s دفعة افتراضية** — قياسي UX قصير وغير مزعج. CubicEase للحركة الناعمة.
- **D-047**: **Card-level Copy button عوضاً عن Toolbar علوي** — يطابق تصميم mockup، أسرع للوصول لكل برومبت بشكل مستقل، يجنّب الالتباس "أي برومبت يُنسخ؟".
- **D-048**: **Star/Pin أزرار toggle مباشرة في الكرت** بدل status icons فقط — الأيقونات تتلوّن Primary عند التفعيل، نقرة واحدة تقلب الحالة. سرعة أكبر للمستخدم بدل فتح Details. الـ Button.Icon style يستهلك حدث النقر فلا ينتقل للـ outer card Button (لا يفتح Details بالخطأ).
- **D-049**: **Pin toggle = reload كامل القائمة** — لأن ORDER BY يحرّك الكرت. **Favorite toggle داخل Favorite chip = reload** كي يختفي الصف غير المفضّل. Favorite toggle في باقي الأحوال = استبدال موضعي (in-place) لتجنّب الـ flicker.

### Stage 7 Decisions (2026-05-12)

- **D-050**: **حذف `StartupUri` من App.xaml** — النافذة تُنشأ يدوياً في `OnStartup` بعد `await ApplyUserPreferencesAsync()`. يضمن أن Theme/Language/FlowDirection مطبَّقة قبل أول رسم بكسل. بدائل (مثل OnSourceInitialized) أصعب وتعرض flash للون الافتراضي.
- **D-051**: **Colors.xaml لا تُدمج XAML-time** — `ThemeService` يدخلها في Resources.MergedDictionaries عبر Dispatcher وقت التشغيل. الـ Insert في الفهرس 0 ضروري لأن باقي الـ dictionaries (Controls, Typography) تستهلك المتغيرات عبر DynamicResource، يجب أن تكون Colors في رأس قائمة البحث.
- **D-052**: **Note cards تبقى pastel فاتحة في كلا الثيمين** — هوية بصرية. الـ workaround: 4 brushes ثابتة `OnNoteFgBrush`/`OnNoteMutedFgBrush`/`OnNoteSurfaceBrush`/`OnNoteBorderBrush` تستخدمها أي عناصر داخل الـ note لضمان قراءة سليمة على الـ pastel.
- **D-053**: **Start with Windows = HKCU\\Run** فقط (لا HKLM) — لا elevation مطلوبة، يخدم المستخدم الحالي. أمن وكافٍ.
- **D-054**: **Export format = JSON v1 schema** — `{ Version, ExportedAt, Prompts[] }`. `Version` field يسمح بترقية الـ schema لاحقاً مع backward compat. `JavaScriptEncoder.UnsafeRelaxedJsonEscaping` يحفظ العربية بدون escape (UTF-8 آمن).
- **D-055**: **Import deduplication = Title+Body key** بعد trim و OrdinalIgnoreCase. بسيط وفعّال؛ لا يحاول مطابقة الأرقام أو timestamps. Categories تُطابق عبر `NameEn` ثم `NameAr` (يدعم استيراد من تثبيت بلغة مختلفة).
- **D-056**: **Backup = ملف copy مباشر** للـ `.db` — لا serialization، ولا تحويل. ينقل كل شيء (settings, prompts, tags, deleted) بدقة 100%. القراءة لاحقاً ممكنة عبر DB Browser.
- **D-057**: **Minimize to tray مؤجَّل لـ Stage 8** — تجنّب تعقيد WPF/WinForms interop في هذه المرحلة. الـ Setting toggle يحفظ القيمة بانتظار التنفيذ. (K-003)
- **D-058**: **SaveFileDialog/OpenFileDialog من `Microsoft.Win32`** — جزء من WPF (ليس WinForms). الـ default filter `*.json` للـ prompts و `*.db` للـ backup. الـ filename يحتوي timestamp فيمكن للمستخدم الاحتفاظ بعدة نسخ.

### Stage 8 Decisions (2026-05-12)

- **D-059**: **Logo.ico = PNG-compressed multi-resolution (Vista+ ICO)** بدقّات 16/32/48/64/128/256. أسلوب modern compact، ذات جودة عالية. يُولَّد ببرنامج PowerShell صغير من Logo.png الأصلي بدل اعتماد ImageMagick أو NuGet خارجي.
- **D-060**: **WinForms مفعَّل بحدود ضيّقة** — `<UseWindowsForms>true</UseWindowsForms>` + `<Using Remove="System.Windows.Forms" />` + `<Using Remove="System.Drawing" />`. النتيجة: WinForms قابل للاستخدام عبر أسماء كاملة فقط (`System.Windows.Forms.NotifyIcon`)؛ لا تعارض مع WPF's UserControl/Application/Path. الاستخدام محصور في `TrayIconHost`.
- **D-061**: **TrayIconHost Singleton في DI مع `Attach(Window)` ديناميكي** بدل أن يأخذ Window في constructor — يحلّ مشكلة: DI لا تعرف Window. يحفظ pattern تسجيل DI نظيف.
- **D-062**: **Closing-while-tray = hide-to-tray** بدل Exit — يطابق سلوك Sticky Notes/Slack/Teams. للخروج الفعلي: قائمة right-click → Exit. (يُمكن مراجعة هذا القرار لاحقاً إن استدعى الاستخدام تغييره.)
- **D-063**: **Icon source للـ tray = `Icon.ExtractAssociatedIcon(exePath)`** — يستفيد من ApplicationIcon المُضمَّن في الـ exe، لا حاجة لمسار `.ico` خارجي وقت التشغيل، يعمل حتى لو نُقل الـ exe لمسار آخر. Fallback إلى `SystemIcons.Application`.

---

## 7. Known Issues

### Open

- **K-002**: **ProduceReferenceAssembly = false في App** — .NET 10 SDK (المثبَّت 10.0.203) يفشل في إنتاج reference assembly لمشروع WPF بهدف `net8.0-windows` (`MSB3883 / FileNotFoundException: refint\PromptNotesManager.App.dll`). الحل المؤقت: `<ProduceReferenceAssembly>false</ProduceReferenceAssembly>` داخل `PromptNotesManager.App.csproj`. لا أثر سلبي لأن التنفيذيات لا تُستخدم كـ Reference. يُعاد تقييم هذا عند ترقية SDK أو إذا قرّرنا تثبيت SDK 8 محدداً عبر `global.json`.

### Closed

- **K-001 ✅ مغلقة في Stage 8**: ApplicationIcon `.ico` متعدد الدقّات (6 سطوح: 16/32/48/64/128/256) مُولَّد من Logo.png ومُضمَّن في الـ exe. أيقونة Windows Explorer / Taskbar / Alt+Tab تعرض الشعار بشكل صحيح.
- **K-003 ✅ مغلقة في Stage 8**: Minimize to tray يعمل عبر `TrayIconHost` (WinForms `NotifyIcon`). التفعيل من Settings، السلوك مرتبط بـ `Window.StateChanged` و `Closing`. Double-click + ContextMenu للاستعادة/الخروج.

---

## How to Use This File (تذكير للوكيل)

1. **قبل أي مرحلة**: اقرأ `agent.md` بالكامل لاستعادة سياق المشروع.
2. **أثناء العمل**: لا تخرج عن المرحلة الحالية ولا تنفّذ مهام مرحلة لاحقة.
3. **بعد كل مرحلة**:
   - أضف قيداً جديداً في **Progress Log** بالتاريخ والملفات.
   - سجّل أي قرار جديد في **Decisions**.
   - سجّل أي مشكلة مؤجلة في **Known Issues**.
   - حدّث **Development Plan** إذا تغيّر نطاق مرحلة.
4. **التوقف الإلزامي**: بعد كل مرحلة اطبع تقرير "Stage Completed" واطلب من المستخدم الفحص قبل الانتقال.
