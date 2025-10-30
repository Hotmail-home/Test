using System;
using System.Collections.Generic;

namespace AtomicLinguisticSystem.Models
{
    /// <summary>
    /// Configuration settings for the Atomic Linguistic System
    /// </summary>
    [Serializable]
    public class ALSConfiguration
    {
        #region Core Settings

        /// <summary>
        /// System name
        /// </summary>
        public string SystemName { get; set; } = "Atomic Linguistic System";

        /// <summary>
        /// System version
        /// </summary>
        public string Version { get; set; } = "1.0.0";

        /// <summary>
        /// Enable debug mode
        /// </summary>
        public bool DebugMode { get; set; } = false;

        /// <summary>
        /// Maximum threads for parallel processing
        /// </summary>
        public int MaxThreads { get; set; } = Environment.ProcessorCount;

        #endregion

        #region Language Processing Settings

        /// <summary>
        /// Default language for processing
        /// </summary>
        public string DefaultLanguage { get; set; } = "en";

        /// <summary>
        /// Supported languages
        /// </summary>
        public List<string> SupportedLanguages { get; set; } = new List<string> { "en", "ar", "fr", "de", "es", "zh" };

        /// <summary>
        /// Enable automatic language detection
        /// </summary>
        public bool AutoDetectLanguage { get; set; } = true;

        /// <summary>
        /// Confidence threshold for language detection
        /// </summary>
        public double LanguageDetectionThreshold { get; set; } = 0.8;

        /// <summary>
        /// Enable spell correction
        /// </summary>
        public bool EnableSpellCorrection { get; set; } = true;

        #endregion

        #region Quantum Processing Settings

        /// <summary>
        /// Enable quantum processing
        /// </summary>
        public bool EnableQuantumProcessing { get; set; } = true;

        /// <summary>
        /// Quantum coherence threshold
        /// </summary>
        public double QuantumCoherenceThreshold { get; set; } = 0.7;

        /// <summary>
        /// Maximum entanglement partners
        /// </summary>
        public int MaxEntanglementPartners { get; set; } = 5;

        /// <summary>
        /// Quantum simulation accuracy
        /// </summary>
        public double QuantumSimulationAccuracy { get; set; } = 0.95;

        #endregion

        #region Performance Settings

        /// <summary>
        /// Cache size in MB
        /// </summary>
        public int CacheSizeMB { get; set; } = 512;

        /// <summary>
        /// Enable performance monitoring
        /// </summary>
        public bool EnablePerformanceMonitoring { get; set; } = true;

        /// <summary>
        /// Performance update interval in milliseconds
        /// </summary>
        public int PerformanceUpdateInterval { get; set; } = 1000;

        /// <summary>
        /// Memory usage threshold (percentage)
        /// </summary>
        public double MemoryThreshold { get; set; } = 80.0;

        #endregion

        #region Logging Settings

        /// <summary>
        /// Enable file logging
        /// </summary>
        public bool EnableFileLogging { get; set; } = true;

        /// <summary>
        /// Enable console logging
        /// </summary>
        public bool EnableConsoleLogging { get; set; } = false;

        /// <summary>
        /// Log directory
        /// </summary>
        public string LogDirectory { get; set; } = "Logs";

        /// <summary>
        /// Minimum log level
        /// </summary>
        public string MinLogLevel { get; set; } = "Information";

        /// <summary>
        /// Maximum log file size in MB
        /// </summary>
        public int MaxLogFileSizeMB { get; set; } = 100;

        #endregion

        #region Data Management Settings

        /// <summary>
        /// Data directory
        /// </summary>
        public string DataDirectory { get; set; } = "Data";

        /// <summary>
        /// Enable data compression
        /// </summary>
        public bool EnableDataCompression { get; set; } = true;

        /// <summary>
        /// Auto-save interval in seconds
        /// </summary>
        public int AutoSaveInterval { get; set; } = 300;

        /// <summary>
        /// Maximum backup files
        /// </summary>
        public int MaxBackupFiles { get; set; } = 10;

        #endregion

        #region AI Processing Settings

        /// <summary>
        /// Enable AI processing
        /// </summary>
        public bool EnableAIProcessing { get; set; } = true;

        /// <summary>
        /// AI model confidence threshold
        /// </summary>
        public double AIConfidenceThreshold { get; set; } = 0.75;

        /// <summary>
        /// Maximum AI processing time in seconds
        /// </summary>
        public int MaxAIProcessingTime { get; set; } = 30;

        /// <summary>
        /// Enable intelligent correction
        /// </summary>
        public bool EnableIntelligentCorrection { get; set; } = true;

        #endregion

        #region Advanced Settings

        /// <summary>
        /// Enable experimental features
        /// </summary>
        public bool EnableExperimentalFeatures { get; set; } = false;

        /// <summary>
        /// Enable golden ratio processing
        /// </summary>
        public bool EnableGoldenRatioProcessing { get; set; } = true;

        /// <summary>
        /// Enable relativistic processing
        /// </summary>
        public bool EnableRelativisticProcessing { get; set; } = true;

        /// <summary>
        /// Enable nuclear interaction processing
        /// </summary>
        public bool EnableNuclearInteractions { get; set; } = true;

        /// <summary>
        /// Enable optical processing
        /// </summary>
        public bool EnableOpticalProcessing { get; set; } = true;

        #endregion

        #region Religious Text Processing

        /// <summary>
        /// Enable Quranic text processing
        /// </summary>
        public bool EnableQuranicProcessing { get; set; } = true;

        /// <summary>
        /// Quranic processing accuracy
        /// </summary>
        public double QuranicProcessingAccuracy { get; set; } = 0.95;

        /// <summary>
        /// Enable religious text validation
        /// </summary>
        public bool EnableReligiousTextValidation { get; set; } = true;

        #endregion

        #region Security Settings

        /// <summary>
        /// Enable encryption
        /// </summary>
        public bool EnableEncryption { get; set; } = false;

        /// <summary>
        /// Encryption key (if enabled)
        /// </summary>
        public string EncryptionKey { get; set; } = string.Empty;

        /// <summary>
        /// Enable access control
        /// </summary>
        public bool EnableAccessControl { get; set; } = false;

        /// <summary>
        /// Last modification timestamp
        /// </summary>
        public DateTime LastModified { get; set; } = DateTime.Now;

        /// <summary>
        /// Configuration ID
        /// </summary>
        public string ConfigurationId { get; set; } = Guid.NewGuid().ToString();

        #endregion

        #region Processing Thresholds

        /// <summary>
        /// Quantum processing threshold
        /// </summary>
        public double QuantumThreshold { get; set; } = 0.5;

        /// <summary>
        /// Correction threshold
        /// </summary>
        public double CorrectionThreshold { get; set; } = 0.7;

        /// <summary>
        /// Interaction threshold
        /// </summary>
        public double InteractionThreshold { get; set; } = 0.3;

        /// <summary>
        /// Maximum quantum states
        /// </summary>
        public int MaxQuantumStates { get; set; } = 1000;

        /// <summary>
        /// Maximum interaction distance
        /// </summary>
        public double MaxInteractionDistance { get; set; } = 10.0;

        /// <summary>
        /// Maximum suggestions for corrections
        /// </summary>
        public int MaxSuggestions { get; set; } = 10;

        /// <summary>
        /// Maximum log entries
        /// </summary>
        public int MaxLogEntries { get; set; } = 50000;

        /// <summary>
        /// Maximum concurrent processes
        /// </summary>
        public int MaxConcurrentProcesses { get; set; } = Environment.ProcessorCount;

        /// <summary>
        /// Cache size
        /// </summary>
        public int CacheSize { get; set; } = 1024;

        /// <summary>
        /// Memory limit in MB
        /// </summary>
        public long MemoryLimit { get; set; } = 2048;

        #endregion

        #region Golden Ratio Settings

        /// <summary>
        /// Target golden ratio
        /// </summary>
        public double TargetGoldenRatio { get; set; } = 1.618033988749895;

        /// <summary>
        /// Golden ratio tolerance
        /// </summary>
        public double GoldenRatioTolerance { get; set; } = 0.01;

        /// <summary>
        /// Maximum optimization iterations
        /// </summary>
        public int MaxOptimizationIterations { get; set; } = 100;

        /// <summary>
        /// Enable golden ratio optimization
        /// </summary>
        public bool EnableGoldenRatioOptimization { get; set; } = true;

        #endregion

        #region Training Settings

        /// <summary>
        /// Prevent duplicate training data
        /// </summary>
        public bool PreventDuplicates { get; set; } = true;

        /// <summary>
        /// Enable auto-save during training
        /// </summary>
        public bool AutoSave { get; set; } = true;

        /// <summary>
        /// Enable incremental training
        /// </summary>
        public bool IncrementalTraining { get; set; } = true;

        /// <summary>
        /// Maximum training file size in MB
        /// </summary>
        public long MaxTrainingFileSize { get; set; } = 100;

        #endregion

        #region Language Detection

        /// <summary>
        /// Enable automatic language detection
        /// </summary>
        public bool EnableAutoLanguageDetection { get; set; } = true;

        #endregion

        #region File System

        /// <summary>
        /// Backup directory
        /// </summary>
        public string BackupDirectory { get; set; } = "Backups";

        /// <summary>
        /// Temporary directory
        /// </summary>
        public string TempDirectory { get; set; } = "Temp";

        /// <summary>
        /// Enable backup
        /// </summary>
        public bool EnableBackup { get; set; } = true;

        /// <summary>
        /// Backup interval in hours
        /// </summary>
        public int BackupInterval { get; set; } = 24;

        /// <summary>
        /// Log retention days
        /// </summary>
        public int LogRetentionDays { get; set; } = 30;

        #endregion

        #region UI Settings

        /// <summary>
        /// UI theme
        /// </summary>
        public string Theme { get; set; } = "Default";

        /// <summary>
        /// Font size
        /// </summary>
        public int FontSize { get; set; } = 12;

        /// <summary>
        /// Font family
        /// </summary>
        public string FontFamily { get; set; } = "Segoe UI";

        /// <summary>
        /// Enable animations
        /// </summary>
        public bool EnableAnimations { get; set; } = true;

        /// <summary>
        /// Auto refresh interval in seconds
        /// </summary>
        public int AutoRefreshInterval { get; set; } = 30;

        #endregion

        #region Network Settings

        /// <summary>
        /// Enable web scraping
        /// </summary>
        public bool EnableWebScraping { get; set; } = false;

        /// <summary>
        /// Request timeout in seconds
        /// </summary>
        public int RequestTimeout { get; set; } = 30;

        /// <summary>
        /// Maximum concurrent requests
        /// </summary>
        public int MaxConcurrentRequests { get; set; } = 5;

        /// <summary>
        /// User agent string
        /// </summary>
        public string UserAgent { get; set; } = "AtomicLinguisticSystem/1.0";

        #endregion

        #region Performance

        /// <summary>
        /// Enable profiling
        /// </summary>
        public bool ProfilingEnabled { get; set; } = false;

        /// <summary>
        /// Enable caching
        /// </summary>
        public bool EnableCaching { get; set; } = true;

        /// <summary>
        /// Log level
        /// </summary>
        public string LogLevel { get; set; } = "Information";

        /// <summary>
        /// Created at timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        #endregion

        #region Constructor

        public ALSConfiguration()
        {
            InitializeDefaults();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Validate configuration settings
        /// </summary>
        public ValidationResult Validate()
        {
            var result = new ValidationResult { IsValid = true };

            // Validate core settings
            if (string.IsNullOrEmpty(SystemName))
            {
                result.AddError("SystemName cannot be empty");
            }

            if (MaxThreads <= 0)
            {
                result.AddError("MaxThreads must be greater than 0");
            }

            // Validate language settings
            if (string.IsNullOrEmpty(DefaultLanguage))
            {
                result.AddError("DefaultLanguage cannot be empty");
            }

            if (SupportedLanguages == null || SupportedLanguages.Count == 0)
            {
                result.AddError("SupportedLanguages cannot be empty");
            }

            if (LanguageDetectionThreshold <= 0 || LanguageDetectionThreshold > 1)
            {
                result.AddError("LanguageDetectionThreshold must be between 0 and 1");
            }

            // Validate quantum settings
            if (QuantumCoherenceThreshold <= 0 || QuantumCoherenceThreshold > 1)
            {
                result.AddError("QuantumCoherenceThreshold must be between 0 and 1");
            }

            if (MaxEntanglementPartners <= 0)
            {
                result.AddError("MaxEntanglementPartners must be greater than 0");
            }

            // Validate performance settings
            if (CacheSizeMB <= 0)
            {
                result.AddError("CacheSizeMB must be greater than 0");
            }

            if (MemoryThreshold <= 0 || MemoryThreshold > 100)
            {
                result.AddError("MemoryThreshold must be between 0 and 100");
            }

            // Validate logging settings
            if (string.IsNullOrEmpty(LogDirectory))
            {
                result.AddError("LogDirectory cannot be empty");
            }

            // Validate data settings
            if (string.IsNullOrEmpty(DataDirectory))
            {
                result.AddError("DataDirectory cannot be empty");
            }

            if (AutoSaveInterval <= 0)
            {
                result.AddError("AutoSaveInterval must be greater than 0");
            }

            // Validate AI settings
            if (AIConfidenceThreshold <= 0 || AIConfidenceThreshold > 1)
            {
                result.AddError("AIConfidenceThreshold must be between 0 and 1");
            }

            if (MaxAIProcessingTime <= 0)
            {
                result.AddError("MaxAIProcessingTime must be greater than 0");
            }

            return result;
        }

        /// <summary>
        /// Clone configuration
        /// </summary>
        public ALSConfiguration Clone()
        {
            return new ALSConfiguration
            {
                SystemName = SystemName,
                Version = Version,
                DebugMode = DebugMode,
                MaxThreads = MaxThreads,
                DefaultLanguage = DefaultLanguage,
                SupportedLanguages = new List<string>(SupportedLanguages),
                AutoDetectLanguage = AutoDetectLanguage,
                LanguageDetectionThreshold = LanguageDetectionThreshold,
                EnableQuantumProcessing = EnableQuantumProcessing,
                QuantumCoherenceThreshold = QuantumCoherenceThreshold,
                MaxEntanglementPartners = MaxEntanglementPartners,
                QuantumSimulationAccuracy = QuantumSimulationAccuracy,
                CacheSizeMB = CacheSizeMB,
                EnablePerformanceMonitoring = EnablePerformanceMonitoring,
                PerformanceUpdateInterval = PerformanceUpdateInterval,
                MemoryThreshold = MemoryThreshold,
                EnableFileLogging = EnableFileLogging,
                EnableConsoleLogging = EnableConsoleLogging,
                LogDirectory = LogDirectory,
                MinLogLevel = MinLogLevel,
                MaxLogFileSizeMB = MaxLogFileSizeMB,
                DataDirectory = DataDirectory,
                EnableDataCompression = EnableDataCompression,
                AutoSaveInterval = AutoSaveInterval,
                MaxBackupFiles = MaxBackupFiles,
                EnableAIProcessing = EnableAIProcessing,
                AIConfidenceThreshold = AIConfidenceThreshold,
                MaxAIProcessingTime = MaxAIProcessingTime,
                EnableIntelligentCorrection = EnableIntelligentCorrection,
                EnableExperimentalFeatures = EnableExperimentalFeatures,
                EnableGoldenRatioProcessing = EnableGoldenRatioProcessing,
                EnableRelativisticProcessing = EnableRelativisticProcessing,
                EnableNuclearInteractions = EnableNuclearInteractions,
                EnableOpticalProcessing = EnableOpticalProcessing,
                EnableQuranicProcessing = EnableQuranicProcessing,
                QuranicProcessingAccuracy = QuranicProcessingAccuracy,
                EnableReligiousTextValidation = EnableReligiousTextValidation,
                EnableEncryption = EnableEncryption,
                EncryptionKey = EncryptionKey,
                EnableAccessControl = EnableAccessControl
            };
        }

        /// <summary>
        /// Reset to default values
        /// </summary>
        public void ResetToDefaults()
        {
            InitializeDefaults();
        }

        #endregion

        #region Private Methods

        private void InitializeDefaults()
        {
            SystemName = "Atomic Linguistic System";
            Version = "1.0.0";
            DebugMode = false;
            MaxThreads = Environment.ProcessorCount;
            DefaultLanguage = "en";
            SupportedLanguages = new List<string> { "en", "ar", "fr", "de", "es", "zh" };
            AutoDetectLanguage = true;
            LanguageDetectionThreshold = 0.8;
            EnableQuantumProcessing = true;
            QuantumCoherenceThreshold = 0.7;
            MaxEntanglementPartners = 5;
            QuantumSimulationAccuracy = 0.95;
            CacheSizeMB = 512;
            EnablePerformanceMonitoring = true;
            PerformanceUpdateInterval = 1000;
            MemoryThreshold = 80.0;
            EnableFileLogging = true;
            EnableConsoleLogging = false;
            LogDirectory = "Logs";
            MinLogLevel = "Information";
            MaxLogFileSizeMB = 100;
            DataDirectory = "Data";
            EnableDataCompression = true;
            AutoSaveInterval = 300;
            MaxBackupFiles = 10;
            EnableAIProcessing = true;
            AIConfidenceThreshold = 0.75;
            MaxAIProcessingTime = 30;
            EnableIntelligentCorrection = true;
            EnableExperimentalFeatures = false;
            EnableGoldenRatioProcessing = true;
            EnableRelativisticProcessing = true;
            EnableNuclearInteractions = true;
            EnableOpticalProcessing = true;
            EnableQuranicProcessing = true;
            QuranicProcessingAccuracy = 0.95;
            EnableReligiousTextValidation = true;
            EnableEncryption = false;
            EncryptionKey = string.Empty;
            EnableAccessControl = false;
        }

        #endregion
    }

    /// <summary>
    /// Configuration validation result
    /// </summary>
    [Serializable]
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public List<string> Warnings { get; set; } = new List<string>();

        public void AddError(string error)
        {
            Errors.Add(error);
            IsValid = false;
        }

        public void AddWarning(string warning)
        {
            Warnings.Add(warning);
        }

        public override string ToString()
        {
            if (IsValid)
            {
                return Warnings.Count > 0 
                    ? $"Valid with {Warnings.Count} warning(s)" 
                    : "Valid";
            }
            else
            {
                return $"Invalid with {Errors.Count} error(s)";
            }
        }
    }
}