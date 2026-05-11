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
- **D-010**: **حزمة SQLite**: القرار النهائي مؤجَّل لـ Stage 2. المرشحون: `Microsoft.Data.Sqlite` (الأبسط والأكثر صيانة) أو `sqlite-net-pcl`.

### Stage 1 Decisions (2026-05-11)

- **D-011**: **MVVM يدوي بدون CommunityToolkit.Mvvm** — نستخدم `ObservableObject` + `RelayCommand` مكتوبة يدوياً (≈100 سطر إجمالاً) بدل CommunityToolkit. السبب: تبسيط المشروع، تقليل التبعيات، تجنّب source generators التي قد تتعارض مع .NET 10 SDK + WPF (راجع K-002). إن احتجنا لاحقاً `[ObservableProperty]` نضيف الحزمة في مرحلة Polish (Stage 8).
- **D-012**: **DI Container = `Microsoft.Extensions.DependencyInjection` 8.0.1**. تأكيد لـ D-009. يُبنى ويُعرَض كـ `App.Services` static لتمكين أي مكان من الحصول على خدمة (يُفضَّل لاحقاً constructor injection فقط).
- **D-013**: **`namespace = PromptNotesManager.ViewModels` و `PromptNotesManager.Services`** داخل مشروع App بدل `PromptNotesManager.App.ViewModels`. السبب: `<RootNamespace>` ضُبط على `PromptNotesManager`، فالـ namespace يأخذ شكل `PromptNotesManager.<folder>` تلقائياً ويصبح اسم الـ assembly (`PromptNotesManager.App`) مستقلاً عن namespaces الكود.
- **D-014**: **جميع Repository interfaces async + CancellationToken** منذ البداية — لتفادي إعادة كتابة التواقيع عند إضافة عمليات طويلة (import/export/backup) في Stage 7.
- **D-015**: **`Prompt.Tags` و `Prompt.Category` خصائص ملاحية** على الـ POCO — repositoryالـ SQLite في Stage 2 سيُعبّئها بـ JOIN واحدة بدل استدعاءات منفصلة.
- **D-016**: **`ThemeService` و `LocalizationService` يقبلان `ISettingsRepository?` اختيارياً** (nullable). السبب: لا يوجد تنفيذ لـ ISettingsRepository بعد (Stage 2)، فالخدمات تعمل بدون persistence حالياً ثم تُحقن تلقائياً بعد ظهور الـ repo.

---

## 7. Known Issues

### Stage 0

- **K-001**: **ApplicationIcon (.ico)** — `Logo.png` موجود لكن `<ApplicationIcon>` في WPF يحتاج صيغة `.ico`. التحويل مؤجَّل إلى Stage 4 (Main UI Shell). حالياً يُترك `<ApplicationIcon>` غير مضبوط في الـ csproj؛ سيُستخدم Logo.png كـ Image داخل XAML فقط.
- **K-002**: **ProduceReferenceAssembly = false في App** — .NET 10 SDK (المثبَّت 10.0.203) يفشل في إنتاج reference assembly لمشروع WPF بهدف `net8.0-windows` (`MSB3883 / FileNotFoundException: refint\PromptNotesManager.App.dll`). الحل المؤقت: `<ProduceReferenceAssembly>false</ProduceReferenceAssembly>` داخل `PromptNotesManager.App.csproj`. لا أثر سلبي لأن التنفيذيات لا تُستخدم كـ Reference. يُعاد تقييم هذا عند ترقية SDK أو إذا قرّرنا تثبيت SDK 8 محدداً عبر `global.json`.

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
