using System;
using System.Collections.Generic;
using AtomicLinguisticSystem.Utils;

namespace AtomicLinguisticSystem.Models
{
    /// <summary>
    /// Training data model
    /// </summary>
    public class TrainingData
    {
        public string Id { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string Category { get; set; } = "General";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsProcessed { get; set; }
        public DateTime? ProcessedAt { get; set; }
        
        // Additional properties for ML training
        public string Input { get; set; } = string.Empty;
        public string Output { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public double Confidence { get; set; } = 1.0;
    }

    /// <summary>
    /// Lexicon entry model
    /// </summary>
    public class LexiconEntry
    {
        public string Token { get; set; } = string.Empty;
        public double Charge { get; set; }
        public double Mass { get; set; }
        public double Energy { get; set; }
        public double Spin { get; set; }
        public double Entropy { get; set; }
        public Dictionary<string, double> SenseProbabilities { get; set; } = new();
        public Language Language { get; set; }
        public AtomType Type { get; set; }
        public int Frequency { get; set; }
        public DateTime LastSeen { get; set; }
        public List<string> Contexts { get; set; } = new();
    }

    /// <summary>
    /// Training data statistics
    /// </summary>
    public class TrainingDataStatistics
    {
        public int TotalEntries { get; set; }
        public int ProcessedEntries { get; set; }
        public int UnprocessedEntries { get; set; }
        public Dictionary<string, int> LanguageDistribution { get; set; } = new();
        public Dictionary<string, int> CategoryDistribution { get; set; } = new();
        public DateTime LastUpdated { get; set; }
    }

    /// <summary>
    /// Backup information
    /// </summary>
    public class BackupInfo
    {
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public long Size { get; set; }
    }

    /// <summary>
    /// Corpus updated event arguments
    /// </summary>
    public class CorpusUpdatedEventArgs : EventArgs
    {
        public int AddedCount { get; set; }
        public int RemovedCount { get; set; }
        public int UpdatedCount { get; set; }
        public int TotalCount { get; set; }
        public string Operation { get; set; } = string.Empty;
    }

    /// <summary>
    /// Lexicon updated event arguments
    /// </summary>
    public class LexiconUpdatedEventArgs : EventArgs
    {
        public int AddedCount { get; set; }
        public int RemovedCount { get; set; }
        public int TotalCount { get; set; }
        public string Operation { get; set; } = string.Empty;
    }


    /// <summary>
    /// Test request class
    /// </summary>
    public class TestRequest
    {
        public string Input { get; set; } = string.Empty;
        public string TestType { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public bool EnableDetailedAnalysis { get; set; }
        public bool ShowConfidenceScore { get; set; }
        public bool EnableAlternativeResults { get; set; }
        public int MaxResults { get; set; }
    }

    /// <summary>
    /// Test result class
    /// </summary>
    public class TestResult
    {
        public DateTime Timestamp { get; set; }
        public string TestType { get; set; } = string.Empty;
        public string Input { get; set; } = string.Empty;
        public string Output { get; set; } = string.Empty;
        public double Confidence { get; set; }
        public int ProcessingTimeMs { get; set; }
        public bool Success { get; set; }
        public List<string> AlternativeResults { get; set; } = new();
        public Dictionary<string, object> Metadata { get; set; } = new();

        public TestResult()
        {
            Timestamp = DateTime.Now;
        }
    }

    /// <summary>
    /// Test history data for persistent storage
    /// </summary>
    public class TestHistoryData
    {
        public DateTime LastSaved { get; set; }
        public List<TestResult> TestResults { get; set; } = new();
        public string Version { get; set; } = "1.0";
    }

    /// <summary>
    /// Training options class
    /// </summary>
    public class TrainingOptions
    {
        public bool EnablePreprocessing { get; set; } = true;
        public bool AutoDetectLanguage { get; set; } = true;
        public string Language { get; set; } = "Auto";
        public int MaxIterations { get; set; } = 100;
        public double LearningRate { get; set; } = 0.01;
        public bool EnableQuantumProcessing { get; set; } = true;
        public bool EnableRelativisticProcessing { get; set; } = true;

        // Additional properties for advanced training
        public bool EnableDeduplication { get; set; } = true;
        public int Epochs { get; set; } = 10;
        public int BatchSize { get; set; } = 32;
        public bool EnableValidation { get; set; } = true;
        public bool EnableEarlyStopping { get; set; } = true;

        // New properties required for advanced training
        public double ValidationSplit { get; set; } = 0.2;
        public string Optimizer { get; set; } = "Adam";
        public string LossFunction { get; set; } = "CategoricalCrossentropy";
        public List<string> Metrics { get; set; } = new List<string> { "accuracy", "precision", "recall" };
        public string Regularization { get; set; } = "L2";
        public double Dropout { get; set; } = 0.2;
    }

    /// <summary>
    /// Performance data point for analytics
    /// </summary>
    public class PerformanceDataPoint
    {
        public DateTime Timestamp { get; set; }
        public double ResponseTimeMs { get; set; }
        public double ThroughputPerSecond { get; set; }
        public double MemoryUsageMB { get; set; }
        public double Accuracy { get; set; }
        public int ActiveConnections { get; set; }
        public int QueueSize { get; set; }
    }
}