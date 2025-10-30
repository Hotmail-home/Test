using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// Spell correction module for linguistic atoms
    /// </summary>
    public class SpellCorrector
    {
        private readonly Dictionary<Language, Dictionary<string, int>> _dictionaries;
        private readonly Dictionary<Language, Dictionary<string, List<string>>> _suggestions;
        private readonly double _correctionThreshold;
        private readonly int _maxSuggestions;
        
        public SpellCorrector(double correctionThreshold = 0.7, int maxSuggestions = 5)
        {
            _dictionaries = new Dictionary<Language, Dictionary<string, int>>();
            _suggestions = new Dictionary<Language, Dictionary<string, List<string>>>();
            _correctionThreshold = correctionThreshold;
            _maxSuggestions = maxSuggestions;
            
            InitializeDictionaries();
        }
        
        /// <summary>
        /// Initialize dictionaries for different languages
        /// </summary>
        private void InitializeDictionaries()
        {
            // Initialize English dictionary
            _dictionaries[Language.English] = new Dictionary<string, int>();
            _suggestions[Language.English] = new Dictionary<string, List<string>>();
            
            // Initialize Arabic dictionary
            _dictionaries[Language.Arabic] = new Dictionary<string, int>();
            _suggestions[Language.Arabic] = new Dictionary<string, List<string>>();
            
            // Add common words to dictionaries
            AddCommonEnglishWords();
            AddCommonArabicWords();
        }
        
        /// <summary>
        /// Add common English words
        /// </summary>
        private void AddCommonEnglishWords()
        {
            string[] commonWords = {
                "the", "be", "to", "of", "and", "a", "in", "that", "have", "i",
                "it", "for", "not", "on", "with", "he", "as", "you", "do", "at",
                "this", "but", "his", "by", "from", "they", "we", "say", "her", "she",
                "or", "an", "will", "my", "one", "all", "would", "there", "their", "what",
                "so", "up", "out", "if", "about", "who", "get", "which", "go", "me",
                "when", "make", "can", "like", "time", "no", "just", "him", "know", "take",
                "people", "into", "year", "your", "good", "some", "could", "them", "see", "other",
                "than", "then", "now", "look", "only", "come", "its", "over", "think", "also",
                "back", "after", "use", "two", "how", "our", "work", "first", "well", "way",
                "even", "new", "want", "because", "any", "these", "give", "day", "most", "us",
                "is", "was", "are", "been", "has", "had", "were", "said", "did", "having",
                "may", "am"
            };
            
            foreach (string word in commonWords)
            {
                _dictionaries[Language.English][word.ToLower()] = 1;
            }
        }
        
        /// <summary>
        /// Add common Arabic words
        /// </summary>
        private void AddCommonArabicWords()
        {
            string[] commonWords = {
                "في", "من", "إلى", "على", "هذا", "هذه", "ذلك", "تلك", "التي", "الذي",
                "كان", "كانت", "يكون", "تكون", "ليس", "ليست", "مع", "كل", "بعض", "أو",
                "بل", "لكن", "ثم", "حتى", "لو", "إن", "أن", "ما", "لا", "لم",
                "لن", "لما", "لماذا", "كيف", "متى", "أين", "من", "ماذا", "هل", "نعم",
                "لا", "أجل", "بلى", "كلا", "ربما", "قد", "سوف", "سي", "س", "لن",
                "الآن", "هنا", "هناك", "حيث", "حين", "عند", "عندما", "بعد", "قبل", "أمام",
                "خلف", "فوق", "تحت", "يمين", "يسار", "داخل", "خارج", "قريب", "بعيد",
                "صغير", "كبير", "طويل", "قصير", "جديد", "قديم", "جيد", "سيء", "سهل", "صعب",
                "أول", "أخير", "أبيض", "أسود", "أحمر", "أخضر", "أزرق", "أصفر", "جميل", "قبيح",
                "سريع", "بطيء", "قوي", "ضعيف", "غني", "فقير", "صحيح", "خطأ", "حق", "باطل",
                "نور", "ظلام", "حب", "كره", "فرح", "حزن", "أمل", "يأس", "نجاح", "فشل",
                "حياة", "موت", "بدء", "نهاية", "صباح", "مساء", "ليل", "نهار", "شمس", "قمر",
                "سماء", "أرض", "ماء", "نار", "هواء", "تراب", "بحر", "نهر", "جبل", "سهل",
                "شجر", "زهر", "عشب", "طير", "سمك", "حيوان", "إنسان", "رجل", "امرأة", "طفل",
                "أب", "أم", "ابن", "بنت", "أخ", "أخت", "زوج", "زوجة", "بيت", "مدرسة", "جامعة",
                "عمل", "وظيفة", "مال", "وقت", "علم", "معرفة", "فهم", "فكر", "قلب", "عقل",
                "روح", "جسد", "يد", "عين", "أذن", "فم", "أنف", "رأس", "شعر", "وجه",
                "كلام", "صوت", "صمت", "ضحك", "بكاء", "نوم", "يقظة", "أكل", "شرب", "لعب",
                "عمل", "قراءة", "كتابة", "رسم", "غناء", "رقص", "سفر", "إقامة", "وصول", "رحيل"
            };
            
            foreach (string word in commonWords)
            {
                _dictionaries[Language.Arabic][word] = 1;
            }
        }
        
        /// <summary>
        /// Correct spelling of a word
        /// </summary>
        public SpellCorrectionResult CorrectSpelling(string word, Language language)
        {
            if (string.IsNullOrEmpty(word))
                return new SpellCorrectionResult { OriginalWord = word, IsCorrect = false };
            
            // Check if word is already correct
            if (IsWordCorrect(word, language))
                return new SpellCorrectionResult 
                { 
                    OriginalWord = word, 
                    CorrectedWord = word, 
                    IsCorrect = true,
                    Confidence = 1.0
                };
            
            // Get suggestions
            List<string> suggestions = GetSuggestions(word, language);
            
            // Select best suggestion
            string bestSuggestion = suggestions.Any() ? suggestions.First() : word;
            double confidence = CalculateCorrectionConfidence(word, bestSuggestion, language);
            
            return new SpellCorrectionResult
            {
                OriginalWord = word,
                CorrectedWord = bestSuggestion,
                Suggestions = suggestions,
                IsCorrect = false,
                Confidence = confidence
            };
        }
        
        /// <summary>
        /// Check if a word is spelled correctly
        /// </summary>
        public bool IsWordCorrect(string word, Language language)
        {
            if (!_dictionaries.ContainsKey(language))
                return true; // Assume correct if no dictionary available
            
            string normalizedWord = NormalizeWord(word, language);
            return _dictionaries[language].ContainsKey(normalizedWord);
        }
        
        /// <summary>
        /// Get spelling suggestions for a word
        /// </summary>
        public List<string> GetSuggestions(string word, Language language)
        {
            List<string> suggestions = new List<string>();
            
            if (!_dictionaries.ContainsKey(language))
                return suggestions;
            
            string normalizedWord = NormalizeWord(word, language);
            
            // Calculate edit distance for all dictionary words
            var candidates = _dictionaries[language].Keys
                .Select(dictWord => new
                {
                    Word = dictWord,
                    Distance = CalculateEditDistance(normalizedWord, dictWord),
                    Similarity = CalculateSimilarity(normalizedWord, dictWord)
                })
                .Where(c => c.Distance <= Math.Max(2, normalizedWord.Length / 2))
                .OrderBy(c => c.Distance)
                .ThenByDescending(c => c.Similarity)
                .Take(_maxSuggestions);
            
            foreach (var candidate in candidates)
            {
                if (candidate.Similarity >= _correctionThreshold)
                {
                    suggestions.Add(candidate.Word);
                }
            }
            
            return suggestions;
        }
        
        /// <summary>
        /// Normalize word for comparison
        /// </summary>
        private string NormalizeWord(string word, Language language)
        {
            if (string.IsNullOrEmpty(word)) return word;
            
            string normalized = word.ToLower().Trim();
            
            // Remove diacritics for Arabic
            if (language == Language.Arabic)
            {
                normalized = RemoveArabicDiacritics(normalized);
            }
            
            // Remove punctuation
            normalized = Regex.Replace(normalized, @"[^\w\s]", "");
            
            return normalized;
        }
        
        /// <summary>
        /// Remove Arabic diacritics
        /// </summary>
        private string RemoveArabicDiacritics(string text)
        {
            string[] diacritics = { "َ", "ُ", "ِ", "ْ", "ً", "ٌ", "ٍ", "ّ", "ـ" };
            
            foreach (string diacritic in diacritics)
            {
                text = text.Replace(diacritic, "");
            }
            
            return text;
        }
        
        /// <summary>
        /// Calculate Levenshtein edit distance between two strings
        /// </summary>
        private int CalculateEditDistance(string s1, string s2)
        {
            int[,] matrix = new int[s1.Length + 1, s2.Length + 1];
            
            // Initialize matrix
            for (int i = 0; i <= s1.Length; i++)
                matrix[i, 0] = i;
            
            for (int j = 0; j <= s2.Length; j++)
                matrix[0, j] = j;
            
            // Fill matrix
            for (int i = 1; i <= s1.Length; i++)
            {
                for (int j = 1; j <= s2.Length; j++)
                {
                    int cost = (s1[i - 1] == s2[j - 1]) ? 0 : 1;
                    
                    matrix[i, j] = Math.Min(
                        Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                        matrix[i - 1, j - 1] + cost);
                }
            }
            
            return matrix[s1.Length, s2.Length];
        }
        
        /// <summary>
        /// Calculate similarity between two strings
        /// </summary>
        private double CalculateSimilarity(string s1, string s2)
        {
            if (string.IsNullOrEmpty(s1) && string.IsNullOrEmpty(s2)) return 1.0;
            if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2)) return 0.0;
            
            int distance = CalculateEditDistance(s1, s2);
            int maxLength = Math.Max(s1.Length, s2.Length);
            
            return 1.0 - (double)distance / maxLength;
        }
        
        /// <summary>
        /// Calculate correction confidence
        /// </summary>
        private double CalculateCorrectionConfidence(string original, string corrected, Language language)
        {
            if (original == corrected) return 1.0;
            
            double similarity = CalculateSimilarity(
                NormalizeWord(original, language),
                NormalizeWord(corrected, language));
            
            // Adjust confidence based on word frequency
            double frequencyFactor = 1.0;
            if (_dictionaries[language].TryGetValue(corrected, out int frequency))
            {
                frequencyFactor = Math.Min(1.0, frequency / 10.0);
            }
            
            return similarity * frequencyFactor;
        }
        
        /// <summary>
        /// Add word to dictionary
        /// </summary>
        public void AddWordToDictionary(string word, Language language, int frequency = 1)
        {
            if (!_dictionaries.ContainsKey(language))
            {
                _dictionaries[language] = new Dictionary<string, int>();
                _suggestions[language] = new Dictionary<string, List<string>>();
            }
            
            string normalizedWord = NormalizeWord(word, language);
            
            if (_dictionaries[language].ContainsKey(normalizedWord))
            {
                _dictionaries[language][normalizedWord] += frequency;
            }
            else
            {
                _dictionaries[language][normalizedWord] = frequency;
            }
        }
        
        /// <summary>
        /// Remove word from dictionary
        /// </summary>
        public bool RemoveWordFromDictionary(string word, Language language)
        {
            if (!_dictionaries.ContainsKey(language))
                return false;
            
            string normalizedWord = NormalizeWord(word, language);
            return _dictionaries[language].Remove(normalizedWord);
        }
        
        /// <summary>
        /// Get dictionary statistics
        /// </summary>
        public DictionaryStatistics GetStatistics(Language language)
        {
            if (!_dictionaries.ContainsKey(language))
                return new DictionaryStatistics();
            
            var dict = _dictionaries[language];
            
            return new DictionaryStatistics
            {
                TotalWords = dict.Count,
                TotalFrequency = dict.Values.Sum(),
                AverageFrequency = dict.Values.Average(),
                MostFrequentWords = dict.OrderByDescending(kvp => kvp.Value)
                                       .Take(10)
                                       .Select(kvp => kvp.Key)
                                       .ToList()
            };
        }
        
        /// <summary>
        /// Correct spelling in a text
        /// </summary>
        public List<SpellCorrectionResult> CorrectText(string text, Language language)
        {
            List<SpellCorrectionResult> results = new List<SpellCorrectionResult>();
            
            if (string.IsNullOrEmpty(text))
                return results;
            
            var words = LinguisticModels.TokenizeText(text);
            
            foreach (string word in words)
            {
                if (ShouldCheckWord(word))
                {
                    SpellCorrectionResult result = CorrectSpelling(word, language);
                    results.Add(result);
                }
            }
            
            return results;
        }
        
        /// <summary>
        /// Check if a word should be spell-checked
        /// </summary>
        private bool ShouldCheckWord(string word)
        {
            if (string.IsNullOrEmpty(word)) return false;
            if (word.Length < 2) return false;
            if (word.All(char.IsDigit)) return false;
            if (Regex.IsMatch(word, @"^[^\w\s]+$")) return false; // Pure symbols
            
            return true;
        }
        
        /// <summary>
        /// Apply corrections to text
        /// </summary>
        public string ApplyCorrections(string text, List<SpellCorrectionResult> corrections)
        {
            if (string.IsNullOrEmpty(text) || !corrections.Any())
                return text;
            
            string correctedText = text;
            
            foreach (var correction in corrections)
            {
                if (!correction.IsCorrect && !string.IsNullOrEmpty(correction.CorrectedWord))
                {
                    correctedText = correctedText.Replace(correction.OriginalWord, correction.CorrectedWord);
                }
            }
            
            return correctedText;
        }
        
        /// <summary>
        /// Learn from corrections
        /// </summary>
        public void LearnFromCorrection(string original, string corrected, Language language)
        {
            if (string.IsNullOrEmpty(original) || string.IsNullOrEmpty(corrected))
                return;
            
            // Add corrected word to dictionary with higher frequency
            AddWordToDictionary(corrected, language, 2);
            
            // Add original word as a suggestion for the corrected word
            if (!_suggestions.ContainsKey(language))
                _suggestions[language] = new Dictionary<string, List<string>>();
            
            if (!_suggestions[language].ContainsKey(corrected))
                _suggestions[language][corrected] = new List<string>();
            
            if (!_suggestions[language][corrected].Contains(original))
            {
                _suggestions[language][corrected].Add(original);
            }
        }
        
        /// <summary>
        /// Export dictionary to file
        /// </summary>
        public void ExportDictionary(Language language, string filePath)
        {
            if (!_dictionaries.ContainsKey(language))
                return;
            
            using (var writer = new System.IO.StreamWriter(filePath))
            {
                foreach (var kvp in _dictionaries[language].OrderByDescending(kvp => kvp.Value))
                {
                    writer.WriteLine($"{kvp.Key}\t{kvp.Value}");
                }
            }
        }
        
        /// <summary>
        /// Import dictionary from file
        /// </summary>
        public void ImportDictionary(Language language, string filePath)
        {
            if (!System.IO.File.Exists(filePath))
                return;
            
            if (!_dictionaries.ContainsKey(language))
            {
                _dictionaries[language] = new Dictionary<string, int>();
            }
            
            using (var reader = new System.IO.StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split('\t');
                    if (parts.Length >= 2)
                    {
                        string word = parts[0].Trim();
                        if (int.TryParse(parts[1], out int frequency))
                        {
                            _dictionaries[language][word] = frequency;
                        }
                    }
                }
            }
        }
    }
    
    /// <summary>
    /// Result of spell correction
    /// </summary>
    public class SpellCorrectionResult
    {
        public string OriginalWord { get; set; }
        public string CorrectedWord { get; set; }
        public List<string> Suggestions { get; set; } = new List<string>();
        public bool IsCorrect { get; set; }
        public double Confidence { get; set; }
    }
    
    /// <summary>
    /// Dictionary statistics
    /// </summary>
    public class DictionaryStatistics
    {
        public int TotalWords { get; set; }
        public int TotalFrequency { get; set; }
        public double AverageFrequency { get; set; }
        public List<string> MostFrequentWords { get; set; } = new List<string>();
    }
}