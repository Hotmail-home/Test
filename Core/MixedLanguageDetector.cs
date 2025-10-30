using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// كاشف اللغات المختلطة
    /// MixedLanguageDetector - الكشف عن اللغات المختلطة والرموز المتنوعة في النصوص
    /// </summary>
    public class MixedLanguageDetector
    {
        private readonly Dictionary<string, LanguageProfile> _languageProfiles;
        private readonly Dictionary<string, SymbolProfile> _symbolProfiles;
        private readonly Dictionary<string, EmojiProfile> _emojiProfiles;
        private readonly Dictionary<string, CodeProfile> _codeProfiles;
        private string _defaultLanguage;

        public MixedLanguageDetector()
        {
            _languageProfiles = InitializeLanguageProfiles();
            _symbolProfiles = InitializeSymbolProfiles();
            _emojiProfiles = InitializeEmojiProfiles();
            _codeProfiles = InitializeCodeProfiles();
            _defaultLanguage = "Mixed"; // Default language
        }

        /// <summary>
        /// Set the default language for detection
        /// </summary>
        /// <param name="language">Default language code or name</param>
        public void SetDefaultLanguage(string language)
        {
            if (!string.IsNullOrEmpty(language))
            {
                _defaultLanguage = language;
            }
        }

        /// <summary>
        /// تهيئة ملفات اللغات
        /// </summary>
        private Dictionary<string, LanguageProfile> InitializeLanguageProfiles()
        {
            return new Dictionary<string, LanguageProfile>
            {
                {"العربية", new LanguageProfile 
                { 
                    Name = "العربية",
                    Code = "ar",
                    Script = "Arabic",
                    CharacterRanges = new[] {0x0600, 0x06FF, 0x0750, 0x077F, 0x08A0, 0x08FF},
                    CommonWords = new[] {"في", "من", "إلى", "على", "مع", "هذا", "هذه", "الذي", "التي", "الذين"},
                    Direction = "RTL",
                    Weight = 1.0
                }},
                {"الإنجليزية", new LanguageProfile 
                { 
                    Name = "الإنجليزية",
                    Code = "en",
                    Script = "Latin",
                    CharacterRanges = new[] {0x0041, 0x005A, 0x0061, 0x007A},
                    CommonWords = new[] {"the", "and", "for", "are", "with", "this", "that", "from", "they", "have"},
                    Direction = "LTR",
                    Weight = 1.0
                }},
                {"الفرنسية", new LanguageProfile 
                { 
                    Name = "الفرنسية",
                    Code = "fr",
                    Script = "Latin",
                    CharacterRanges = new[] {0x0041, 0x005A, 0x0061, 0x007A, 0x00C0, 0x00FF},
                    CommonWords = new[] {"le", "de", "et", "pour", "avec", "ce", "dans", "par", "que", "les"},
                    Direction = "LTR",
                    Weight = 0.9
                }},
                {"الألمانية", new LanguageProfile 
                { 
                    Name = "الألمانية",
                    Code = "de",
                    Script = "Latin",
                    CharacterRanges = new[] {0x0041, 0x005A, 0x0061, 0x007A, 0x00C0, 0x00FF},
                    CommonWords = new[] {"der", "die", "und", "in", "den", "von", "zu", "das", "mit", "sich"},
                    Direction = "LTR",
                    Weight = 0.9
                }},
                {"الإسبانية", new LanguageProfile 
                { 
                    Name = "الإسبانية",
                    Code = "es",
                    Script = "Latin",
                    CharacterRanges = new[] {0x0041, 0x005A, 0x0061, 0x007A, 0x00C0, 0x00FF},
                    CommonWords = new[] {"el", "la", "de", "que", "y", "a", "en", "un", "es", "se"},
                    Direction = "LTR",
                    Weight = 0.9
                }},
                {"الفارسية", new LanguageProfile 
                { 
                    Name = "الفارسية",
                    Code = "fa",
                    Script = "Arabic",
                    CharacterRanges = new[] {0x0600, 0x06FF, 0x0750, 0x077F, 0x08A0, 0x08FF, 0xFB50, 0xFDFF, 0xFE70, 0xFEFF},
                    CommonWords = new[] {"و", "به", "از", "که", "را", "در", "برای", "با", "این", "است"},
                    Direction = "RTL",
                    Weight = 0.8
                }},
                {"الأوردو", new LanguageProfile 
                { 
                    Name = "الأوردو",
                    Code = "ur",
                    Script = "Arabic",
                    CharacterRanges = new[] {0x0600, 0x06FF, 0x0750, 0x077F, 0xFB50, 0xFDFF, 0xFE70, 0xFEFF},
                    CommonWords = new[] {"اور", "پر", "سے", "کے", "کی", "کا", "ہے", "میں", "کو", "نے"},
                    Direction = "RTL",
                    Weight = 0.8
                }},
                {"الصينية", new LanguageProfile 
                { 
                    Name = "الصينية",
                    Code = "zh",
                    Script = "Han",
                    CharacterRanges = new[] {0x4E00, 0x9FFF, 0x3400, 0x4DBF, 0x20000, 0x2A6DF},
                    CommonWords = new[] {"的", "是", "在", "了", "和", "有", "我", "他", "她", "它"},
                    Direction = "LTR",
                    Weight = 0.7
                }},
                {"اليابانية", new LanguageProfile 
                { 
                    Name = "اليابانية",
                    Code = "ja",
                    Script = "Mixed",
                    CharacterRanges = new[] {0x3040, 0x309F, 0x30A0, 0x30FF, 0x4E00, 0x9FFF},
                    CommonWords = new[] {"の", "に", "は", "を", "た", "が", "で", "て", "と", "し"},
                    Direction = "LTR",
                    Weight = 0.7
                }},
                {"الروسية", new LanguageProfile 
                { 
                    Name = "الروسية",
                    Code = "ru",
                    Script = "Cyrillic",
                    CharacterRanges = new[] {0x0400, 0x04FF, 0x0500, 0x052F},
                    CommonWords = new[] {"и", "в", "не", "на", "я", "быть", "он", "с", "как", "что"},
                    Direction = "LTR",
                    Weight = 0.8
                }}
            };
        }

        /// <summary>
        /// تهيئة ملفات الرموز
        /// </summary>
        private Dictionary<string, SymbolProfile> InitializeSymbolProfiles()
        {
            return new Dictionary<string, SymbolProfile>
            {
                {"رياضيات", new SymbolProfile 
                { 
                    Name = "رموز رياضية",
                    Category = "Mathematics",
                    Symbols = new[] {"+", "-", "×", "÷", "=", "≠", "≈", "≤", "≥", "∞", "∑", "∏", "∫", "∂", "√", "π", "θ", "α", "β", "γ"},
                    Pattern = @"[\+\-\×\÷\=\≠\≈\≤\≥\∞\∑\∏\∫\∂\√\π\θ\α\β\γ]",
                    Weight = 0.8
                }},
                {"علمية", new SymbolProfile 
                { 
                    Name = "رموز علمية",
                    Category = "Science",
                    Symbols = new[] {"°", "℃", "℉", "℧", "Å", "Ω", "µ", "ν", "τ", "φ", "ψ", "χ", "ρ", "σ", "δ", "ε", "λ", "ξ"},
                    Pattern = @"[°℃℉℧ÅΩµντφψχρσδελξ]",
                    Weight = 0.7
                }},
                {"عملات", new SymbolProfile 
                { 
                    Name = "رموز عملات",
                    Category = "Currency",
                    Symbols = new[] {"$", "€", "£", "¥", "₹", "₽", "₺", "₩", "₪", "₦", "₨", "₡", "₢", "₣", "₤", "₥", "₦", "₧", "₨", "₩"},
                    Pattern = @"[\$\€\£\¥\₹\₽\₺\₩\₪\₦\₨\₡\₢\₣\₤\₥\₦\₧\₨\₩]",
                    Weight = 0.6
                }},
                {"ترقيم", new SymbolProfile 
                { 
                    Name = "رموز ترقيم",
                    Category = "Punctuation",
                    Symbols = new[] {".", ",", ";", ":", "!", "?", "…", "–", "—", "'", "\"", "(", ")", "[", "]", "{", "}", "/", "\\"},
                    Pattern = @"[.,;:!\?…\-\—\'""\(\)\[\]\{}/\\]",
                    Weight = 0.5
                }},
                {"خاصة", new SymbolProfile 
                { 
                    Name = "رموز خاصة",
                    Category = "Special",
                    Symbols = new[] {"@", "#", "%", "&", "*", "^", "|", "~", "`", "<", ">", "©", "®", "™", "§", "¶", "†", "‡", "•", "‰"},
                    Pattern = @"[@#%&\*\^|~`<>©®™§¶†‡•‰]",
                    Weight = 0.6
                }}
            };
        }

        /// <summary>
        /// تهيئة ملفات الإيموجي
        /// </summary>
        private Dictionary<string, EmojiProfile> InitializeEmojiProfiles()
        {
            return new Dictionary<string, EmojiProfile>
            {
                {"وجوه", new EmojiProfile 
                { 
                    Name = "إيموجي الوجوه",
                    Category = "Faces",
                    Emojis = new[] {"😀", "😃", "😄", "😁", "😆", "😅", "😂", "🤣", "😊", "😇", "🙂", "🙃", "😉", "😌", "😍", "🥰", "😘", "😗", "😙", "😚"},
                    EmotionalTone = "إيجابية",
                    Energy = 0.8
                }},
                {"مشاعر", new EmojiProfile 
                { 
                    Name = "إيموجي المشاعر",
                    Category = "Emotions",
                    Emojis = new[] {"❤️", "💕", "💖", "💗", "💓", "💞", "💝", "🔥", "✨", "🌟", "💫", "⭐", "🌠", "☀️", "🌙", "🌈", "⚡", "💥", "💢", "🎯"},
                    EmotionalTone = "عاطفية",
                    Energy = 0.9
                }},
                {"أشياء", new EmojiProfile 
                { 
                    Name = "إيموجي الأشياء",
                    Category = "Objects",
                    Emojis = new[] {"📱", "💻", "⌨️", "🖥️", "🖨️", "🖱️", "🕹️", "🗜️", "💽", "💾", "💿", "📀", "📼", "📷", "📸", "📹", "🎥", "📽️", "🎞️", "📞"},
                    EmotionalTone="حيادية",
                    Energy = 0.5
                }},
                {"طبيعة", new EmojiProfile 
                { 
                    Name = "إيموجي الطبيعة",
                    Category = "Nature",
                    Emojis = new[] {"🌳", "🌲", "🌴", "🌵", "🌾", "🌿", "☘️", "🍀", "🌺", "🌸", "🌼", "🌻", "🌷", "🌹", "🥀", "🌏", "🌍", "🌎", "🌐", "🗺️"},
                    EmotionalTone = "هادئة",
                    Energy = 0.6
                }},
                {"أعلام", new EmojiProfile 
                { 
                    Name = "إيموجي الأعلام",
                    Category = "Flags",
                    Emojis = new[] {"🏳️", "🏴", "🏁", "🚩", "🎌", "🏴‍☠️", "🇦🇨", "🇦🇩", "🇦🇪", "🇦🇫", "🇦🇬", "🇦🇮", "🇦🇱", "🇦🇲", "🇦🇴", "🇦🇶", "🇦🇷", "🇦🇸", "🇦🇹", "🇦🇺"},
                    EmotionalTone = "رسمية",
                    Energy = 0.4
                }}
            };
        }

        /// <summary>
        /// تهيئة ملفات الأكواد
        /// </summary>
        private Dictionary<string, CodeProfile> InitializeCodeProfiles()
        {
            return new Dictionary<string, CodeProfile>
            {
                {"JavaScript", new CodeProfile 
                { 
                    Name = "JavaScript",
                    Language = "JavaScript",
                    Keywords = new[] {"function", "var", "let", "const", "if", "else", "for", "while", "return", "class", "import", "export"},
                    SyntaxPattern = @"function\s+\w+\s*\([^)]*\)\s*\{[^}]*\}",
                    CommentPattern = @"//.*?$|/\*[\s\S]*?\*/",
                    StringPattern = @"'[^']*'|""[^""]*""|`[^`]*`",
                    Weight = 0.9
                }},
                {"Python", new CodeProfile 
                { 
                    Name = "Python",
                    Language = "Python",
                    Keywords = new[] {"def", "class", "if", "elif", "else", "for", "while", "return", "import", "from", "as", "try", "except"},
                    SyntaxPattern = @"def\s+\w+\s*\([^)]*\)\s*:",
                    CommentPattern = @"#.*?$",
                    StringPattern = @"'[^']*'|""[^""]*""|'''[^']*'''|""""""[^""]*""""""",
                    Weight = 0.9
                }},
                {"CSharp", new CodeProfile 
                { 
                    Name = "C#",
                    Language = "CSharp",
                    Keywords = new[] {"public", "private", "class", "void", "int", "string", "if", "else", "for", "foreach", "while", "return"},
                    SyntaxPattern = @"(public|private|internal)\s+\w+\s+\w+\s*\([^)]*\)\s*\{[^}]*\}",
                    CommentPattern = @"//.*?$|/\*[\s\S]*?\*/",
                    StringPattern = @"@?""[^""]*""|'[^']*'",
                    Weight = 0.9
                }},
                {"HTML", new CodeProfile 
                { 
                    Name = "HTML",
                    Language = "HTML",
                    Keywords = new[] {"html", "head", "body", "div", "span", "p", "h1", "h2", "h3", "h4", "h5", "h6", "a", "img", "script"},
                    SyntaxPattern = @"<[^>]+>.*?</[^>]+>|<[^>]+/>",
                    CommentPattern = @"<!--[\s\S]*?-->",
                    StringPattern = @"[""][^""]*[""]|'[^']*'",
                    Weight = 0.8
                }},
                {"CSS", new CodeProfile 
                { 
                    Name = "CSS",
                    Language = "CSS",
                    Keywords = new[] {"color", "background", "margin", "padding", "border", "width", "height", "display", "position", "float"},
                    SyntaxPattern = @"\.\w+\s*\{[^}]*\}|\w+\s*\{[^}]*\}",
                    CommentPattern = @"\/\*[\s\S]*?\*\/",
                    StringPattern = @"[""][^""]*[""]|'[^']*'",
                    Weight = 0.8
                }},
                {"SQL", new CodeProfile 
                { 
                    Name = "SQL",
                    Language = "SQL",
                    Keywords = new[] {"SELECT", "FROM", "WHERE", "INSERT", "UPDATE", "DELETE", "CREATE", "ALTER", "DROP", "JOIN", "INNER", "LEFT", "RIGHT"},
                    SyntaxPattern = @"SELECT\s+.*\s+FROM\s+.*(?:\s+WHERE\s+.*)?;",
                    CommentPattern = @"--.*?$|/\*[\s\S]*?\*/",
                    StringPattern = @"'[^']*'",
                    Weight = 0.8
                }}
            };
        }

        /// <summary>
        /// تحليل النص المختلط
        /// </summary>
        public MixedLanguageAnalysis AnalyzeMixedLanguage(string text)
        {
            var analysis = new MixedLanguageAnalysis
            {
                OriginalText = text,
                DetectedLanguages = new List<DetectedLanguage>(),
                DetectedSymbols = new List<DetectedSymbol>(),
                DetectedEmojis = new List<DetectedEmoji>(),
                DetectedCode = new List<DetectedCode>(),
                LanguageDistribution = new Dictionary<string, double>(),
                MixedLanguageComplexityMetrics = new MixedLanguageComplexityMetrics(),
                Recommendations = new List<string>()
            };

            // كشف اللغات
            analysis.DetectedLanguages = DetectLanguages(text);
            
            // كشف الرموز
            analysis.DetectedSymbols = DetectSymbols(text);
            
            // كشف الإيموجي
            analysis.DetectedEmojis = DetectEmojis(text);
            
            // كشف الأكواد
            analysis.DetectedCode = DetectCode(text);
            
            // حساب توزيع اللغات
            analysis.LanguageDistribution = CalculateLanguageDistribution(text, analysis.DetectedLanguages);
            
            // حساب مقاييس التعقيد
            analysis.MixedLanguageComplexityMetrics = CalculateMixedLanguageComplexityMetrics(analysis);
            
            // إنشاء التوصيات
            analysis.Recommendations = GenerateRecommendations(analysis);

            return analysis;
        }

        /// <summary>
        /// كشف اللغات في النص
        /// </summary>
        private List<DetectedLanguage> DetectLanguages(string text)
        {
            var detectedLanguages = new List<DetectedLanguage>();

            foreach (var profile in _languageProfiles.Values)
            {
                var detection = DetectSingleLanguage(text, profile);
                if (detection.Confidence > 0.1)
                {
                    detectedLanguages.Add(detection);
                }
            }

            return detectedLanguages.OrderByDescending(l => l.Confidence).ToList();
        }

        /// <summary>
        /// كشف لغة واحدة
        /// </summary>
        private DetectedLanguage DetectSingleLanguage(string text, LanguageProfile profile)
        {
            int characterCount = 0;
            int wordCount = 0;
            var positions = new List<int>();

            // عد الحروف الخاصة باللغة
            foreach (char c in text)
            {
                if (IsCharacterInLanguage(c, profile))
                {
                    characterCount++;
                    positions.Add(text.IndexOf(c));
                }
            }

            // عد الكلمات الشائعة
            var words = text.Split(new[] { ' ', '\t', '\n', '.', ',', ';', ':', '!', '?', '(', ')', '[', ']', '{', '}' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string word in words)
            {
                if (profile.CommonWords.Contains(word.ToLower()))
                {
                    wordCount++;
                }
            }

            double characterConfidence = text.Length > 0 ? (double)characterCount / text.Length : 0;
            double wordConfidence = words.Length > 0 ? (double)wordCount / words.Length : 0;
            double overallConfidence = (characterConfidence * 0.7 + wordConfidence * 0.3) * profile.Weight;

            return new DetectedLanguage
            {
                Language = profile.Name,
                Code = profile.Code,
                Script = profile.Script,
                Direction = profile.Direction,
                Confidence = overallConfidence,
                CharacterCount = characterCount,
                WordCount = wordCount,
                Positions = positions,
                SampleText = ExtractSampleText(text, positions)
            };
        }

        /// <summary>
        /// كشف الرموز في النص
        /// </summary>
        private List<DetectedSymbol> DetectSymbols(string text)
        {
            var detectedSymbols = new List<DetectedSymbol>();

            foreach (var profile in _symbolProfiles.Values)
            {
                var matches = Regex.Matches(text, profile.Pattern);
                if (matches.Count > 0)
                {
                    detectedSymbols.Add(new DetectedSymbol
                    {
                        Category = profile.Name,
                        Type = profile.Category,
                        Symbols = matches.Cast<Match>().Select(m => m.Value).Distinct().ToList(),
                        Count = matches.Count,
                        Positions = matches.Cast<Match>().Select(m => m.Index).ToList(),
                        Weight = profile.Weight
                    });
                }
            }

            return detectedSymbols.OrderByDescending(s => s.Count).ToList();
        }

        /// <summary>
        /// كشف الإيموجي في النص
        /// </summary>
        private List<DetectedEmoji> DetectEmojis(string text)
        {
            var detectedEmojis = new List<DetectedEmoji>();

            foreach (var profile in _emojiProfiles.Values)
            {
                var foundEmojis = new List<string>();
                var positions = new List<int>();

                foreach (string emoji in profile.Emojis)
                {
                    int index = text.IndexOf(emoji);
                    while (index != -1)
                    {
                        foundEmojis.Add(emoji);
                        positions.Add(index);
                        index = text.IndexOf(emoji, index + 1);
                    }
                }

                if (foundEmojis.Any())
                {
                    detectedEmojis.Add(new DetectedEmoji
                    {
                        Category = profile.Name,
                        Type = profile.Category,
                        Emojis = foundEmojis.Distinct().ToList(),
                        Count = foundEmojis.Count,
                        Positions = positions,
                        EmotionalTone = profile.EmotionalTone,
                        Energy = profile.Energy
                    });
                }
            }

            return detectedEmojis.OrderByDescending(e => e.Count).ToList();
        }

        /// <summary>
        /// كشف الأكواد في النص
        /// </summary>
        private List<DetectedCode> DetectCode(string text)
        {
            var detectedCode = new List<DetectedCode>();

            foreach (var profile in _codeProfiles.Values)
            {
                var syntaxMatches = Regex.Matches(text, profile.SyntaxPattern, RegexOptions.Multiline);
                var keywordMatches = Regex.Matches(text, $@"\b({string.Join("|", profile.Keywords)})\b", RegexOptions.IgnoreCase);

                if (syntaxMatches.Count > 0 || keywordMatches.Count > 0)
                {
                    detectedCode.Add(new DetectedCode
                    {
                        Language = profile.Language,
                        SyntaxMatches = syntaxMatches.Cast<Match>().Select(m => m.Value).ToList(),
                        KeywordMatches = keywordMatches.Cast<Match>().Select(m => m.Value).ToList(),
                        TotalMatches = syntaxMatches.Count + keywordMatches.Count,
                        Positions = syntaxMatches.Cast<Match>().Select(m => m.Index).Concat(keywordMatches.Cast<Match>().Select(m => m.Index)).ToList(),
                        Confidence = CalculateCodeConfidence(syntaxMatches.Count, keywordMatches.Count, profile.Weight)
                    });
                }
            }

            return detectedCode.OrderByDescending(c => c.Confidence).ToList();
        }

        /// <summary>
        /// حساب توزيع اللغات
        /// </summary>
        private Dictionary<string, double> CalculateLanguageDistribution(string text, List<DetectedLanguage> languages)
        {
            var distribution = new Dictionary<string, double>();
            double totalConfidence = languages.Sum(l => l.Confidence);

            if (totalConfidence > 0)
            {
                foreach (var language in languages)
                {
                    distribution[language.Language] = language.Confidence / totalConfidence;
                }
            }

            return distribution;
        }

        /// <summary>
        /// حساب مقاييس التعقيد
        /// </summary>
        private MixedLanguageComplexityMetrics CalculateMixedLanguageComplexityMetrics(MixedLanguageAnalysis analysis)
        {
            var metrics = new MixedLanguageComplexityMetrics
            {
                LanguageComplexity = CalculateLanguageComplexity(analysis.DetectedLanguages),
                SymbolComplexity = CalculateSymbolComplexity(analysis.DetectedSymbols),
                EmojiComplexity = CalculateEmojiComplexity(analysis.DetectedEmojis),
                CodeComplexity = CalculateCodeComplexity(analysis.DetectedCode),
                OverallComplexity = 0
            };

            metrics.OverallComplexity = (metrics.LanguageComplexity * 0.3 +
                                        metrics.SymbolComplexity * 0.2 +
                                        metrics.EmojiComplexity * 0.2 +
                                        metrics.CodeComplexity * 0.3);

            return metrics;
        }

        /// <summary>
        /// حساب تعقيد اللغات
        /// </summary>
        private double CalculateLanguageComplexity(List<DetectedLanguage> languages)
        {
            if (languages.Count <= 1) return 0.1;
            
            double entropy = 0;
            double totalConfidence = languages.Sum(l => l.Confidence);

            foreach (var language in languages)
            {
                double probability = language.Confidence / totalConfidence;
                if (probability > 0)
                {
                    entropy -= probability * Math.Log(probability);
                }
            }

            return Math.Min(entropy / Math.Log(languages.Count), 1.0);
        }

        /// <summary>
        /// حساب تعقيد الرموز
        /// </summary>
        private double CalculateSymbolComplexity(List<DetectedSymbol> symbols)
        {
            if (!symbols.Any()) return 0;

            double totalSymbols = symbols.Sum(s => s.Count);
            double weightedSum = symbols.Sum(s => s.Count * s.Weight);

            return totalSymbols > 0 ? weightedSum / totalSymbols : 0;
        }

        /// <summary>
        /// حساب تعقيد الإيموجي
        /// </summary>
        private double CalculateEmojiComplexity(List<DetectedEmoji> emojis)
        {
            if (!emojis.Any()) return 0;

            double totalEmojis = emojis.Sum(e => e.Count);
            double energySum = emojis.Sum(e => e.Count * e.Energy);

            return totalEmojis > 0 ? energySum / totalEmojis : 0;
        }

        /// <summary>
        /// حساب تعقيد الأكواد
        /// </summary>
        private double CalculateCodeComplexity(List<DetectedCode> codes)
        {
            if (!codes.Any()) return 0;

            return codes.Average(c => c.Confidence);
        }

        /// <summary>
        /// إنشاء التوصيات
        /// </summary>
        private List<string> GenerateRecommendations(MixedLanguageAnalysis analysis)
        {
            var recommendations = new List<string>();

            if (analysis.DetectedLanguages.Count > 3)
            {
                recommendations.Add("النص يحتوي على عدد كبير من اللغات، قد يؤثر ذلك على الوضوح");
            }

            if (analysis.MixedLanguageComplexityMetrics.OverallComplexity > 0.8)
            {
                recommendations.Add("النص معقد جداً، يُنصح بتبسيطه لتحسين الفهم");
            }

            if (analysis.DetectedEmojis.Any(e => e.EmotionalTone == "عاطفية" && e.Count > 5))
            {
                recommendations.Add("النص يحتوي على many إيموجي عاطفية، قد يكون غير مناسب للسياق الرسمي");
            }

            if (analysis.DetectedCode.Any())
            {
                recommendations.Add("تم اكتشاف أكواد برمجية في النص، يُنصح بفصلها عن النص العادي");
            }

            var dominantLanguage = analysis.LanguageDistribution.OrderByDescending(kv => kv.Value).FirstOrDefault();
            if (!dominantLanguage.Equals(default))
            {
                recommendations.Add($"اللغة المهيمنة في النص هي: {dominantLanguage.Key} ({dominantLanguage.Value:P1})");
            }

            return recommendations;
        }

        /// <summary>
        /// التحقق من أن الحرف ينتمي للغة
        /// </summary>
        private bool IsCharacterInLanguage(char c, LanguageProfile profile)
        {
            for (int i = 0; i < profile.CharacterRanges.Length; i += 2)
            {
                if (c >= profile.CharacterRanges[i] && c <= profile.CharacterRanges[i + 1])
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// استخراج نص عينة
        /// </summary>
        private string ExtractSampleText(string text, List<int> positions)
        {
            if (!positions.Any()) return "";

            var sampleWords = new List<string>();
            var words = text.Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words.Take(5))
            {
                if (word.Length > 2)
                {
                    sampleWords.Add(word);
                }
            }

            return string.Join(" ", sampleWords);
        }

        /// <summary>
        /// حساب ثقة الكود
        /// </summary>
        private double CalculateCodeConfidence(int syntaxMatches, int keywordMatches, double weight)
        {
            double syntaxScore = Math.Min(syntaxMatches / 10.0, 1.0);
            double keywordScore = Math.Min(keywordMatches / 20.0, 1.0);
            
            return (syntaxScore * 0.7 + keywordScore * 0.3) * weight;
        }

        /// <summary>
        /// الحصول على ملخص اللغات
        /// </summary>
        public LanguageSummary GetLanguageSummary(string text)
        {
            var analysis = AnalyzeMixedLanguage(text);
            
            return new LanguageSummary
            {
                OriginalText = text,
                PrimaryLanguage = analysis.DetectedLanguages.OrderByDescending(l => l.Confidence).FirstOrDefault()?.Language ?? "غير محدد",
                LanguageCount = analysis.DetectedLanguages.Count,
                HasSymbols = analysis.DetectedSymbols.Any(),
                HasEmojis = analysis.DetectedEmojis.Any(),
                HasCode = analysis.DetectedCode.Any(),
                Complexity = analysis.MixedLanguageComplexityMetrics.OverallComplexity,
                IsMixed = analysis.DetectedLanguages.Count > 1
            };
        }
    }

    // نماذج البيانات الداعمة
    public class LanguageProfile
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Script { get; set; }
        public int[] CharacterRanges { get; set; }
        public string[] CommonWords { get; set; }
        public string Direction { get; set; }
        public double Weight { get; set; }
    }

    public class SymbolProfile
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public string[] Symbols { get; set; }
        public string Pattern { get; set; }
        public double Weight { get; set; }
    }

    public class EmojiProfile
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public string[] Emojis { get; set; }
        public string EmotionalTone { get; set; }
        public double Energy { get; set; }
    }

    public class CodeProfile
    {
        public string Name { get; set; }
        public string Language { get; set; }
        public string[] Keywords { get; set; }
        public string SyntaxPattern { get; set; }
        public string CommentPattern { get; set; }
        public string StringPattern { get; set; }
        public double Weight { get; set; }
    }

    public class MixedLanguageAnalysis
    {
        public string OriginalText { get; set; }
        public List<DetectedLanguage> DetectedLanguages { get; set; }
        public List<DetectedSymbol> DetectedSymbols { get; set; }
        public List<DetectedEmoji> DetectedEmojis { get; set; }
        public List<DetectedCode> DetectedCode { get; set; }
        public Dictionary<string, double> LanguageDistribution { get; set; }
        public MixedLanguageComplexityMetrics MixedLanguageComplexityMetrics { get; set; }
        public List<string> Recommendations { get; set; }
    }

    public class DetectedLanguage
    {
        public string Language { get; set; }
        public string Code { get; set; }
        public string Script { get; set; }
        public string Direction { get; set; }
        public double Confidence { get; set; }
        public int CharacterCount { get; set; }
        public int WordCount { get; set; }
        public List<int> Positions { get; set; }
        public string SampleText { get; set; }
    }

    public class DetectedSymbol
    {
        public string Category { get; set; }
        public string Type { get; set; }
        public List<string> Symbols { get; set; }
        public int Count { get; set; }
        public List<int> Positions { get; set; }
        public double Weight { get; set; }
    }

    public class DetectedEmoji
    {
        public string Category { get; set; }
        public string Type { get; set; }
        public List<string> Emojis { get; set; }
        public int Count { get; set; }
        public List<int> Positions { get; set; }
        public string EmotionalTone { get; set; }
        public double Energy { get; set; }
    }

    public class DetectedCode
    {
        public string Language { get; set; }
        public List<string> SyntaxMatches { get; set; }
        public List<string> KeywordMatches { get; set; }
        public int TotalMatches { get; set; }
        public List<int> Positions { get; set; }
        public double Confidence { get; set; }
    }

    public class MixedLanguageComplexityMetrics
    {
        public double LanguageComplexity { get; set; }
        public double SymbolComplexity { get; set; }
        public double EmojiComplexity { get; set; }
        public double CodeComplexity { get; set; }
        public double OverallComplexity { get; set; }
    }

    public class LanguageSummary
    {
        public string OriginalText { get; set; }
        public string PrimaryLanguage { get; set; }
        public int LanguageCount { get; set; }
        public bool HasSymbols { get; set; }
        public bool HasEmojis { get; set; }
        public bool HasCode { get; set; }
        public double Complexity { get; set; }
        public bool IsMixed { get; set; }
    }
}