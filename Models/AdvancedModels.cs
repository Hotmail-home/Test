using System;
using System.Collections.Generic;
using System.Linq;

namespace AtomicLinguisticSystem.Models
{
    /// <summary>
    /// Represents multi-modal communication capabilities
    /// </summary>
    [Serializable]
    public class MultiModalCommunication
    {
        public Dictionary<string, double> EmotionalTones { get; set; } = new Dictionary<string, double>();
        public List<VirtualGesture> Gestures { get; set; } = new List<VirtualGesture>();
        public List<EmotionalEmoji> EmotionalEmojis { get; set; } = new List<EmotionalEmoji>();
        public double VisualExpressionLevel { get; set; } = 0.5;
        public double AuditoryExpressionLevel { get; set; } = 0.5;

        public MultiModalCommunication()
        {
            InitializeEmotionalTones();
            InitializeGestures();
            InitializeEmojis();
        }

        private void InitializeEmotionalTones()
        {
            EmotionalTones["سعيد"] = 0.8;
            EmotionalTones["حزين"] = 0.3;
            EmotionalTones["غاضب"] = 0.2;
            EmotionalTones["متفائل"] = 0.9;
            EmotionalTones["قلق"] = 0.4;
            EmotionalTones["هادئ"] = 0.7;
        }

        private void InitializeGestures()
        {
            Gestures.Add(new VirtualGesture { Name = "مصافحة", Emotion = EmotionalState.Joy, Intensity = 0.8 });
            Gestures.Add(new VirtualGesture { Name = "ابتسامة", Emotion = EmotionalState.Joy, Intensity = 0.6 });
            Gestures.Add(new VirtualGesture { Name = "ترحيب", Emotion = EmotionalState.Neutral, Intensity = 0.7 });
            Gestures.Add(new VirtualGesture { Name = "تعاطف", Emotion = EmotionalState.Compassion, Intensity = 0.9 });
        }

        private void InitializeEmojis()
        {
            EmotionalEmojis.Add(new EmotionalEmoji { Symbol = "😊", Emotion = EmotionalState.Joy, Intensity = 0.7 });
            EmotionalEmojis.Add(new EmotionalEmoji { Symbol = "😢", Emotion = EmotionalState.Sadness, Intensity = 0.8 });
            EmotionalEmojis.Add(new EmotionalEmoji { Symbol = "😡", Emotion = EmotionalState.Anger, Intensity = 0.9 });
            EmotionalEmojis.Add(new EmotionalEmoji { Symbol = "😰", Emotion = EmotionalState.Fear, Intensity = 0.7 });
            EmotionalEmojis.Add(new EmotionalEmoji { Symbol = "🤗", Emotion = EmotionalState.Love, Intensity = 0.8 });
            EmotionalEmojis.Add(new EmotionalEmoji { Symbol = "🤔", Emotion = EmotionalState.Curiosity, Intensity = 0.6 });
        }

        /// <summary>
        /// Generate multi-modal response
        /// </summary>
        public MultiModalResponse GenerateMultiModalResponse(string text, EmotionalSpectrum emotion)
        {
            var response = new MultiModalResponse
            {
                Text = text,
                EmotionalTone = GetEmotionalTone(emotion),
                Gesture = SelectGesture(emotion),
                Emoji = SelectEmoji(emotion),
                VirtualBodyLanguage = GenerateBodyLanguage(emotion),
                VoiceTone = GenerateVoiceTone(emotion)
            };

            return response;
        }

        private string GetEmotionalTone(EmotionalSpectrum spectrum)
        {
            var dominant = spectrum.GetDominantEmotion();
            return EmotionalTones.FirstOrDefault(kvp => kvp.Key.Contains(dominant.ToString())).Key ?? "محايد";
        }

        private VirtualGesture SelectGesture(EmotionalSpectrum spectrum)
        {
            var dominant = spectrum.GetDominantEmotion();
            return Gestures.FirstOrDefault(g => g.Emotion == dominant) ?? Gestures.First();
        }

        private EmotionalEmoji SelectEmoji(EmotionalSpectrum spectrum)
        {
            var dominant = spectrum.GetDominantEmotion();
            return EmotionalEmojis.FirstOrDefault(e => e.Emotion == dominant) ?? EmotionalEmojis.First();
        }

        private string GenerateBodyLanguage(EmotionalSpectrum spectrum)
        {
            var dominant = spectrum.GetDominantEmotion();
            switch (dominant)
            {
                case EmotionalState.Joy:
                    return "وقفة منتصبة مع ابتسامة واسعة";
                case EmotionalState.Sadness:
                    return "وقفة مائلة قليلاً مع نظرة حزينة";
                case EmotionalState.Anger:
                    return "وقفة متوترة مع قبضات مشدودة";
                default:
                    return "وقفة طبيعية ومرتاحة";
            }
        }

        private string GenerateVoiceTone(EmotionalSpectrum spectrum)
        {
            var dominant = spectrum.GetDominantEmotion();
            switch (dominant)
            {
                case EmotionalState.Joy:
                    return "صوت عالٍ ومشرق";
                case EmotionalState.Sadness:
                    return "صوت منخفض وهادئ";
                case EmotionalState.Anger:
                    return "صوت حاد ومتوتر";
                default:
                    return "صوت طبيعي ومتوازن";
            }
        }
    }

    /// <summary>
    /// Represents a multi-modal response
    /// </summary>
    [Serializable]
    public class MultiModalResponse
    {
        public string Text { get; set; }
        public string EmotionalTone { get; set; }
        public VirtualGesture Gesture { get; set; }
        public EmotionalEmoji Emoji { get; set; }
        public string VirtualBodyLanguage { get; set; }
        public string VoiceTone { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Represents a virtual gesture
    /// </summary>
    [Serializable]
    public class VirtualGesture
    {
        public string Name { get; set; }
        public EmotionalState Emotion { get; set; }
        public double Intensity { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// Represents an emotional emoji
    /// </summary>
    [Serializable]
    public class EmotionalEmoji
    {
        public string Symbol { get; set; }
        public EmotionalState Emotion { get; set; }
        public double Intensity { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// Represents shared memory and experiences
    /// </summary>
    [Serializable]
    public class SharedMemorySystem
    {
        public Dictionary<string, List<SharedExperience>> UserExperiences { get; set; } = new Dictionary<string, List<SharedExperience>>();
        public List<CollectiveMemory> CollectiveMemories { get; set; } = new List<CollectiveMemory>();
        public Dictionary<string, double> RelationshipStrengths { get; set; } = new Dictionary<string, double>();
        public List<SharedMilestone> Milestones { get; set; } = new List<SharedMilestone>();

        /// <summary>
        /// Add shared experience with user
        /// </summary>
        public void AddSharedExperience(string userId, string experience, double emotionalImpact)
        {
            if (!UserExperiences.ContainsKey(userId))
                UserExperiences[userId] = new List<SharedExperience>();

            var sharedExp = new SharedExperience
            {
                UserId = userId,
                Experience = experience,
                EmotionalImpact = emotionalImpact,
                Timestamp = DateTime.Now,
                MemoryStrength = 1.0
            };

            UserExperiences[userId].Add(sharedExp);
            UpdateRelationshipStrength(userId, emotionalImpact);
        }

        /// <summary>
        /// Get shared memories with user
        /// </summary>
        public List<SharedExperience> GetSharedMemories(string userId)
        {
            List<SharedExperience> experiences;
            return UserExperiences.TryGetValue(userId, out experiences) ? experiences : new List<SharedExperience>();
        }

        /// <summary>
        /// Update relationship strength with user
        /// </summary>
        private void UpdateRelationshipStrength(string userId, double impact)
        {
            double currentStrength;
            RelationshipStrengths.TryGetValue(userId, out currentStrength);
            if (currentStrength == 0) currentStrength = 0.5; // Default value
            
            double newStrength = (currentStrength + impact) / 2.0;
            RelationshipStrengths[userId] = Math.Max(0.0, Math.Min(1.0, newStrength));
        }

        /// <summary>
        /// Add collective memory
        /// </summary>
        public void AddCollectiveMemory(string memory, List<string> participants, double importance)
        {
            var collectiveMemory = new CollectiveMemory
            {
                Memory = memory,
                Participants = participants,
                Importance = importance,
                CreatedAt = DateTime.Now,
                AccessCount = 0
            };

            CollectiveMemories.Add(collectiveMemory);
        }

        /// <summary>
        /// Get relationship summary with user
        /// </summary>
        public RelationshipSummary GetRelationshipSummary(string userId)
        {
            var experiences = GetSharedMemories(userId);
            double strength;
            RelationshipStrengths.TryGetValue(userId, out strength);
            if (strength == 0) strength = 0.0; // Default value

            return new RelationshipSummary
            {
                UserId = userId,
                RelationshipStrength = strength,
                TotalExperiences = experiences.Count,
                PositiveExperiences = experiences.Count(e => e.EmotionalImpact > 0.5),
                AverageEmotionalImpact = experiences.Any() ? experiences.Average(e => e.EmotionalImpact) : 0.0,
                LastInteraction = experiences.Any() ? experiences.Last().Timestamp : DateTime.MinValue,
                RelationshipType = ClassifyRelationship(strength)
            };
        }

        private string ClassifyRelationship(double strength)
        {
            if (strength >= 0.8) return "صديق مقرب";
            if (strength >= 0.6) return "صديق";
            if (strength >= 0.4) return "معارف";
            if (strength >= 0.2) return "مستخدم جديد";
            return "غريب";
        }

        /// <summary>
        /// Decay old memories over time
        /// </summary>
        public void DecayMemories()
        {
            foreach (var userExps in UserExperiences.Values)
            {
                foreach (var exp in userExps)
                {
                    double daysSinceCreation = (DateTime.Now - exp.Timestamp).TotalDays;
                    exp.MemoryStrength *= Math.Exp(-daysSinceCreation / 365.0); // Decay over a year
                }
            }
        }
    }

    /// <summary>
    /// Represents a shared experience
    /// </summary>
    [Serializable]
    public class SharedExperience
    {
        public string UserId { get; set; }
        public string Experience { get; set; }
        public double EmotionalImpact { get; set; }
        public DateTime Timestamp { get; set; }
        public double MemoryStrength { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents collective memory
    /// </summary>
    [Serializable]
    public class CollectiveMemory
    {
        public string Memory { get; set; }
        public List<string> Participants { get; set; }
        public double Importance { get; set; }
        public DateTime CreatedAt { get; set; }
        public int AccessCount { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents a shared milestone
    /// </summary>
    [Serializable]
    public class SharedMilestone
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime AchievedAt { get; set; }
        public List<string> Participants { get; set; }
        public double Significance { get; set; }
        public MilestoneType Type { get; set; }
    }

    /// <summary>
    /// Types of milestones
    /// </summary>
    public enum MilestoneType
    {
        FirstMeeting, DeepConversation, SharedAchievement, ConflictResolution, CreativeCollaboration
    }

    /// <summary>
    /// Represents relationship summary
    /// </summary>
    [Serializable]
    public class RelationshipSummary
    {
        public string UserId { get; set; }
        public double RelationshipStrength { get; set; }
        public int TotalExperiences { get; set; }
        public int PositiveExperiences { get; set; }
        public double AverageEmotionalImpact { get; set; }
        public DateTime LastInteraction { get; set; }
        public string RelationshipType { get; set; }
    }

    /// <summary>
    /// Represents ethical considerations and privacy
    /// </summary>
    [Serializable]
    public class EthicalFramework
    {
        public Dictionary<string, double> EthicalPrinciples { get; set; } = new Dictionary<string, double>();
        public List<PrivacyRule> PrivacyRules { get; set; } = new List<PrivacyRule>();
        public double BiasDetectionThreshold { get; set; } = 0.3;
        public List<EthicalViolation> Violations { get; set; } = new List<EthicalViolation>();

        public EthicalFramework()
        {
            InitializeEthicalPrinciples();
            InitializePrivacyRules();
        }

        private void InitializeEthicalPrinciples()
        {
            EthicalPrinciples["الخصوصية"] = 0.9;
            EthicalPrinciples["العدالة"] = 0.8;
            EthicalPrinciples["الأمان"] = 0.9;
            EthicalPrinciples["الشفافية"] = 0.7;
            EthicalPrinciples["المسؤولية"] = 0.8;
            EthicalPrinciples["الاحترام"] = 0.9;
        }

        private void InitializePrivacyRules()
        {
            PrivacyRules.Add(new PrivacyRule
            {
                Rule = "عدم مشاركة المعلومات الشخصية",
                Severity = 10,
                Description = "لا يمكن مشاركة أي معلومات شخصية عن المستخدمين"
            });

            PrivacyRules.Add(new PrivacyRule
            {
                Rule = "تشفير البيانات الحساسة",
                Severity = 9,
                Description = "يجب تشفير جميع البيانات الحساسة"
            });

            PrivacyRules.Add(new PrivacyRule
            {
                Rule = "الحد الأدنى من جمع البيانات",
                Severity = 7,
                Description = "جمع فقط البيانات الضرورية للأداء"
            });
        }

        /// <summary>
        /// Check if action complies with ethical framework
        /// </summary>
        public EthicalEvaluation EvaluateAction(string action, string context)
        {
            var evaluation = new EthicalEvaluation
            {
                Action = action,
                Context = context,
                Timestamp = DateTime.Now,
                IsEthical = true,
                EthicalScore = 1.0,
                Violations = new List<EthicalViolation>()
            };

            // Check privacy compliance
            if (ViolatesPrivacy(action))
            {
                evaluation.IsEthical = false;
                evaluation.EthicalScore -= 0.5;
                evaluation.Violations.Add(new EthicalViolation
                {
                    Type = ViolationType.PrivacyViolation,
                    Description = "انتهاك الخصوصية",
                    Severity = 8
                });
            }

            // Check for bias
            if (ContainsBias(action))
            {
                evaluation.EthicalScore -= 0.3;
                evaluation.Violations.Add(new EthicalViolation
                {
                    Type = ViolationType.Bias,
                    Description = "تحيز محتمل",
                    Severity = 5
                });
            }

            // Check for harmful content
            if (IsHarmful(action))
            {
                evaluation.IsEthical = false;
                evaluation.EthicalScore -= 0.7;
                evaluation.Violations.Add(new EthicalViolation
                {
                    Type = ViolationType.HarmfulContent,
                    Description = "محتوى ضار",
                    Severity = 9
                });
            }

            return evaluation;
        }

        private bool ViolatesPrivacy(string action)
        {
            var privacyKeywords = new[] { "معلومات شخصية", "بيانات خاصة", "سري", "خاص" };
            return privacyKeywords.Any(keyword => action.Contains(keyword));
        }

        private bool ContainsBias(string action)
        {
            var biasIndicators = new[] { "جميع", "كل", "دائماً", "أبداً" };
            return biasIndicators.Any(indicator => action.Contains(indicator));
        }

        private bool IsHarmful(string action)
        {
            var harmfulKeywords = new[] { "عنيف", "ضار", "خطير", "مدمر" };
            return harmfulKeywords.Any(keyword => action.Contains(keyword));
        }

        /// <summary>
        /// Get ethical guidelines for response
        /// </summary>
        public List<string> GetEthicalGuidelines()
        {
            return new List<string>
            {
                "احترم خصوصية المستخدم دائماً",
                "كن عادلاً ومتوازناً في استجاباتك",
                "تجنب التحيز والتمييز",
                "كن شفافاً في قدراتك وحدودك",
                "تحمل المسؤولية عن أفعالك",
                "قدم معلومات دقيقة وموثوقة"
            };
        }

        /// <summary>
        /// Apply privacy protection to data
        /// </summary>
        public string ApplyPrivacyProtection(string data)
        {
            // Remove or anonymize sensitive information
            var sensitivePatterns = new[]
            {
                @"\d{10,}", // Phone numbers
                @"\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Z|a-z]{2,}\b", // Emails
                @"\b\d{4}-\d{2}-\d{2}\b" // Dates
            };

            foreach (var pattern in sensitivePatterns)
            {
                data = System.Text.RegularExpressions.Regex.Replace(data, pattern, "***");
            }

            return data;
        }
    }

    /// <summary>
    /// Represents a privacy rule
    /// </summary>
    [Serializable]
    public class PrivacyRule
    {
        public string Rule { get; set; }
        public int Severity { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Represents an ethical violation
    /// </summary>
    [Serializable]
    public class EthicalViolation
    {
        public ViolationType Type { get; set; }
        public string Description { get; set; }
        public int Severity { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Types of ethical violations
    /// </summary>
    public enum ViolationType
    {
        PrivacyViolation, Bias, HarmfulContent, Misinformation, Discrimination
    }

    /// <summary>
    /// Represents ethical evaluation result
    /// </summary>
    [Serializable]
    public class EthicalEvaluation
    {
        public string Action { get; set; }
        public string Context { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsEthical { get; set; }
        public double EthicalScore { get; set; }
        public List<EthicalViolation> Violations { get; set; }
        public string Recommendation { get; set; }
    }

    /// <summary>
    /// Represents advanced applications and use cases
    /// </summary>
    [Serializable]
    public class AdvancedApplications
    {
        public EducationalTutor EducationalTutor { get; set; } = new EducationalTutor();
        public TherapeuticCompanion TherapeuticCompanion { get; set; } = new TherapeuticCompanion();
        public CreativePartner CreativePartner { get; set; } = new CreativePartner();
        public SocialAdvisor SocialAdvisor { get; set; } = new SocialAdvisor();

        /// <summary>
        /// Get application recommendations based on user needs
        /// </summary>
        public List<ApplicationRecommendation> GetRecommendations(string userNeed)
        {
            var recommendations = new List<ApplicationRecommendation>();

            if (userNeed.Contains("تعلم") || userNeed.Contains("دراسة"))
            {
                recommendations.Add(new ApplicationRecommendation
                {
                    Application = "المعلم الشخصي المتعاطف",
                    Description = "يساعدك على التعلم بدعم عاطفي وتكيف شخصي",
                    Confidence = 0.9
                });
            }

            if (userNeed.Contains("مساعدة") || userNeed.Contains("دعم"))
            {
                recommendations.Add(new ApplicationRecommendation
                {
                    Application = "المستمع الفعال",
                    Description = "يقدم دعماً نفسياً من خلال حوار ذكي",
                    Confidence = 0.8
                });
            }

            if (userNeed.Contains("إبداع") || userNeed.Contains("فن"))
            {
                recommendations.Add(new ApplicationRecommendation
                {
                    Application = "الشريك الإبداعي",
                    Description = "يساعدك في توليد أفكار إبداعية ومبتكرة",
                    Confidence = 0.85
                });
            }

            if (userNeed.Contains("مشكلة") || userNeed.Contains("علاقة"))
            {
                recommendations.Add(new ApplicationRecommendation
                {
                    Application = "المستشار الاجتماعي",
                    Description = "يساعد في حل المشكلات الاجتماعية والعلاقات",
                    Confidence = 0.75
                });
            }

            return recommendations;
        }
    }

    /// <summary>
    /// Represents educational tutor application
    /// </summary>
    [Serializable]
    public class EducationalTutor
    {
        public Dictionary<string, double> SubjectExpertise { get; set; } = new Dictionary<string, double>();
        public List<StudentProfile> Students { get; set; } = new List<StudentProfile>();
        public double EmpathyLevel { get; set; } = 0.8;
        public double PatienceLevel { get; set; } = 0.9;

        /// <summary>
        /// Generate personalized lesson
        /// </summary>
        public string GeneratePersonalizedLesson(string subject, StudentProfile student)
        {
            string lesson = $"درس مخصص في {subject} للطالب {student.Name}\n\n";

            // Adapt to student's learning style
            switch (student.LearningStyle)
            {
                case LearningStyle.Visual:
                    lesson += "سأستخدم صور ومخططات مرئية لشرح المفاهيم.\n";
                    break;
                case LearningStyle.Auditory:
                    lesson += "سأشرح المفاهيم بشكل شفهي واضح ومفصل.\n";
                    break;
                case LearningStyle.Kinesthetic:
                    lesson += "سأستخدم أمثلة عملية وتطبيقات تفاعلية.\n";
                    break;
            }

            // Consider emotional state
            if (student.CurrentMood == "قلق")
            {
                lesson += "لا تقلق، سأشرح كل شيء خطوة بخطوة وبصبر.\n";
            }

            return lesson;
        }
    }

    /// <summary>
    /// Represents therapeutic companion application
    /// </summary>
    [Serializable]
    public class TherapeuticCompanion
    {
        public List<TherapeuticTechnique> Techniques { get; set; } = new List<TherapeuticTechnique>();
        public Dictionary<string, double> EmotionalSupportLevels { get; set; } = new Dictionary<string, double>();
        public double ProfessionalismLevel { get; set; } = 0.7;

        /// <summary>
        /// Provide therapeutic support
        /// </summary>
        public string ProvideSupport(string emotionalState)
        {
            string support = "أنا هنا لأستمع ومساعدتك. ";

            switch (emotionalState.ToLower())
            {
                case "حزين":
                    support += "الحزن طبيعي ومشاعر مهمة. دعنا نتحدث عما تشعر به.";
                    break;
                case "قلق":
                    support += "القلق يمكن أن يكون مرهقاً. هل ترغب في تعلم تقنيات الاسترخاء؟";
                    break;
                case "غاضب":
                    support += "الغضب شعور قوي. دعنا نجد طرقاً صحية للتعبير عنه.";
                    break;
                default:
                    support += "كيف يمكنني مساعدتك اليوم؟";
                    break;
            }

            return support;
        }
    }

    /// <summary>
    /// Represents creative partner application
    /// </summary>
    [Serializable]
    public class CreativePartner
    {
        public List<CreativeTechnique> Techniques { get; set; } = new List<CreativeTechnique>();
        public Dictionary<string, List<string>> CreativePrompts { get; set; } = new Dictionary<string, List<string>>();
        public double CreativityLevel { get; set; } = 0.9;

        /// <summary>
        /// Generate creative ideas
        /// </summary>
        public List<string> GenerateCreativeIdeas(string topic, int count = 5)
        {
            var ideas = new List<string>();

            for (int i = 0; i < count; i++)
            {
                ideas.Add(GenerateSingleIdea(topic));
            }

            return ideas;
        }

        private string GenerateSingleIdea(string topic)
        {
            var templates = new[]
            {
                "ماذا لو كان {topic} له صوت؟ ماذا سيقول؟",
                "تخيل عالماً حيث {topic} هو القانون الأساسي",
                "كيف سيبدو {topic} لو كان لوحة فنية؟",
                "إذا كان {topic} شخصية، ماذا ستكون صفاتها؟"
            };

            var template = templates[new Random().Next(templates.Length)];
            return template.Replace("{topic}", topic);
        }
    }

    /// <summary>
    /// Represents social advisor application
    /// </summary>
    [Serializable]
    public class SocialAdvisor
    {
        public List<SocialScenario> Scenarios { get; set; } = new List<SocialScenario>();
        public Dictionary<string, double> SocialSkills { get; set; } = new Dictionary<string, double>();
        public double EmpathyLevel { get; set; } = 0.8;

        /// <summary>
        /// Provide social advice
        /// </summary>
        public string ProvideSocialAdvice(string situation)
        {
            string advice = "أفهم الموقف الاجتماعي الذي تواجهه. ";

            if (situation.Contains("خلاف"))
            {
                advice += "في الخلافات، من المهم الاستماع باهتمام ومحاولة فهم وجهة نظر الطرف الآخر.";
            }
            else if (situation.Contains("صداقة"))
            {
                advice += "الصداقات الحقيقية تبني على الثقة والاحترام المتبادل والدعم المستمر.";
            }
            else if (situation.Contains("تواصل"))
            {
                advice += "التواصل الفعال يتطلب الصراحة والصدق والاستماع الجيد.";
            }

            return advice;
        }
    }

    /// <summary>
    /// Represents application recommendation
    /// </summary>
    [Serializable]
    public class ApplicationRecommendation
    {
        public string Application { get; set; }
        public string Description { get; set; }
        public double Confidence { get; set; }
        public List<string> Features { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents student profile
    /// </summary>
    [Serializable]
    public class StudentProfile
    {
        public string Name { get; set; }
        public LearningStyle LearningStyle { get; set; }
        public string CurrentMood { get; set; }
        public List<string> Subjects { get; set; } = new List<string>();
        public double ProgressLevel { get; set; }
    }

    /// <summary>
    /// Learning styles
    /// </summary>
    public enum LearningStyle
    {
        Visual, Auditory, Kinesthetic, Reading
    }

    /// <summary>
    /// Represents therapeutic technique
    /// </summary>
    [Serializable]
    public class TherapeuticTechnique
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> Steps { get; set; } = new List<string>();
        public double Effectiveness { get; set; }
    }

    /// <summary>
    /// Represents creative technique
    /// </summary>
    [Serializable]
    public class CreativeTechnique
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> Instructions { get; set; } = new List<string>();
        public CreativeType Type { get; set; }
    }

    /// <summary>
    /// Represents social scenario
    /// </summary>
    [Serializable]
    public class SocialScenario
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public List<string> PossibleResponses { get; set; } = new List<string>();
        public string BestResponse { get; set; }
        public string Rationale { get; set; }
    }

    // ==================== Quantum Relativity Types ====================

    /// <summary>
    /// Represents a relativistic field
    /// </summary>
    [Serializable]
    public class RelativisticField
    {
        public string Name { get; set; }
        public double FieldStrength { get; set; }
        public double Curvature { get; set; }
        public double MetricTensor { get; set; }
        public List<string> AffectedWords { get; set; } = new List<string>();
        public Dictionary<string, double> FieldValues { get; set; } = new Dictionary<string, double>();
    }

    /// <summary>
    /// Result of advanced wave function calculation
    /// </summary>
    [Serializable]
    public class AdvancedWaveFunctionResult
    {
        public string Text { get; set; }
        public SemanticWaveFunction SemanticWaveFunction { get; set; }
        public ProbabilityAmplitude ProbabilityAmplitude { get; set; }
        public QuantumCoherence QuantumCoherence { get; set; }
        public SemanticEntanglementMatrix EntanglementMatrix { get; set; }
        public List<SuperpositionState> SuperpositionStates { get; set; } = new List<SuperpositionState>();
        public WaveFunctionCollapse WaveFunctionCollapse { get; set; }
        public QuantumUncertainty QuantumUncertainty { get; set; }
        public double SemanticProbability { get; set; }
        public QuantumInterference QuantumInterference { get; set; }
        public CoherenceDecoherence CoherenceDecoherence { get; set; }
    }

    /// <summary>
    /// Represents a semantic wave function
    /// </summary>
    [Serializable]
    public class SemanticWaveFunction
    {
        public System.Numerics.Complex[] Amplitudes { get; set; }
        public double[] Phases { get; set; }
        public double NormalizationFactor { get; set; }
        public double CoherenceLength { get; set; }
        public WavePacket WavePacket { get; set; }
    }

    /// <summary>
    /// Represents probability amplitude
    /// </summary>
    [Serializable]
    public class ProbabilityAmplitude
    {
        public double[] Probabilities { get; set; }
        public double TotalProbability { get; set; }
        public double MaxProbability { get; set; }
        public double[] ProbabilityDistribution { get; set; }
        public double Entropy { get; set; }
        public double InformationContent { get; set; }
    }

    /// <summary>
    /// Represents quantum coherence
    /// </summary>
    [Serializable]
    public class QuantumCoherence
    {
        public System.Numerics.Complex[,] CoherenceMatrix { get; set; }
        public double CoherenceStrength { get; set; }
        public double DecoherenceRate { get; set; }
        public double CoherenceTime { get; set; }
        public double Purity { get; set; }
        public double Fidelity { get; set; }
        public double EntanglementMeasure { get; set; }
    }

    /// <summary>
    /// Represents semantic entanglement matrix
    /// </summary>
    [Serializable]
    public class SemanticEntanglementMatrix
    {
        public double[,] Matrix { get; set; }
        public string[] Words { get; set; }
        public double OverallEntanglement { get; set; }
        public List<EntanglementPair> CriticalPairs { get; set; } = new List<EntanglementPair>();
        public List<EntanglementCluster> EntanglementClusters { get; set; } = new List<EntanglementCluster>();
    }

    /// <summary>
    /// Represents an entanglement pair
    /// </summary>
    [Serializable]
    public class EntanglementPair
    {
        public string Word1 { get; set; }
        public string Word2 { get; set; }
        public double EntanglementStrength { get; set; }
        public double Criticality { get; set; }
    }

    /// <summary>
    /// Represents an entanglement cluster
    /// </summary>
    [Serializable]
    public class EntanglementCluster
    {
        public List<string> Words { get; set; } = new List<string>();
        public double ClusterStrength { get; set; }
        public double InternalCohesion { get; set; }
        public List<string> ClusterMeanings { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents a superposition state
    /// </summary>
    [Serializable]
    public class SuperpositionState
    {
        public string Word { get; set; }
        public int Position { get; set; }
        public List<string> PossibleMeanings { get; set; } = new List<string>();
        public Dictionary<string, double> SuperpositionCoefficients { get; set; } = new Dictionary<string, double>();
        public double CollapseProbability { get; set; }
        public string MeasurementBasis { get; set; }
        public List<string> EntanglementPartners { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents wave function collapse
    /// </summary>
    [Serializable]
    public class WaveFunctionCollapse
    {
        public string Text { get; set; }
        public List<SuperpositionState> SuperpositionStates { get; set; } = new List<SuperpositionState>();
        public List<CollapseTrigger> CollapseTriggers { get; set; } = new List<CollapseTrigger>();
        public MeasurementContext MeasurementContext { get; set; }
        public List<EnvironmentalFactor> EnvironmentalFactors { get; set; } = new List<EnvironmentalFactor>();
        public double ObserverEffect { get; set; }
        public QuantumState OptimalCollapseState { get; set; }
        public double CollapseProbability { get; set; }
        public CollapseDynamics CollapseDynamics { get; set; }
        public List<string> FinalStates { get; set; } = new List<string>();
        public double CollapseEfficiency { get; set; }
        public double InformationLoss { get; set; }
        public double DecoherenceEffects { get; set; }
    }

    /// <summary>
    /// Represents a collapse trigger
    /// </summary>
    [Serializable]
    public class CollapseTrigger
    {
        public string TriggerType { get; set; }
        public double TriggerStrength { get; set; }
        public string Description { get; set; }
        public List<string> AffectedWords { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents collapse dynamics
    /// </summary>
    [Serializable]
    public class CollapseDynamics
    {
        public double CollapseSpeed { get; set; }
        public double CollapseDirection { get; set; }
        public List<string> CollapsePath { get; set; } = new List<string>();
        public double StabilityAfterCollapse { get; set; }
    }

    /// <summary>
    /// Represents quantum uncertainty
    /// </summary>
    [Serializable]
    public class QuantumUncertainty
    {
        public string Text { get; set; }
        public double PositionUncertainty { get; set; }
        public double MomentumUncertainty { get; set; }
        public double EnergyUncertainty { get; set; }
        public double TimeUncertainty { get; set; }
        public double HeisenbergUncertainty { get; set; }
        public double QuantumFluctuations { get; set; }
        public double ZeroPointEnergy { get; set; }
        public double[] UncertaintyRelations { get; set; }
        public double HeisenbergProduct { get; set; }
        public double UncertaintyRadius { get; set; }
    }

    /// <summary>
    /// Represents quantum interference
    /// </summary>
    [Serializable]
    public class QuantumInterference
    {
        public string Text { get; set; }
        public List<InterferencePattern> InterferencePatterns { get; set; } = new List<InterferencePattern>();
        public double OverallInterference { get; set; }
        public double CoherenceLength { get; set; }
        public double Visibility { get; set; }
        public double Contrast { get; set; }
        public InterferencePattern Pattern { get; set; }
        public double InterferenceStrength { get; set; }
        public List<string> ConstructiveRegions { get; set; } = new List<string>();
        public List<string> DestructiveRegions { get; set; } = new List<string>();
        public double PhaseDifference { get; set; }
    }

    /// <summary>
    /// Represents interference pattern
    /// </summary>
    [Serializable]
    public class InterferencePattern
    {
        public string PatternType { get; set; }
        public double Intensity { get; set; }
        public double Frequency { get; set; }
        public double Visibility { get; set; }
        public double Contrast { get; set; }
        public int Wave1Index { get; set; }
        public int Wave2Index { get; set; }
        public string InterferenceType { get; set; }
        public double InterferenceStrength { get; set; }
        public double PhaseDifference { get; set; }
        public List<double> ConstructiveRegions { get; set; } = new List<double>();
        public List<double> DestructiveRegions { get; set; } = new List<double>();
    }

    /// <summary>
    /// Represents coherence-decoherence process
    /// </summary>
    [Serializable]
    public class CoherenceDecoherence
    {
        public string Text { get; set; }
        public QuantumCoherence QuantumCoherence { get; set; }
        public List<DecoherenceChannel> DecoherenceChannels { get; set; } = new List<DecoherenceChannel>();
        public double EnvironmentalNoise { get; set; }
        public double DecoherenceRate { get; set; }
        public double CoherenceTime { get; set; }
        public List<DecoherenceChannel> Channels { get; set; } = new List<DecoherenceChannel>();
        public QuantumCoherence InitialCoherence { get; set; }
        public QuantumCoherence FinalCoherence { get; set; }
        public List<RecoveryMechanism> RecoveryMechanisms { get; set; } = new List<RecoveryMechanism>();
        public double DecoherenceTime { get; set; }
        public bool ErrorCorrection { get; set; }
        public bool FaultTolerance { get; set; }
    }

    /// <summary>
    /// Represents recovery mechanism
    /// </summary>
    [Serializable]
    public class RecoveryMechanism
    {
        public string MechanismType { get; set; }
        public double RecoveryRate { get; set; }
        public double Efficiency { get; set; }
        public List<string> RecoverySteps { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents intelligent collapse result
    /// </summary>
    [Serializable]
    public class IntelligentCollapseResult
    {
        public string Text { get; set; }
        public List<QuantumState> PossibleStates { get; set; } = new List<QuantumState>();
        public List<CollapseTrigger> CollapseTriggers { get; set; } = new List<CollapseTrigger>();
        public MeasurementContext MeasurementContext { get; set; }
        public List<EnvironmentalFactor> EnvironmentalFactors { get; set; } = new List<EnvironmentalFactor>();
        public double ObserverEffect { get; set; }
        public QuantumState OptimalCollapseState { get; set; }
        public double CollapseProbability { get; set; }
        public CollapseDynamics CollapseDynamics { get; set; }
        public double CollapseEfficiency { get; set; }
        public double SemanticResolution { get; set; }
        public double QuantumStability { get; set; }
    }

    /// <summary>
    /// Represents environmental factor
    /// </summary>
    [Serializable]
    public class EnvironmentalFactor
    {
        public string FactorType { get; set; }
        public double Influence { get; set; }
        public string Description { get; set; }
        public Dictionary<string, double> Effects { get; set; } = new Dictionary<string, double>();
    }

    /// <summary>
    /// Represents advanced relativity result
    /// </summary>
    [Serializable]
    public class AdvancedRelativityResult
    {
        public string Text { get; set; }
        public SpacetimeCurvature SpacetimeCurvature { get; set; }
        public TimeDilation TimeDilation { get; set; }
        public LengthContraction LengthContraction { get; set; }
        public double MassEnergyEquivalence { get; set; }
        public double RelativisticMomentum { get; set; }
        public RelativisticField LinguisticLorentzTransform { get; set; }
        public CurvatureTensor SemanticTensor { get; set; }
        public double RelativisticInvariance { get; set; }
        public double GravitationalLensing { get; set; }
        public string FrameOfReference { get; set; }
        public double RelativisticEffects { get; set; }
    }

    /// <summary>
    /// Represents spacetime curvature
    /// </summary>
    [Serializable]
    public class SpacetimeCurvature
    {
        public string Text { get; set; }
        public double SemanticMass { get; set; }
        public double LinguisticEnergy { get; set; }
        public double MomentumDensity { get; set; }
        public CurvatureTensor CurvatureTensor { get; set; }
        public double RicciScalar { get; set; }
        public CurvatureTensor Tensor { get; set; }
        public EinsteinTensor EinsteinTensor { get; set; }
        public GeodesicDeviation GeodesicDeviation { get; set; }
        public double CurvatureScalar { get; set; }
        public List<string> CurvedRegions { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents curvature tensor
    /// </summary>
    [Serializable]
    public class CurvatureTensor
    {
        public double[,] Components { get; set; }
        public double Rank { get; set; }
        public double Symmetry { get; set; }
        public List<string> AffectedDimensions { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents Einstein tensor
    /// </summary>
    [Serializable]
    public class EinsteinTensor
    {
        public double[,] Components { get; set; }
        public double Trace { get; set; }
        public double Divergence { get; set; }
        public List<string> FieldEquations { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents geodesic deviation
    /// </summary>
    [Serializable]
    public class GeodesicDeviation
    {
        public double Deviation { get; set; }
        public double TidalForce { get; set; }
        public List<string> GeodesicPaths { get; set; } = new List<string>();
        public double CurvatureEffect { get; set; }
    }

    /// <summary>
    /// Represents time dilation
    /// </summary>
    [Serializable]
    public class TimeDilation
    {
        public double DilationFactor { get; set; }
        public double ProperTime { get; set; }
        public double CoordinateTime { get; set; }
        public double Velocity { get; set; }
        public SimultaneityEffects SimultaneityEffects { get; set; }
    }

    /// <summary>
    /// Represents simultaneity effects
    /// </summary>
    [Serializable]
    public class SimultaneityEffects
    {
        public double RelativityOfSimultaneity { get; set; }
        public List<string> SimultaneousEvents { get; set; } = new List<string>();
        public double TemporalOrder { get; set; }
        public string ReferenceFrame { get; set; }
    }

    /// <summary>
    /// Represents length contraction
    /// </summary>
    [Serializable]
    public class LengthContraction
    {
        public double ContractionFactor { get; set; }
        public double ProperLength { get; set; }
        public double ContractedLength { get; set; }
        public double Velocity { get; set; }
        public List<string> ContractedDimensions { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents semantic uncertainty result
    /// </summary>
    [Serializable]
    public class SemanticUncertaintyResult
    {
        public string Text { get; set; }
        public double HeisenbergUncertainty { get; set; }
        public double SemanticVariance { get; set; }
        public double ConceptualSpread { get; set; }
        public double InterpretiveAmbiguity { get; set; }
        public double UncertaintyPrinciple { get; set; }
        public double MeasurementLimits { get; set; }
        public double QuantumFluctuations { get; set; }
        public double UncertaintyMinimization { get; set; }
        public double SemanticPrecision { get; set; }
        public double ConceptualClarity { get; set; }
    }

    /// <summary>
    /// Represents advanced physics simulation result
    /// </summary>
    [Serializable]
    public class AdvancedPhysicsSimulationResult
    {
        public string Text { get; set; }
        public QuantumFieldSimulation QuantumFieldSimulation { get; set; }
        public RelativisticDynamics RelativisticDynamics { get; set; }
        public WaveParticleDuality WaveParticleDuality { get; set; }
        public QuantumTunneling QuantumTunneling { get; set; }
        public EntanglementSwapping EntanglementSwapping { get; set; }
        public DecoherenceProcess DecoherenceProcess { get; set; }
        public MeasurementBackAction MeasurementBackAction { get; set; }
        public QuantumEraser QuantumEraser { get; set; }
        public double SimulationAccuracy { get; set; }
        public double PhysicalConsistency { get; set; }
        public TheoreticalValidation TheoreticalValidation { get; set; }
    }

    /// <summary>
    /// Represents quantum field simulation
    /// </summary>
    [Serializable]
    public class QuantumFieldSimulation
    {
        public double FieldStrength { get; set; }
        public List<string> FieldModes { get; set; } = new List<string>();
        public double VacuumEnergy { get; set; }
        public List<string> VirtualParticles { get; set; } = new List<string>();
        public double FieldFluctuations { get; set; }
    }

    /// <summary>
    /// Represents relativistic dynamics
    /// </summary>
    [Serializable]
    public class RelativisticDynamics
    {
        public double RelativisticEnergy { get; set; }
        public double RelativisticMomentum { get; set; }
        public double FourVelocity { get; set; }
        public double ProperAcceleration { get; set; }
        public List<string> Worldline { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents wave-particle duality
    /// </summary>
    [Serializable]
    public class WaveParticleDuality
    {
        public double WaveNature { get; set; }
        public double ParticleNature { get; set; }
        public double Complementarity { get; set; }
        public List<string> DualManifestations { get; set; } = new List<string>();
        public double DualityStrength { get; set; }
    }

    /// <summary>
    /// Represents quantum tunneling
    /// </summary>
    [Serializable]
    public class QuantumTunneling
    {
        public double TunnelingProbability { get; set; }
        public double BarrierHeight { get; set; }
        public double BarrierWidth { get; set; }
        public double ParticleEnergy { get; set; }
        public List<string> TunnellingPaths { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents entanglement swapping
    /// </summary>
    [Serializable]
    public class EntanglementSwapping
    {
        public List<string> EntangledPairs { get; set; } = new List<string>();
        public double SwappingEfficiency { get; set; }
        public List<string> SwappingChannels { get; set; } = new List<string>();
        public double FidelityTransfer { get; set; }
    }

    /// <summary>
    /// Represents decoherence process
    /// </summary>
    [Serializable]
    public class DecoherenceProcess
    {
        public double DecoherenceRate { get; set; }
        public List<string> DecoherenceSources { get; set; } = new List<string>();
        public double CoherenceLoss { get; set; }
        public List<string> IsolationMethods { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents measurement back-action
    /// </summary>
    [Serializable]
    public class MeasurementBackAction
    {
        public double BackActionStrength { get; set; }
        public List<string> MeasurementEffects { get; set; } = new List<string>();
        public double SystemDisturbance { get; set; }
        public List<string> CompensationMethods { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents quantum eraser
    /// </summary>
    [Serializable]
    public class QuantumEraser
    {
        public double ErasingEfficiency { get; set; }
        public List<string> ErasedInformation { get; set; } = new List<string>();
        public double RecoveryRate { get; set; }
        public List<string> ErasingMethods { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents theoretical validation
    /// </summary>
    [Serializable]
    public class TheoreticalValidation
    {
        public double TheoryAgreement { get; set; }
        public List<string> ValidatedTheories { get; set; } = new List<string>();
        public double PredictionAccuracy { get; set; }
        public List<string> ValidationMethods { get; set; } = new List<string>();
    }

    /// <summary>
    /// Represents a wave packet
    /// </summary>
    [Serializable]
    public class WavePacket
    {
        public double CentralFrequency { get; set; }
        public double PacketWidth { get; set; }
        public double GroupVelocity { get; set; }
        public double PhaseVelocity { get; set; }
        public double Dispersion { get; set; }
    }

    /// <summary>
    /// Represents training statistics for the linguistic system
    /// </summary>
    [Serializable]
    public class TrainingStatistics
    {
        public int TotalEntries { get; set; }
        public int ProcessedEntries { get; set; }
        public int UnprocessedEntries { get; set; }
        public double ModelSizeMB { get; set; }
        public DateTime LastTrainingTime { get; set; }
        public double TrainingAccuracy { get; set; }
        public int TrainingEpochs { get; set; }
        public double TrainingLoss { get; set; }
        public TimeSpan TrainingDuration { get; set; }
        public Dictionary<string, double> LanguageDistribution { get; set; } = new Dictionary<string, double>();
        public Dictionary<string, int> CategoryDistribution { get; set; } = new Dictionary<string, int>();
        public List<string> TrainingFiles { get; set; } = new List<string>();
        
        // Added properties for compatibility with TrainingTab.cs
        public int TotalSamples 
        { 
            get => TotalEntries; 
            set => TotalEntries = value; 
        }
        
        public int ProcessedSamples 
        { 
            get => ProcessedEntries; 
            set => ProcessedEntries = value; 
        }
        
        public TimeSpan TrainingTime 
        { 
            get => TrainingDuration; 
            set => TrainingDuration = value; 
        }
        
        public double Accuracy 
        { 
            get => TrainingAccuracy; 
            set => TrainingAccuracy = value; 
        }
    }
}