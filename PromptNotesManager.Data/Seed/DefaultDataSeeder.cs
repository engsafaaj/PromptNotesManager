using Microsoft.Data.Sqlite;
using PromptNotesManager.Data.SQLite;

namespace PromptNotesManager.Data.Seed;

public sealed class DefaultDataSeeder
{
    private readonly ISqliteConnectionFactory _factory;

    public DefaultDataSeeder(ISqliteConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);

        await SeedCategoriesAsync(conn, ct).ConfigureAwait(false);
        await SeedTemplatesAsync(conn, ct).ConfigureAwait(false);
    }

    private static async Task SeedCategoriesAsync(SqliteConnection conn, CancellationToken ct)
    {
        if (await CountAsync(conn, "Categories", ct).ConfigureAwait(false) > 0) return;

        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText =
            "INSERT INTO Categories (NameAr, NameEn, IconKey, SortOrder) " +
            "VALUES ($ar, $en, $icon, $sort);";

        foreach (var (ar, en, icon, sort) in DefaultCategories)
        {
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("$ar",   ar);
            cmd.Parameters.AddWithValue("$en",   en);
            cmd.Parameters.AddWithValue("$icon", (object?)icon ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$sort", sort);
            await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }

        await tx.CommitAsync(ct).ConfigureAwait(false);
    }

    private static async Task SeedTemplatesAsync(SqliteConnection conn, CancellationToken ct)
    {
        if (await CountAsync(conn, "PromptTemplates", ct).ConfigureAwait(false) > 0) return;

        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText =
            "INSERT INTO PromptTemplates (TitleAr, TitleEn, BodyAr, BodyEn, CategoryKey, SortOrder) " +
            "VALUES ($titleAr, $titleEn, $bodyAr, $bodyEn, $catKey, $sort);";

        foreach (var t in DefaultTemplates)
        {
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("$titleAr", t.TitleAr);
            cmd.Parameters.AddWithValue("$titleEn", t.TitleEn);
            cmd.Parameters.AddWithValue("$bodyAr",  t.BodyAr);
            cmd.Parameters.AddWithValue("$bodyEn",  t.BodyEn);
            cmd.Parameters.AddWithValue("$catKey",  (object?)t.CategoryKey ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$sort",    t.SortOrder);
            await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }

        await tx.CommitAsync(ct).ConfigureAwait(false);
    }

    private static async Task<long> CountAsync(SqliteConnection conn, string table, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT COUNT(*) FROM {table};";
        var result = await cmd.ExecuteScalarAsync(ct).ConfigureAwait(false);
        return result is long n ? n : Convert.ToInt64(result);
    }

    private static readonly (string NameAr, string NameEn, string? IconKey, int SortOrder)[] DefaultCategories =
    {
        ("الكل",      "All",         "all",        0),
        ("المفضلة",  "Favorites",   "favorite",   1),
        ("البرمجة",  "Coding",      "code",       2),
        ("الكتابة",  "Writing",     "writing",    3),
        ("التصميم",  "Design",      "design",     4),
        ("البحث",    "Research",    "research",   5),
        ("التسويق",  "Marketing",   "marketing",  6),
        ("الترجمة",  "Translation", "translate",  7)
    };

    private static readonly (string TitleAr, string TitleEn, string BodyAr, string BodyEn, string? CategoryKey, int SortOrder)[] DefaultTemplates =
    {
        (
            "مراجعة كود", "Code Review",
            "راجِع الكود التالي وحدّد المشاكل المحتملة، أخطاء الأداء، الأمان، وقابلية القراءة. اقترح تحسينات واضحة مع شرح موجز لكل نقطة.\n\n```\n[الصق الكود هنا]\n```",
            "Review the following code and identify potential bugs, performance issues, security concerns, and readability problems. Suggest specific improvements with a brief rationale for each.\n\n```\n[paste code here]\n```",
            "code", 0
        ),
        (
            "مقال SEO", "SEO Article",
            "اكتب مقالاً متوافقاً مع معايير SEO حول [الموضوع] يستهدف الكلمة المفتاحية [الكلمة]. أدرج عنواناً جذاباً، مقدمة، ثلاثة عناوين فرعية H2 على الأقل، خاتمة، وقائمة بكلمات مفتاحية ذات صلة.",
            "Write an SEO-optimized article about [topic] targeting the keyword [keyword]. Include a compelling H1, an intro, at least three H2 sub-sections, a conclusion, and a list of related keywords.",
            "writing", 1
        ),
        (
            "إيميل احترافي", "Professional Email",
            "اكتب رسالة بريد إلكتروني احترافية موجّهة إلى [المستلم] حول [الموضوع]. حافِظ على نبرة [رسمية/ودّية]، واجعل الرسالة موجزة وواضحة مع دعوة إلى إجراء في النهاية.",
            "Write a professional email to [recipient] about [topic]. Keep the tone [formal/friendly], make it concise and clear, and end with a call to action.",
            "writing", 2
        ),
        (
            "صورة", "Image Prompt",
            "أنشئ برومبت لتوليد صورة تحتوي على [الموضوع]، بأسلوب [الأسلوب الفني]، وإضاءة [نوع الإضاءة]، ومنظور [زاوية الكاميرا]، وألوان غالبة [الألوان]. أضف تفاصيل دقيقة للخامات والخلفية.",
            "Create an image-generation prompt for [subject], in a [art style] style, with [lighting] lighting, [camera angle] perspective, and a dominant palette of [colors]. Add fine details about textures and background.",
            "design", 3
        ),
        (
            "بحث", "Research Summary",
            "ابحث في [الموضوع] وقدّم ملخصاً مبنياً على مصادر موثوقة. غطّ الخلفية العامة، أهم النتائج الحديثة، وجهات النظر المتعارضة، وفجوات البحث المحتملة. اذكر المصادر.",
            "Research [topic] and provide a summary based on reliable sources. Cover background, the latest findings, conflicting viewpoints, and potential research gaps. Cite sources.",
            "research", 4
        ),
        (
            "تلخيص", "Summarization",
            "لخّص النص التالي في 3 إلى 5 نقاط رئيسية تحفظ المعنى الأساسي، ثم اكتب جملة واحدة تختصر الفكرة كاملة.\n\n[النص هنا]",
            "Summarize the following text into 3–5 key bullet points that preserve the core meaning, then write one sentence capturing the overall idea.\n\n[text here]",
            "writing", 5
        ),
        (
            "ترجمة", "Translation",
            "ترجِم النص التالي من [اللغة المصدر] إلى [اللغة الهدف] مع الحفاظ على المعنى، النبرة، والمصطلحات الفنية. قدّم بدائل عند وجود غموض.\n\n[النص هنا]",
            "Translate the following text from [source language] to [target language] preserving meaning, tone, and technical terms. Provide alternatives where ambiguity exists.\n\n[text here]",
            "translate", 6
        )
    };
}
