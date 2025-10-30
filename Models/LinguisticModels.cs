using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AtomicLinguisticSystem.Models
{
    /// <summary>
    /// Linguistic models for text analysis and processing
    /// </summary>
    public static class LinguisticModels
    {
        /// <summary>
        /// Detect language of the given text
        /// </summary>
        public static Language DetectLanguage(string text)
        {
            if (string.IsNullOrEmpty(text)) return Language.Mixed;
            
            int arabicChars = text.Count(c => c >= 0x0600 && c <= 0x06FF);
            int englishChars = text.Count(c => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'));
            int chineseChars = text.Count(c => c >= 0x4E00 && c <= 0x9FFF);
            int frenchChars = text.Count(c => "àâäçéèêëïîôöùûüÿ".Contains(c.ToString().ToLower()));
            int germanChars = text.Count(c => "äöüß".Contains(c.ToString().ToLower()));
            int spanishChars = text.Count(c => "ñáéíóúü".Contains(c.ToString().ToLower()));
            
            int totalChars = text.Length;
            
            if (arabicChars > totalChars * 0.3) return Language.Arabic;
            if (englishChars > totalChars * 0.3) return Language.English;
            if (chineseChars > totalChars * 0.3) return Language.Chinese;
            if (frenchChars > totalChars * 0.1) return Language.French;
            if (germanChars > totalChars * 0.1) return Language.German;
            if (spanishChars > totalChars * 0.1) return Language.Spanish;
            
            return Language.Mixed;
        }
        
        /// <summary>
        /// Detect type of linguistic atom
        /// </summary>
        public static AtomType DetectAtomType(string text)
        {
            if (string.IsNullOrEmpty(text)) return AtomType.Symbol;
            
            // Check for numbers
            if (Regex.IsMatch(text, @"^\d+(\.\d+)?$")) return AtomType.Number;
            
            // Check for mathematical expressions
            if (Regex.IsMatch(text, @"[+\-*/=<>]|\^|sqrt|sin|cos|tan|log|π|∫|∑|∏")) return AtomType.Mathematical;
            
            // Check for code patterns
            if (IsCodePattern(text)) return AtomType.Code;
            
            // Check for emojis
            if (Regex.IsMatch(text, @"[\u{1F600}-\u{1F64F}]|[\u{1F300}-\u{1F5FF}]|[\u{1F680}-\u{1F6FF}]|[\u{1F1E0}-\u{1F1FF}]|[\u{2600}-\u{26FF}]|[\u{2700}-\u{27BF}]", RegexOptions.Compiled)) return AtomType.Emoji;
            
            // Check for Quranic text (simplified detection)
            if (IsQuranicPattern(text)) return AtomType.Quranic;
            
            // Check for symbols
            if (Regex.IsMatch(text, @"^[^\w\s]$")) return AtomType.Symbol;
            
            // Check for mixed content
            if (HasMixedContent(text)) return AtomType.Mixed;
            
            return AtomType.Word;
        }
        
        /// <summary>
        /// Detect programming language type
        /// </summary>
        public static CodeType DetectCodeType(string text)
        {
            if (string.IsNullOrEmpty(text)) return CodeType.Unknown;
            
            string lowerText = text.ToLower();
            
            // C# patterns
            if (Regex.IsMatch(lowerText, @"using\s+System|public\s+class|namespace\s+\w+|Console\.WriteLine")) return CodeType.CSharp;
            
            // Java patterns
            if (Regex.IsMatch(lowerText, @"import\s+java\.|public\s+class\s+\w+|System\.out\.println")) return CodeType.Java;
            
            // Python patterns
            if (Regex.IsMatch(lowerText, @"import\s+\w+|def\s+\w+\(|print\(|if\s+__name__|self\.")) return CodeType.Python;
            
            // JavaScript patterns
            if (Regex.IsMatch(lowerText, @"function\s+\w+\(|var\s+\w+|console\.log|document\.|window\.|=>")) return CodeType.JavaScript;
            
            // SQL patterns
            if (Regex.IsMatch(lowerText, @"SELECT\s+|FROM\s+|WHERE\s+|INSERT\s+INTO|UPDATE\s+|DELETE\s+FROM")) return CodeType.SQL;
            
            // HTML patterns
            if (Regex.IsMatch(lowerText, @"<[^>]+>|</[^>]+>|<!DOCTYPE|<html|<div|<span")) return CodeType.HTML;
            
            // CSS patterns
            if (Regex.IsMatch(lowerText, @"@\w+|\.\w+\{|#\w+\{|color:|background:|margin:|padding:")) return CodeType.CSS;
            
            return CodeType.Unknown;
        }
        
        /// <summary>
        /// Tokenize text into linguistic atoms
        /// </summary>
        public static List<string> TokenizeText(string text)
        {
            if (string.IsNullOrEmpty(text)) return new List<string>();
            
            List<string> tokens = new List<string>();
            
            // Arabic and English word patterns
            string pattern = @"(\b[\p{L}\p{M}']+\b|[\u0600-\u06FF]+|\d+\.?\d*|[^\w\s])";
            
            foreach (Match match in Regex.Matches(text, pattern, RegexOptions.Compiled))
            {
                string token = match.Value.Trim();
                if (!string.IsNullOrEmpty(token))
                {
                    tokens.Add(token);
                }
            }
            
            return tokens;
        }
        
        /// <summary>
        /// Extract morphemes from a word
        /// </summary>
        public static List<string> ExtractMorphemes(string word, Language language)
        {
            List<string> morphemes = new List<string>();
            
            if (string.IsNullOrEmpty(word)) return morphemes;
            
            switch (language)
            {
                case Language.Arabic:
                    morphemes = ExtractArabicMorphemes(word);
                    break;
                case Language.English:
                    morphemes = ExtractEnglishMorphemes(word);
                    break;
                default:
                    morphemes.Add(word);
                    break;
            }
            
            return morphemes;
        }
        
        /// <summary>
        /// Extract Arabic morphemes (prefixes, roots, suffixes)
        /// </summary>
        private static List<string> ExtractArabicMorphemes(string word)
        {
            List<string> morphemes = new List<string>();
            
            // Common Arabic prefixes
            string[] prefixes = { "ال", "و", "ف", "ب", "ك", "ل", "س", "ي", "ت", "ن", "م" };
            
            // Common Arabic suffixes
            string[] suffixes = { "ة", "ون", "ين", "ات", "ان", "كم", "هن", "ها", "ني", "ك", "ه" };
            
            string remaining = word;
            
            // Extract prefixes
            foreach (string prefix in prefixes.OrderByDescending(p => p.Length))
            {
                if (remaining.StartsWith(prefix))
                {
                    morphemes.Add(prefix);
                    remaining = remaining.Substring(prefix.Length);
                    break;
                }
            }
            
            // Extract suffixes
            foreach (string suffix in suffixes.OrderByDescending(s => s.Length))
            {
                if (remaining.EndsWith(suffix))
                {
                    if (remaining.Length > suffix.Length)
                    {
                        string root = remaining.Substring(0, remaining.Length - suffix.Length);
                        if (!string.IsNullOrEmpty(root))
                            morphemes.Add(root);
                    }
                    morphemes.Add(suffix);
                    remaining = "";
                    break;
                }
            }
            
            // Add remaining part if any
            if (!string.IsNullOrEmpty(remaining))
            {
                morphemes.Add(remaining);
            }
            
            return morphemes.Count > 0 ? morphemes : new List<string> { word };
        }
        
        /// <summary>
        /// Extract English morphemes (prefixes, roots, suffixes)
        /// </summary>
        private static List<string> ExtractEnglishMorphemes(string word)
        {
            List<string> morphemes = new List<string>();
            
            // Common English prefixes
            string[] prefixes = { "un", "re", "in", "dis", "en", "non", "im", "over", "mis", "out", "up", "pre", "anti", "de", "fore", "inter", "mid", "sub", "super", "semi", "auto", "co", "ex", "extra", "hyper", "micro", "multi", "post", "pro", "pseudo", "vice" };
            
            // Common English suffixes
            string[] suffixes = { "ing", "ed", "ly", "es", "s", "tion", "ness", "ment", "ful", "less", "able", "ible", "ous", "ious", "al", "ial", "ic", "ical", "ive", "ary", "ory", "ize", "ise", "fy", "ty", "ity", "ship", "hood", "ward", "wise", "like" };
            
            string lowerWord = word.ToLower();
            string remaining = word;
            
            // Extract prefixes
            foreach (string prefix in prefixes.OrderByDescending(p => p.Length))
            {
                if (lowerWord.StartsWith(prefix))
                {
                    morphemes.Add(word.Substring(0, prefix.Length));
                    remaining = word.Substring(prefix.Length);
                    lowerWord = lowerWord.Substring(prefix.Length);
                    break;
                }
            }
            
            // Extract suffixes
            foreach (string suffix in suffixes.OrderByDescending(s => s.Length))
            {
                if (lowerWord.EndsWith(suffix))
                {
                    if (remaining.Length > suffix.Length)
                    {
                        string root = remaining.Substring(0, remaining.Length - suffix.Length);
                        if (!string.IsNullOrEmpty(root))
                            morphemes.Add(root);
                    }
                    morphemes.Add(word.Substring(word.Length - suffix.Length));
                    remaining = "";
                    break;
                }
            }
            
            // Add remaining part if any
            if (!string.IsNullOrEmpty(remaining))
            {
                morphemes.Add(remaining);
            }
            
            return morphemes.Count > 0 ? morphemes : new List<string> { word };
        }
        
        /// <summary>
        /// Extract stem from a word
        /// </summary>
        public static string ExtractStem(string word, Language language)
        {
            if (string.IsNullOrEmpty(word)) return word;
            
            switch (language)
            {
                case Language.Arabic:
                    return ExtractArabicStem(word);
                case Language.English:
                    return ExtractEnglishStem(word);
                default:
                    return word;
            }
        }
        
        /// <summary>
        /// Extract Arabic stem (simplified)
        /// </summary>
        private static string ExtractArabicStem(string word)
        {
            // Remove common prefixes
            string[] prefixes = { "ال", "و", "ف", "ب", "ك", "ل", "س", "ي", "ت", "ن", "م" };
            string stem = word;
            
            foreach (string prefix in prefixes.OrderByDescending(p => p.Length))
            {
                if (stem.StartsWith(prefix))
                {
                    stem = stem.Substring(prefix.Length);
                    break;
                }
            }
            
            // Remove common suffixes
            string[] suffixes = { "ة", "ون", "ين", "ات", "ان", "كم", "هن", "ها", "ني", "ك", "ه" };
            
            foreach (string suffix in suffixes.OrderByDescending(s => s.Length))
            {
                if (stem.EndsWith(suffix))
                {
                    if (stem.Length > suffix.Length)
                    {
                        stem = stem.Substring(0, stem.Length - suffix.Length);
                    }
                    break;
                }
            }
            
            return string.IsNullOrEmpty(stem) ? word : stem;
        }
        
        /// <summary>
        /// Extract English stem (simplified Porter stemming)
        /// </summary>
        private static string ExtractEnglishStem(string word)
        {
            string stem = word.ToLower();
            
            // Simple stemming rules
            if (stem.EndsWith("ies")) stem = stem.Substring(0, stem.Length - 3) + "y";
            else if (stem.EndsWith("ied")) stem = stem.Substring(0, stem.Length - 3) + "y";
            else if (stem.EndsWith("ying")) stem = stem.Substring(0, stem.Length - 4);
            else if (stem.EndsWith("ing")) stem = stem.Substring(0, stem.Length - 3);
            else if (stem.EndsWith("ly")) stem = stem.Substring(0, stem.Length - 2);
            else if (stem.EndsWith("ed")) stem = stem.Substring(0, stem.Length - 2);
            else if (stem.EndsWith("es")) stem = stem.Substring(0, stem.Length - 2);
            else if (stem.EndsWith("s") && stem.Length > 2) stem = stem.Substring(0, stem.Length - 1);
            
            return stem;
        }
        
        /// <summary>
        /// Extract root from a word (simplified)
        /// </summary>
        public static string ExtractRoot(string word, Language language)
        {
            // This is a simplified implementation
            // In a real system, you would use a comprehensive dictionary
            return ExtractStem(word, language);
        }
        
        /// <summary>
        /// Check if text matches code patterns
        /// </summary>
        private static bool IsCodePattern(string text)
        {
            string[] codePatterns = {
                @"function\s+\w+\s*\(",
                @"def\s+\w+\s*\(",
                @"class\s+\w+",
                @"public\s+class",
                @"import\s+\w+",
                @"using\s+\w+",
                @"if\s*\(",
                @"for\s*\(",
                @"while\s*\(",
                @"@\w+",
                @"<[^>]+>",
                @"\.\w+\s*\{",
                @"console\.",
                @"System\.",
                @"print\s*\("
            };
            
            return codePatterns.Any(pattern => Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase));
        }
        
        /// <summary>
        /// Check if text matches Quranic patterns
        /// </summary>
        private static bool IsQuranicPattern(string text)
        {
            // Simplified Quranic detection
            string[] quranicMarkers = { "بسم الله", "الرحمن الرحيم", "قل هو", "سبحان", "الحمد لله", "لا إله إلا الله" };
            
            return quranicMarkers.Any(marker => text.Contains(marker));
        }
        
        /// <summary>
        /// Check if text has mixed content
        /// </summary>
        private static bool HasMixedContent(string text)
        {
            bool hasArabic = text.Any(c => c >= 0x0600 && c <= 0x06FF);
            bool hasEnglish = text.Any(c => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'));
            bool hasNumbers = text.Any(char.IsDigit);
            bool hasSymbols = text.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));
            
            int contentTypes = 0;
            if (hasArabic) contentTypes++;
            if (hasEnglish) contentTypes++;
            if (hasNumbers) contentTypes++;
            if (hasSymbols) contentTypes++;
            
            return contentTypes > 1;
        }
        
        /// <summary>
        /// Calculate semantic similarity between two texts
        /// </summary>
        public static double CalculateSemanticSimilarity(string text1, string text2)
        {
            if (string.IsNullOrEmpty(text1) || string.IsNullOrEmpty(text2)) return 0.0;
            
            // Simple Jaccard similarity
            var words1 = new HashSet<string>(TokenizeText(text1.ToLower()));
            var words2 = new HashSet<string>(TokenizeText(text2.ToLower()));
            
            if (!words1.Any() || !words2.Any()) return 0.0;
            
            var intersection = words1.Intersect(words2);
            var union = words1.Union(words2);
            
            return (double)intersection.Count() / union.Count();
        }
        
        /// <summary>
        /// Detect sentence boundaries
        /// </summary>
        public static List<int> DetectSentenceBoundaries(string text)
        {
            List<int> boundaries = new List<int>();
            
            if (string.IsNullOrEmpty(text)) return boundaries;
            
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '.' || c == '!' || c == '?' || c == '؛' || c == '؟')
                {
                    // Check if it's end of sentence
                    if (i == text.Length - 1 || char.IsWhiteSpace(text[i + 1]))
                    {
                        boundaries.Add(i + 1);
                    }
                }
            }
            
            return boundaries;
        }
        
        /// <summary>
        /// Detect paragraph boundaries
        /// </summary>
        public static List<int> DetectParagraphBoundaries(string text)
        {
            List<int> boundaries = new List<int>();
            
            if (string.IsNullOrEmpty(text)) return boundaries;
            
            for (int i = 0; i < text.Length - 1; i++)
            {
                if (text[i] == '\n' && text[i + 1] == '\n')
                {
                    boundaries.Add(i + 2);
                }
            }
            
            return boundaries;
        }
        
        /// <summary>
        /// Calculate readability score (simplified Flesch Reading Ease)
        /// </summary>
        public static double CalculateReadabilityScore(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0.0;
            
            var sentences = Regex.Split(text, @"[.!?]+").Where(s => !string.IsNullOrWhiteSpace(s)).Count();
            var words = TokenizeText(text).Count;
            var syllables = CountSyllables(text);
            
            if (sentences == 0 || words == 0) return 0.0;
            
            // Flesch Reading Ease: 206.835 - 1.015 * (words/sentences) - 84.6 * (syllables/words)
            double score = 206.835 - (1.015 * words / sentences) - (84.6 * syllables / words);
            
            return Math.Max(0, Math.Min(100, score));
        }
        
        /// <summary>
        /// Count syllables in text (simplified)
        /// </summary>
        private static int CountSyllables(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            
            var words = TokenizeText(text);
            int syllableCount = 0;
            
            foreach (var word in words)
            {
                syllableCount += CountWordSyllables(word);
            }
            
            return syllableCount;
        }
        
        /// <summary>
        /// Count syllables in a word (simplified)
        /// </summary>
        private static int CountWordSyllables(string word)
        {
            if (string.IsNullOrEmpty(word)) return 0;
            
            word = word.ToLower();
            int syllables = 0;
            
            // Count vowel groups
            bool previousWasVowel = false;
            foreach (char c in word)
            {
                bool isVowel = "aeiouy".Contains(c);
                if (isVowel && !previousWasVowel)
                {
                    syllables++;
                }
                previousWasVowel = isVowel;
            }
            
            // Adjust for silent 'e'
            if (word.EndsWith("e") && syllables > 1)
            {
                syllables--;
            }
            
            return Math.Max(1, syllables);
        }
        
        /// <summary>
        /// Detect sentiment of text (simplified)
        /// </summary>
        public static (double positive, double negative, double neutral) DetectSentiment(string text)
        {
            if (string.IsNullOrEmpty(text)) return (0.0, 0.0, 1.0);
            
            // Simplified sentiment words
            string[] positiveWords = { "good", "great", "excellent", "amazing", "wonderful", "fantastic", "beautiful", "love", "happy", "joy", "excellent", "ممتاز", "رائع", "جميل", "سعيد", "فرح", "حب" };
            string[] negativeWords = { "bad", "terrible", "awful", "horrible", "hate", "sad", "angry", "disappointed", "poor", "worst", "سيء", "فظيع", "مروع", "كره", "حزين", "غاضب", "محبط" };
            
            var words = TokenizeText(text.ToLower());
            int positiveCount = 0;
            int negativeCount = 0;
            
            foreach (var word in words)
            {
                if (positiveWords.Contains(word)) positiveCount++;
                if (negativeWords.Contains(word)) negativeCount++;
            }
            
            int totalSentimentWords = positiveCount + negativeCount;
            int totalWords = words.Count;
            
            if (totalSentimentWords == 0) return (0.0, 0.0, 1.0);
            
            double positive = (double)positiveCount / totalWords;
            double negative = (double)negativeCount / totalWords;
            double neutral = 1.0 - positive - negative;
            
            return (positive, negative, Math.Max(0, neutral));
        }
    }
}