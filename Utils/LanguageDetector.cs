using System;
using System.Collections.Generic;
using System.Linq;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Utils
{
    /// <summary>
    /// Simple language detector based on character patterns
    /// </summary>
    public static class LanguageDetector
    {
        private static readonly Dictionary<string, HashSet<char>> LanguageCharacterSets = new()
        {
            { "Arabic", new HashSet<char>("ابتثجحخدذرزسشصضطظعغفقكلمنهويءآأؤإئابةى".ToCharArray()) },
            { "English", new HashSet<char>("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray()) },
            { "French", new HashSet<char>("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZàâäçéèêëïîôöùûüÿñæœ".ToCharArray()) },
            { "German", new HashSet<char>("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZäöüß".ToCharArray()) },
            { "Spanish", new HashSet<char>("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZñáéíóúü¿¡".ToCharArray()) },
            { "Russian", new HashSet<char>("абвгдеёжзийклмнопрстуфхцчшщъыьэюяАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ".ToCharArray()) },
            { "Chinese", new HashSet<char>("的一是了我不人在他有这个上们来到时大地为子中你说生国年着就那和要她出也得里后自以会家可下而过天去能对小多然于心学么之都好看起发当没成只如事把还用第样道想作种开美总从无情面最女但现前些所同日手又行意动方期它头经长儿回位分爱老因很给名法间斯知世什两次使身者被高已亲其进此话常与活正感".ToCharArray()) },
            { "Japanese", new HashSet<char>("あいうえおかきくけこさしすせそたちつてとなにぬねのはひふへほまみむめもやゆよらりるれろわをんアイウエオカキクケコサシスセソタチツテトナニヌネノハヒフヘホマミムメモヤユヨラリルレロワヲンー".ToCharArray()) },
            { "Urdu", new HashSet<char>("ابپتٹثجچحخدڈذرڑزژسشصضطظعغفقکگلمنںوؤہھءآأؤإئابةىیے".ToCharArray()) },
            { "Persian", new HashSet<char>("ابپتثجچحخدذرزژسشصضطظعغفقکگلمنوهی".ToCharArray()) },
            { "Hebrew", new HashSet<char>("אבגדהוזחטיכלמנסעפצקרשתםןץףך".ToCharArray()) }
        };

        /// <summary>
        /// Detect the language of a given text
        /// </summary>
        /// <param name="text">Text to analyze</param>
        /// <returns>Detected language name</returns>
        public static string Detect(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "Unknown";

            var scores = new Dictionary<string, double>();

            foreach (var language in LanguageCharacterSets)
            {
                int matchingChars = 0;
                int totalChars = 0;

                foreach (char c in text)
                {
                    if (char.IsLetter(c))
                    {
                        totalChars++;
                        if (language.Value.Contains(c))
                        {
                            matchingChars++;
                        }
                    }
                }

                if (totalChars > 0)
                {
                    scores[language.Key] = (double)matchingChars / totalChars;
                }
            }

            if (scores.Any())
            {
                var bestMatch = scores.OrderByDescending(kvp => kvp.Value).First();
                return bestMatch.Value > 0.3 ? bestMatch.Key : "Unknown";
            }

            return "Unknown";
        }

        /// <summary>
        /// Detect language and return as Language enum
        /// </summary>
        /// <param name="text">Text to analyze</param>
        /// <returns>Detected language as enum</returns>
        public static Language DetectLanguage(string text)
        {
            string languageName = Detect(text);
            
            return languageName switch
            {
                "Arabic" => Language.Arabic,
                "English" => Language.English,
                "French" => Language.French,
                "German" => Language.German,
                "Spanish" => Language.Spanish,
                "Russian" => Language.Russian,
                "Chinese" => Language.Chinese,
                "Japanese" => Language.Japanese,
                "Urdu" => Language.Urdu,
                "Persian" => Language.Persian,
                "Hebrew" => Language.Hebrew,
                _ => Language.Unknown
            };
        }

        /// <summary>
        /// Get confidence score for language detection
        /// </summary>
        /// <param name="text">Text to analyze</param>
        /// <param name="language">Language to check</param>
        /// <returns>Confidence score between 0 and 1</returns>
        public static double GetConfidence(string text, string language)
        {
            if (string.IsNullOrWhiteSpace(text) || !LanguageCharacterSets.ContainsKey(language))
                return 0.0;

            var charSet = LanguageCharacterSets[language];
            int matchingChars = 0;
            int totalChars = 0;

            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    totalChars++;
                    if (charSet.Contains(c))
                    {
                        matchingChars++;
                    }
                }
            }

            return totalChars > 0 ? (double)matchingChars / totalChars : 0.0;
        }

        /// <summary>
        /// Get all possible languages with their confidence scores
        /// </summary>
        /// <param name="text">Text to analyze</param>
        /// <returns>Dictionary of language names and confidence scores</returns>
        public static Dictionary<string, double> GetAllPossibilities(string text)
        {
            var results = new Dictionary<string, double>();

            if (string.IsNullOrWhiteSpace(text))
                return results;

            foreach (var language in LanguageCharacterSets)
            {
                double confidence = GetConfidence(text, language.Key);
                if (confidence > 0.1) // Only include languages with some confidence
                {
                    results[language.Key] = confidence;
                }
            }

            return results.OrderByDescending(kvp => kvp.Value)
                         .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }
    }
}