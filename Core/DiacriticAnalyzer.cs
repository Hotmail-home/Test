using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// محلل التشكيل الدقيق
    /// DiacriticAnalyzer - تحليل متقدم للتشكيل العربي وتأثيره على المعنى
    /// </summary>
    public class DiacriticAnalyzer
    {
        private readonly Dictionary<char, DiacriticPattern> _diacriticPatterns;
        private readonly Dictionary<string, DiacriticRule> _diacriticRules;
        private readonly Dictionary<string, SemanticImpact> _semanticImpacts;
        private readonly HashSet<char> _allDiacritics;

        public DiacriticAnalyzer()
        {
            _diacriticPatterns = InitializeDiacriticPatterns();
            _diacriticRules = InitializeDiacriticRules();
            _semanticImpacts = InitializeSemanticImpacts();
            _allDiacritics = new HashSet<char>(_diacriticPatterns.Keys);
        }

        /// <summary>
        /// تهيئة أنماط التشكيل
        /// </summary>
        private Dictionary<char, DiacriticPattern> InitializeDiacriticPatterns()
        {
            return new Dictionary<char, DiacriticPattern>
            {
                {'َ', new DiacriticPattern { Name = "فتحة", Type = "short_vowel", Sound = "a", Weight = 0.3, Position = "above" }},
                {'ُ', new DiacriticPattern { Name = "ضمة", Type = "short_vowel", Sound = "u", Weight = 0.4, Position = "above" }},
                {'ِ', new DiacriticPattern { Name = "كسرة", Type = "short_vowel", Sound = "i", Weight = 0.35, Position = "below" }},
                {'ْ', new DiacriticPattern { Name = "سكون", Type = "no_vowel", Sound = "", Weight = 0.1, Position = "above" }},
                {'ً', new DiacriticPattern { Name = "تنوين فتح", Type = "tanwin", Sound = "an", Weight = 0.6, Position = "above" }},
                {'ٌ', new DiacriticPattern { Name = "تنوين ضم", Type = "tanwin", Sound = "un", Weight = 0.7, Position = "above" }},
                {'ٍ', new DiacriticPattern { Name = "تنوين كسر", Type = "tanwin", Sound = "in", Weight = 0.65, Position = "below" }},
                {'ّ', new DiacriticPattern { Name = "شدة", Type = "emphasis", Sound = "double", Weight = 0.8, Position = "above" }},
                {'ـ', new DiacriticPattern { Name = "مد", Type = "extension", Sound = "long", Weight = 0.5, Position = "middle" }},
                {'ٓ', new DiacriticPattern { Name = "مد طويل", Type = "long_extension", Sound = "very_long", Weight = 0.9, Position = "above" }},
                {'ٔ', new DiacriticPattern { Name = "همزة فوق", Type = "hamza", Sound = "'", Weight = 0.7, Position = "above" }},
                {'ٕ', new DiacriticPattern { Name = "همزة تحت", Type = "hamza", Sound = "'", Weight = 0.7, Position = "below" }},
                {'ٰ', new DiacriticPattern { Name = "ألف صغيرة", Type = "superscript_alef", Sound = "a", Weight = 0.4, Position = "above" }},
                {'ٖ', new DiacriticPattern { Name = "مثلث الفتح", Type = "subtle_fatha", Sound = "a", Weight = 0.25, Position = "above" }},
                {'ٗ', new DiacriticPattern { Name = "مثلث الضم", Type = "subtle_damma", Sound = "u", Weight = 0.25, Position = "above" }},
                {'٘', new DiacriticPattern { Name = "مثلث الكسر", Type = "subtle_kasra", Sound = "i", Weight = 0.25, Position = "below" }}
            };
        }

        /// <summary>
        /// تهيئة قواعد التشكيل
        /// </summary>
        private Dictionary<string, DiacriticRule> InitializeDiacriticRules()
        {
            return new Dictionary<string, DiacriticRule>
            {
                {"فتحة_آخر_كلمة", new DiacriticRule
                {
                    Pattern = @"[\u0600-\u06FF]َ[^\u0600-\u06FF\u064B-\u0652]",
                    Description = "فتحة في آخر الكلمة",
                    Impact = "نصب",
                    GrammaticalFunction = "منصوب"
                }},
                {"ضمة_آخر_كلمة", new DiacriticRule
                {
                    Pattern = @"[\u0600-\u06FF]ُ[^\u0600-\u06FF\u064B-\u0652]",
                    Description = "ضمة في آخر الكلمة",
                    Impact = "رفع",
                    GrammaticalFunction = "مرفوع"
                }},
                {"كسرة_آخر_كلمة", new DiacriticRule
                {
                    Pattern = @"[\u0600-\u06FF]ِ[^\u0600-\u06FF\u064B-\u0652]",
                    Description = "كسرة في آخر الكلمة",
                    Impact = "جر",
                    GrammaticalFunction = "مجرور"
                }},
                {"سكون_آخر_كلمة", new DiacriticRule
                {
                    Pattern = @"[\u0600-\u06FF]ْ[^\u0600-\u06FF\u064B-\u0652]",
                    Description = "سكون في آخر الكلمة",
                    Impact = "وقف",
                    GrammaticalFunction = "مبني"
                }},
                {"شدة_مع_حركة", new DiacriticRule
                {
                    Pattern = @"[\u0600-\u06FF]ّ[َُِ]",
                    Description = "شدة متبوعة بحركة",
                    Impact = "تشديد",
                    GrammaticalFunction = "مشدد"
                }},
                {"تنوين_متنوع", new DiacriticRule
                {
                    Pattern = @"[\u0600-\u06FF][ًٌٍ]",
                    Description = "تنوين في آخر الكلمة",
                    Impact = "تنكير",
                    GrammaticalFunction = "نكرة"
                }},
                {"همزة_مفتوحة", new DiacriticRule
                {
                    Pattern = @"أَ|إِ|ؤُ|ئِ|ئَ",
                    Description = "همزة مع حركة",
                    Impact = "همزة متحركة",
                    GrammaticalFunction = "همزة"
                }},
                {"ألف_لينة", new DiacriticRule
                {
                    Pattern = @"[\u0600-\u06FF]َا",
                    Description = "ألف لينة بعد فتحة",
                    Impact = "مد طبيعي",
                    GrammaticalFunction = "مد"
                }},
                {"واو_لينة", new DiacriticRule
                {
                    Pattern = @"[\u0600-\u06FF]ُو",
                    Description = "واو لينة بعد ضمة",
                    Impact = "مد طبيعي",
                    GrammaticalFunction = "مد"
                }},
                {"ياء_لينة", new DiacriticRule
                {
                    Pattern = @"[\u0600-\u06FF]ِي",
                    Description = "ياء لينة بعد كسرة",
                    Impact = "مد طبيعي",
                    GrammaticalFunction = "مد"
                }}
            };
        }

        /// <summary>
        /// تهيئة التأثيرات الدلالية
        /// </summary>
        private Dictionary<string, SemanticImpact> InitializeSemanticImpacts()
        {
            return new Dictionary<string, SemanticImpact>
            {
                {"عَلِمَ", new SemanticImpact { BaseWord = "علم", Meaning = "عرف", DiacriticImpact = "ماضي مبني للمعلوم", Confidence = 0.95 }},
                {"عُلِمَ", new SemanticImpact { BaseWord = "علم", Meaning = "تم التعرف", DiacriticImpact = "ماضي مبني للمجهول", Confidence = 0.95 }},
                {"عَلَّمَ", new SemanticImpact { BaseWord = "علم", Meaning = "درس", DiacriticImpact = "ماضي للتعدية", Confidence = 0.90 }},
                {"عَالِم", new SemanticImpact { BaseWord = "علم", Meaning = "شخص يعرف", DiacriticImpact = "اسم فاعل", Confidence = 0.85 }},
                {"مَعْلُوم", new SemanticImpact { BaseWord = "علم", Meaning = "شيء معروف", DiacriticImpact = "اسم مفعول", Confidence = 0.85 }},
                {"عِلْم", new SemanticImpact { BaseWord = "علم", Meaning = "المعرفة", DiacriticImpact = "مصدر", Confidence = 0.90 }},
                {"عَلَم", new SemanticImpact { BaseWord = "علم", Meaning = "علامة", DiacriticImpact = "اسم عين", Confidence = 0.80 }},
                {"كُتُبٌ", new SemanticImpact { BaseWord = "كتب", Meaning = "مجموعة كتب", DiacriticImpact = "جمع تكسير", Confidence = 0.90 }},
                {"كِتَابٌ", new SemanticImpact { BaseWord = "كتب", Meaning = "مجلد", DiacriticImpact = "مفرد", Confidence = 0.90 }},
                {"كَتَبَ", new SemanticImpact { BaseWord = "كتب", Meaning = "دوّن", DiacriticImpact = "فعل ماضي", Confidence = 0.95 }},
                {"يَكْتُبُ", new SemanticImpact { BaseWord = "كتب", Meaning = "يدوّن", DiacriticImpact = "فعل مضارع", Confidence = 0.95 }},
                {"اكْتُبْ", new SemanticImpact { BaseWord = "كتب", Meaning = "دوّن (أمر)", DiacriticImpact = "فعل أمر", Confidence = 0.95 }},
                {"مَكْتُوبٌ", new SemanticImpact { BaseWord = "كتب", Meaning = "مكتوب", DiacriticImpact = "اسم مفعول", Confidence = 0.85 }},
                {"كَاتِبٌ", new SemanticImpact { BaseWord = "كتب", Meaning = "شخص يكتب", DiacriticImpact = "اسم فاعل", Confidence = 0.85 }}
            };
        }

        /// <summary>
        /// تحليل التشكيل في النص
        /// </summary>
        public DiacriticAnalysis AnalyzeDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new DiacriticAnalysis { OriginalText = text };

            var analysis = new DiacriticAnalysis
            {
                OriginalText = text,
                DiacriticDistribution = new Dictionary<string, int>(),
                GrammaticalPatterns = new List<GrammaticalPattern>(),
                SemanticVariations = new List<SemanticVariation>(),
                PhoneticCharacteristics = new PhoneticCharacteristics(),
                ConfidenceMetrics = new ConfidenceMetrics()
            };

            // تحليل توزيع التشكيل
            analysis.DiacriticDistribution = AnalyzeDiacriticDistribution(text);

            // استخراج الأنماط النحوية
            analysis.GrammaticalPatterns = ExtractGrammaticalPatterns(text);

            // تحليل التغيرات الدلالية
            analysis.SemanticVariations = AnalyzeSemanticVariations(text);

            // حساب الخصائص الصوتية
            analysis.PhoneticCharacteristics = CalculatePhoneticCharacteristics(text);

            // حساب مقاييس الثقة
            analysis.ConfidenceMetrics = CalculateConfidenceMetrics(text);

            return analysis;
        }

        /// <summary>
        /// تحليل توزيع التشكيل
        /// </summary>
        private Dictionary<string, int> AnalyzeDiacriticDistribution(string text)
        {
            var distribution = new Dictionary<string, int>();

            foreach (var pattern in _diacriticPatterns)
            {
                int count = text.Count(c => c == pattern.Key);
                if (count > 0)
                {
                    distribution[pattern.Value.Name] = count;
                }
            }

            return distribution;
        }

        /// <summary>
        /// استخراج الأنماط النحوية
        /// </summary>
        private List<GrammaticalPattern> ExtractGrammaticalPatterns(string text)
        {
            var patterns = new List<GrammaticalPattern>();

            foreach (var rule in _diacriticRules)
            {
                try
                {
                    var matches = Regex.Matches(text, rule.Value.Pattern);
                    foreach (Match match in matches)
                    {
                        patterns.Add(new GrammaticalPattern
                        {
                            Text = match.Value,
                            Position = match.Index,
                            Rule = rule.Value.Description,
                            GrammaticalFunction = rule.Value.GrammaticalFunction,
                            Impact = rule.Value.Impact
                        });
                    }
                }
                catch (RegexMatchTimeoutException)
                {
                    // تجاهل الأخطاء الناتجة عن المهلة الزمنية للتعابير النمطية
                    continue;
                }
            }

            return patterns;
        }

        /// <summary>
        /// تحليل التغيرات الدلالية
        /// </summary>
        private List<SemanticVariation> AnalyzeSemanticVariations(string text)
        {
            var variations = new List<SemanticVariation>();

            foreach (var impact in _semanticImpacts)
            {
                if (text.Contains(impact.Key))
                {
                    variations.Add(new SemanticVariation
                    {
                        Word = impact.Key,
                        BaseWord = impact.Value.BaseWord,
                        OriginalMeaning = impact.Value.Meaning,
                        DiacriticImpact = impact.Value.DiacriticImpact,
                        Confidence = impact.Value.Confidence,
                        Positions = FindAllPositions(text, impact.Key)
                    });
                }
            }

            return variations;
        }

        /// <summary>
        /// حساب الخصائص الصوتية
        /// </summary>
        private PhoneticCharacteristics CalculatePhoneticCharacteristics(string text)
        {
            var characteristics = new PhoneticCharacteristics();

            // حساب نسب الحركات
            int fathaCount = text.Count(c => c == 'َ');
            int dammaCount = text.Count(c => c == 'ُ');
            int kasraCount = text.Count(c => c == 'ِ');
            int totalVowels = fathaCount + dammaCount + kasraCount;

            if (totalVowels > 0)
            {
                characteristics.FathaRatio = (double)fathaCount / totalVowels;
                characteristics.DammaRatio = (double)dammaCount / totalVowels;
                characteristics.KasraRatio = (double)kasraCount / totalVowels;
            }

            // حساب التشكيل الكلي
            int totalLetters = text.Count(c => IsArabicLetter(c));
            int totalDiacritics = text.Count(IsDiacritic);
            characteristics.DiacriticDensity = totalLetters > 0 ? (double)totalDiacritics / totalLetters : 0;

            // حساب التعقيد الصوتي
            characteristics.PhoneticComplexity = CalculatePhoneticComplexity(text);

            return characteristics;
        }

        /// <summary>
        /// حساب مقاييس الثقة
        /// </summary>
        private ConfidenceMetrics CalculateConfidenceMetrics(string text)
        {
            var metrics = new ConfidenceMetrics();

            // ثقة التشكيل
            int totalLetters = text.Count(c => IsArabicLetter(c));
            int diacriticizedLetters = CountDiacriticizedLetters(text);
            metrics.DiacriticConfidence = totalLetters > 0 ? (double)diacriticizedLetters / totalLetters : 0;

            // ثقة النمط النحوي
            var patterns = ExtractGrammaticalPatterns(text);
            metrics.GrammaticalConfidence = patterns.Count > 0 ? patterns.Average(p => 0.8) : 0.3;

            // ثقة المعنى الدلالي
            var variations = AnalyzeSemanticVariations(text);
            metrics.SemanticConfidence = variations.Count > 0 ? variations.Average(v => v.Confidence) : 0.4;

            // الثقة الإجمالية
            metrics.OverallConfidence = (metrics.DiacriticConfidence * 0.4 +
                                       metrics.GrammaticalConfidence * 0.3 +
                                       metrics.SemanticConfidence * 0.3);

            return metrics;
        }

        /// <summary>
        /// حساب التعقيد الصوتي
        /// </summary>
        private double CalculatePhoneticComplexity(string text)
        {
            double complexity = 0;

            // تعقيد الشدة
            int shaddaCount = text.Count(c => c == 'ّ');
            complexity += shaddaCount * 0.8;

            // تعقيد التنوين
            int tanwinCount = text.Count(c => "ًٌٍ".Contains(c));
            complexity += tanwinCount * 0.6;

            // تعقيد المد
            int maddCount = text.Count(c => c == 'ـ' || c == 'ٓ');
            complexity += maddCount * 0.5;

            // تعقيد السكون
            int sukunCount = text.Count(c => c == 'ْ');
            complexity += sukunCount * 0.3;

            // تعقيد الهمزات
            int hamzaCount = text.Count(c => c == 'ٔ' || c == 'ٕ');
            complexity += hamzaCount * 0.7;

            int totalDiacritics = text.Count(IsDiacritic);
            return totalDiacritics > 0 ? complexity / totalDiacritics : 0;
        }

        /// <summary>
        /// عد الحروف المشكلة
        /// </summary>
        private int CountDiacriticizedLetters(string text)
        {
            int count = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (IsArabicLetter(text[i]))
                {
                    // تحقق مما إذا كان الحرف الحالي مشكلاً مباشرةً
                    if (i + 1 < text.Length && IsDiacritic(text[i + 1]))
                    {
                        count++;
                    }
                    // تحقق مما إذا كان الحرف الحالي مشكلاً بحركة سابقة (للألف)
                    else if (text[i] == 'ا' && i > 0 && IsDiacritic(text[i - 1]))
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        /// <summary>
        /// إيجاد جميع مواضع كلمة في النص
        /// </summary>
        private List<int> FindAllPositions(string text, string word)
        {
            var positions = new List<int>();
            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(word))
                return positions;

            int index = 0;
            while ((index = text.IndexOf(word, index, StringComparison.Ordinal)) != -1)
            {
                positions.Add(index);
                index += word.Length;
            }
            return positions;
        }

        /// <summary>
        /// التحقق من الحرف العربي
        /// </summary>
        private bool IsArabicLetter(char c)
        {
            // الحروف العربية الأساسية
            return (c >= '\u0600' && c <= '\u06FF') && !IsDiacritic(c);
        }

        /// <summary>
        /// التحقق من التشكيل
        /// </summary>
        private bool IsDiacritic(char c)
        {
            // تشمل جميع علامات التشكيل العربية القياسية
            return _allDiacritics.Contains(c) || (c >= '\u064B' && c <= '\u0652');
        }

        /// <summary>
        /// إزالة التشكيل من النص
        /// </summary>
        public string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            var result = new StringBuilder(text.Length);
            foreach (char c in text)
            {
                if (!IsDiacritic(c))
                    result.Append(c);
            }
            return result.ToString();
        }

        /// <summary>
        /// إضافة تشكيل تلقائي (محسّن)
        /// </summary>
        public string AutoDiacritize(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            var result = new StringBuilder(text);

            // قواعد محسّنة لإضافة التشكيل
            // التعريف بالضمة
            result = ApplyRule(result, @"\bال([\u0600-\u06FF]{2,})\b", "الُ$1ُ");

            // التاء المربوطة بالضمة
            result = ApplyRule(result, @"\b([\u0600-\u06FF]+)ة\b", "$1ُةُ");

            // جمع التكسير بالكسرة
            result = ApplyRule(result, @"\b([\u0600-\u06FF]+)ات\b", "$1َاتٌ");

            // الأفعال المضارعة بالضمة
            result = ApplyRule(result, @"\bي([\u0600-\u06FF]{2,})\b", "يَ$1ُ");

            // الأسماء المنصوبة بالفتحة
            result = ApplyRule(result, @"\b([\u0600-\u06FF]{2,})َا\b", "$1َا");

            // الأسماء المجرورة بالكسرة
            result = ApplyRule(result, @"\b([\u0600-\u06FF]{2,})ِي\b", "$1ِي");

            return result.ToString();
        }

        /// <summary>
        /// تطبيق قاعدة على النص
        /// </summary>
        private StringBuilder ApplyRule(StringBuilder text, string pattern, string replacement)
        {
            try
            {
                return new StringBuilder(Regex.Replace(text.ToString(), pattern, replacement));
            }
            catch
            {
                return text;
            }
        }

        /// <summary>
        /// مقارنة نصين مع التشكيل
        /// </summary>
        public DiacriticComparison CompareDiacritics(string text1, string text2)
        {
            return new DiacriticComparison
            {
                Text1 = text1 ?? string.Empty,
                Text2 = text2 ?? string.Empty,
                Similarity = CalculateDiacriticSimilarity(text1, text2),
                Differences = FindDiacriticDifferences(text1, text2),
                Confidence1 = CalculateConfidenceMetrics(text1 ?? string.Empty),
                Confidence2 = CalculateConfidenceMetrics(text2 ?? string.Empty)
            };
        }

        /// <summary>
        /// حساب تشابه التشكيل بين نصين
        /// </summary>
        private double CalculateDiacriticSimilarity(string text1, string text2)
        {
            if (string.IsNullOrEmpty(text1) && string.IsNullOrEmpty(text2)) return 1.0;
            if (string.IsNullOrEmpty(text1) || string.IsNullOrEmpty(text2)) return 0.0;

            // إزالة التشكيل لمقارنة الحروف فقط
            string text1NoDiacritics = RemoveDiacritics(text1);
            string text2NoDiacritics = RemoveDiacritics(text2);

            // مقارنة النصوص بدون تشكيل
            int letterMatches = 0;
            int minLength = Math.Min(text1NoDiacritics.Length, text2NoDiacritics.Length);
            for (int i = 0; i < minLength; i++)
            {
                if (text1NoDiacritics[i] == text2NoDiacritics[i])
                    letterMatches++;
            }
            double letterSimilarity = (double)letterMatches / Math.Max(text1NoDiacritics.Length, text2NoDiacritics.Length);

            // مقارنة التشكيل فقط
            int diacriticMatches = 0;
            int diacriticCount = 0;
            minLength = Math.Min(text1.Length, text2.Length);
            for (int i = 0; i < minLength; i++)
            {
                bool isDiacritic1 = IsDiacritic(text1[i]);
                bool isDiacritic2 = IsDiacritic(text2[i]);

                if (isDiacritic1 || isDiacritic2)
                {
                    diacriticCount++;
                    if (text1[i] == text2[i])
                        diacriticMatches++;
                }
            }
            double diacriticSimilarity = diacriticCount > 0 ? (double)diacriticMatches / diacriticCount : 1.0;

            // التشابه الإجمالي (60% للحروف، 40% للتشكيل)
            return letterSimilarity * 0.6 + diacriticSimilarity * 0.4;
        }

        /// <summary>
        /// إيجاد اختلافات التشكيل
        /// </summary>
        private List<DiacriticDifference> FindDiacriticDifferences(string text1, string text2)
        {
            var differences = new List<DiacriticDifference>();

            if (string.IsNullOrEmpty(text1) || string.IsNullOrEmpty(text2))
                return differences;

            int maxLength = Math.Max(text1.Length, text2.Length);

            for (int i = 0; i < maxLength; i++)
            {
                char char1 = i < text1.Length ? text1[i] : '\0';
                char char2 = i < text2.Length ? text2[i] : '\0';

                if (char1 != char2)
                {
                    differences.Add(new DiacriticDifference
                    {
                        Position = i,
                        Character1 = char1,
                        Character2 = char2,
                        Type = ClassifyDifference(char1, char2)
                    });
                }
            }

            return differences;
        }

        /// <summary>
        /// تصنيف نوع الاختلاف
        /// </summary>
        private string ClassifyDifference(char char1, char char2)
        {
            bool isDiacritic1 = IsDiacritic(char1);
            bool isDiacritic2 = IsDiacritic(char2);

            if (isDiacritic1 && isDiacritic2) return "diacritic_change";
            if (isDiacritic1 && !isDiacritic2) return "diacritic_added";
            if (!isDiacritic1 && isDiacritic2) return "diacritic_removed";
            return "letter_change";
        }
    }

    // نماذج البيانات الداعمة
    public class DiacriticPattern
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Sound { get; set; }
        public double Weight { get; set; }
        public string Position { get; set; }
    }

    public class DiacriticRule
    {
        public string Pattern { get; set; }
        public string Description { get; set; }
        public string Impact { get; set; }
        public string GrammaticalFunction { get; set; }
    }

    public class SemanticImpact
    {
        public string BaseWord { get; set; }
        public string Meaning { get; set; }
        public string DiacriticImpact { get; set; }
        public double Confidence { get; set; }
    }

    public class DiacriticAnalysis
    {
        public string OriginalText { get; set; }
        public Dictionary<string, int> DiacriticDistribution { get; set; }
        public List<GrammaticalPattern> GrammaticalPatterns { get; set; }
        public List<SemanticVariation> SemanticVariations { get; set; }
        public PhoneticCharacteristics PhoneticCharacteristics { get; set; }
        public ConfidenceMetrics ConfidenceMetrics { get; set; }
    }

    public class GrammaticalPattern
    {
        public string Text { get; set; }
        public int Position { get; set; }
        public string Rule { get; set; }
        public string GrammaticalFunction { get; set; }
        public string Impact { get; set; }
    }

    public class SemanticVariation
    {
        public string Word { get; set; }
        public string BaseWord { get; set; }
        public string OriginalMeaning { get; set; }
        public string DiacriticImpact { get; set; }
        public double Confidence { get; set; }
        public List<int> Positions { get; set; }
    }

    public class PhoneticCharacteristics
    {
        public double FathaRatio { get; set; }
        public double DammaRatio { get; set; }
        public double KasraRatio { get; set; }
        public double DiacriticDensity { get; set; }
        public double PhoneticComplexity { get; set; }
    }

    public class ConfidenceMetrics
    {
        public double DiacriticConfidence { get; set; }
        public double GrammaticalConfidence { get; set; }
        public double SemanticConfidence { get; set; }
        public double OverallConfidence { get; set; }
    }

    public class DiacriticComparison
    {
        public string Text1 { get; set; }
        public string Text2 { get; set; }
        public double Similarity { get; set; }
        public List<DiacriticDifference> Differences { get; set; }
        public ConfidenceMetrics Confidence1 { get; set; }
        public ConfidenceMetrics Confidence2 { get; set; }
    }

    public class DiacriticDifference
    {
        public int Position { get; set; }
        public char Character1 { get; set; }
        public char Character2 { get; set; }
        public string Type { get; set; }
    }
}