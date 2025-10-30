using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AtomicLinguisticSystem.Models;
using AtomicLinguisticSystem.Utils;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// مدير البيانات لإدارة عمليات CRUD على بيانات التدريب
    /// Data manager for CRUD operations on training data
    /// </summary>
    public class DataManager : IDisposable
    {
        #region Fields and Properties

        private readonly CorpusManager _corpusManager;
        private readonly string _dataDirectory;
        private readonly string _backupDirectory;
        private readonly object _lockObject = new object();
        private readonly Dictionary<string, object> _memoryCache = new Dictionary<string, object>();
        private bool _disposed = false;

        #endregion

        #region Constructor

        public DataManager()
        {
            _corpusManager = new CorpusManager(
                new FileManager(),
                Logger.Instance,
                new ConfigManager()
            );
            _dataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            _backupDirectory = Path.Combine(_dataDirectory, "Backups");

            EnsureDirectoriesExist();
        }

        #endregion

        #region Private Methods

        private void EnsureDirectoriesExist()
        {
            try
            {
                if (!Directory.Exists(_dataDirectory))
                    Directory.CreateDirectory(_dataDirectory);

                if (!Directory.Exists(_backupDirectory))
                    Directory.CreateDirectory(_backupDirectory);
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error creating directories: {ex.Message}");
                throw;
            }
        }

        private void SaveTrainingData(TrainingData data)
        {
            try
            {
                var allData = GetAllTrainingData();
                allData.Add(data);

                var dataFile = Path.Combine(_dataDirectory, "training_data.json");
                var json = JsonSerializer.Serialize(allData, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                File.WriteAllText(dataFile, json);
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error saving training data: {ex.Message}");
                throw;
            }
        }

        private bool IsDuplicateData(string text)
        {
            try
            {
                var allData = GetAllTrainingData();
                return allData.Any(d => d.Text.Equals(text, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error checking for duplicate data: {ex.Message}");
                return false;
            }
        }

        private void CreateBackup(TrainingData data)
        {
            try
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var backupFile = Path.Combine(_backupDirectory, $"deleted_item_{data.Id}_{timestamp}.json");

                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                File.WriteAllText(backupFile, json);
            }
            catch (Exception ex)
            {
                Logger.Instance.LogWarning("DataManager", $"Error creating item backup: {ex.Message}");
            }
        }

        private void CleanOldBackups()
        {
            try
            {
                var backupFiles = Directory.GetFiles(_backupDirectory, "training_data_backup_*.json")
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(f => f.CreationTime)
                    .Skip(10); // Keep only last 10 backups

                foreach (var file in backupFiles)
                {
                    try
                    {
                        file.Delete();
                    }
                    catch (Exception ex)
                    {
                        Logger.Instance.LogWarning("DataManager", $"Error deleting old backup {file.Name}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogWarning("DataManager", $"Error cleaning old backups: {ex.Message}");
            }
        }

        #endregion

        #region Training Data Operations

        /// <summary>
        /// إضافة بيانات تدريب جديدة
        /// Add new training data
        /// </summary>
        public bool AddTrainingData(string text, string language, string category = "General")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return false;

                // Check for duplicates
                if (IsDuplicateData(text))
                    return false;

                var trainingData = new TrainingData
                {
                    Id = Guid.NewGuid().ToString(),
                    Text = text,
                    Language = language,
                    Category = category,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    IsProcessed = false,
                    ProcessedAt = null
                };

                _corpusManager.AddTrainingData(text, language);
                SaveTrainingData(trainingData);

                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error adding training data: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// الحصول على جميع بيانات التدريب
        /// Get all training data
        /// </summary>
        public List<TrainingData> GetAllTrainingData()
        {
            try
            {
                var dataFile = Path.Combine(_dataDirectory, "training_data.json");
                if (!File.Exists(dataFile))
                    return new List<TrainingData>();

                var json = File.ReadAllText(dataFile);
                return JsonSerializer.Deserialize<List<TrainingData>>(json) ?? new List<TrainingData>();
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error loading training data: {ex.Message}");
                return new List<TrainingData>();
            }
        }

        /// <summary>
        /// الحصول على بيانات التدريب حسب المعرف
        /// Get training data by ID
        /// </summary>
        public TrainingData GetTrainingDataById(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return null;

                var allData = GetAllTrainingData();
                return allData.FirstOrDefault(d => d.Id == id);
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error getting training data by ID: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// تحديث بيانات التدريب
        /// Update training data
        /// </summary>
        public bool UpdateTrainingData(TrainingData data)
        {
            try
            {
                if (data == null || string.IsNullOrWhiteSpace(data.Id))
                    return false;

                var allData = GetAllTrainingData();
                var existingDataIndex = allData.FindIndex(d => d.Id == data.Id);

                if (existingDataIndex < 0)
                    return false;

                // Update properties
                allData[existingDataIndex].Text = data.Text;
                allData[existingDataIndex].Language = data.Language;
                allData[existingDataIndex].Category = data.Category;
                allData[existingDataIndex].UpdatedAt = DateTime.Now;
                allData[existingDataIndex].IsProcessed = data.IsProcessed;
                allData[existingDataIndex].ProcessedAt = data.ProcessedAt;

                // Save updated data
                var dataFile = Path.Combine(_dataDirectory, "training_data.json");
                var json = JsonSerializer.Serialize(allData, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                File.WriteAllText(dataFile, json);

                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error updating training data: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// حذف بيانات التدريب
        /// Delete training data
        /// </summary>
        public bool DeleteTrainingData(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return false;

                var allData = GetAllTrainingData();
                var dataToRemoveIndex = allData.FindIndex(d => d.Id == id);

                if (dataToRemoveIndex < 0)
                    return false;

                // Create backup before deletion
                CreateBackup(allData[dataToRemoveIndex]);

                // Remove from list
                allData.RemoveAt(dataToRemoveIndex);

                // Save updated data
                var dataFile = Path.Combine(_dataDirectory, "training_data.json");
                var json = JsonSerializer.Serialize(allData, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                File.WriteAllText(dataFile, json);

                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error deleting training data: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// البحث في بيانات التدريب
        /// Search training data
        /// </summary>
        public List<TrainingData> SearchTrainingData(string searchTerm, string language = null, string category = null)
        {
            try
            {
                var allData = GetAllTrainingData();
                var query = allData.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(d => d.Text.ToLower().Contains(searchTerm.ToLower()));
                }

                if (!string.IsNullOrWhiteSpace(language))
                {
                    query = query.Where(d => d.Language.Equals(language, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrWhiteSpace(category))
                {
                    query = query.Where(d => d.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
                }

                return query.OrderByDescending(d => d.CreatedAt).ToList();
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error searching training data: {ex.Message}");
                return new List<TrainingData>();
            }
        }

        /// <summary>
        /// الحصول على إحصائيات بيانات التدريب
        /// Get training data statistics
        /// </summary>
        public TrainingDataStatistics GetTrainingDataStatistics()
        {
            try
            {
                var allData = GetAllTrainingData();

                return new TrainingDataStatistics
                {
                    TotalEntries = allData.Count,
                    ProcessedEntries = allData.Count(d => d.IsProcessed),
                    UnprocessedEntries = allData.Count(d => !d.IsProcessed),
                    LanguageDistribution = allData.GroupBy(d => d.Language)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    CategoryDistribution = allData.GroupBy(d => d.Category)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    LastUpdated = allData.Any() ? allData.Max(d => d.UpdatedAt) : DateTime.MinValue
                };
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error getting training data statistics: {ex.Message}");
                return new TrainingDataStatistics();
            }
        }

        #endregion

        #region Backup and Restore Operations

        /// <summary>
        /// إنشاء نسخة احتياطية
        /// Create backup
        /// </summary>
        public bool CreateBackup()
        {
            try
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var backupFile = Path.Combine(_backupDirectory, $"training_data_backup_{timestamp}.json");

                var allData = GetAllTrainingData();
                var json = JsonSerializer.Serialize(allData, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                File.WriteAllText(backupFile, json);

                // Clean old backups (keep last 10)
                CleanOldBackups();

                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error creating backup: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// استعادة من نسخة احتياطية
        /// Restore from backup
        /// </summary>
        public bool RestoreFromBackup(string backupFile)
        {
            try
            {
                if (!File.Exists(backupFile))
                    return false;

                // Create current backup before restore
                CreateBackup();

                var json = File.ReadAllText(backupFile);
                var backupData = JsonSerializer.Deserialize<List<TrainingData>>(json);

                if (backupData == null)
                    return false;

                // Save restored data
                var dataFile = Path.Combine(_dataDirectory, "training_data.json");
                var restoredJson = JsonSerializer.Serialize(backupData, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                File.WriteAllText(dataFile, restoredJson);

                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error restoring from backup: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// الحصول على قائمة النسخ الاحتياطية
        /// Get backup list
        /// </summary>
        public List<BackupInfo> GetBackupList()
        {
            try
            {
                var backupFiles = Directory.GetFiles(_backupDirectory, "training_data_backup_*.json");
                var backups = new List<BackupInfo>();

                foreach (var file in backupFiles)
                {
                    var fileInfo = new FileInfo(file);
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    var timestampPart = fileName.Replace("training_data_backup_", "");

                    if (DateTime.TryParseExact(timestampPart, "yyyyMMdd_HHmmss", null, System.Globalization.DateTimeStyles.None, out var timestamp))
                    {
                        backups.Add(new BackupInfo
                        {
                            FileName = fileInfo.Name,
                            FilePath = file,
                            CreatedAt = timestamp,
                            Size = fileInfo.Length
                        });
                    }
                }

                return backups.OrderByDescending(b => b.CreatedAt).ToList();
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error getting backup list: {ex.Message}");
                return new List<BackupInfo>();
            }
        }

        #endregion

        #region Data Import/Export

        /// <summary>
        /// استيراد البيانات من ملف
        /// Import data from file
        /// </summary>
        public int ImportFromFile(string filePath, string language = "Auto", string category = "Imported")
        {
            try
            {
                if (!File.Exists(filePath))
                    return 0;

                var content = File.ReadAllText(filePath);
                var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                var importedCount = 0;
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var detectedLanguage = language == "Auto" ? LanguageDetector.Detect(line) : language;
                    if (AddTrainingData(line.Trim(), detectedLanguage, category))
                    {
                        importedCount++;
                    }
                }

                return importedCount;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error importing from file: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// تصدير البيانات إلى ملف
        /// Export data to file
        /// </summary>
        public bool ExportToFile(string filePath, string language = null, string category = null)
        {
            try
            {
                var data = SearchTrainingData("", language, category);

                using (var writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
                {
                    foreach (var item in data)
                    {
                        writer.WriteLine(item.Text);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error exporting to file: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region Model Loading

        /// <summary>
        /// Load model from file path
        /// </summary>
        public void LoadModel(string modelPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(modelPath))
                {
                    throw new ArgumentException("Model path cannot be null or empty", nameof(modelPath));
                }

                if (!File.Exists(modelPath))
                {
                    throw new FileNotFoundException($"Model file not found: {modelPath}");
                }

                // Check file size (limit to 100MB for performance)
                var fileInfo = new FileInfo(modelPath);
                if (fileInfo.Length > 100 * 1024 * 1024)
                {
                    throw new InvalidOperationException($"Model file too large: {fileInfo.Length:N0} bytes (max: 100MB)");
                }

                // Load model based on file extension
                var extension = Path.GetExtension(modelPath).ToLowerInvariant();
                switch (extension)
                {
                    case ".json":
                        LoadJsonModel(modelPath);
                        break;
                    case ".xml":
                        LoadXmlModel(modelPath);
                        break;
                    case ".bin":
                    case ".model":
                        LoadBinaryModel(modelPath);
                        break;
                    default:
                        throw new NotSupportedException($"Unsupported model format: {extension}");
                }

                Logger.Instance.LogInformation("DataManager", $"Model loaded successfully from: {modelPath}");
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error loading model from {modelPath}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Load JSON model
        /// </summary>
        private void LoadJsonModel(string modelPath)
        {
            try
            {
                var json = File.ReadAllText(modelPath);

                // Try to deserialize as different model types
                if (json.Contains("\"Atoms\"") || json.Contains("\"Bonds\""))
                {
                    var molecule = JsonSerializer.Deserialize<LinguisticMolecule>(json);
                    if (molecule != null)
                    {
                        // Cache the loaded molecule
                        _memoryCache["current_molecule"] = molecule;
                    }
                }
                else if (json.Contains("\"Text\"") && json.Contains("\"Language\""))
                {
                    var trainingData = JsonSerializer.Deserialize<List<TrainingData>>(json);
                    if (trainingData != null)
                    {
                        _memoryCache["training_data"] = trainingData;
                    }
                }

                Logger.Instance.LogInformation("DataManager", $"JSON model loaded: {modelPath}");
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error loading JSON model: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Load XML model
        /// </summary>
        private void LoadXmlModel(string modelPath)
        {
            try
            {
                var xmlDoc = new System.Xml.XmlDocument();
                xmlDoc.Load(modelPath);

                // Process XML model based on root element
                var rootElement = xmlDoc.DocumentElement?.Name;
                switch (rootElement)
                {
                    case "LinguisticMolecule":
                        // Process XML molecule
                        _memoryCache["xml_model"] = xmlDoc;
                        break;
                    case "TrainingData":
                        // Process XML training data
                        _memoryCache["xml_training"] = xmlDoc;
                        break;
                    default:
                        throw new NotSupportedException($"Unsupported XML model type: {rootElement}");
                }

                Logger.Instance.LogInformation("DataManager", $"XML model loaded: {modelPath}");
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error loading XML model: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Load binary model
        /// </summary>
        private void LoadBinaryModel(string modelPath)
        {
            try
            {
                var bytes = File.ReadAllBytes(modelPath);

                // Simple binary model validation
                if (bytes.Length < 4)
                {
                    throw new InvalidDataException("Invalid binary model file");
                }

                // Cache binary model data
                _memoryCache["binary_model"] = bytes;
                _memoryCache["binary_model_path"] = modelPath;

                Logger.Instance.LogInformation("DataManager", $"Binary model loaded: {modelPath} ({bytes.Length:N0} bytes)");
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error loading binary model: {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Cache Management

        /// <summary>
        /// Clear all cached data
        /// </summary>
        public void ClearCache()
        {
            try
            {
                lock (_lockObject)
                {
                    // Clear memory cache
                    _memoryCache.Clear();

                    // Clear file caches
                    if (Directory.Exists(_dataDirectory))
                    {
                        var cacheDirs = new[] { "Cache", "Temp", "Logs" };
                        foreach (var dir in cacheDirs)
                        {
                            var fullPath = Path.Combine(_dataDirectory, dir);
                            if (Directory.Exists(fullPath))
                            {
                                try
                                {
                                    var files = Directory.GetFiles(fullPath, "*.*", SearchOption.AllDirectories);
                                    foreach (var file in files)
                                    {
                                        try
                                        {
                                            File.Delete(file);
                                        }
                                        catch
                                        {
                                            // Ignore individual file deletion errors
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Logger.Instance.LogWarning("DataManager", $"Error clearing cache directory {dir}: {ex.Message}");
                                }
                            }
                        }
                    }

                    Logger.Instance.LogInformation("DataManager", "Cache cleared successfully");
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("DataManager", $"Error clearing cache: {ex.Message}");
            }
        }

        #endregion

        #region IDisposable Implementation

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // Clear cache and release managed resources
                    ClearCache();
                }

                _disposed = true;
            }
        }

        #endregion
    }

    #region Supporting Classes

    /// <summary>
    /// Static DataManager instance for easy access
    /// </summary>
    public static class StaticDataManager
    {
        private static DataManager _instance;
        private static readonly object _lockObject = new object();

        public static DataManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lockObject)
                    {
                        if (_instance == null)
                        {
                            _instance = new DataManager();
                        }
                    }
                }
                return _instance;
            }
            set
            {
                lock (_lockObject)
                {
                    _instance = value;
                }
            }
        }

        public static void Initialize()
        {
            // Force creation of the instance
            if (_instance == null)
            {
                lock (_lockObject)
                {
                    if (_instance == null)
                    {
                        _instance = new DataManager();
                    }
                }
            }
        }

        /// <summary>
        /// Cleanup resources
        /// </summary>
        public static void Cleanup()
        {
            lock (_lockObject)
            {
                _instance?.ClearCache();
                _instance?.Dispose();
                _instance = null;
            }
        }
    }

    #endregion
}