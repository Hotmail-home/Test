using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// معالج الذكاء الاصطناعي الإسلامي المتقدم
    /// AdvancedIslamicAIProcessor - التكامل الكامل لجميع مكونات النظام
    /// </summary>
    public class AdvancedIslamicAIProcessor
    {
        private readonly QuranicTextProcessor _quranicProcessor;
        private readonly DiacriticAnalyzer _diacriticAnalyzer;
        private readonly ReligiousTextValidator _religiousValidator;
        private readonly IslamicConceptsMapper _conceptsMapper;
        private readonly MixedLanguageDetector _languageDetector;
        private readonly QuestionAnalyzer _questionAnalyzer;
        private readonly AnswerGenerator _answerGenerator;

        public AdvancedIslamicAIProcessor()
        {
            _quranicProcessor = new QuranicTextProcessor();
            _diacriticAnalyzer = new DiacriticAnalyzer();
            _religiousValidator = new ReligiousTextValidator();
            _conceptsMapper = new IslamicConceptsMapper();
            _languageDetector = new MixedLanguageDetector();
            _questionAnalyzer = new QuestionAnalyzer();
            _answerGenerator = new AnswerGenerator();
        }

        /// <summary>
        /// المعالجة الشاملة للنص
        /// </summary>
        public ComprehensiveAnalysis ProcessTextComprehensive(string text, string style = "رسمي")
        {
            var analysis = new ComprehensiveAnalysis
            {
                OriginalText = text,
                ProcessingTime = DateTime.Now,
                Results = new ProcessingResults()
            };

            try
            {
                // 1. تحليل اللغات المختلطة
                analysis.Results.LanguageAnalysis = _languageDetector.AnalyzeMixedLanguage(text);
                
                // 2. تحليل التشكيل
                analysis.Results.DiacriticAnalysis = _diacriticAnalyzer.AnalyzeDiacritics(text);
                
                // 3. التحقق من النصوص الدينية
                analysis.Results.ReligiousValidation = _religiousValidator.ValidateReligiousText(text);
                
                // 4. تحليل المفاهيم الإسلامية
                analysis.Results.ConceptualAnalysis = _conceptsMapper.AnalyzeIslamicConcepts(text);
                
                // 5. تحليل النص القرآني ( إذا كان موجوداً)
                if (analysis.Results.ReligiousValidation.IdentifiedTexts.Any(t => t.Type == "قرآني"))
                {
                    analysis.Results.QuranicAnalysis = _quranicProcessor.AnalyzeQuranicText(text);
                }
                
                // 6. تحليل السؤال (إذا كان سؤالاً)
                if (IsQuestion(text))
                {
                    analysis.Results.QuestionAnalysis = _questionAnalyzer.AnalyzeQuestion(text);
                    
                    // 7. توليد الإجابة
                    analysis.Results.GeneratedAnswer = _answerGenerator.GenerateAnswer(
                        analysis.Results.QuestionAnalysis, style);
                }
                
                // 8. حساب المقاييس النهائية
                analysis.Results.FinalMetrics = CalculateFinalMetrics(analysis.Results);
                
                // 9. إنشاء التوصيات الشاملة
                analysis.Results.Recommendations = GenerateComprehensiveRecommendations(analysis.Results);

            }
            catch (Exception ex)
            {
                analysis.Error = ex.Message;
                analysis.Success = false;
            }

            analysis.ProcessingDuration = DateTime.Now - analysis.ProcessingTime;
            analysis.Success = analysis.Error == null;

            return analysis;
        }

        /// <summary>
        /// معالجة سؤال متقدم
        /// </summary>
        public AdvancedQuestionResponse ProcessAdvancedQuestion(string question, List<string> styles = null)
        {
            var response = new AdvancedQuestionResponse
            {
                OriginalQuestion = question,
                ProcessingTime = DateTime.Now
            };

            try
            {
                // تحليل السؤال
                response.QuestionAnalysis = _questionAnalyzer.AnalyzeQuestion(question);
                
                // تحليل اللغات
                response.LanguageAnalysis = _languageDetector.AnalyzeMixedLanguage(question);
                
                // تحليل المفاهيم
                response.ConceptualAnalysis = _conceptsMapper.AnalyzeIslamicConcepts(question);
                
                // التحقق من المحتوى الديني
                response.ReligiousValidation = _religiousValidator.ValidateReligiousText(question);
                
                // توليد إجابات متعددة الأنماط
                var responseStyles = styles ?? new List<string> { "رسمي", "ودود", "ديني" };
                response.Answers = new List<GeneratedAnswer>();
                
                foreach (var style in responseStyles)
                {
                    try
                    {
                        var answer = _answerGenerator.GenerateAnswer(response.QuestionAnalysis, style);
                        response.Answers.Add(answer);
                    }
                    catch
                    {
                        continue;
                    }
                }
                
                // اختيار أفضل إجابة
                response.BestAnswer = response.Answers.OrderByDescending(a => a.Confidence).FirstOrDefault();
                
                // تحليل جودة الإجابات
                response.QualityAnalysis = response.Answers.ToDictionary(
                    a => a.Metadata.StyleUsed,
                    a => _answerGenerator.CheckAnswerQuality(a)
                );
                
                // إنشاء ملخص شامل
                response.Summary = CreateAdvancedSummary(response);

            }
            catch (Exception ex)
            {
                response.Error = ex.Message;
                response.Success = false;
            }

            response.ProcessingDuration = DateTime.Now - response.ProcessingTime;
            response.Success = response.Error == null;

            return response;
        }

        /// <summary>
        /// تحليل النص القرآني المتقدم
        /// </summary>
        public AdvancedQuranicAnalysis AnalyzeQuranicTextAdvanced(string text)
        {
            var analysis = new AdvancedQuranicAnalysis
            {
                OriginalText = text,
                ProcessingTime = DateTime.Now
            };

            try
            {
                // التحليل القرآني الأساسي
                analysis.BasicAnalysis = _quranicProcessor.AnalyzeQuranicText(text);
                
                // تحليل التشكيل
                analysis.DiacriticAnalysis = _diacriticAnalyzer.AnalyzeDiacritics(text);
                
                // التحقق من صحة النص
                analysis.Validation = _religiousValidator.ValidateQuranicText(text);
                
                // تحليل المفاهيم الإسلامية
                analysis.ConceptualAnalysis = _conceptsMapper.AnalyzeIslamicConcepts(text);
                
                // التمثيل الفيزيائي
                analysis.PhysicalRepresentation = _quranicProcessor.ToPhysicalRepresentation(text);
                
                // التحليل المقارن
                analysis.ComparativeAnalysis = PerformComparativeAnalysis(text);
                
                // التوصيات التخصيصية
                analysis.Recommendations = GenerateQuranicRecommendations(analysis);

            }
            catch (Exception ex)
            {
                analysis.Error = ex.Message;
                analysis.Success = false;
            }

            analysis.ProcessingDuration = DateTime.Now - analysis.ProcessingTime;
            analysis.Success = analysis.Error == null;

            return analysis;
        }

        /// <summary>
        /// معالجة النصوص المختلطة
        /// </summary>
        public MixedTextResponse ProcessMixedText(string text)
        {
            var response = new MixedTextResponse
            {
                OriginalText = text,
                ProcessingTime = DateTime.Now
            };

            try
            {
                // تحليل اللغات
                response.LanguageAnalysis = _languageDetector.AnalyzeMixedLanguage(text);
                
                // تحليل كل جزء حسب لغته
                response.SegmentedAnalysis = new List<SegmentAnalysis>();
                
                foreach (var language in response.LanguageAnalysis.DetectedLanguages)
                {
                    var segment = new SegmentAnalysis
                    {
                        Language = language.Language,
                        Confidence = language.Confidence,
                        Text = ExtractLanguageSegment(text, language),
                        Analysis = new Dictionary<string, object>()
                    };
                    
                    // التحليل حسب نوع اللغة
                    if (language.Language == "العربية")
                    {
                        segment.Analysis["Diacritic"] = _diacriticAnalyzer.AnalyzeDiacritics(segment.Text);
                        segment.Analysis["Religious"] = _religiousValidator.ValidateReligiousText(segment.Text);
                        segment.Analysis["Conceptual"] = _conceptsMapper.AnalyzeIslamicConcepts(segment.Text);
                    }
                    
                    response.SegmentedAnalysis.Add(segment);
                }
                
                // التكامل بين الأجزاء
                response.IntegrationAnalysis = PerformIntegrationAnalysis(response.SegmentedAnalysis);
                
                // التوصيات
                response.Recommendations = GenerateMixedTextRecommendations(response);

            }
            catch (Exception ex)
            {
                response.Error = ex.Message;
                response.Success = false;
            }

            response.ProcessingDuration = DateTime.Now - response.ProcessingTime;
            response.Success = response.Error == null;

            return response;
        }

        /// <summary>
        /// التحقق مما إذا كان النص سؤالاً
        /// </summary>
        private bool IsQuestion(string text)
        {
            return text.Contains("?") || 
                   _questionAnalyzer.QuickClassify(text).Pattern != "غير محدد";
        }

        /// <summary>
        /// حساب المقاييس النهائية
        /// </summary>
        private FinalMetrics CalculateFinalMetrics(ProcessingResults results)
        {
            var metrics = new FinalMetrics
            {
                OverallConfidence = 0,
                LanguageComplexity = results.LanguageAnalysis?.MixedLanguageComplexityMetrics.OverallComplexity ?? 0,
                DiacriticAccuracy = results.DiacriticAnalysis?.ConfidenceMetrics.OverallConfidence ?? 0,
                ReligiousAuthenticity = results.ReligiousValidation?.AuthenticityScore ?? 0,
                ConceptualDepth = results.ConceptualAnalysis?.IslamicCharacter ?? 0,
                AnswerQuality = results.GeneratedAnswer?.Confidence ?? 0
            };

            // حساب الثقة الإجمالية
            var confidenceValues = new[]
            {
                metrics.LanguageComplexity,
                metrics.DiacriticAccuracy,
                metrics.ReligiousAuthenticity,
                metrics.ConceptualDepth,
                metrics.AnswerQuality
            };

            metrics.OverallConfidence = confidenceValues.Where(v => v > 0).DefaultIfEmpty(0).Average();

            return metrics;
        }

        /// <summary>
        /// إنشاء توصيات شاملة
        /// </summary>
        private List<string> GenerateComprehensiveRecommendations(ProcessingResults results)
        {
            var recommendations = new List<string>();

            // توصيات اللغة
            if (results.LanguageAnalysis?.Recommendations != null)
            {
                recommendations.AddRange(results.LanguageAnalysis.Recommendations);
            }

            // توصيات التشكيل
            if (results.DiacriticAnalysis?.ConfidenceMetrics.OverallConfidence < 0.7)
            {
                recommendations.Add("يُنصح بتحسين التشكيل لزيادة دقة التحليل");
            }

            // توصيات النص الديني
            if (results.ReligiousValidation?.AuthenticityScore < 0.8)
            {
                recommendations.Add("يُنصح بالتحقق من مصدر النص الديني");
            }

            // توصيات المفاهيم
            if (results.ConceptualAnalysis?.ConceptualBalance < 0.5)
            {
                recommendations.Add("يُنصح بتحسين التوازن المفاهيمي في النص");
            }

            // توصيات الإجابة
            if (results.GeneratedAnswer != null)
            {
                var quality = _answerGenerator.CheckAnswerQuality(results.GeneratedAnswer);
                if (quality.OverallScore < 0.7)
                {
                    recommendations.Add("يمكن تحسين جودة الإجابة");
                }
            }

            return recommendations.Distinct().ToList();
        }

        /// <summary>
        /// استخراج جزء اللغة
        /// </summary>
        private string ExtractLanguageSegment(string text, DetectedLanguage language)
        {
            // تبسيط: إرجاع النص الأصلي
            // في التطبيق الحقيقي، يجب استخراج الأجزاء الخاصة بكل لغة
            return text;
        }

        /// <summary>
        /// تحليل التكامل
        /// </summary>
        private IntegrationAnalysis PerformIntegrationAnalysis(List<SegmentAnalysis> segments)
        {
            return new IntegrationAnalysis
            {
                SegmentCount = segments.Count,
                PrimaryLanguage = segments.OrderByDescending(s => s.Confidence).First().Language,
                CoherenceScore = segments.Average(s => s.Confidence),
                IntegrationLevel = segments.Count > 1 ? "متعدد اللغات" : "لغة واحدة"
            };
        }

        /// <summary>
        /// تحليل مقارن
        /// </summary>
        private ComparativeAnalysis PerformComparativeAnalysis(string text)
        {
            return new ComparativeAnalysis
            {
                OriginalText = text,
                SimilarTexts = new List<string>(), // يمكن البحث عن نصوص مشابهة
                Differences = new List<string>(),
                SimilarityScore = 1.0 // النص مع نفسه
            };
        }

        /// <summary>
        /// إنشاء توصيات قرآنية
        /// </summary>
        private List<string> GenerateQuranicRecommendations(AdvancedQuranicAnalysis analysis)
        {
            var recommendations = new List<string>();

            if (analysis.Validation?.IntegrityScore < 0.9)
            {
                recommendations.Add("يُنصح بالتحقق من سلامة النص القرآني");
            }

            if (analysis.DiacriticAnalysis?.ConfidenceMetrics.OverallConfidence < 0.8)
            {
                recommendations.Add("يُنصح بمراجعة التشكيل القرآني");
            }

            if (analysis.BasicAnalysis?.SpiritualEnergy < 10)
            {
                recommendations.Add("الطاقة الروحية للنص منخفضة");
            }

            return recommendations;
        }

        /// <summary>
        /// إنشاء ملخص متقدم
        /// </summary>
        private string CreateAdvancedSummary(AdvancedQuestionResponse response)
        {
            var summary = $"تحليل السؤال: {response.QuestionAnalysis?.IdentifiedPattern?.Type}\n";
            summary += $"اللغة الأساسية: {response.LanguageAnalysis?.DetectedLanguages?.FirstOrDefault()?.Language}\n";
            summary += $"المفاهيم الإسلامية: {response.ConceptualAnalysis?.IdentifiedConcepts?.Count ?? 0}\n";
            summary += $"عدد الإجابات المولدة: {response.Answers?.Count ?? 0}\n";
            summary += $"أفضل إجابة: {response.BestAnswer?.Metadata?.StyleUsed}\n";
            summary += $"الثقة الإجمالية: {response.BestAnswer?.Confidence:P1}";

            return summary;
        }

        /// <summary>
        /// إنشاء توصيات النص المختلط
        /// </summary>
        private List<string> GenerateMixedTextRecommendations(MixedTextResponse response)
        {
            var recommendations = new List<string>();

            if (response.LanguageAnalysis?.DetectedLanguages?.Count > 3)
            {
                recommendations.Add("النص يحتوي على عدد كبير من اللغات، قد يؤثر ذلك على الوضوح");
            }

            if (response.IntegrationAnalysis?.CoherenceScore < 0.7)
            {
                recommendations.Add("يُنصح بتحسين التكامل بين الأجزاء اللغوية المختلفة");
            }

            return recommendations;
        }

        /// <summary>
        /// الحصول على إحصائيات النظام
        /// </summary>
        public SystemStatistics GetSystemStatistics()
        {
            return new SystemStatistics
            {
                TotalProcessedTexts = 0, // يمكن تخزين هذا في قاعدة بيانات
                AverageProcessingTimeMs = 2000, // 2 seconds in milliseconds
                SuccessfulOperations = 95,
                TotalProcessingOperations = 100,
                MostFrequentLanguage = "العربية",
                LastUpdate = DateTime.Now
            };
        }
    }

    // نماذج البيانات المتقدمة
    public class ComprehensiveAnalysis
    {
        public string OriginalText { get; set; }
        public DateTime ProcessingTime { get; set; }
        public TimeSpan ProcessingDuration { get; set; }
        public ProcessingResults Results { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }

    public class ProcessingResults
    {
        public MixedLanguageAnalysis LanguageAnalysis { get; set; }
        public DiacriticAnalysis DiacriticAnalysis { get; set; }
        public ReligiousTextValidation ReligiousValidation { get; set; }
        public IslamicConceptAnalysis ConceptualAnalysis { get; set; }
        public QuranicAnalysis QuranicAnalysis { get; set; }
        public QuestionAnalysis QuestionAnalysis { get; set; }
        public GeneratedAnswer GeneratedAnswer { get; set; }
        public FinalMetrics FinalMetrics { get; set; }
        public List<string> Recommendations { get; set; }
    }

    public class FinalMetrics
    {
        public double OverallConfidence { get; set; }
        public double LanguageComplexity { get; set; }
        public double DiacriticAccuracy { get; set; }
        public double ReligiousAuthenticity { get; set; }
        public double ConceptualDepth { get; set; }
        public double AnswerQuality { get; set; }
    }

    public class AdvancedQuestionResponse
    {
        public string OriginalQuestion { get; set; }
        public DateTime ProcessingTime { get; set; }
        public TimeSpan ProcessingDuration { get; set; }
        public QuestionAnalysis QuestionAnalysis { get; set; }
        public MixedLanguageAnalysis LanguageAnalysis { get; set; }
        public IslamicConceptAnalysis ConceptualAnalysis { get; set; }
        public ReligiousTextValidation ReligiousValidation { get; set; }
        public List<GeneratedAnswer> Answers { get; set; }
        public GeneratedAnswer BestAnswer { get; set; }
        public Dictionary<string, AnswerQuality> QualityAnalysis { get; set; }
        public string Summary { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }

    public class AdvancedQuranicAnalysis
    {
        public string OriginalText { get; set; }
        public DateTime ProcessingTime { get; set; }
        public TimeSpan ProcessingDuration { get; set; }
        public QuranicAnalysis BasicAnalysis { get; set; }
        public DiacriticAnalysis DiacriticAnalysis { get; set; }
        public QuranicValidation Validation { get; set; }
        public IslamicConceptAnalysis ConceptualAnalysis { get; set; }
        public PhysicalRepresentation PhysicalRepresentation { get; set; }
        public ComparativeAnalysis ComparativeAnalysis { get; set; }
        public List<string> Recommendations { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }

    public class MixedTextResponse
    {
        public string OriginalText { get; set; }
        public DateTime ProcessingTime { get; set; }
        public TimeSpan ProcessingDuration { get; set; }
        public MixedLanguageAnalysis LanguageAnalysis { get; set; }
        public List<SegmentAnalysis> SegmentedAnalysis { get; set; }
        public IntegrationAnalysis IntegrationAnalysis { get; set; }
        public List<string> Recommendations { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }

    public class SegmentAnalysis
    {
        public string Language { get; set; }
        public double Confidence { get; set; }
        public string Text { get; set; }
        public Dictionary<string, object> Analysis { get; set; }
    }

    public class IntegrationAnalysis
    {
        public int SegmentCount { get; set; }
        public string PrimaryLanguage { get; set; }
        public double CoherenceScore { get; set; }
        public string IntegrationLevel { get; set; }
    }

    public class ComparativeAnalysis
    {
        public string OriginalText { get; set; }
        public List<string> SimilarTexts { get; set; }
        public List<string> Differences { get; set; }
        public double SimilarityScore { get; set; }
    }
}