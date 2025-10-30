using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// مخطط المفاهيم الإسلامية
    /// IslamicConceptsMapper - رطط وتحليل المفاهيم الإسلامية في النصوص
    /// </summary>
    public class IslamicConceptsMapper
    {
        private readonly Dictionary<string, IslamicConcept> _islamicConcepts;
        private readonly Dictionary<string, ConceptRelation> _conceptRelations;
        private readonly Dictionary<string, ConceptCategory> _conceptCategories;
        private readonly Dictionary<string, SemanticField> _semanticFields;

        public IslamicConceptsMapper()
        {
            _islamicConcepts = InitializeIslamicConcepts();
            _conceptRelations = InitializeConceptRelations();
            _conceptCategories = InitializeConceptCategories();
            _semanticFields = InitializeSemanticFields();
        }

        /// <summary>
        /// تهيئة المفاهيم الإسلامية
        /// </summary>
        private Dictionary<string, IslamicConcept> InitializeIslamicConcepts()
        {
            return new Dictionary<string, IslamicConcept>
            {
                // التوحيد
                {"الله", new IslamicConcept 
                { 
                    Name = "الله",
                    Category = "التوحيد",
                    Level = "أساسي",
                    Definition = "الخالق العظيم المستحق للعبادة وحده",
                    Attributes = new List<string> {"الخالق", "الرازق", "الرحمن", "الرحيم", "الملك"},
                    Antonyms = new List<string> {"الشرك", "الكفر"},
                    RelatedConcepts = new List<string> {"الإيمان", "العبادة", "التوكل"},
                    Weight = 1.0
                }},
                {"التوحيد", new IslamicConcept 
                { 
                    Name = "التوحيد",
                    Category = "العقيدة",
                    Level = "أساسي",
                    Definition = "إفراد الله بالعبادة والربوبية والأسماء والصفات",
                    Attributes = new List<string> {"الإخلاص", "الإفراد", "الاخلاص"},
                    Antonyms = new List<string> {"الشرك", "الإلحاد"},
                    RelatedConcepts = new List<string> {"الله", "الإيمان", "العبادة"},
                    Weight = 1.0
                }},
                {"الشرك", new IslamicConcept 
                { 
                    Name = "الشرك",
                    Category = "العقيدة",
                    Level = "تحذير",
                    Definition = "جعل شريك لله في ربوبيته أو ألوهيته أو أسمائه وصفاته",
                    Attributes = new List<string> {"الكفر", "الظلم", "الذنب العظيم"},
                    Antonyms = new List<string> {"التوحيد", "الإخلاص", "الإيمان"},
                    RelatedConcepts = new List<string> {"الكفر", "النفاق", "الذنوب"},
                    Weight = 0.9
                }},

                // العبادات
                {"الصلاة", new IslamicConcept 
                { 
                    Name = "الصلاة",
                    Category = "العبادات",
                    Level = "ركن",
                    Definition = "العلاقة المباشرة بين العبد وربه",
                    Attributes = new List<string> {"عماد الدين", "الميقات", "الخشوع", "الخشوع"},
                    Antonyms = new List<string> {"الترك", "الإهمال", "الكسل"},
                    RelatedConcepts = new List<string> {"الوضوء", "القبلة", "المسجد", "الدعاء"},
                    Weight = 0.95
                }},
                {"الزكاة", new IslamicConcept 
                { 
                    Name = "الزكاة",
                    Category = "العبادات",
                    Level = "ركن",
                    Definition = "حق معلوم في المال يدفعه المالك للمستحقين",
                    Attributes = new List<string> {"تطهير", "نماء", "بركة", "إحسان"},
                    Antonyms = new List<string> {"البخل", "الشح", "المنع"},
                    RelatedConcepts = new List<string> {"المال", "الفقراء", "الإحسان", "الصدقة"},
                    Weight = 0.9
                }},
                {"الصوم", new IslamicConcept 
                { 
                    Name = "الصوم",
                    Category = "العبادات",
                    Level = "ركن",
                    Definition = "الإمساك عن المفطرات من طلوع الفجر إلى غروب الشمس",
                    Attributes = new List<string> {"الصبر", "الإمساك", "التعبد", "التقوى"},
                    Antonyms = new List<string> {"الفطر", "الأكل", "الشرب"},
                    RelatedConcepts = new List<string> {"رمضان", "الإفطار", "السحور", "التهجد"},
                    Weight = 0.9
                }},
                {"الحج", new IslamicConcept 
                { 
                    Name = "الحج",
                    Category = "العبادات",
                    Level = "ركن",
                    Definition = "زيارة البيت الحرام لأداء المناسك",
                    Attributes = new List<string> {"البيت الحرام", "المناسك", "الإحرام", "الوقوف"},
                    Antonyms = new List<string> {"التخلف", "الإهمال"},
                    RelatedConcepts = new List<string> {"مكة", "المنى", "عرفة", "الإحرام"},
                    Weight = 0.9
                }},

                // الأخلاق
                {"الإحسان", new IslamicConcept 
                { 
                    Name = "الإحسان",
                    Category = "الأخلاق",
                    Level = "مقام",
                    Definition = "أن تعبد الله كأنك تراه",
                    Attributes = new List<string> {"الإتقان", "الجودة", "الخير", "العطاء"},
                    Antonyms = new List<string> {"الإساءة", "التفريط", "الإهمال"},
                    RelatedConcepts = new List<string> {"الإيمان", "الإسلام", "المراقبة", "التقوى"},
                    Weight = 0.95
                }},
                {"الصدق", new IslamicConcept 
                { 
                    Name = "الصدق",
                    Category = "الأخلاق",
                    Level = "فضيلة",
                    Definition = "مطابقة القول للواقع",
                    Attributes = new List<string> {"الأمانة", "الوفاء", "الوضوح", "الثقة"},
                    Antonyms = new List<string> {"الكذب", "النفاق", "الخداع"},
                    RelatedConcepts = new List<string> {"الأمانة", "الوفاء", "الثقة", "البر"},
                    Weight = 0.85
                }},
                {"الأمانة", new IslamicConcept 
                { 
                    Name = "الأمانة",
                    Category = "الأخلاق",
                    Level = "فضيلة",
                    Definition = "حفظ الحقوق وأداء الواجبات",
                    Attributes = new List<string> {"الوفاء", "الذمة", "الحفظ", "الأداء"},
                    Antonyms = new List<string> {"الخيانة", "الغدر", "التفريط"},
                    RelatedConcepts = new List<string> {"الصدق", "الوفاء", "الذمة", "المسؤولية"},
                    Weight = 0.85
                }},

                // المعاملات
                {"البيع", new IslamicConcept 
                { 
                    Name = "البيع",
                    Category = "المعاملات",
                    Level = "عقد",
                    Definition = "مبادلة مال بمال",
                    Attributes = new List<string> {"التراضي", "العقد", "المبادلة", "الملكية"},
                    Antonyms = new List<string> {"الربا", "الغش", "الاحتكار"},
                    RelatedConcepts = new List<string> {"الشراء", "السعر", "السلعة", "الربح"},
                    Weight = 0.7
                }},
                {"الربا", new IslamicConcept 
                { 
                    Name = "الربا",
                    Category = "المعاملات",
                    Level = "حرام",
                    Definition = "الزيادة في المال بغير مقابل",
                    Attributes = new List<string> {"الحرام", "الظلم", "الاستغلال", "الزيادة"},
                    Antonyms = new List<string> {"البيع", "القرض الحسن", "الصدقة"},
                    RelatedConcepts = new List<string> {"الفائدة", "البنوك", "الديون", "الاستغلال"},
                    Weight = 0.8
                }}
            };
        }

        /// <summary>
        /// تهيئة علاقات المفاهيم
        /// </summary>
        private Dictionary<string, ConceptRelation> InitializeConceptRelations()
        {
            return new Dictionary<string, ConceptRelation>
            {
                {"الله_العبادة", new ConceptRelation 
                { 
                    Concept1 = "الله",
                    Concept2 = "العبادة",
                    RelationType = "تستلزم",
                    Strength = 1.0,
                    Description = "العبادة لا تكون إلا لله"
                }},
                {"التوحيد_الإيمان", new ConceptRelation 
                { 
                    Concept1 = "التوحيد",
                    Concept2 = "الإيمان",
                    RelationType = "جزء من",
                    Strength = 0.9,
                    Description = "التوحيد هو أساس الإيمان"
                }},
                {"الصلاة_الخشوع", new ConceptRelation 
                { 
                    Concept1 = "الصلاة",
                    Concept2 = "الخشوع",
                    RelationType = "تكتمل ب",
                    Strength = 0.8,
                    Description = "الصلاة تكتمل بالخشوع"
                }},
                {"الصدق_الأمانة", new ConceptRelation 
                { 
                    Concept1 = "الصدق",
                    Concept2 = "الأمانة",
                    RelationType = "تتقاطع مع",
                    Strength = 0.7,
                    Description = "الصدق والأمانة من صفات المؤمنين"
                }},
                {"الربا_الظلم", new ConceptRelation 
                { 
                    Concept1 = "الربا",
                    Concept2 = "الظلم",
                    RelationType = "شكل من",
                    Strength = 0.9,
                    Description = "الربا من أشكال الظلم"
                }}
            };
        }

        /// <summary>
        /// تهيئة فئات المفاهيم
        /// </summary>
        private Dictionary<string, ConceptCategory> InitializeConceptCategories()
        {
            return new Dictionary<string, ConceptCategory>
            {
                {"العقيدة", new ConceptCategory 
                { 
                    Name = "العقيدة",
                    Description = "المفاهيم المتعلقة بالإيمان والتوحيد",
                    Importance = "أساسي",
                    Concepts = new List<string> {"الله", "التوحيد", "الشرك", "الإيمان", "الإسلام", "الكفر"}
                }},
                {"العبادات", new ConceptCategory 
                { 
                    Name = "العبادات",
                    Description = "الأعمال التعبدية المفروضة والمسنونة",
                    Importance = "أساسي",
                    Concepts = new List<string> {"الصلاة", "الزكاة", "الصوم", "الحج", "الذكر", "الدعاء"}
                }},
                {"الأخلاق", new ConceptCategory 
                { 
                    Name = "الأخلاق",
                    Description = "الصفات الحميدة والذميمة",
                    Importance = "عالي",
                    Concepts = new List<string> {"الإحسان", "الصدق", "الأمانة", "الصبر", "التواضع", "الكبر"}
                }},
                {"المعاملات", new ConceptCategory 
                { 
                    Name = "المعاملات",
                    Description = "العلاقات المالية والاجتماعية",
                    Importance = "عالي",
                    Concepts = new List<string> {"البيع", "الشراء", "الربا", "القرض", "الشركة", "الضمان"}
                }}
            };
        }

        /// <summary>
        /// تهيئة الحقول الدلالية
        /// </summary>
        private Dictionary<string, SemanticField> InitializeSemanticFields()
        {
            return new Dictionary<string, SemanticField>
            {
                {"الربوبية", new SemanticField 
                { 
                    Name = "الربوبية",
                    CoreConcepts = new List<string> {"الله", "الخالق", "الرازق", "المهيمن"},
                    RelatedTerms = new List<string> {"رب", "سيد", "مالك", "مسيطر"},
                    FieldStrength = 1.0
                }},
                {"الألوهية", new SemanticField 
                { 
                    Name = "الألوهية",
                    CoreConcepts = new List<string> {"الله", "العبادة", "التوحيد", "الدعاء"},
                    RelatedTerms = new List<string> {"إله", "معبود", "توحيد", "إخلاص"},
                    FieldStrength = 1.0
                }},
                {"التقوى", new SemanticField 
                { 
                    Name = "التقوى",
                    CoreConcepts = new List<string> {"التقوى", "الخوف", "الطاعة", "الامتثال"},
                    RelatedTerms = new List<string> {"اتق الله", "خشية", "ورع", "زهد"},
                    FieldStrength = 0.8
                }}
            };
        }

        /// <summary>
        /// تحليل المفاهيم الإسلامية في النص
        /// </summary>
        public IslamicConceptAnalysis AnalyzeIslamicConcepts(string text)
        {
            var analysis = new IslamicConceptAnalysis
            {
                OriginalText = text,
                IdentifiedConcepts = new List<IdentifiedConcept>(),
                ConceptRelations = new List<FoundRelation>(),
                SemanticFields = new List<FoundSemanticField>(),
                ConceptDensity = 0,
                ConceptualBalance = 0,
                IslamicCharacter = 0,
                Recommendations = new List<string>()
            };

            // تحديد المفاهيم في النص
            analysis.IdentifiedConcepts = IdentifyConcepts(text);
            
            // استخراج العلاقات بين المفاهيم
            analysis.ConceptRelations = ExtractConceptRelations(text, analysis.IdentifiedConcepts);
            
            // تحديد الحقول الدلالية
            analysis.SemanticFields = IdentifySemanticFields(text, analysis.IdentifiedConcepts);
            
            // حساب كثافة المفاهيم
            analysis.ConceptDensity = CalculateConceptDensity(text, analysis.IdentifiedConcepts);
            
            // حساب التوازن المفاهيمي
            analysis.ConceptualBalance = CalculateConceptualBalance(analysis.IdentifiedConcepts);
            
            // حساب الطابع الإسلامي
            analysis.IslamicCharacter = CalculateIslamicCharacter(analysis.IdentifiedConcepts);
            
            // إنشاء التوصيات
            analysis.Recommendations = GenerateConceptRecommendations(analysis);

            return analysis;
        }

        /// <summary>
        /// تحديد المفاهيم في النص
        /// </summary>
        private List<IdentifiedConcept> IdentifyConcepts(string text)
        {
            var identifiedConcepts = new List<IdentifiedConcept>();

            foreach (var concept in _islamicConcepts)
            {
                var positions = FindAllPositions(text, concept.Key);
                if (positions.Any())
                {
                    identifiedConcepts.Add(new IdentifiedConcept
                    {
                        Concept = concept.Value,
                        Positions = positions,
                        Frequency = positions.Count,
                        Context = ExtractContext(text, positions),
                        Confidence = CalculateConceptConfidence(text, concept.Key)
                    });
                }
            }

            return identifiedConcepts.OrderByDescending(c => c.Frequency).ToList();
        }

        /// <summary>
        /// استخراج العلاقات بين المفاهيم
        /// </summary>
        private List<FoundRelation> ExtractConceptRelations(string text, List<IdentifiedConcept> concepts)
        {
            var relations = new List<FoundRelation>();
            var conceptNames = concepts.Select(c => c.Concept.Name).ToList();

            foreach (var relation in _conceptRelations)
            {
                if (conceptNames.Contains(relation.Value.Concept1) && conceptNames.Contains(relation.Value.Concept2))
                {
                    relations.Add(new FoundRelation
                    {
                        Relation = relation.Value,
                        Evidence = FindRelationEvidence(text, relation.Value),
                        Strength = relation.Value.Strength
                    });
                }
            }

            return relations;
        }

        /// <summary>
        /// تحديد الحقول الدلالية
        /// </summary>
        private List<FoundSemanticField> IdentifySemanticFields(string text, List<IdentifiedConcept> concepts)
        {
            var fields = new List<FoundSemanticField>();

            foreach (var field in _semanticFields)
            {
                var fieldConcepts = concepts.Where(c => 
                    field.Value.CoreConcepts.Contains(c.Concept.Name) ||
                    field.Value.RelatedTerms.Contains(c.Concept.Name)
                ).ToList();

                if (fieldConcepts.Any())
                {
                    fields.Add(new FoundSemanticField
                    {
                        Field = field.Value,
                        FoundConcepts = fieldConcepts,
                        Coverage = (double)fieldConcepts.Count / field.Value.CoreConcepts.Count,
                        Strength = field.Value.FieldStrength * (double)fieldConcepts.Count / field.Value.CoreConcepts.Count
                    });
                }
            }

            return fields.OrderByDescending(f => f.Strength).ToList();
        }

        /// <summary>
        /// حساب كثافة المفاهيم
        /// </summary>
        private double CalculateConceptDensity(string text, List<IdentifiedConcept> concepts)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;

            int totalWords = text.Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
            int conceptOccurrences = concepts.Sum(c => c.Frequency);

            return totalWords > 0 ? (double)conceptOccurrences / totalWords : 0;
        }

        /// <summary>
        /// حساب التوازن المفاهيمي
        /// </summary>
        private double CalculateConceptualBalance(List<IdentifiedConcept> concepts)
        {
            if (!concepts.Any()) return 0;

            var categories = concepts.GroupBy(c => c.Concept.Category).ToList();
            if (categories.Count() <= 1) return 0.5;

            double totalWeight = concepts.Sum(c => c.Concept.Weight);
            double categoryBalance = 0;

            foreach (var category in categories)
            {
                double categoryWeight = category.Sum(c => c.Concept.Weight);
                double expectedWeight = totalWeight / categories.Count();
                categoryBalance += 1.0 - Math.Abs(categoryWeight - expectedWeight) / expectedWeight;
            }

            return categoryBalance / categories.Count();
        }

        /// <summary>
        /// حساب الطابع الإسلامي
        /// </summary>
        private double CalculateIslamicCharacter(List<IdentifiedConcept> concepts)
        {
            if (!concepts.Any()) return 0;

            double totalWeight = 0;
            double islamicWeight = 0;

            foreach (var concept in concepts)
            {
                totalWeight += concept.Concept.Weight * concept.Frequency;
                
                if (concept.Concept.Category == "العقيدة" || 
                    concept.Concept.Category == "العبادات" ||
                    concept.Concept.Level == "أساسي" ||
                    concept.Concept.Level == "ركن")
                {
                    islamicWeight += concept.Concept.Weight * concept.Frequency;
                }
            }

            return totalWeight > 0 ? islamicWeight / totalWeight : 0;
        }

        /// <summary>
        /// إنشاء توصيات المفاهيم
        /// </summary>
        private List<string> GenerateConceptRecommendations(IslamicConceptAnalysis analysis)
        {
            var recommendations = new List<string>();

            if (analysis.ConceptDensity < 0.1)
            {
                recommendations.Add("النص يحتوي على مفاهيم إسلامية قليلة، يمكن إثراؤه بمفاهيم إسلامية أكثر");
            }

            if (analysis.ConceptualBalance < 0.5)
            {
                recommendations.Add("يُنصح بتحسين التوازن المفاهيمي من خلال تنوع الفئات المفاهيمية");
            }

            if (analysis.IslamicCharacter < 0.6)
            {
                recommendations.Add("يمكن تعزيز الطابع الإسلامي للنص بإضافة مفاهيم عقائدية أو عبادية");
            }

            if (!analysis.SemanticFields.Any())
            {
                recommendations.Add("لم يتم تحديد حقول دلالية واضحة، يُنصح بتركيز المفاهيم حول محاور محددة");
            }

            var topConcepts = analysis.IdentifiedConcepts.Take(3).Select(c => c.Concept.Name);
            if (topConcepts.Any())
            {
                recommendations.Add($"المفاهيم الأبرز في النص: {string.Join(", ", topConcepts)}");
            }

            return recommendations;
        }

        /// <summary>
        /// إيجاد جميع مواضع كلمة في النص
        /// </summary>
        private List<int> FindAllPositions(string text, string word)
        {
            var positions = new List<int>();
            int index = text.IndexOf(word);
            while (index != -1)
            {
                positions.Add(index);
                index = text.IndexOf(word, index + 1);
            }
            return positions;
        }

        /// <summary>
        /// استخراج السياق
        /// </summary>
        private List<string> ExtractContext(string text, List<int> positions)
        {
            var contexts = new List<string>();
            int contextLength = 50;

            foreach (int position in positions)
            {
                int start = Math.Max(0, position - contextLength);
                int end = Math.Min(text.Length, position + contextLength);
                contexts.Add(text.Substring(start, end - start));
            }

            return contexts;
        }

        /// <summary>
        /// حساب ثقة المفهوم
        /// </summary>
        private double CalculateConceptConfidence(string text, string concept)
        {
            int frequency = FindAllPositions(text, concept).Count;
            int totalWords = text.Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
            
            double frequencyScore = totalWords > 0 ? (double)frequency / totalWords : 0;
            double lengthScore = concept.Length > 3 ? 0.8 : 0.5;
            
            return Math.Min(frequencyScore * 10 + lengthScore, 1.0);
        }

        /// <summary>
        /// إيجاد أدلة العلاقة
        /// </summary>
        private List<string> FindRelationEvidence(string text, ConceptRelation relation)
        {
            var evidence = new List<string>();
            
            // البحث عن الكلمتين في نفس السياق
            int contextLength = 100;
            var positions1 = FindAllPositions(text, relation.Concept1);
            var positions2 = FindAllPositions(text, relation.Concept2);

            foreach (int pos1 in positions1)
            {
                foreach (int pos2 in positions2)
                {
                    if (Math.Abs(pos1 - pos2) <= contextLength)
                    {
                        int start = Math.Min(pos1, pos2);
                        int end = Math.Max(pos1, pos2) + Math.Max(relation.Concept1.Length, relation.Concept2.Length);
                        string context = text.Substring(start, Math.Min(end - start, contextLength));
                        evidence.Add(context);
                    }
                }
            }

            return evidence;
        }

        /// <summary>
        /// الحصول على مفهوم إسلامي
        /// </summary>
        public IslamicConcept GetIslamicConcept(string name)
        {
            return _islamicConcepts.ContainsKey(name) ? _islamicConcepts[name] : null;
        }

        /// <summary>
        /// البحث عن مفاهيم مشابهة
        /// </summary>
        public List<IslamicConcept> FindSimilarConcepts(string query, double threshold = 0.7)
        {
            var similarConcepts = new List<IslamicConcept>();

            foreach (var concept in _islamicConcepts.Values)
            {
                double similarity = CalculateConceptSimilarity(query, concept);
                if (similarity >= threshold)
                {
                    similarConcepts.Add(concept);
                }
            }

            return similarConcepts.OrderByDescending(c => CalculateConceptSimilarity(query, c)).ToList();
        }

        /// <summary>
        /// حساب تشابه المفاهيم
        /// </summary>
        private double CalculateConceptSimilarity(string query, IslamicConcept concept)
        {
            double nameSimilarity = CalculateStringSimilarity(query, concept.Name);
            double definitionSimilarity = CalculateStringSimilarity(query, concept.Definition);
            double attributesSimilarity = concept.Attributes.Any(a => CalculateStringSimilarity(query, a) > 0.8) ? 0.5 : 0;

            return (nameSimilarity * 0.6 + definitionSimilarity * 0.3 + attributesSimilarity * 0.1);
        }

        /// <summary>
        /// حساب تشابه النصوص
        /// </summary>
        private double CalculateStringSimilarity(string s1, string s2)
        {
            if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2)) return 0;

            s1 = s1.ToLower();
            s2 = s2.ToLower();

            if (s1 == s2) return 1.0;
            if (s1.Contains(s2) || s2.Contains(s1)) return 0.8;

            // حساب التشابه البسيط
            int commonChars = 0;
            int minLength = Math.Min(s1.Length, s2.Length);

            for (int i = 0; i < minLength; i++)
            {
                if (s1[i] == s2[i]) commonChars++;
            }

            return (double)commonChars / Math.Max(s1.Length, s2.Length);
        }

        /// <summary>
        /// إنشاء خريطة مفاهيمية
        /// </summary>
        public ConceptualMap CreateConceptualMap(string text)
        {
            var analysis = AnalyzeIslamicConcepts(text);
            
            return new ConceptualMap
            {
                OriginalText = text,
                Analysis = analysis,
                CentralConcepts = analysis.IdentifiedConcepts.Where(c => c.Concept.Weight >= 0.8).ToList(),
                SupportingConcepts = analysis.IdentifiedConcepts.Where(c => c.Concept.Weight < 0.8).ToList(),
                Connections = analysis.ConceptRelations,
                ThematicClusters = GroupConceptsByTheme(analysis.IdentifiedConcepts)
            };
        }

        /// <summary>
        /// تجميع المفاهيم حسب المحور
        /// </summary>
        private List<ThematicCluster> GroupConceptsByTheme(List<IdentifiedConcept> concepts)
        {
            var clusters = new List<ThematicCluster>();
            var grouped = concepts.GroupBy(c => c.Concept.Category);

            foreach (var group in grouped)
            {
                clusters.Add(new ThematicCluster
                {
                    Theme = group.Key,
                    Concepts = group.ToList(),
                    Strength = group.Sum(c => c.Concept.Weight) / group.Count(),
                    Coverage = (double)group.Count() / concepts.Count
                });
            }

            return clusters.OrderByDescending(c => c.Strength).ToList();
        }
    }

    // نماذج البيانات الداعمة
    public class IslamicConcept
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public string Level { get; set; }
        public string Definition { get; set; }
        public List<string> Attributes { get; set; }
        public List<string> Antonyms { get; set; }
        public List<string> RelatedConcepts { get; set; }
        public double Weight { get; set; }
    }

    public class ConceptRelation
    {
        public string Concept1 { get; set; }
        public string Concept2 { get; set; }
        public string RelationType { get; set; }
        public double Strength { get; set; }
        public string Description { get; set; }
    }

    public class ConceptCategory
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Importance { get; set; }
        public List<string> Concepts { get; set; }
    }

    public class SemanticField
    {
        public string Name { get; set; }
        public List<string> CoreConcepts { get; set; }
        public List<string> RelatedTerms { get; set; }
        public double FieldStrength { get; set; }
    }

    public class IslamicConceptAnalysis
    {
        public string OriginalText { get; set; }
        public List<IdentifiedConcept> IdentifiedConcepts { get; set; }
        public List<FoundRelation> ConceptRelations { get; set; }
        public List<FoundSemanticField> SemanticFields { get; set; }
        public double ConceptDensity { get; set; }
        public double ConceptualBalance { get; set; }
        public double IslamicCharacter { get; set; }
        public List<string> Recommendations { get; set; }
    }

    public class IdentifiedConcept
    {
        public IslamicConcept Concept { get; set; }
        public List<int> Positions { get; set; }
        public int Frequency { get; set; }
        public List<string> Context { get; set; }
        public double Confidence { get; set; }
    }

    public class FoundRelation
    {
        public ConceptRelation Relation { get; set; }
        public List<string> Evidence { get; set; }
        public double Strength { get; set; }
    }

    public class FoundSemanticField
    {
        public SemanticField Field { get; set; }
        public List<IdentifiedConcept> FoundConcepts { get; set; }
        public double Coverage { get; set; }
        public double Strength { get; set; }
    }

    public class ConceptualMap
    {
        public string OriginalText { get; set; }
        public IslamicConceptAnalysis Analysis { get; set; }
        public List<IdentifiedConcept> CentralConcepts { get; set; }
        public List<IdentifiedConcept> SupportingConcepts { get; set; }
        public List<FoundRelation> Connections { get; set; }
        public List<ThematicCluster> ThematicClusters { get; set; }
    }

    public class ThematicCluster
    {
        public string Theme { get; set; }
        public List<IdentifiedConcept> Concepts { get; set; }
        public double Strength { get; set; }
        public double Coverage { get; set; }
    }
}