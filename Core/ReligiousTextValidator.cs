using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// مدقق النصوص الدينية
    /// ReligiousTextValidator - التحقق من صحة النصوص الدينية وتحليلها
    /// </summary>
    public class ReligiousTextValidator
    {
        private readonly Dictionary<string, QuranicVerse> _quranicVersesDatabase;
        private readonly Dictionary<string, HadithInfo> _hadithDatabase;
        private readonly Dictionary<string, IslamicTerm> _islamicTerms;
        private readonly Dictionary<string, ValidationRule> _validationRules;

        public ReligiousTextValidator()
        {
            _quranicVersesDatabase = InitializeQuranicDatabase();
            _hadithDatabase = InitializeHadithDatabase();
            _islamicTerms = InitializeIslamicTerms();
            _validationRules = InitializeValidationRules();
        }

        /// <summary>
        /// تهيئة قاعدة بيانات الآيات القرآنية
        /// </summary>
        private Dictionary<string, QuranicVerse> InitializeQuranicDatabase()
        {
            return new Dictionary<string, QuranicVerse>
            {
                {"بِسْمِ اللَّهِ الرَّحْمَنِ الرَّحِيمِ", new QuranicVerse 
                { 
                    Surah = 1, 
                    Ayah = 1, 
                    Text = "بِسْمِ اللَّهِ الرَّحْمَنِ الرَّحِيمِ",
                    Type = "Basmala",
                    Authenticity = 1.0
                }},
                {"الْحَمْدُ لِلَّهِ رَبِّ الْعَالَمِينَ", new QuranicVerse 
                { 
                    Surah = 1, 
                    Ayah = 2, 
                    Text = "الْحَمْدُ لِلَّهِ رَبِّ الْعَالَمِينَ",
                    Type = "Hamd",
                    Authenticity = 1.0
                }},
                {"الرَّحْمَنِ الرَّحِيمِ", new QuranicVerse 
                { 
                    Surah = 1, 
                    Ayah = 3, 
                    Text = "الرَّحْمَنِ الرَّحِيمِ",
                    Type = "Sifat",
                    Authenticity = 1.0
                }},
                {"مَالِكِ يَوْمِ الدِّينِ", new QuranicVerse 
                { 
                    Surah = 1, 
                    Ayah = 4, 
                    Text = "مَالِكِ يَوْمِ الدِّينِ",
                    Type = "Maliki",
                    Authenticity = 1.0
                }},
                {"إِيَّاكَ نَعْبُدُ وَإِيَّاكَ نَسْتَعِينُ", new QuranicVerse 
                { 
                    Surah = 1, 
                    Ayah = 5, 
                    Text = "إِيَّاكَ نَعْبُدُ وَإِيَّاكَ نَسْتَعِينُ",
                    Type = "Ibadah",
                    Authenticity = 1.0
                }},
                {"قُلْ هُوَ اللَّهُ أَحَدٌ", new QuranicVerse 
                { 
                    Surah = 112, 
                    Ayah = 1, 
                    Text = "قُلْ هُوَ اللَّهُ أَحَدٌ",
                    Type = "Tawhid",
                    Authenticity = 1.0
                }},
                {"اللَّهُ الصَّمَدُ", new QuranicVerse 
                { 
                    Surah = 112, 
                    Ayah = 2, 
                    Text = "اللَّهُ الصَّمَدُ",
                    Type = "Samad",
                    Authenticity = 1.0
                }},
                {"لَمْ يَلِدْ وَلَمْ يُولَدْ", new QuranicVerse 
                { 
                    Surah = 112, 
                    Ayah = 3, 
                    Text = "لَمْ يَلِدْ وَلَمْ يُولَدْ",
                    Type = "Tawhid",
                    Authenticity = 1.0
                }},
                {"وَلَمْ يَكُن لَّهُ كُفُوًا أَحَدٌ", new QuranicVerse 
                { 
                    Surah = 112, 
                    Ayah = 4, 
                    Text = "وَلَمْ يَكُن لَّهُ كُفُوًا أَحَدٌ",
                    Type = "Tawhid",
                    Authenticity = 1.0
                }}
            };
        }

        /// <summary>
        /// تهيئة قاعدة بيانات الأحاديث
        /// </summary>
        private Dictionary<string, HadithInfo> InitializeHadithDatabase()
        {
            return new Dictionary<string, HadithInfo>
            {
                {"إِنَّمَا الْأَعْمَالُ بِالنِّيَّاتِ", new HadithInfo 
                { 
                    Text = "إِنَّمَا الْأَعْمَالُ بِالنِّيَّاتِ",
                    Narrator = "عمر بن الخطاب",
                    Source = "صحيح البخاري",
                    Authenticity = "صحيح",
                    Confidence = 1.0
                }},
                {"مَنْ عَمِلَ عَمَلًا لَيْسَ عَلَيْهِ أَمْرُنَا فَهُوَ رَدٌّ", new HadithInfo 
                { 
                    Text = "مَنْ عَمِلَ عَمَلًا لَيْسَ عَلَيْهِ أَمْرُنَا فَهُوَ رَدٌّ",
                    Narrator = "عائشة أم المؤمنين",
                    Source = "صحيح مسلم",
                    Authenticity = "صحيح",
                    Confidence = 1.0
                }},
                {"الْحَلَالُ بَيِّنٌ وَالْحَرَامُ بَيِّنٌ", new HadithInfo 
                { 
                    Text = "الْحَلَالُ بَيِّنٌ وَالْحَرَامُ بَيِّنٌ",
                    Narrator = "النعمان بن بشير",
                    Source = "صحيح مسلم",
                    Authenticity = "صحيح",
                    Confidence = 1.0
                }}
            };
        }

        /// <summary>
        /// تهيئة المصطلحات الإسلامية
        /// </summary>
        private Dictionary<string, IslamicTerm> InitializeIslamicTerms()
        {
            return new Dictionary<string, IslamicTerm>
            {
                {"الله", new IslamicTerm 
                { 
                    Term = "الله",
                    Category = "الأسماء الحسنى",
                    Meaning = "الذات الإلهية المستحقة للعبادة",
                    Importance = "عالي جداً"
                }},
                {"الإسلام", new IslamicTerm 
                { 
                    Term = "الإسلام",
                    Category = "الديانات",
                    Meaning = "الاستسلام لله والخضوع له",
                    Importance = "عالي"
                }},
                {"الإيمان", new IslamicTerm 
                { 
                    Term = "الإيمان",
                    Category = "أركان الدين",
                    Meaning = "التصديق القلبي والاقرار باللسان",
                    Importance = "عالي"
                }},
                {"الإحسان", new IslamicTerm 
                { 
                    Term = "الإحسان",
                    Category = "أركان الدين",
                    Meaning = "أن تعبد الله كأنك تراه",
                    Importance = "عالي"
                }},
                {"الصلاة", new IslamicTerm 
                { 
                    Term = "الصلاة",
                    Category = "العبادات",
                    Meaning = "العلاقة بين العبد وربه",
                    Importance = "عالي جداً"
                }},
                {"الزكاة", new IslamicTerm 
                { 
                    Term = "الزكاة",
                    Category = "العبادات",
                    Meaning = "تطهير المال بحق الله فيه",
                    Importance = "عالي"
                }},
                {"صوم", new IslamicTerm 
                { 
                    Term = "صوم",
                    Category = "العبادات",
                    Meaning = "الإمساك عن المفطرات من طلوع الفجر",
                    Importance = "عالي"
                }},
                {"حج", new IslamicTerm 
                { 
                    Term = "حج",
                    Category = "العبادات",
                    Meaning = "زيارة البيت الحرام لأداء المناسك",
                    Importance = "عالي"
                }}
            };
        }

        /// <summary>
        /// تهيئة قواعد التحقق
        /// </summary>
        private Dictionary<string, ValidationRule> InitializeValidationRules()
        {
            return new Dictionary<string, ValidationRule>
            {
                {"quranic_integrity", new ValidationRule 
                { 
                    Name = "سلامة النص القرآني",
                    Description = "التحقق من عدم التحريف في النص القرآني",
                    Pattern = @"^[\u0600-\u06FF\s\.\,\:\;\-\!\?\''\(\)\[\]\""]+$",
                    Weight = 1.0
                }},
                {"divine_names", new ValidationRule 
                { 
                    Name = "الأسماء الإلهية",
                    Description = "التحقق من احترام الأسماء الإلهية",
                    Pattern = @"(الله|الرحمن|الرحيم|الملك|القدوس|السلام|المؤمن|المهيمن|العزيز|الجبار|المتكبر)",
                    Weight = 0.9
                }},
                {"prophet_names", new ValidationRule 
                { 
                    Name = "أسماء الأنبياء",
                    Description = "التحقق من احترام أسماء الأنبياء",
                    Pattern = @"(محمد|إبراهيم|موسى|عيسى|نوح|آدم|يوسف|إسماعيل|يعقوب|داود|سليمان)",
                    Weight = 0.8
                }},
                {"islamic_concepts", new ValidationRule 
                { 
                    Name = "المفاهيم الإسلامية",
                    Description = "التحقق من المفاهيم الإسلامية الأساسية",
                    Pattern = @"(الإسلام|الإيمان|الإحسان|الصلاة|الزكاة|الصوم|الحج|القرآن|السنة)",
                    Weight = 0.7
                }}
            };
        }

        /// <summary>
        /// التحقق من النص الديني
        /// </summary>
        public ReligiousTextValidation ValidateReligiousText(string text)
        {
            var validation = new ReligiousTextValidation
            {
                OriginalText = text,
                ValidationResults = new List<ValidationResult>(),
                IdentifiedTexts = new List<IdentifiedText>(),
                AuthenticityScore = 0,
                ComplianceScore = 0,
                Recommendations = new List<string>()
            };

            // تحديد نوع النص
            validation.IdentifiedTexts = IdentifyTextType(text);
            
            // التحقق من القواعد
            validation.ValidationResults = ApplyValidationRules(text);
            
            // حساب درجة الأصالة
            validation.AuthenticityScore = CalculateAuthenticityScore(text, validation.IdentifiedTexts);
            
            // حساب درجة التوافق
            validation.ComplianceScore = CalculateComplianceScore(validation.ValidationResults);
            
            // إنشاء التوصيات
            validation.Recommendations = GenerateRecommendations(validation);

            return validation;
        }

        /// <summary>
        /// تحديد نوع النص
        /// </summary>
        private List<IdentifiedText> IdentifyTextType(string text)
        {
            var identifiedTexts = new List<IdentifiedText>();

            // البحث في الآيات القرآنية
            foreach (var verse in _quranicVersesDatabase)
            {
                if (text.Contains(verse.Key) || IsSimilarText(text, verse.Key))
                {
                    identifiedTexts.Add(new IdentifiedText
                    {
                        Type = "قرآني",
                        Reference = $"سورة {verse.Value.Surah}، آية {verse.Value.Ayah}",
                        Confidence = CalculateSimilarity(text, verse.Key),
                        MatchedText = verse.Key,
                        OriginalSource = verse.Value
                    });
                }
            }

            // البحث في الأحاديث
            foreach (var hadith in _hadithDatabase)
            {
                if (text.Contains(hadith.Key) || IsSimilarText(text, hadith.Key))
                {
                    identifiedTexts.Add(new IdentifiedText
                    {
                        Type = "حديث نبوي",
                        Reference = $"رواه {hadith.Value.Narrator} من {hadith.Value.Source}",
                        Confidence = CalculateSimilarity(text, hadith.Key),
                        MatchedText = hadith.Key,
                        OriginalSource = hadith.Value
                    });
                }
            }

            // البحث في المصطلحات الإسلامية
            foreach (var term in _islamicTerms)
            {
                if (text.Contains(term.Key))
                {
                    identifiedTexts.Add(new IdentifiedText
                    {
                        Type = "مصطلح إسلامي",
                        Reference = term.Value.Category,
                        Confidence = 0.8,
                        MatchedText = term.Key,
                        OriginalSource = term.Value
                    });
                }
            }

            return identifiedTexts;
        }

        /// <summary>
        /// تطبيق قواعد التحقق
        /// </summary>
        private List<ValidationResult> ApplyValidationRules(string text)
        {
            var results = new List<ValidationResult>();

            foreach (var rule in _validationRules)
            {
                var result = new ValidationResult
                {
                    RuleName = rule.Value.Name,
                    Description = rule.Value.Description,
                    Passed = false,
                    Score = 0,
                    Details = new List<string>()
                };

                // تطبيق القاعدة
                var matches = Regex.Matches(text, rule.Value.Pattern);
                result.Passed = matches.Count > 0;
                result.Score = result.Passed ? rule.Value.Weight : 0;
                result.Details.Add($"تم العثور على {matches.Count} تطابق");

                results.Add(result);
            }

            return results;
        }

        /// <summary>
        /// حساب درجة الأصالة
        /// </summary>
        private double CalculateAuthenticityScore(string text, List<IdentifiedText> identifiedTexts)
        {
            if (identifiedTexts.Count == 0) return 0.1;

            double totalScore = 0;
            foreach (var identified in identifiedTexts)
            {
                if (identified.OriginalSource is QuranicVerse quranicVerse)
                {
                    totalScore += quranicVerse.Authenticity * identified.Confidence;
                }
                else if (identified.OriginalSource is HadithInfo hadithInfo)
                {
                    totalScore += hadithInfo.Confidence * identified.Confidence;
                }
                else
                {
                    totalScore += 0.8 * identified.Confidence;
                }
            }

            return Math.Min(totalScore / identifiedTexts.Count, 1.0);
        }

        /// <summary>
        /// حساب درجة التوافق
        /// </summary>
        private double CalculateComplianceScore(List<ValidationResult> results)
        {
            if (results.Count == 0) return 0;

            double totalScore = results.Sum(r => r.Score);
            return totalScore / results.Count;
        }

        /// <summary>
        /// إنشاء التوصيات
        /// </summary>
        private List<string> GenerateRecommendations(ReligiousTextValidation validation)
        {
            var recommendations = new List<string>();

            if (validation.AuthenticityScore < 0.5)
            {
                recommendations.Add("يُنصح بالتحقق من مصدر النص والتأكد من أصالته");
            }

            if (validation.ComplianceScore < 0.7)
            {
                recommendations.Add("يُنصح بمراجعة النص للتأكد من توافقه مع القواعد الإسلامية");
            }

            var failedRules = validation.ValidationResults.Where(r => !r.Passed).ToList();
            if (failedRules.Any())
            {
                recommendations.Add($"يُنصح بالاهتمام بالقواعد التالية: {string.Join(", ", failedRules.Select(r => r.RuleName))}");
            }

            if (validation.IdentifiedTexts.Count == 0)
            {
                recommendations.Add("لم يتم التعرف على النص، يُنصح بالتحقق من صحة الكتابة والتشكيل");
            }

            return recommendations;
        }

        /// <summary>
        /// التحقق من تشابه النصوص
        /// </summary>
        private bool IsSimilarText(string text1, string text2)
        {
            return CalculateSimilarity(text1, text2) > 0.8;
        }

        /// <summary>
        /// حساب تشابه النصوص
        /// </summary>
        private double CalculateSimilarity(string text1, string text2)
        {
            // إزالة التشكيل للمقارنة
            string cleanText1 = RemoveDiacritics(text1).Trim();
            string cleanText2 = RemoveDiacritics(text2).Trim();

            if (cleanText1 == cleanText2) return 1.0;
            if (string.IsNullOrEmpty(cleanText1) || string.IsNullOrEmpty(cleanText2)) return 0.0;

            // حساب مسافة ليفنشتاين
            int distance = LevenshteinDistance(cleanText1, cleanText2);
            int maxLength = Math.Max(cleanText1.Length, cleanText2.Length);
            
            return 1.0 - (double)distance / maxLength;
        }

        /// <summary>
        /// حساب مسافة ليفنشتاين
        /// </summary>
        private int LevenshteinDistance(string s1, string s2)
        {
            int[,] matrix = new int[s1.Length + 1, s2.Length + 1];

            for (int i = 0; i <= s1.Length; i++)
                matrix[i, 0] = i;

            for (int j = 0; j <= s2.Length; j++)
                matrix[0, j] = j;

            for (int i = 1; i <= s1.Length; i++)
            {
                for (int j = 1; j <= s2.Length; j++)
                {
                    int cost = s1[i - 1] == s2[j - 1] ? 0 : 1;
                    matrix[i, j] = Math.Min(
                        Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                        matrix[i - 1, j - 1] + cost);
                }
            }

            return matrix[s1.Length, s2.Length];
        }

        /// <summary>
        /// إزالة التشكيل
        /// </summary>
        private string RemoveDiacritics(string text)
        {
            var diacritics = new[] { 'َ', 'ُ', 'ِ', 'ْ', 'ً', 'ٌ', 'ٍ', 'ّ', 'ـ' };
            foreach (char diacritic in diacritics)
            {
                text = text.Replace(diacritic.ToString(), "");
            }
            return text;
        }

        /// <summary>
        /// التحقق من النص القرآني
        /// </summary>
        public QuranicValidation ValidateQuranicText(string text)
        {
            var validation = new QuranicValidation
            {
                OriginalText = text,
                IsQuranic = false,
                MatchedVerses = new List<QuranicVerseMatch>(),
                IntegrityScore = 0,
                Corrections = new List<string>()
            };

            // البحث عن مطابقات في القرآن
            foreach (var verse in _quranicVersesDatabase)
            {
                double similarity = CalculateSimilarity(text, verse.Key);
                if (similarity > 0.7)
                {
                    validation.MatchedVerses.Add(new QuranicVerseMatch
                    {
                        Verse = verse.Value,
                        Similarity = similarity,
                        Differences = FindDifferences(text, verse.Key)
                    });
                }
            }

            validation.IsQuranic = validation.MatchedVerses.Any();
            validation.IntegrityScore = validation.MatchedVerses.Any() ? 
                validation.MatchedVerses.Max(v => v.Similarity) : 0;

            // إنشاء التصويبات
            if (validation.MatchedVerses.Any())
            {
                var bestMatch = validation.MatchedVerses.OrderByDescending(v => v.Similarity).First();
                if (bestMatch.Similarity < 1.0)
                {
                    validation.Corrections.Add($"النص الصحيح: {bestMatch.Verse.Text}");
                }
            }

            return validation;
        }

        /// <summary>
        /// إيجاد الاختلافات بين نصين
        /// </summary>
        private List<string> FindDifferences(string text1, string text2)
        {
            var differences = new List<string>();
            string clean1 = RemoveDiacritics(text1);
            string clean2 = RemoveDiacritics(text2);

            if (clean1 != clean2)
            {
                differences.Add("اختلاف في النص بدون تشكيل");
            }

            // يمكن إضافة المزيد من فحوصات الاختلاف هنا
            return differences;
        }

        /// <summary>
        /// الحصول على معلومات النص الديني
        /// </summary>
        public ReligiousTextInfo GetReligiousTextInfo(string text)
        {
            var info = new ReligiousTextInfo
            {
                QueryText = text,
                FoundTexts = new List<FoundText>(),
                Summary = ""
            };

            // البحث في جميع المصادر
            foreach (var verse in _quranicVersesDatabase)
            {
                if (text.Contains(verse.Key))
                {
                    info.FoundTexts.Add(new FoundText
                    {
                        Type = "قرآني",
                        Text = verse.Key,
                        Source = $"سورة {verse.Value.Surah}، آية {verse.Value.Ayah}",
                        Authenticity = "مقدس"
                    });
                }
            }

            foreach (var hadith in _hadithDatabase)
            {
                if (text.Contains(hadith.Key))
                {
                    info.FoundTexts.Add(new FoundText
                    {
                        Type = "حديث نبوي",
                        Text = hadith.Key,
                        Source = $"{hadith.Value.Source}",
                        Authenticity = hadith.Value.Authenticity
                    });
                }
            }

            // إنشاء ملخص
            if (info.FoundTexts.Any())
            {
                info.Summary = $"تم العثور على {info.FoundTexts.Count} نصوص دينية مطابقة";
            }
            else
            {
                info.Summary = "لم يتم العثور على نصوص دينية مطابقة";
            }

            return info;
        }
    }

    // نماذج البيانات الداعمة
    public class QuranicVerse
    {
        public int Surah { get; set; }
        public int Ayah { get; set; }
        public string Text { get; set; }
        public string Type { get; set; }
        public double Authenticity { get; set; }
    }

    public class HadithInfo
    {
        public string Text { get; set; }
        public string Narrator { get; set; }
        public string Source { get; set; }
        public string Authenticity { get; set; }
        public double Confidence { get; set; }
    }

    public class IslamicTerm
    {
        public string Term { get; set; }
        public string Category { get; set; }
        public string Meaning { get; set; }
        public string Importance { get; set; }
    }

    public class ValidationRule
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Pattern { get; set; }
        public double Weight { get; set; }
    }

    public class ReligiousTextValidation
    {
        public string OriginalText { get; set; }
        public List<ValidationResult> ValidationResults { get; set; }
        public List<IdentifiedText> IdentifiedTexts { get; set; }
        public double AuthenticityScore { get; set; }
        public double ComplianceScore { get; set; }
        public List<string> Recommendations { get; set; }
    }

    public class ValidationResult
    {
        public string RuleName { get; set; }
        public string Description { get; set; }
        public bool Passed { get; set; }
        public double Score { get; set; }
        public List<string> Details { get; set; }
    }

    public class IdentifiedText
    {
        public string Type { get; set; }
        public string Reference { get; set; }
        public double Confidence { get; set; }
        public string MatchedText { get; set; }
        public object OriginalSource { get; set; }
    }

    public class QuranicValidation
    {
        public string OriginalText { get; set; }
        public bool IsQuranic { get; set; }
        public List<QuranicVerseMatch> MatchedVerses { get; set; }
        public double IntegrityScore { get; set; }
        public List<string> Corrections { get; set; }
    }

    public class QuranicVerseMatch
    {
        public QuranicVerse Verse { get; set; }
        public double Similarity { get; set; }
        public List<string> Differences { get; set; }
    }

    public class ReligiousTextInfo
    {
        public string QueryText { get; set; }
        public List<FoundText> FoundTexts { get; set; }
        public string Summary { get; set; }
    }

    public class FoundText
    {
        public string Type { get; set; }
        public string Text { get; set; }
        public string Source { get; set; }
        public string Authenticity { get; set; }
    }
}