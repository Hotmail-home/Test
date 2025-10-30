using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// محلل الأسئلة الذكي
    /// QuestionAnalyzer - تحليل متقدم للأسئلة وتصنيفها واستخلاص المعلومات
    /// </summary>
    public class QuestionAnalyzer
    {
        private readonly Dictionary<string, QuestionPattern> _questionPatterns;
        private readonly Dictionary<string, QuestionType> _questionTypes;
        private readonly Dictionary<string, IntentCategory> _intentCategories;
        private readonly Dictionary<string, ComplexityLevel> _complexityLevels;

        public QuestionAnalyzer()
        {
            _questionPatterns = InitializeQuestionPatterns();
            _questionTypes = InitializeQuestionTypes();
            _intentCategories = InitializeIntentCategories();
            _complexityLevels = InitializeComplexityLevels();
        }

        /// <summary>
        /// تهيئة أنماط الأسئلة
        /// </summary>
        private Dictionary<string, QuestionPattern> InitializeQuestionPatterns()
        {
            return new Dictionary<string, QuestionPattern>
            {
                {"ما", new QuestionPattern 
                { 
                    Pattern = @"^(ما|ما هو|ما هي|ماذا)",
                    QuestionWord = "ما",
                    Type = "تعريفية",
                    ExpectedAnswer = "تعريف وشرح",
                    Examples = new[] {"ما هو الإسلام؟", "ما هي الصلاة؟", "ماذا يعني الإيمان؟"},
                    Weight = 0.9
                }},
                {"من", new QuestionPattern 
                { 
                    Pattern = @"^(من|من هو|من هي)",
                    QuestionWord = "من",
                    Type = "شخصية",
                    ExpectedAnswer = "اسم شخص أو كيان",
                    Examples = new[] {"من هو النبي محمد؟", "من هي خديجة؟", "من هم الصحابة؟"},
                    Weight = 0.9
                }},
                {"متى", new QuestionPattern 
                { 
                    Pattern = @"^(متى|في أي وقت)",
                    QuestionWord = "متى",
                    Type = "زمانية",
                    ExpectedAnswer = "زمن أو تاريخ",
                    Examples = new[] {"متى فرضت الصلاة؟", "متى حدثت غزوة بدر؟", "متى جاء رمضان؟"},
                    Weight = 0.8
                }},
                {"أين", new QuestionPattern 
                { 
                    Pattern = @"^(أين|في أي مكان)",
                    QuestionWord = "أين",
                    Type = "مكانية",
                    ExpectedAnswer = "مكان أو موقع",
                    Examples = new[] {"أين تقع مكة؟", "أين ولد النبي؟", "أين المسجد الحرام؟"},
                    Weight = 0.8
                }},
                {"لماذا", new QuestionPattern 
                { 
                    Pattern = @"^(لماذا|لأي سبب|لماذا)",
                    QuestionWord = "لماذا",
                    Type = "سببية",
                    ExpectedAnswer = "سبب أو تفسير",
                    Examples = new[] {"لماذا نصوم رمضان؟", "لماذا فرضت الصلاة؟", "لماذا نحج البيت؟"},
                    Weight = 0.95
                }},
                {"كيف", new QuestionPattern 
                { 
                    Pattern = @"^(كيف|بماذا|كيفية)",
                    QuestionWord = "كيف",
                    Type = "إجرائية",
                    ExpectedAnswer = "طريقة أو كيفية",
                    Examples = new[] {"كيف نصلي؟", "كيف نتوضأ؟", "كيف نؤدي الحج؟"},
                    Weight = 0.9
                }},
                {"هل", new QuestionPattern 
                { 
                    Pattern = @"^(هل|هل يمكن|هل يجوز)",
                    QuestionWord = "هل",
                    Type = "نعم/لا",
                    ExpectedAnswer = "نعم أو لا مع التوضيح",
                    Examples = new[] {"هل الصلاة واجبة؟", "هل يجوز الصوم في السفر؟", "هل الحج واجب؟"},
                    Weight = 0.7
                }},
                {"كم", new QuestionPattern 
                { 
                    Pattern = @"^(كم|كم عدد|ما مقدار)",
                    QuestionWord = "كم",
                    Type = "كمية",
                    ExpectedAnswer = "رقم أو مقدار",
                    Examples = new[] {"كم عدد الصلوات؟", "كم ركعة في صلاة الفجر؟", "كم يوم في رمضان؟"},
                    Weight = 0.8
                }},
                {"أي", new QuestionPattern 
                { 
                    Pattern = @"^(أي|أيهما|أيهم)",
                    QuestionWord = "أي",
                    Type = "اختيارية",
                    ExpectedAnswer = "اختيار من متعدد",
                    Examples = new[] {"أي الأعمال أفضل؟", "أي وقت أفضل للدعاء؟", "أي الصلوات أقصر؟"},
                    Weight = 0.75
                }},
                {"هل_الشرطية", new QuestionPattern 
                { 
                    Pattern = @"^(هل لو|إذا ما|لو)",
                    QuestionWord = "هل_شرطية",
                    Type = "افتراضية",
                    ExpectedAnswer = "تحليل افتراضي",
                    Examples = new[] {"لو لم أصلي ماذا يحدث؟", "إذا فاتني العصر ماذا أفعل؟"},
                    Weight = 0.85
                }}
            };
        }

        /// <summary>
        /// تهيئة أنواع الأسئلة
        /// </summary>
        private Dictionary<string, QuestionType> InitializeQuestionTypes()
        {
            return new Dictionary<string, QuestionType>
            {
                {"دينية", new QuestionType 
                { 
                    Name = "دينية",
                    Category = "الدين الإسلامي",
                    Keywords = new[] {"الله", "الإسلام", "القرآن", "الصلاة", "الصوم", "الحج", "الزكاة", "النبي", "الجنة", "النار"},
                    SubTypes = new[] {"عقائدية", "عبادات", "أخلاق", "معاملات", "تاريخية"},
                    Complexity = "متوسط",
                    Weight = 1.0
                }},
                {"علمية", new QuestionType 
                { 
                    Name = "علمية",
                    Category = "العلوم",
                    Keywords = new[] {"علم", "بحث", "تجربة", "نظرية", "قانون", "مادة", "طاقة", "خلية", "ذرة"},
                    SubTypes = new[] {"فيزياء", "كيمياء", "أحياء", "رياضيات", "فلك"},
                    Complexity = "عالي",
                    Weight = 0.9
                }},
                {"تاريخية", new QuestionType 
                { 
                    Name = "تاريخية",
                    Category = "التاريخ",
                    Keywords = new[] {"تاريخ", "سنة", "عام", "قرن", "معركة", "حكم", "دولة", "حضارة", "عصر"},
                    SubTypes = new[] {"إسلامية", "عالمية", "حديثة", "قديمة"},
                    Complexity = "متوسط",
                    Weight = 0.8
                }},
                {"لغوية", new QuestionType 
                { 
                    Name = "لغوية",
                    Category = "اللغة",
                    Keywords = new[] {"لغة", "كلمة", "معنى", "قاعدة", "نحو", "صرف", "بلاغة", "أدب"},
                    SubTypes = new[] {"عربية", "إنجليزية", "نحو", "صرف", "بلاغة"},
                    Complexity = "متوسط",
                    Weight = 0.7
                }},
                {"شخصية", new QuestionType 
                { 
                    Name = "شخصية",
                    Category = "الذات",
                    Keywords = new[] {"أنا", "لي", "نفسي", "حياتي", "مشاعري", "أفكاري", "رأيي"},
                    SubTypes = new[] {"نفسية", "اجتماعية", "مهنية", "عائلية"},
                    Complexity = "منخفض",
                    Weight = 0.6
                }},
                {"عملية", new QuestionType 
                { 
                    Name = "عملية",
                    Category = "الإجراءات",
                    Keywords = new[] {"كيف", "طريقة", "خطوات", "إجراء", "عملية", "تنفيذ", "تطبيق"},
                    SubTypes = new[] {"تعليمية", "إدارية", "تقنية", "يدوية"},
                    Complexity = "منخفض",
                    Weight = 0.7
                }}
            };
        }

        /// <summary>
        /// تهيئة فئات النوايا
        /// </summary>
        private Dictionary<string, IntentCategory> InitializeIntentCategories()
        {
            return new Dictionary<string, IntentCategory>
            {
                {"المعرفة", new IntentCategory 
                { 
                    Name = "المعرفة",
                    Description = "رغبة في الحصول على معلومات",
                    Indicators = new[] {"ما هو", "ما هي", "اشرح", "عرفني", "أريد أن أعرف"},
                    ResponseType = "معلوماتي",
                    Urgency = "عادي"
                }},
                {"المساعدة", new IntentCategory 
                { 
                    Name = "المساعدة",
                    Description = "طلب مساعدة أو دعم",
                    Indicators = new[] {"ساعدني", "كيف يمكنني", "أحتاج مساعدة", "ماذا أفعل"},
                    ResponseType = "إرشادي",
                    Urgency = "مرتفع"
                }},
                {"التحقق", new IntentCategory 
                { 
                    Name = "التحقق",
                    Description = "التأكد من صحة معلومة",
                    Indicators = new[] {"هل صحيح", "هل هذا صحيح", "تأكد", "هل يؤكد"},
                    ResponseType = "تأكيدي",
                    Urgency = "عادي"
                }},
                {"المقارنة", new IntentCategory 
                { 
                    Name = "المقارنة",
                    Description = "مقارنة بين أشياء",
                    Indicators = new[] {"ما الفرق", "قارن بين", "أيهما أفضل", "ما المشابهة"},
                    ResponseType = "مقارن",
                    Urgency = "عادي"
                }},
                {"التقييم", new IntentCategory 
                { 
                    Name = "التقييم",
                    Description = "طلب رأي أو تقييم",
                    Indicators = new[] {"ما رأيك", "هل هذا جيد", "قيم", "احكم"},
                    ResponseType = "تقييمي",
                    Urgency = "منخفض"
                }},
                {"الاستكشاف", new IntentCategory 
                { 
                    Name = "الاستكشاف",
                    Description = "استكشاف إمكانيات",
                    Indicators = new[] {"ماذا لو", "هل يمكن", "هل هناك", "استكشف"},
                    ResponseType = "استكشافي",
                    Urgency = "منخفض"
                }}
            };
        }

        /// <summary>
        /// تهيئة مستويات التعقيد
        /// </summary>
        private Dictionary<string, ComplexityLevel> InitializeComplexityLevels()
        {
            return new Dictionary<string, ComplexityLevel>
            {
                {"بسيط", new ComplexityLevel 
                { 
                    Name = "بسيط",
                    Level = 1,
                    Description = "سؤال مباشر بإجابة واحدة",
                    Characteristics = new[] {"كلمة سؤال واحدة", "موضوع محدد", "إجابة قصيرة"},
                    EstimatedTime = "30 ثانية",
                    RequiredKnowledge = "أساسي"
                }},
                {"متوسط", new ComplexityLevel 
                { 
                    Name = "متوسط",
                    Level = 2,
                    Description = "سؤال يتطلب شرحاً وتفصيلاً",
                    Characteristics = new[] {"كلمة سؤال واحدة", "موضوع متعدد الجوانب", "إجابة متوسطة"},
                    EstimatedTime = "1-2 دقيقة",
                    RequiredKnowledge = "متوسط"
                }},
                {"معقد", new ComplexityLevel 
                { 
                    Name = "معقد",
                    Level = 3,
                    Description = "سؤال يتطلب تحليلاً عميقاً",
                    Characteristics = new[] {"كلمات سؤال متعددة", "موضوع معقد", "إجابة مفصلة"},
                    EstimatedTime = "3-5 دقائق",
                    RequiredKnowledge = "متقدم"
                }},
                {"متقدم", new ComplexityLevel 
                { 
                    Name = "متقدم",
                    Level = 4,
                    Description = "سؤال يتطلب بحثاً وتحليلاً",
                    Characteristics = new[] {"أسئلة مركبة", "موضوع متخصص", "إجابة شاملة"},
                    EstimatedTime = "5+ دقائق",
                    RequiredKnowledge = "خبير"
                }}
            };
        }

        /// <summary>
        /// تحليل السؤال
        /// </summary>
        public QuestionAnalysis AnalyzeQuestion(string question)
        {
            var analysis = new QuestionAnalysis
            {
                OriginalQuestion = question,
                CleanedQuestion = CleanQuestion(question),
                IdentifiedPattern = IdentifyQuestionPattern(question),
                QuestionType = IdentifyQuestionType(question),
                Intent = IdentifyIntent(question),
                Complexity = CalculateComplexity(question),
                KeyEntities = ExtractKeyEntities(question),
                QuestionStructure = AnalyzeQuestionStructure(question),
                ExpectedAnswerFormat = DetermineExpectedAnswerFormat(question),
                ConfidenceScore = 0,
                Recommendations = new List<string>()
            };

            // حساب درجة الثقة
            analysis.ConfidenceScore = CalculateConfidenceScore(analysis);
            
            // إنشاء التوصيات
            analysis.Recommendations = GenerateRecommendations(analysis);

            return analysis;
        }

        /// <summary>
        /// تنظيف السؤال
        /// </summary>
        private string CleanQuestion(string question)
        {
            // إزالة علامات الترقيم الزائدة
            question = Regex.Replace(question, @"[!?]{2,}", "?");
            
            // إزالة المسافات الزائدة
            question = Regex.Replace(question, @"\s+", " ");
            
            // إزالة الحروف الزخرفية
            question = Regex.Replace(question, @"[^\w\s\?\.\!\u0600-\u06FF]", "");
            
            return question.Trim();
        }

        /// <summary>
        /// تحديد نمط السؤال
        /// </summary>
        private QuestionPattern IdentifyQuestionPattern(string question)
        {
            foreach (var pattern in _questionPatterns.Values)
            {
                if (Regex.IsMatch(question, pattern.Pattern, RegexOptions.IgnoreCase))
                {
                    return pattern;
                }
            }

            // نمط افتراضي للأسئلة غير المعروفة
            return new QuestionPattern
            {
                Pattern = @"^(.*)\?$",
                QuestionWord = "غير محدد",
                Type = "عامة",
                ExpectedAnswer = "متنوع",
                Examples = new[] {question},
                Weight = 0.5
            };
        }

        /// <summary>
        /// تحديد نوع السؤال
        /// </summary>
        private QuestionType IdentifyQuestionType(string question)
        {
            var scores = new Dictionary<string, double>();

            foreach (var type in _questionTypes.Values)
            {
                double score = 0;
                foreach (string keyword in type.Keywords)
                {
                    if (question.Contains(keyword))
                    {
                        score += 1.0;
                    }
                }
                scores[type.Name] = score * type.Weight;
            }

            if (scores.Any())
            {
                var bestType = scores.OrderByDescending(kv => kv.Value).First();
                if (bestType.Value > 0)
                {
                    return _questionTypes[bestType.Key];
                }
            }

            // نوع افتراضي
            return new QuestionType
            {
                Name = "عامة",
                Category = "عام",
                Keywords = new string[0],
                SubTypes = new string[0],
                Complexity = "غير محدد",
                Weight = 0.5
            };
        }

        /// <summary>
        /// تحديد نية السؤال
        /// </summary>
        private IntentCategory IdentifyIntent(string question)
        {
            foreach (var intent in _intentCategories.Values)
            {
                foreach (string indicator in intent.Indicators)
                {
                    if (question.Contains(indicator))
                    {
                        return intent;
                    }
                }
            }

            // نية افتراضية
            return _intentCategories["المعرفة"];
        }

        /// <summary>
        /// حساب تعقيد السؤال
        /// </summary>
        private ComplexityLevel CalculateComplexity(string question)
        {
            int wordCount = question.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
            int questionWords = _questionPatterns.Keys.Count(kw => question.Contains(kw));
            bool hasConditional = question.Contains("إذا") || question.Contains("لو") || question.Contains("عندما");
            bool hasComparison = question.Contains("أم") || question.Contains("أو") || question.Contains("بين");
            bool hasMultipleQuestions = question.Split('?').Length > 2;

            int complexityScore = 0;
            
            // عدد الكلمات
            if (wordCount > 15) complexityScore += 2;
            else if (wordCount > 8) complexityScore += 1;
            
            // كلمات السؤال
            if (questionWords > 1) complexityScore += 2;
            else if (questionWords == 1) complexityScore += 1;
            
            // التعابير المعقدة
            if (hasConditional) complexityScore += 2;
            if (hasComparison) complexityScore += 1;
            if (hasMultipleQuestions) complexityScore += 2;

            // تحديد المستوى
            if (complexityScore >= 5) return _complexityLevels["متقدم"];
            if (complexityScore >= 3) return _complexityLevels["معقد"];
            if (complexityScore >= 1) return _complexityLevels["متوسط"];
            return _complexityLevels["بسيط"];
        }

        /// <summary>
        /// استخراج الكيانات الرئيسية
        /// </summary>
        private List<KeyEntity> ExtractKeyEntities(string question)
        {
            var entities = new List<KeyEntity>();

            // كيانات دينية
            var religiousTerms = new[] {"الله", "القرآن", "النبي", "الصلاة", "الصوم", "الحج", "الزكاة", "الجنة", "النار", "الإسلام", "الإيمان"};
            foreach (var term in religiousTerms)
            {
                if (question.Contains(term))
                {
                    entities.Add(new KeyEntity
                    {
                        Text = term,
                        Type = "ديني",
                        Importance = "عالي",
                        Position = question.IndexOf(term)
                    });
                }
            }

            // كيانات زمنية
            var timePattern = new Regex(@"\b(اليوم|غداً|الأمس|رمضان|شعبان|ذو الحجة|صفر|ربيع|جمادى|رجب|شعبان|رمضان|شوال|ذو القعدة|ذو الحجة)\b");
            var timeMatches = timePattern.Matches(question);
            foreach (Match match in timeMatches)
            {
                entities.Add(new KeyEntity
                {
                    Text = match.Value,
                    Type = "زمني",
                    Importance = "متوسط",
                    Position = match.Index
                });
            }

            // كيانات مكانية
            var placePattern = new Regex(@"\b(مكة|المدينة|القدس|مصر|الشام|العراق|الحجاز|نجد|اليمن)\b");
            var placeMatches = placePattern.Matches(question);
            foreach (Match match in placeMatches)
            {
                entities.Add(new KeyEntity
                {
                    Text = match.Value,
                    Type = "مكاني",
                    Importance = "متوسط",
                    Position = match.Index
                });
            }

            // كيانات عددية
            var numberPattern = new Regex(@"\b(\d+|واحد|اثنان|ثلاثة|أربعة|خمسة|ستة|سبعة|ثمانية|تسعة|عشرة)\b");
            var numberMatches = numberPattern.Matches(question);
            foreach (Match match in numberMatches)
            {
                entities.Add(new KeyEntity
                {
                    Text = match.Value,
                    Type = "عددي",
                    Importance = "منخفض",
                    Position = match.Index
                });
            }

            return entities.OrderByDescending(e => e.Position == 0 ? 1000 : e.Position).ToList();
        }

        /// <summary>
        /// تحليل بنية السؤال
        /// </summary>
        private QuestionStructure AnalyzeQuestionStructure(string question)
        {
            var structure = new QuestionStructure
            {
                WordCount = question.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length,
                CharacterCount = question.Length,
                HasQuestionMark = question.Contains("?"),
                HasExclamation = question.Contains("!"),
                QuestionWords = new List<string>(),
                Modifiers = new List<string>(),
                MainSubject = "",
                QuestionDepth = 1
            };

            // استخراج كلمات السؤال
            foreach (var word in _questionPatterns.Keys)
            {
                if (question.Contains(word))
                {
                    structure.QuestionWords.Add(word);
                }
            }

            // استخراج المعدلات
            var modifiers = new[] {"أيضاً", "فقط", "بالتأكيد", "ربما", "قد", "سوف", "س", "لن", "لم"};
            foreach (var modifier in modifiers)
            {
                if (question.Contains(modifier))
                {
                    structure.Modifiers.Add(modifier);
                }
            }

            // تحديد الموضوع الرئيسي (تبسيط)
            var words = question.Split(new[] { ' ', '\t', '?', '!' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length > 1)
            {
                structure.MainSubject = words[words.Length / 2]; // كلمة في المنتصف كموضوع تقديري
            }

            // حساب عمق السؤال
            structure.QuestionDepth = 1 + structure.QuestionWords.Count + structure.Modifiers.Count;

            return structure;
        }

        /// <summary>
        /// تحديد تنسيق الإجابة المتوقع
        /// </summary>
        private AnswerFormat DetermineExpectedAnswerFormat(string question)
        {
            var pattern = IdentifyQuestionPattern(question);
            
            switch (pattern.Type)
            {
                case "نعم/لا":
                    return new AnswerFormat
                    {
                        Type = "ثنائي",
                        ExpectedLength = "قصير",
                        RequiredElements = new[] {"نعم/لا", "توضيح"},
                        Examples = new[] {"نعم، لأن...", "لا، بسبب..."}
                    };
                    
                case "كمية":
                    return new AnswerFormat
                    {
                        Type = "عددي",
                        ExpectedLength = "قصير",
                        RequiredElements = new[] {"رقم", "وحدة"},
                        Examples = new[] {"5 مرات", "30 يوماً", "2.5%"}
                    };
                    
                case "تعريفية":
                    return new AnswerFormat
                    {
                        Type = "شرحي",
                        ExpectedLength = "متوسط",
                        RequiredElements = new[] {"تعريف", "تفصيل", "أمثلة"},
                        Examples = new[] {"هو...", "تعتبر...", "مثال على ذلك..."}
                    };
                    
                case "إجرائية":
                    return new AnswerFormat
                    {
                        Type = "خطوات",
                        ExpectedLength = "متوسط",
                        RequiredElements = new[] {"خطوات", "ترتيب", "طريقة"},
                        Examples = new[] {"أولاً...", "ثانياً...", "أخيراً..."}
                    };
                    
                case "سببية":
                    return new AnswerFormat
                    {
                        Type = "تحليلي",
                        ExpectedLength = "طويل",
                        RequiredElements = new[] {"سبب", "نتيجة", "دليل"},
                        Examples = new[] {"لأن...", "نتيجة لذلك...", "دليل على ذلك..."}
                    };
                    
                default:
                    return new AnswerFormat
                    {
                        Type = "عام",
                        ExpectedLength = "متوسط",
                        RequiredElements = new[] {"إجابة", "توضيح"},
                        Examples = new[] {"...", "حيث أن..."}
                    };
            }
        }

        /// <summary>
        /// حساب درجة الثقة
        /// </summary>
        private double CalculateConfidenceScore(QuestionAnalysis analysis)
        {
            double score = 0;

            // ثقة النمط
            score += analysis.IdentifiedPattern.Weight * 0.3;

            // ثقة النوع
            score += analysis.QuestionType.Weight * 0.2;

            // ثقة الكيانات
            if (analysis.KeyEntities.Any())
            {
                score += 0.2;
            }

            // ثقة البنية
            if (analysis.QuestionStructure.HasQuestionMark)
            {
                score += 0.1;
            }

            // ثقة التعقيد
            score += (4.0 - analysis.Complexity.Level) * 0.05;

            // ثقة النية
            score += 0.15;

            return Math.Min(score, 1.0);
        }

        /// <summary>
        /// إنشاء التوصيات
        /// </summary>
        private List<string> GenerateRecommendations(QuestionAnalysis analysis)
        {
            var recommendations = new List<string>();

            if (analysis.ConfidenceScore < 0.5)
            {
                recommendations.Add("السؤال غير واضح تماماً، يُنصح بإعادة صياغته");
            }

            if (analysis.Complexity.Level >= 3)
            {
                recommendations.Add("السؤال معقد، قد يتطلب إجابة مفصلة");
            }

            if (analysis.QuestionStructure.QuestionWords.Count > 1)
            {
                recommendations.Add("السؤال يحتوي على multiple أسئلة، يُنصح تقسيمه");
            }

            if (!analysis.QuestionStructure.HasQuestionMark)
            {
                recommendations.Add("يُنصح إضافة علامة استفهام في نهاية السؤال");
            }

            if (analysis.KeyEntities.Count == 0)
            {
                recommendations.Add("السؤال عام جداً، يُنصح تحديد الموضوع بشكل أدق");
            }

            if (analysis.Intent.Name == "المساعدة")
            {
                recommendations.Add("هذا سؤال مساعدة، يجب تقديم إجابة عملية وواضحة");
            }

            return recommendations;
        }

        /// <summary>
        /// تحليل مجموعة أسئلة
        /// </summary>
        public BatchQuestionAnalysis AnalyzeBatchQuestions(List<string> questions)
        {
            var batchAnalysis = new BatchQuestionAnalysis
            {
                Questions = questions,
                IndividualAnalyses = new List<QuestionAnalysis>(),
                Summary = new BatchSummary(),
                Recommendations = new List<string>()
            };

            // تحليل كل سؤال
            foreach (var question in questions)
            {
                batchAnalysis.IndividualAnalyses.Add(AnalyzeQuestion(question));
            }

            // إنشاء ملخص
            batchAnalysis.Summary = CreateBatchSummary(batchAnalysis.IndividualAnalyses);
            
            // إنشاء توصيات للمجموعة
            batchAnalysis.Recommendations = GenerateBatchRecommendations(batchAnalysis.IndividualAnalyses);

            return batchAnalysis;
        }

        /// <summary>
        /// إنشاء ملخص المجموعة
        /// </summary>
        private BatchSummary CreateBatchSummary(List<QuestionAnalysis> analyses)
        {
            var summary = new BatchSummary
            {
                TotalQuestions = analyses.Count,
                AverageComplexity = analyses.Average(a => a.Complexity.Level),
                MostCommonType = analyses.GroupBy(a => a.QuestionType.Name)
                                        .OrderByDescending(g => g.Count())
                                        .First().Key,
                MostCommonIntent = analyses.GroupBy(a => a.Intent.Name)
                                         .OrderByDescending(g => g.Count())
                                         .First().Key,
                AverageConfidence = analyses.Average(a => a.ConfidenceScore),
                QuestionTypes = analyses.GroupBy(a => a.QuestionType.Name)
                                      .ToDictionary(g => g.Key, g => g.Count()),
                ComplexityDistribution = analyses.GroupBy(a => a.Complexity.Name)
                                               .ToDictionary(g => g.Key, g => g.Count())
            };

            return summary;
        }

        /// <summary>
        /// إنشاء توصيات للمجموعة
        /// </summary>
        private List<string> GenerateBatchRecommendations(List<QuestionAnalysis> analyses)
        {
            var recommendations = new List<string>();

            var lowConfidenceQuestions = analyses.Where(a => a.ConfidenceScore < 0.5).ToList();
            if (lowConfidenceQuestions.Any())
            {
                recommendations.Add($"يوجد {lowConfidenceQuestions.Count} أسئلة تحتاج إلى إعادة صياغة");
            }

            var complexQuestions = analyses.Where(a => a.Complexity.Level >= 3).ToList();
            if (complexQuestions.Any())
            {
                recommendations.Add($"يوجد {complexQuestions.Count} أسئلة معقدة تتطلب إجابات مفصلة");
            }

            var helpQuestions = analyses.Where(a => a.Intent.Name == "المساعدة").ToList();
            if (helpQuestions.Any())
            {
                recommendations.Add($"يوجد {helpQuestions.Count} أسئلة مساعدة تحتاج إلى إجابات عملية");
            }

            return recommendations;
        }

        /// <summary>
        /// الحصول على تصنيف السؤال السريع
        /// </summary>
        public QuickQuestionClassification QuickClassify(string question)
        {
            var pattern = IdentifyQuestionPattern(question);
            var type = IdentifyQuestionType(question);
            var complexity = CalculateComplexity(question);

            return new QuickQuestionClassification
            {
                Question = question,
                Pattern = pattern.Type,
                Type = type.Name,
                Complexity = complexity.Name,
                IsClear = question.Contains("?"),
                EstimatedDifficulty = complexity.Level
            };
        }
    }

    // نماذج البيانات الداعمة
    public class QuestionPattern
    {
        public string Pattern { get; set; }
        public string QuestionWord { get; set; }
        public string Type { get; set; }
        public string ExpectedAnswer { get; set; }
        public string[] Examples { get; set; }
        public double Weight { get; set; }
    }

    public class QuestionType
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public string[] Keywords { get; set; }
        public string[] SubTypes { get; set; }
        public string Complexity { get; set; }
        public double Weight { get; set; }
    }

    public class IntentCategory
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string[] Indicators { get; set; }
        public string ResponseType { get; set; }
        public string Urgency { get; set; }
    }

    public class ComplexityLevel
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public string Description { get; set; }
        public string[] Characteristics { get; set; }
        public string EstimatedTime { get; set; }
        public string RequiredKnowledge { get; set; }
    }

    public class QuestionAnalysis
    {
        public string OriginalQuestion { get; set; }
        public string CleanedQuestion { get; set; }
        public QuestionPattern IdentifiedPattern { get; set; }
        public QuestionType QuestionType { get; set; }
        public IntentCategory Intent { get; set; }
        public ComplexityLevel Complexity { get; set; }
        public List<KeyEntity> KeyEntities { get; set; }
        public QuestionStructure QuestionStructure { get; set; }
        public AnswerFormat ExpectedAnswerFormat { get; set; }
        public double ConfidenceScore { get; set; }
        public List<string> Recommendations { get; set; }
    }

    public class KeyEntity
    {
        public string Text { get; set; }
        public string Type { get; set; }
        public string Importance { get; set; }
        public int Position { get; set; }
    }

    public class QuestionStructure
    {
        public int WordCount { get; set; }
        public int CharacterCount { get; set; }
        public bool HasQuestionMark { get; set; }
        public bool HasExclamation { get; set; }
        public List<string> QuestionWords { get; set; }
        public List<string> Modifiers { get; set; }
        public string MainSubject { get; set; }
        public int QuestionDepth { get; set; }
    }

    public class AnswerFormat
    {
        public string Type { get; set; }
        public string ExpectedLength { get; set; }
        public string[] RequiredElements { get; set; }
        public string[] Examples { get; set; }
    }

    public class BatchQuestionAnalysis
    {
        public List<string> Questions { get; set; }
        public List<QuestionAnalysis> IndividualAnalyses { get; set; }
        public BatchSummary Summary { get; set; }
        public List<string> Recommendations { get; set; }
    }

    public class BatchSummary
    {
        public int TotalQuestions { get; set; }
        public double AverageComplexity { get; set; }
        public string MostCommonType { get; set; }
        public string MostCommonIntent { get; set; }
        public double AverageConfidence { get; set; }
        public Dictionary<string, int> QuestionTypes { get; set; }
        public Dictionary<string, int> ComplexityDistribution { get; set; }
    }

    public class QuickQuestionClassification
    {
        public string Question { get; set; }
        public string Pattern { get; set; }
        public string Type { get; set; }
        public string Complexity { get; set; }
        public bool IsClear { get; set; }
        public int EstimatedDifficulty { get; set; }
    }
}