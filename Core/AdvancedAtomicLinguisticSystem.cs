using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using System.Text;
using System.Text.RegularExpressions;
using System.Runtime.Serialization;
using System.Threading;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Globalization;
using AtomicLinguisticSystem.Models;
using AtomicLinguisticSystem.Utils;
using AtomicLinguisticSystem.Modules;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// Advanced Atomic Linguistic System - Professional Implementation
    /// Provides comprehensive linguistic processing with quantum-enhanced capabilities
    /// </summary>
    public sealed class AdvancedAtomicLinguisticSystem : IDisposable
    {
        #region Constants and Static Fields

        private const string SYSTEM_VERSION = "1.0.0.0";
        private const int MAX_TRAINING_SAMPLES = 1000000;
        private const int CACHE_SIZE = 10000;
        private const int PROCESSING_TIMEOUT_MS = 30000;
        
        private static readonly object _lockObject = new object();
        private static AdvancedAtomicLinguisticSystem _instance;

        #endregion

        #region Private Fields

        // Core Processing Components
        private AdvancedAtomicLinguisticModel _baseModel;
        private QuantumModule _quantumModule;
        private RelativityModule _relativityModule;
        private InteractionEngine _interactionEngine;
        private Atomicizer _atomicizer;

        // Advanced Processing Components
        private UnifiedPhysicsEngine _unifiedPhysicsEngine;
        private UniversalTextProcessor _universalTextProcessor;
        private AdvancedIntelligentCorrectionSystem _correctionSystem;
        private CorpusManager _corpusManager;
        private DataManager _dataManager;
        private MixedLanguageDetector _mixedLanguageDetector;

        // System Management
        private ConfigManager _configManager;
        private PerformanceManager _performanceManager;
        private Logger _logger;

        // Data Storage
        private readonly List<TrainingData> _trainingDataList;
        private readonly Dictionary<string, object> _processingCache;
        private readonly Queue<ProcessingRequest> _requestQueue;

        // System State
        private int _totalTrainedSamples;
        private DateTime _lastTrainingTime;
        private DateTime _startTime;
        private DateTime _createdAt;
        private DateTime _lastInteraction;
        private bool _isInitialized;
        private bool _isDisposed;

        // Analytics and Monitoring
        private readonly List<TestResult> _recentTestResults;
        private readonly Dictionary<string, int> _languageUsageCount;
        private int _totalOperations;
        private DateTime _lastOperationTime;

        #endregion

        #region Events

        /// <summary>
        /// Occurs when system status changes
        /// </summary>
        public event EventHandler<string> StatusChanged;

        /// <summary>
        /// Occurs when processing progress updates
        /// </summary>
        public event EventHandler<(int progress, string operation)> ProgressUpdated;

        /// <summary>
        /// Occurs when system data is updated
        /// </summary>
        public event EventHandler<EventArgs> DataUpdated;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the singleton instance of the system
        /// </summary>
        public static AdvancedAtomicLinguisticSystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lockObject)
                    {
                        if (_instance == null)
                        {
                            _instance = new AdvancedAtomicLinguisticSystem();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Gets the system start time
        /// </summary>
        public DateTime StartTime => _startTime;

        /// <summary>
        /// Gets the system version
        /// </summary>
        public string Version => SYSTEM_VERSION;

        /// <summary>
        /// Gets whether the system is initialized
        /// </summary>
        public bool IsInitialized => _isInitialized;

        /// <summary>
        /// Gets the total number of trained samples
        /// </summary>
        public int TotalTrainedSamples => _totalTrainedSamples;

        /// <summary>
        /// Gets the total number of operations performed
        /// </summary>
        public int TotalOperations => _totalOperations;

        // Advanced Components Properties
        public EmotionalSpectrum EmotionalSpectrum { get; private set; }
        public EmotionalIntelligence EmotionalIntelligence { get; private set; }
        public ContinuousLearningSystem LearningSystem { get; private set; }
        public PersonalityProfile Personality { get; private set; }
        public EmpathyEngine EmpathyEngine { get; private set; }
        public CreativityEngine CreativityEngine { get; private set; }
        public ConsciousnessEngine ConsciousnessEngine { get; private set; }

        // System Properties
        public string SystemName { get; set; } = "Advanced Atomic Linguistic System";
        public string UserId { get; set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime LastInteraction { get; private set; }
        public double SystemConfidence { get; set; } = 0.8;

        #endregion

        #region Constructor and Initialization

        /// <summary>
        /// Private constructor for singleton pattern
        /// </summary>
        private AdvancedAtomicLinguisticSystem()
        {
            try
            {
                _startTime = DateTime.Now;
                _createdAt = _startTime;
                _lastInteraction = _startTime;
                _isInitialized = false;
                _isDisposed = false;

                // Initialize collections
                _trainingDataList = new List<TrainingData>();
                _processingCache = new Dictionary<string, object>();
                _requestQueue = new Queue<ProcessingRequest>();
                _recentTestResults = new List<TestResult>();
                _languageUsageCount = new Dictionary<string, int>();

                // Initialize core components
                InitializeCoreComponents();
                InitializeAdvancedComponents();
                InitializePersonality();
                InitializeProcessingComponents();

                _isInitialized = true;
                _logger?.LogInformation("AdvancedAtomicLinguisticSystem", "Advanced Atomic Linguistic System initialized successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("AdvancedAtomicLinguisticSystem", $"Failed to initialize system: {ex.Message}", ex);
                throw new InvalidOperationException("System initialization failed", ex);
            }
        }

        /// <summary>
        /// Initialize core processing components
        /// </summary>
        private void InitializeCoreComponents()
        {
            _baseModel = new AdvancedAtomicLinguisticModel();
            _quantumModule = new QuantumModule();
            _relativityModule = new RelativityModule();
            _atomicizer = new Atomicizer();
            _interactionEngine = new InteractionEngine(_atomicizer);
        }

        /// <summary>
        /// Initialize advanced processing components
        /// </summary>
        private void InitializeAdvancedComponents()
        {
            // Emotional Components
            EmotionalSpectrum = new EmotionalSpectrum();
            EmotionalIntelligence = new EmotionalIntelligence();

            // Learning Components
            LearningSystem = new ContinuousLearningSystem();

            // Human-like Components
            EmpathyEngine = new EmpathyEngine();
            CreativityEngine = new CreativityEngine();
            ConsciousnessEngine = new ConsciousnessEngine();
        }

        /// <summary>
        /// Initialize personality profile
        /// </summary>
        private void InitializePersonality()
        {
            Personality = new PersonalityProfile
            {
                Openness = 0.7,
                Creativity = 0.8,
                Agreeableness = 0.9,
                Curiosity = 0.8,
                Humor = 0.6,
                Formality = 0.5
            };
        }

        /// <summary>
        /// Initialize processing and management components
        /// </summary>
        private void InitializeProcessingComponents()
        {
            try
            {
                _configManager = new ConfigManager("Data/config.json");
                _performanceManager = new PerformanceManager(_configManager);
                _logger = new Logger();

                _unifiedPhysicsEngine = new UnifiedPhysicsEngine();
                _universalTextProcessor = new UniversalTextProcessor();
                _correctionSystem = new AdvancedIntelligentCorrectionSystem();
                _corpusManager = new CorpusManager(new FileManager(), _logger, _configManager);
                _dataManager = new DataManager();
                _mixedLanguageDetector = new MixedLanguageDetector();

                _logger.LogInformation("AdvancedAtomicLinguisticSystem", "Processing components initialized successfully");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to initialize processing components: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Public initialization method for external calls
        /// </summary>
        public static void Initialize()
        {
            var instance = Instance;
            if (!instance._isInitialized)
            {
                throw new InvalidOperationException("System failed to initialize properly");
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Process text input with comprehensive linguistic analysis
        /// </summary>
        /// <param name="input">The input text to process</param>
        /// <returns>Processing result with analysis</returns>
        public async Task<ProcessingResult> ProcessTextAsync(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Input text cannot be null or empty", nameof(input));
            }

            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(AdvancedAtomicLinguisticSystem));
            }

            var requestId = GenerateRequestId();
            var request = new ProcessingRequest
            {
                Id = requestId,
                Input = input,
                Timestamp = DateTime.Now,
                Priority = ProcessingPriority.Normal
            };

            try
            {
                // Update analytics
                UpdateAnalytics(input);

                // Detect language
                var detectedLanguage = DetectLanguage(input);
                UpdateLanguageUsage(detectedLanguage);

                // Process through pipeline
                var result = await ProcessThroughPipelineAsync(request);

                // Update system state
                _lastInteraction = DateTime.Now;
                _totalOperations++;

                // Trigger events
                StatusChanged?.Invoke(this, $"Processed: {input.Substring(0, Math.Min(50, input.Length))}...");
                DataUpdated?.Invoke(this, EventArgs.Empty);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError("AdvancedAtomicLinguisticSystem", $"Error processing text: {ex.Message}", ex);
                throw new InvalidOperationException($"Text processing failed: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Load training data from file with validation
        /// </summary>
        /// <param name="filePath">Path to training data file</param>
        public void LoadTrainingData(string filePath)
        {
            ValidateFilePath(filePath);

            try
            {
                using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                using (var reader = new BinaryReader(fileStream))
                {
                    // Validate file header
                    var header = reader.ReadString();
                    if (header != "ATOMIC_TRAINING_DATA_V1")
                    {
                        throw new InvalidDataException("Invalid training data file format");
                    }

                    var version = reader.ReadString();
                    var timestamp = DateTime.FromBinary(reader.ReadInt64());
                    var count = reader.ReadInt32();

                    if (count > MAX_TRAINING_SAMPLES)
                    {
                        throw new InvalidDataException($"Training data exceeds maximum limit: {count}");
                    }

                    // Clear existing data
                    _trainingDataList.Clear();

                    // Load training data
                    for (int i = 0; i < count; i++)
                    {
                        var data = DeserializeTrainingData(reader);
                        _trainingDataList.Add(data);
                        _corpusManager?.AddTrainingData(data);
                    }

                    _totalTrainedSamples = count;
                    _lastTrainingTime = timestamp;

                    _logger.LogInformation("AdvancedAtomicLinguisticSystem", $"Training data loaded successfully: {count} samples from {filePath}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("AdvancedAtomicLinguisticSystem", $"Error loading training data: {ex.Message}", ex);
                throw new InvalidOperationException($"Failed to load training data: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Save training data to file with integrity checks
        /// </summary>
        /// <param name="filePath">Path to save training data</param>
        public void SaveTrainingData(string filePath)
        {
            ValidateFilePath(filePath);

            try
            {
                // Ensure directory exists
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                using (var writer = new BinaryWriter(fileStream))
                {
                    // Write header
                    writer.Write("ATOMIC_TRAINING_DATA_V1");
                    writer.Write(SYSTEM_VERSION);
                    writer.Write(DateTime.Now.ToBinary());
                    writer.Write(_trainingDataList.Count);

                    // Write training data
                    foreach (var data in _trainingDataList)
                    {
                        SerializeTrainingData(writer, data);
                    }

                    writer.Flush();
                }

                // Verify file integrity
                var fileInfo = new FileInfo(filePath);
                if (!fileInfo.Exists || fileInfo.Length == 0)
                {
                    throw new InvalidOperationException("Failed to create training data file");
                }

                _logger.LogInformation("AdvancedAtomicLinguisticSystem", $"Training data saved successfully: {_trainingDataList.Count} samples to {filePath}");
            }
            catch (Exception ex)
            {
                _logger.LogError("AdvancedAtomicLinguisticSystem", $"Error saving training data: {ex.Message}", ex);
                throw new InvalidOperationException($"Failed to save training data: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Load model from file with validation
        /// </summary>
        /// <param name="modelPath">Path to model file</param>
        public void LoadModel(string modelPath)
        {
            ValidateFilePath(modelPath);

            try
            {
                var modelInfo = new FileInfo(modelPath);
                
                // Validate model file
                if (modelInfo.Length == 0)
                {
                    throw new InvalidDataException("Model file is empty");
                }

                if (modelInfo.Length > 500 * 1024 * 1024) // 500MB limit
                {
                    throw new InvalidDataException($"Model file exceeds size limit: {modelInfo.Length} bytes");
                }

                // Load model using data manager
                _dataManager.LoadModel(modelPath);

                // Validate model loading
                if (_baseModel == null)
                {
                    throw new InvalidOperationException("Model loading failed - base model is null");
                }

                _logger.LogInformation("AdvancedAtomicLinguisticSystem", $"Model loaded successfully: {modelPath} ({modelInfo.Length:N0} bytes)");
            }
            catch (Exception ex)
            {
                _logger.LogError("AdvancedAtomicLinguisticSystem", $"Error loading model: {ex.Message}", ex);
                throw new InvalidOperationException($"Failed to load model: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Export training data to specified format
        /// </summary>
        /// <param name="filePath">Export file path</param>
        /// <param name="format">Export format</param>
        public async Task ExportTrainingDataAsync(string filePath, ExportFormat format = ExportFormat.Json)
        {
            ValidateFilePath(filePath);

            try
            {
                switch (format)
                {
                    case ExportFormat.Json:
                        await ExportToJsonAsync(filePath);
                        break;
                    case ExportFormat.Csv:
                        await ExportToCsvAsync(filePath);
                        break;
                    case ExportFormat.Xml:
                        await ExportToXmlAsync(filePath);
                        break;
                    default:
                        throw new ArgumentException($"Unsupported export format: {format}");
                }

                _logger.LogInformation("AdvancedAtomicLinguisticSystem", $"Training data exported successfully: {filePath} ({format})");
            }
            catch (Exception ex)
            {
                _logger.LogError("AdvancedAtomicLinguisticSystem", $"Error exporting training data: {ex.Message}", ex);
                throw new InvalidOperationException($"Failed to export training data: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get system performance statistics
        /// </summary>
        /// <returns>Performance statistics</returns>
        public PerformanceStats GetPerformanceStats()
        {
            return new PerformanceStats
            {
                TotalOperations = _totalOperations,
                TotalTrainedSamples = _totalTrainedSamples,
                Uptime = DateTime.Now - _startTime,
                LastOperationTime = _lastOperationTime,
                CacheSize = _processingCache.Count,
                QueueSize = _requestQueue.Count,
                MemoryUsage = GC.GetTotalMemory(false),
                SystemConfidence = SystemConfidence
            };
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Process text through the complete processing pipeline
        /// </summary>
        private async Task<ProcessingResult> ProcessThroughPipelineAsync(ProcessingRequest request)
        {
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                // Stage 1: Language Detection
                var languageSummary = _mixedLanguageDetector.GetLanguageSummary(request.Input);
                var language = languageSummary.PrimaryLanguage;
                
                // Stage 2: Text Preprocessing
                var preprocessedText = _universalTextProcessor.ProcessUniversalText(request.Input);
                
                // Stage 3: Atomic Analysis
                var atomicAnalysis = _atomicizer.AtomicizeText(preprocessedText.OriginalText);
                
                // Stage 4: Quantum Processing
                var quantumResult = await _quantumModule.ProcessMoleculeAsync(atomicAnalysis);
                
                // Stage 5: Relativity Processing
                var relativityResult = _relativityModule.ProcessMolecule(atomicAnalysis);
                
                // Stage 6: Interaction Processing
                var interactionResult = _interactionEngine.CalculateInteraction(atomicAnalysis, atomicAnalysis);
                
                // Stage 7: Final Processing
                var finalResult = await _baseModel.ProcessAsync(request.Input);
                
                stopwatch.Stop();
                
                return new ProcessingResult
                {
                    RequestId = request.Id,
                    Result = finalResult.Text,
                    Confidence = finalResult.Confidence,
                    Language = language,
                    ProcessingTime = stopwatch.Elapsed,
                    Timestamp = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError("AdvancedAtomicLinguisticSystem", $"Pipeline processing failed: {ex.Message}", ex);
                
                return new ProcessingResult
                {
                    RequestId = request.Id,
                    Result = string.Empty,
                    Confidence = 0.0,
                    Language = "Unknown",
                    ProcessingTime = stopwatch.Elapsed,
                    Timestamp = DateTime.Now,
                    Error = ex.Message
                };
            }
        }

        /// <summary>
        /// Detect language of input text
        /// </summary>
        private string DetectLanguage(string text)
        {
            try
            {
                var summary = _mixedLanguageDetector.GetLanguageSummary(text);
                return summary.PrimaryLanguage;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("AdvancedAtomicLinguisticSystem", $"Language detection failed: {ex.Message}");
                return "Unknown";
            }
        }

        /// <summary>
        /// Update analytics data
        /// </summary>
        private void UpdateAnalytics(string input)
        {
            _lastOperationTime = DateTime.Now;
            
            // Clean old test results
            if (_recentTestResults.Count > 1000)
            {
                _recentTestResults.RemoveRange(0, _recentTestResults.Count - 1000);
            }
        }

        /// <summary>
        /// Update language usage statistics
        /// </summary>
        private void UpdateLanguageUsage(string language)
        {
            if (_languageUsageCount.ContainsKey(language))
            {
                _languageUsageCount[language]++;
            }
            else
            {
                _languageUsageCount[language] = 1;
            }
        }

        /// <summary>
        /// Generate unique request ID
        /// </summary>
        private string GenerateRequestId()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 8);
        }

        /// <summary>
        /// Validate file path
        /// </summary>
        private void ValidateFilePath(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));
            }

            try
            {
                var fullPath = Path.GetFullPath(filePath);
                var directory = Path.GetDirectoryName(fullPath);
                
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Invalid file path: {ex.Message}", nameof(filePath));
            }
        }

        /// <summary>
        /// Serialize training data to binary format
        /// </summary>
        private void SerializeTrainingData(BinaryWriter writer, TrainingData data)
        {
            writer.Write(data.Input ?? string.Empty);
            writer.Write(data.Output ?? string.Empty);
            writer.Write(data.Language ?? string.Empty);
            writer.Write(data.Timestamp.ToBinary());
            writer.Write(data.Confidence);
        }

        /// <summary>
        /// Deserialize training data from binary format
        /// </summary>
        private TrainingData DeserializeTrainingData(BinaryReader reader)
        {
            return new TrainingData
            {
                Input = reader.ReadString(),
                Output = reader.ReadString(),
                Language = reader.ReadString(),
                Timestamp = DateTime.FromBinary(reader.ReadInt64()),
                Confidence = reader.ReadDouble()
            };
        }

        /// <summary>
        /// Export training data to JSON format
        /// </summary>
        private async Task ExportToJsonAsync(string filePath)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(_trainingDataList, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            });

            await FileHelper.WriteAllTextAsync(filePath, json);
        }

        /// <summary>
        /// Export training data to CSV format
        /// </summary>
        private async Task ExportToCsvAsync(string filePath)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Input,Output,Language,Timestamp,Confidence");

            foreach (var data in _trainingDataList)
            {
                var input = EscapeCsvField(data.Input);
                var output = EscapeCsvField(data.Output);
                var language = EscapeCsvField(data.Language);
                
                csv.AppendLine($"{input},{output},{language},{data.Timestamp:yyyy-MM-dd HH:mm:ss},{data.Confidence}");
            }

            await FileHelper.WriteAllTextAsync(filePath, csv.ToString());
        }

        /// <summary>
        /// Export training data to XML format
        /// </summary>
        private async Task ExportToXmlAsync(string filePath)
        {
            var xml = new StringBuilder();
            xml.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            xml.AppendLine("<TrainingData>");

            foreach (var data in _trainingDataList)
            {
                xml.AppendLine("  <Data>");
                xml.AppendLine($"    <Input>{System.Security.SecurityElement.Escape(data.Input ?? "")}</Input>");
                xml.AppendLine($"    <Output>{System.Security.SecurityElement.Escape(data.Output ?? "")}</Output>");
                xml.AppendLine($"    <Language>{System.Security.SecurityElement.Escape(data.Language ?? "")}</Language>");
                xml.AppendLine($"    <Timestamp>{data.Timestamp:yyyy-MM-ddTHH:mm:ss}</Timestamp>");
                xml.AppendLine($"    <Confidence>{data.Confidence}</Confidence>");
                xml.AppendLine("  </Data>");
            }

            xml.AppendLine("</TrainingData>");
            await FileHelper.WriteAllTextAsync(filePath, xml.ToString());
        }

        /// <summary>
        /// Escape CSV field to handle commas and quotes
        /// </summary>
        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return string.Empty;

            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }

            return field;
        }

        #endregion

        #region IDisposable Implementation

        /// <summary>
        /// Dispose system resources
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Dispose implementation
        /// </summary>
        private void Dispose(bool disposing)
        {
            if (!_isDisposed && disposing)
            {
                try
                {
                    // Save any pending data
                    if (_trainingDataList?.Count > 0)
                    {
                        var backupPath = Path.Combine("Data", $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.dat");
                        SaveTrainingData(backupPath);
                    }

                    // Dispose components that implement IDisposable
                    _baseModel?.Dispose();
                    _quantumModule?.Dispose();
                    // _relativityModule?.Dispose(); // Does not implement IDisposable
                    // _unifiedPhysicsEngine?.Dispose(); // Does not implement IDisposable
                    // _universalTextProcessor?.Dispose(); // Does not implement IDisposable
                    // _correctionSystem?.Dispose(); // Does not implement IDisposable
                    // _corpusManager?.Dispose(); // Does not implement IDisposable
                    // _dataManager?.Dispose(); // Does not implement IDisposable
                    // _mixedLanguageDetector?.Dispose(); // Does not implement IDisposable
                    _configManager?.Dispose();
                    _performanceManager?.Dispose();
                    _logger?.Dispose();

                    // Clear collections
                    _trainingDataList?.Clear();
                    _processingCache?.Clear();
                    _requestQueue?.Clear();
                    _recentTestResults?.Clear();
                    _languageUsageCount?.Clear();

                    _isDisposed = true;
                    _logger?.LogInformation("AdvancedAtomicLinguisticSystem", "Advanced Atomic Linguistic System disposed successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError("AdvancedAtomicLinguisticSystem", $"Error during disposal: {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// Finalizer
        /// </summary>
        ~AdvancedAtomicLinguisticSystem()
        {
            Dispose(false);
        }

        #endregion
    }

    #region Supporting Classes and Enums

    /// <summary>
    /// Processing request data structure
    /// </summary>
    public sealed class ProcessingRequest
    {
        public string Id { get; set; }
        public string Input { get; set; }
        public DateTime Timestamp { get; set; }
        public ProcessingPriority Priority { get; set; }
    }

    /// <summary>
    /// Processing result data structure
    /// </summary>
    public sealed class ProcessingResult
    {
        public string RequestId { get; set; }
        public string Result { get; set; }
        public double Confidence { get; set; }
        public string Language { get; set; }
        public TimeSpan ProcessingTime { get; set; }
        public DateTime Timestamp { get; set; }
        public string Error { get; set; }
    }

    /// <summary>
    /// Performance statistics data structure
    /// </summary>
    public sealed class PerformanceStats
    {
        public int TotalOperations { get; set; }
        public int TotalTrainedSamples { get; set; }
        public TimeSpan Uptime { get; set; }
        public DateTime LastOperationTime { get; set; }
        public int CacheSize { get; set; }
        public int QueueSize { get; set; }
        public long MemoryUsage { get; set; }
        public double SystemConfidence { get; set; }
    }

    /// <summary>
    /// Processing priority enumeration
    /// </summary>
    public enum ProcessingPriority
    {
        Low = 0,
        Normal = 1,
        High = 2,
        Critical = 3
    }

    /// <summary>
    /// Export format enumeration
    /// </summary>
    public enum ExportFormat
    {
        Json,
        Csv,
        Xml
    }

    #endregion
}