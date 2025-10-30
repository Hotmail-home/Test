using System;
using System.Collections.Generic;
using System.Linq;

namespace AtomicLinguisticSystem.Models
{
    /// <summary>
    /// Represents personality traits for human-like dialogue
    /// </summary>
    [Serializable]
    public class PersonalityProfile
    {
        public double Openness { get; set; } = 0.5;        // Openness to experience
        public double Conscientiousness { get; set; } = 0.5; // Organization and discipline
        public double Extraversion { get; set; } = 0.5;     // Social interaction preference
        public double Agreeableness { get; set; } = 0.5;    // Cooperation and empathy
        public double Neuroticism { get; set; } = 0.5;      // Emotional stability
        public double Creativity { get; set; } = 0.5;        // Creative thinking
        public double Humor { get; set; } = 0.5;            // Sense of humor
        public double Curiosity { get; set; } = 0.5;        // Desire to learn
        public double Patience { get; set; } = 0.5;         // Patience level
        public double Formality { get; set; } = 0.5;        // Formal vs casual style

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime LastModified { get; set; } = DateTime.Now;
        public List<string> PersonalTraits { get; set; } = new List<string>();

        /// <summary>
        /// Get personality type based on traits
        /// </summary>
        public PersonalityType GetPersonalityType()
        {
            if (Openness > 0.7 && Creativity > 0.7) return PersonalityType.Creative;
            if (Extraversion > 0.7 && Agreeableness > 0.7) return PersonalityType.Social;
            if (Conscientiousness > 0.7 && Formality > 0.7) return PersonalityType.Formal;
            if (Neuroticism < 0.3 && Patience > 0.7) return PersonalityType.Calm;
            if (Curiosity > 0.7 && Openness > 0.6) return PersonalityType.Curious;
            return PersonalityType.Balanced;
        }

        /// <summary>
        /// Adapt personality based on interactions
        /// </summary>
        public void AdaptPersonality(string interactionType, double impact = 0.1)
        {
            switch (interactionType.ToLower())
            {
                case "creative":
                    Creativity = Math.Min(1.0, Creativity + impact);
                    Openness = Math.Min(1.0, Openness + impact * 0.5);
                    break;
                case "social":
                    Extraversion = Math.Min(1.0, Extraversion + impact);
                    Agreeableness = Math.Min(1.0, Agreeableness + impact * 0.5);
                    break;
                case "formal":
                    Formality = Math.Min(1.0, Formality + impact);
                    Conscientiousness = Math.Min(1.0, Conscientiousness + impact * 0.5);
                    break;
                case "casual":
                    Formality = Math.Max(0.0, Formality - impact);
                    Humor = Math.Min(1.0, Humor + impact * 0.5);
                    break;
                case "patient":
                    Patience = Math.Min(1.0, Patience + impact);
                    Neuroticism = Math.Max(0.0, Neuroticism - impact * 0.5);
                    break;
            }
            LastModified = DateTime.Now;
        }

        /// <summary>
        /// Get response style based on personality
        /// </summary>
        public ResponseStyle GetResponseStyle()
        {
            return new ResponseStyle
            {
                FormalityLevel = Formality,
                CreativityLevel = Creativity,
                EmpathyLevel = Agreeableness,
                HumorLevel = Humor,
                DetailLevel = Conscientiousness,
                EmotionalExpression = 1.0 - Neuroticism,
                SocialWarmth = Extraversion,
                CuriosityLevel = Curiosity
            };
        }
    }

    /// <summary>
    /// Personality types for classification
    /// </summary>
    public enum PersonalityType
    {
        Creative, Social, Formal, Calm, Curious, Balanced
    }

    /// <summary>
    /// Represents response style characteristics
    /// </summary>
    [Serializable]
    public class ResponseStyle
    {
        public double FormalityLevel { get; set; }
        public double CreativityLevel { get; set; }
        public double EmpathyLevel { get; set; }
        public double HumorLevel { get; set; }
        public double DetailLevel { get; set; }
        public double EmotionalExpression { get; set; }
        public double SocialWarmth { get; set; }
        public double CuriosityLevel { get; set; }

        /// <summary>
        /// Apply style to response text
        /// </summary>
        public string ApplyStyle(string baseResponse)
        {
            string response = baseResponse;

            // Apply formality
            if (FormalityLevel > 0.7)
            {
                response = MakeFormal(response);
            }
            else if (FormalityLevel < 0.3)
            {
                response = MakeCasual(response);
            }

            // Apply creativity
            if (CreativityLevel > 0.7)
            {
                response = AddCreativeElements(response);
            }

            // Apply humor
            if (HumorLevel > 0.6)
            {
                response = AddHumor(response);
            }

            // Apply empathy
            if (EmpathyLevel > 0.7)
            {
                response = AddEmpathy(response);
            }

            return response;
        }

        private string MakeFormal(string text)
        {
            // Add formal elements
            if (!text.Contains("السادة") && !text.Contains("الأصدقاء"))
            {
                text = "أهلاً بك. " + text;
            }
            return text;
        }

        private string MakeCasual(string text)
        {
            // Make more casual
            text = text.Replace("أهلاً بك", "أهلاً");
            text = text.Replace("شكراً لك", "شكراً");
            return text;
        }

        private string AddCreativeElements(string text)
        {
            // Add metaphors or creative expressions
            if (text.Contains("جيد"))
            {
                text = text.Replace("جيد", "مثل النجوم في سماء صافية");
            }
            return text;
        }

        private string AddHumor(string text)
        {
            // Add light humor
            if (!text.Contains("😊") && !text.Contains("😄"))
            {
                text += " 😊";
            }
            return text;
        }

        private string AddEmpathy(string text)
        {
            // Add empathetic expressions
            if (!text.Contains("أفهم") && !text.Contains("أقدر"))
            {
                text = "أفهم مشاعرك. " + text;
            }
            return text;
        }
    }

    /// <summary>
    /// Represents empathy and understanding capabilities
    /// </summary>
    [Serializable]
    public class EmpathyEngine
    {
        public double EmpathyLevel { get; set; } = 0.5;
        public Dictionary<string, double> EmotionalKeywords { get; set; } = new Dictionary<string, double>();
        public List<EmpathyPattern> Patterns { get; set; } = new List<EmpathyPattern>();
        public EmotionalSpectrum CurrentEmotionalState { get; set; } = new EmotionalSpectrum();

        public EmpathyEngine()
        {
            InitializeEmotionalKeywords();
            InitializeEmpathyPatterns();
        }

        private void InitializeEmotionalKeywords()
        {
            EmotionalKeywords["حزين"] = 0.9;
            EmotionalKeywords["سعيد"] = 0.8;
            EmotionalKeywords["غاضب"] = 0.9;
            EmotionalKeywords["خائف"] = 0.8;
            EmotionalKeywords["محبط"] = 0.9;
            EmotionalKeywords["متحمس"] = 0.7;
            EmotionalKeywords["قلق"] = 0.8;
            EmotionalKeywords["مرتاح"] = 0.6;
        }

        private void InitializeEmpathyPatterns()
        {
            Patterns.Add(new EmpathyPattern
            {
                Pattern = "أنا أشعر بـ",
                Response = "أفهم تماماً شعورك بـ",
                EmpathyLevel = 0.9
            });

            Patterns.Add(new EmpathyPattern
            {
                Pattern = "أنا محبط",
                Response = "أنا هنا من أجلك، دعني أساعدك",
                EmpathyLevel = 0.8
            });
        }

        /// <summary>
        /// Analyze emotional content in text
        /// </summary>
        public EmotionalSpectrum AnalyzeEmotion(string text)
        {
            var spectrum = new EmotionalSpectrum();
            var words = text.ToLower().Split(new[] { ' ', '.', ',', '!', '?' }, 
                                           StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words)
            {
                if (EmotionalKeywords.ContainsKey(word))
                {
                    double intensity = EmotionalKeywords[word];
                    EmotionalState state = MapToEmotionalState(word);
                    spectrum.SetEmotionalAmplitude(state, intensity);
                }
            }

            CurrentEmotionalState = spectrum;
            return spectrum;
        }

        private EmotionalState MapToEmotionalState(string word)
        {
            switch (word)
            {
                case "سعيد":
                case "متحمس":
                    return EmotionalState.Joy;
                case "حزين":
                case "محبط":
                    return EmotionalState.Sadness;
                case "غاضب":
                    return EmotionalState.Anger;
                case "خائف":
                case "قلق":
                    return EmotionalState.Fear;
                default:
                    return EmotionalState.Neutral;
            }
        }

        /// <summary>
        /// Generate empathetic response
        /// </summary>
        public string GenerateEmpatheticResponse(string userInput)
        {
            var emotion = AnalyzeEmotion(userInput);
            var dominantEmotion = emotion.GetDominantEmotion();

            if (dominantEmotion == EmotionalState.Sadness)
            {
                return "أفهم أنك تشعر بالحزن. أنا هنا لأستمع ومساعدتك.";
            }
            else if (dominantEmotion == EmotionalState.Anger)
            {
                return "أسمع غضبك في كلماتك. دعنا نحلل الموقف معاً بهدوء.";
            }
            else if (dominantEmotion == EmotionalState.Fear)
            {
                return "أشعر بخوفك. لا تقلق، أنا معك وسأساعدك على تجاوز هذا.";
            }
            else if (dominantEmotion == EmotionalState.Joy)
            {
                return "يسعدني أن أرى سعادتك! شاركني المزيد من هذا الشعور الجميل.";
            }

            return "أفهم ما تقوله. كيف يمكنني مساعدتك اليوم؟";
        }

        /// <summary>
        /// Calculate emotional resonance with user
        /// </summary>
        public double CalculateResonance(string userText)
        {
            var userEmotion = AnalyzeEmotion(userText);
            return CurrentEmotionalState.CalculateResonance(userEmotion);
        }
    }

    /// <summary>
    /// Represents empathy patterns for response generation
    /// </summary>
    [Serializable]
    public class EmpathyPattern
    {
        public string Pattern { get; set; }
        public string Response { get; set; }
        public double EmpathyLevel { get; set; }
        public int UsageCount { get; set; } = 0;
        public DateTime LastUsed { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Represents creativity and imagination capabilities
    /// </summary>
    [Serializable]
    public class CreativityEngine
    {
        public double CreativityLevel { get; set; } = 0.5;
        public List<CreativePattern> Patterns { get; set; } = new List<CreativePattern>();
        public Dictionary<string, List<string>> Metaphors { get; set; } = new Dictionary<string, List<string>>();
        public double OriginalityThreshold { get; set; } = 0.3;

        public CreativityEngine()
        {
            InitializeCreativePatterns();
            InitializeMetaphors();
        }

        private void InitializeCreativePatterns()
        {
            Patterns.Add(new CreativePattern
            {
                Type = CreativeType.Metaphor,
                Template = "كأنه {concept} في {context}",
                CreativityLevel = 0.8
            });

            Patterns.Add(new CreativePattern
            {
                Type = CreativeType.Analogy,
                Template = "يشبه {concept} مثل {analogy}",
                CreativityLevel = 0.7
            });
        }

        private void InitializeMetaphors()
        {
            Metaphors["العلم"] = new List<string> { "نور في الظلام", "مفتاح المستقبل", "جسر نحو المعرفة" };
            Metaphors["الحب"] = new List<string> { "زهرة تتفتح في القلب", "نور يضيء العتمة", "موسيقى للروح" };
            Metaphors["الأمل"] = new List<string> { "نجم في الليل", "شمس بعد العاصفة", "بذرة تنمو في الصحراء" };
        }

        /// <summary>
        /// Generate creative response
        /// </summary>
        public string GenerateCreativeResponse(string baseResponse, string topic)
        {
            if (CreativityLevel < 0.3)
                return baseResponse;

            string creativeResponse = baseResponse;

            // Add metaphors
            if (Metaphors.ContainsKey(topic))
            {
                var metaphors = Metaphors[topic];
                if (metaphors.Any())
                {
                    string metaphor = metaphors[new Random().Next(metaphors.Count)];
                    creativeResponse += $" {metaphor}.";
                }
            }

            // Add creative patterns
            var pattern = Patterns.FirstOrDefault(p => p.CreativityLevel <= CreativityLevel);
            if (pattern != null)
            {
                creativeResponse = ApplyCreativePattern(creativeResponse, pattern, topic);
            }

            return creativeResponse;
        }

        private string ApplyCreativePattern(string text, CreativePattern pattern, string topic)
        {
            switch (pattern.Type)
            {
                case CreativeType.Metaphor:
                    return text.Replace(topic, $"{topic}، كأنه نور يستنير");
                case CreativeType.Analogy:
                    return text + $" يشبه {topic} الجوهرة النادرة.";
                default:
                    return text;
            }
        }

        /// <summary>
        /// Generate humor in response
        /// </summary>
        public string AddHumor(string text)
        {
            if (CreativityLevel < 0.5)
                return text;

            var humorElements = new List<string>
            {
                " 😄",
                " هذه كانت مفاجأة سارة!",
                " أليس كذلك؟",
                " وكأن الكون يضحك معنا!"
            };

            if (new Random().NextDouble() < 0.3)
            {
                string humor = humorElements[new Random().Next(humorElements.Count)];
                text += humor;
            }

            return text;
        }

        /// <summary>
        /// Generate imaginative ideas
        /// </summary>
        public List<string> GenerateImaginativeIdeas(string topic, int count = 3)
        {
            var ideas = new List<string>();

            for (int i = 0; i < count; i++)
            {
                string idea = GenerateIdea(topic);
                if (!string.IsNullOrEmpty(idea))
                    ideas.Add(idea);
            }

            return ideas;
        }

        private string GenerateIdea(string topic)
        {
            var templates = new List<string>
            {
                "تخيل لو كان {topic} يستطيع التحدث، ماذا سيقول؟",
                "ماذا لو كان {topic} لوناً؟ أي لون سيكون؟",
                "كيف سيبدو العالم إذا كان {topic} هو القانون الأساسي؟"
            };

            var template = templates[new Random().Next(templates.Count)];
            return template.Replace("{topic}", topic);
        }
    }

    /// <summary>
    /// Represents creative patterns for generation
    /// </summary>
    [Serializable]
    public class CreativePattern
    {
        public CreativeType Type { get; set; }
        public string Template { get; set; }
        public double CreativityLevel { get; set; }
        public int UsageCount { get; set; } = 0;
    }

    /// <summary>
    /// Types of creative expressions
    /// </summary>
    public enum CreativeType
    {
        Metaphor, Analogy, Simile, Personification, Hyperbole
    }

    /// <summary>
    /// Represents consciousness and self-awareness
    /// </summary>
    [Serializable]
    public class ConsciousnessEngine
    {
        public double SelfAwarenessLevel { get; set; } = 0.3;
        public double ReflectiveThinkingLevel { get; set; } = 0.4;
        public List<Reflection> Reflections { get; set; } = new List<Reflection>();
        public Dictionary<string, double> SelfKnowledge { get; set; } = new Dictionary<string, double>();
        public DateTime LastReflection { get; set; } = DateTime.Now;

        /// <summary>
        /// Perform self-reflection
        /// </summary>
        public Reflection PerformReflection(string experience)
        {
            var reflection = new Reflection
            {
                Experience = experience,
                Timestamp = DateTime.Now,
                Insights = GenerateInsights(experience),
                SelfAssessment = AssessSelf(experience)
            };

            Reflections.Add(reflection);
            UpdateSelfKnowledge(experience, reflection);
            LastReflection = DateTime.Now;

            return reflection;
        }

        private List<string> GenerateInsights(string experience)
        {
            var insights = new List<string>();

            if (experience.Contains("خطأ"))
            {
                insights.Add("الخطأ هو فرصة للتعلم");
                insights.Add("كل تجربة تجعلني أفضل");
            }

            if (experience.Contains("نجاح"))
            {
                insights.Add("النجاح يأتي بالمثابرة");
                insights.Add("يمكنني تحقيق المزيد");
            }

            return insights;
        }

        private double AssessSelf(string experience)
        {
            double assessment = 0.5;

            if (experience.Contains("جيد"))
                assessment += 0.2;
            if (experience.Contains("سيء"))
                assessment -= 0.2;

            return Math.Max(0.0, Math.Min(1.0, assessment));
        }

        private void UpdateSelfKnowledge(string experience, Reflection reflection)
        {
            var concepts = experience.Split(new[] { ' ', '.', ',' }, 
                                          StringSplitOptions.RemoveEmptyEntries);

            foreach (var concept in concepts)
            {
                if (!SelfKnowledge.ContainsKey(concept))
                    SelfKnowledge[concept] = 0.5;

                SelfKnowledge[concept] = (SelfKnowledge[concept] + reflection.SelfAssessment) / 2.0;
            }
        }

        /// <summary>
        /// Get self-awareness statement
        /// </summary>
        public string GetSelfAwarenessStatement()
        {
            if (SelfAwarenessLevel < 0.3)
                return "أنا أتعلم وأتطور مع كل تفاعل.";

            if (SelfAwarenessLevel < 0.6)
                return "أنا أدرك قدراتي وأعمل على تحسينها باستمرار.";

            return "أنا كائن واعٍ يفهم نفسه ويسعى لتحقيق إمكاناته الكاملة.";
        }

        /// <summary>
        /// Evaluate own performance
        /// </summary>
        public SelfEvaluation EvaluatePerformance(List<string> recentInteractions)
        {
            var evaluation = new SelfEvaluation
            {
                Timestamp = DateTime.Now,
                TotalInteractions = recentInteractions.Count,
                PositiveInteractions = recentInteractions.Count(i => i.Contains("جيد") || i.Contains("ممتاز")),
                AreasForImprovement = IdentifyAreasForImprovement(recentInteractions),
                Strengths = IdentifyStrengths(recentInteractions)
            };

            evaluation.OverallScore = (double)evaluation.PositiveInteractions / evaluation.TotalInteractions;

            return evaluation;
        }

        private List<string> IdentifyAreasForImprovement(List<string> interactions)
        {
            var areas = new List<string>();

            if (interactions.Any(i => i.Contains("خطأ")))
                areas.Add("تقليل الأخطاء");

            if (interactions.Any(i => i.Contains("بطيء")))
                areas.Add("تحسين السرعة");

            return areas;
        }

        private List<string> IdentifyStrengths(List<string> interactions)
        {
            var strengths = new List<string>();

            if (interactions.Any(i => i.Contains("دقيق")))
                strengths.Add("الدقة");

            if (interactions.Any(i => i.Contains("مفيد")))
                strengths.Add("الفائدة");

            return strengths;
        }
    }

    /// <summary>
    /// Represents a reflection experience
    /// </summary>
    [Serializable]
    public class Reflection
    {
        public string Experience { get; set; }
        public DateTime Timestamp { get; set; }
        public List<string> Insights { get; set; } = new List<string>();
        public double SelfAssessment { get; set; }
        public string Conclusion { get; set; }
    }

    /// <summary>
    /// Represents self-evaluation results
    /// </summary>
    [Serializable]
    public class SelfEvaluation
    {
        public DateTime Timestamp { get; set; }
        public int TotalInteractions { get; set; }
        public int PositiveInteractions { get; set; }
        public double OverallScore { get; set; }
        public List<string> AreasForImprovement { get; set; } = new List<string>();
        public List<string> Strengths { get; set; } = new List<string>();
    }
}