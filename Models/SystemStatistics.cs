using System;
using System.Collections.Generic;

namespace AtomicLinguisticSystem.Models
{
    /// <summary>
    /// System-wide statistics and performance metrics
    /// </summary>
    [Serializable]
    public class SystemStatistics
    {
        #region Basic Statistics

        /// <summary>
        /// Total number of processed texts
        /// </summary>
        public long TotalProcessedTexts { get; set; }

        /// <summary>
        /// Total number of processed words
        /// </summary>
        public long TotalProcessedWords { get; set; }

        /// <summary>
        /// Total number of processed characters
        /// </summary>
        public long TotalProcessedCharacters { get; set; }

        /// <summary>
        /// System uptime in seconds
        /// </summary>
        public double UptimeSeconds { get; set; }

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime LastUpdate { get; set; } = DateTime.Now;

        #endregion

        #region Performance Statistics

        /// <summary>
        /// Average processing time per text (milliseconds)
        /// </summary>
        public double AverageProcessingTimeMs { get; set; }

        /// <summary>
        /// Peak processing time (milliseconds)
        /// </summary>
        public double PeakProcessingTimeMs { get; set; }

        /// <summary>
        /// Minimum processing time (milliseconds)
        /// </summary>
        public double MinProcessingTimeMs { get; set; }

        /// <summary>
        /// Total processing operations
        /// </summary>
        public long TotalProcessingOperations { get; set; }

        /// <summary>
        /// Successful processing operations
        /// </summary>
        public long SuccessfulOperations { get; set; }

        /// <summary>
        /// Failed processing operations
        /// </summary>
        public long FailedOperations { get; set; }

        /// <summary>
        /// Success rate (percentage)
        /// </summary>
        public double SuccessRate => TotalProcessingOperations > 0 
            ? (double)SuccessfulOperations / TotalProcessingOperations * 100 
            : 0.0;

        #endregion

        #region Memory Statistics

        /// <summary>
        /// Current memory usage in MB
        /// </summary>
        public double CurrentMemoryUsageMB { get; set; }

        /// <summary>
        /// Peak memory usage in MB
        /// </summary>
        public double PeakMemoryUsageMB { get; set; }

        /// <summary>
        /// Average memory usage in MB
        /// </summary>
        public double AverageMemoryUsageMB { get; set; }

        /// <summary>
        /// Cache size in MB
        /// </summary>
        public double CacheSizeMB { get; set; }

        /// <summary>
        /// Cache hit rate (percentage)
        /// </summary>
        public double CacheHitRate { get; set; }

        #endregion

        #region Language Statistics

        /// <summary>
        /// Statistics by language
        /// </summary>
        public Dictionary<string, LanguageStatistics> LanguageStats { get; set; } = new Dictionary<string, LanguageStatistics>();

        /// <summary>
        /// Most frequently processed language
        /// </summary>
        public string MostFrequentLanguage { get; set; }

        /// <summary>
        /// Number of languages processed
        /// </summary>
        public int LanguagesProcessed => LanguageStats.Count;

        #endregion

        #region Quantum Statistics

        /// <summary>
        /// Total quantum operations performed
        /// </summary>
        public long TotalQuantumOperations { get; set; }

        /// <summary>
        /// Successful quantum operations
        /// </summary>
        public long SuccessfulQuantumOperations { get; set; }

        /// <summary>
        /// Quantum coherence rate (percentage)
        /// </summary>
        public double QuantumCoherenceRate { get; set; }

        /// <summary>
        /// Average entanglement strength
        /// </summary>
        public double AverageEntanglementStrength { get; set; }

        /// <summary>
        /// Total collapsed wave functions
        /// </summary>
        public long TotalCollapsedWaveFunctions { get; set; }

        #endregion

        #region AI Statistics

        /// <summary>
        /// Total AI processing operations
        /// </summary>
        public long TotalAIOperations { get; set; }

        /// <summary>
        /// Successful AI operations
        /// </summary>
        public long SuccessfulAIOperations { get; set; }

        /// <summary>
        /// Average AI confidence score
        /// </summary>
        public double AverageAIConfidence { get; set; }

        /// <summary>
        /// Total intelligent corrections made
        /// </summary>
        public long TotalIntelligentCorrections { get; set; }

        /// <summary>
        /// AI accuracy rate (percentage)
        /// </summary>
        public double AIAccuracyRate => TotalAIOperations > 0 
            ? (double)SuccessfulAIOperations / TotalAIOperations * 100 
            : 0.0;

        #endregion

        #region Error Statistics

        /// <summary>
        /// Statistics by error type
        /// </summary>
        public Dictionary<string, long> ErrorCounts { get; set; } = new Dictionary<string, long>();

        /// <summary>
        /// Most common error
        /// </summary>
        public string MostCommonError { get; set; }

        /// <summary>
        /// Total error count
        /// </summary>
        public long TotalErrors => FailedOperations;

        /// <summary>
        /// Error rate (percentage)
        /// </summary>
        public double ErrorRate => TotalProcessingOperations > 0 
            ? (double)FailedOperations / TotalProcessingOperations * 100 
            : 0.0;

        #endregion

        #region User Statistics

        /// <summary>
        /// Total number of unique users
        /// </summary>
        public int UniqueUsers { get; set; }

        /// <summary>
        /// Total number of sessions
        /// </summary>
        public long TotalSessions { get; set; }

        /// <summary>
        /// Average session duration in minutes
        /// </summary>
        public double AverageSessionDurationMinutes { get; set; }

        /// <summary>
        /// Statistics by user
        /// </summary>
        public Dictionary<string, UserStatistics> UserStats { get; set; } = new Dictionary<string, UserStatistics>();

        #endregion

        #region Constructor

        public SystemStatistics()
        {
            InitializeDefaults();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Update statistics with new processing data
        /// </summary>
        public void UpdateProcessingStats(long wordsProcessed, long charactersProcessed, double processingTimeMs, bool success)
        {
            TotalProcessedWords += wordsProcessed;
            TotalProcessedCharacters += charactersProcessed;
            TotalProcessingOperations++;
            
            if (success)
            {
                SuccessfulOperations++;
            }
            else
            {
                FailedOperations++;
            }

            // Update processing time statistics
            if (processingTimeMs > 0)
            {
                if (PeakProcessingTimeMs == 0 || processingTimeMs > PeakProcessingTimeMs)
                {
                    PeakProcessingTimeMs = processingTimeMs;
                }

                if (MinProcessingTimeMs == 0 || processingTimeMs < MinProcessingTimeMs)
                {
                    MinProcessingTimeMs = processingTimeMs;
                }

                // Calculate running average
                AverageProcessingTimeMs = (AverageProcessingTimeMs * (TotalProcessingOperations - 1) + processingTimeMs) / TotalProcessingOperations;
            }

            LastUpdate = DateTime.Now;
        }

        /// <summary>
        /// Update language statistics
        /// </summary>
        public void UpdateLanguageStats(string language, long wordsProcessed, double confidence)
        {
            if (!LanguageStats.ContainsKey(language))
            {
                LanguageStats[language] = new LanguageStatistics
                {
                    Language = language,
                    TotalWords = 0,
                    TotalTexts = 0,
                    AverageConfidence = 0.0
                };
            }

            var stats = LanguageStats[language];
            stats.TotalWords += wordsProcessed;
            stats.TotalTexts++;
            stats.AverageConfidence = (stats.AverageConfidence * (stats.TotalTexts - 1) + confidence) / stats.TotalTexts;

            // Update most frequent language
            if (string.IsNullOrEmpty(MostFrequentLanguage) || 
                LanguageStats[language].TotalWords > LanguageStats[MostFrequentLanguage].TotalWords)
            {
                MostFrequentLanguage = language;
            }
        }

        /// <summary>
        /// Update quantum statistics
        /// </summary>
        public void UpdateQuantumStats(long operations, long successful, double coherenceRate, double avgEntanglement)
        {
            TotalQuantumOperations += operations;
            SuccessfulQuantumOperations += successful;
            
            // Update averages
            var totalOps = TotalQuantumOperations;
            QuantumCoherenceRate = (QuantumCoherenceRate * (totalOps - operations) + coherenceRate * operations) / totalOps;
            AverageEntanglementStrength = (AverageEntanglementStrength * (totalOps - operations) + avgEntanglement * operations) / totalOps;
        }

        /// <summary>
        /// Update AI statistics
        /// </summary>
        public void UpdateAIStats(long operations, long successful, double avgConfidence, long corrections)
        {
            TotalAIOperations += operations;
            SuccessfulAIOperations += successful;
            TotalIntelligentCorrections += corrections;
            
            // Update average confidence
            if (operations > 0)
            {
                AverageAIConfidence = (AverageAIConfidence * (TotalAIOperations - operations) + avgConfidence * operations) / TotalAIOperations;
            }
        }

        /// <summary>
        /// Record an error
        /// </summary>
        public void RecordError(string errorType)
        {
            if (!ErrorCounts.ContainsKey(errorType))
            {
                ErrorCounts[errorType] = 0;
            }
            ErrorCounts[errorType]++;

            // Update most common error
            if (string.IsNullOrEmpty(MostCommonError) || 
                ErrorCounts[errorType] > ErrorCounts[MostCommonError])
            {
                MostCommonError = errorType;
            }
        }

        /// <summary>
        /// Update memory statistics
        /// </summary>
        public void UpdateMemoryStats(double currentUsageMB, double cacheSizeMB, double cacheHitRate)
        {
            CurrentMemoryUsageMB = currentUsageMB;
            
            if (currentUsageMB > PeakMemoryUsageMB)
            {
                PeakMemoryUsageMB = currentUsageMB;
            }

            // Update average (simplified running average)
            if (AverageMemoryUsageMB == 0)
            {
                AverageMemoryUsageMB = currentUsageMB;
            }
            else
            {
                AverageMemoryUsageMB = (AverageMemoryUsageMB + currentUsageMB) / 2.0;
            }

            CacheSizeMB = cacheSizeMB;
            CacheHitRate = cacheHitRate;
        }

        /// <summary>
        /// Get summary statistics
        /// </summary>
        public string GetSummary()
        {
            return $"System Statistics:\n" +
                   $"- Uptime: {UptimeSeconds:F1} seconds\n" +
                   $"- Texts Processed: {TotalProcessedTexts:N0}\n" +
                   $"- Words Processed: {TotalProcessedWords:N0}\n" +
                   $"- Success Rate: {SuccessRate:F2}%\n" +
                   $"- Average Processing Time: {AverageProcessingTimeMs:F2} ms\n" +
                   $"- Memory Usage: {CurrentMemoryUsageMB:F1} MB\n" +
                   $"- Languages Processed: {LanguagesProcessed}\n" +
                   $"- Quantum Operations: {TotalQuantumOperations:N0}\n" +
                   $"- AI Operations: {TotalAIOperations:N0}\n" +
                   $"- Error Rate: {ErrorRate:F2}%";
        }

        /// <summary>
        /// Reset all statistics
        /// </summary>
        public void Reset()
        {
            InitializeDefaults();
        }

        #endregion

        #region Private Methods

        private void InitializeDefaults()
        {
            TotalProcessedTexts = 0;
            TotalProcessedWords = 0;
            TotalProcessedCharacters = 0;
            UptimeSeconds = 0;
            LastUpdate = DateTime.Now;
            AverageProcessingTimeMs = 0;
            PeakProcessingTimeMs = 0;
            MinProcessingTimeMs = 0;
            TotalProcessingOperations = 0;
            SuccessfulOperations = 0;
            FailedOperations = 0;
            CurrentMemoryUsageMB = 0;
            PeakMemoryUsageMB = 0;
            AverageMemoryUsageMB = 0;
            CacheSizeMB = 0;
            CacheHitRate = 0;
            LanguageStats.Clear();
            MostFrequentLanguage = string.Empty;
            TotalQuantumOperations = 0;
            SuccessfulQuantumOperations = 0;
            QuantumCoherenceRate = 0;
            AverageEntanglementStrength = 0;
            TotalCollapsedWaveFunctions = 0;
            TotalAIOperations = 0;
            SuccessfulAIOperations = 0;
            AverageAIConfidence = 0;
            TotalIntelligentCorrections = 0;
            ErrorCounts.Clear();
            MostCommonError = string.Empty;
            UniqueUsers = 0;
            TotalSessions = 0;
            AverageSessionDurationMinutes = 0;
            UserStats.Clear();
        }

        #endregion
    }

    /// <summary>
    /// Language-specific statistics
    /// </summary>
    [Serializable]
    public class LanguageStatistics
    {
        public string Language { get; set; } = string.Empty;
        public long TotalWords { get; set; }
        public long TotalTexts { get; set; }
        public double AverageConfidence { get; set; }
        public DateTime LastProcessed { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// User-specific statistics
    /// </summary>
    [Serializable]
    public class UserStatistics
    {
        public string UserId { get; set; } = string.Empty;
        public long TotalSessions { get; set; }
        public long TotalTextsProcessed { get; set; }
        public long TotalWordsProcessed { get; set; }
        public double AverageSessionDurationMinutes { get; set; }
        public DateTime LastActivity { get; set; } = DateTime.Now;
        public List<string> PreferredLanguages { get; set; } = new List<string>();
    }
}