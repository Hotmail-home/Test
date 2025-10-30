using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.Json;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Utils
{
    /// <summary>
    /// File manager for handling data persistence and loading
    /// </summary>
    public class FileManager
    {
        private readonly string _dataDirectory;
        private readonly string _trainingDataDirectory;
        private readonly string _lexiconDirectory;
        private readonly string _modelsDirectory;
        private readonly string _backupDirectory;
        
        public FileManager(string dataDirectory = "Data")
        {
            _dataDirectory = dataDirectory;
            _trainingDataDirectory = Path.Combine(_dataDirectory, "TrainingData");
            _lexiconDirectory = Path.Combine(_dataDirectory, "Lexicon");
            _modelsDirectory = Path.Combine(_dataDirectory, "Models");
            _backupDirectory = Path.Combine(_dataDirectory, "Backup");
            
            EnsureDirectoriesExist();
        }
        
        /// <summary>
        /// Ensure all required directories exist
        /// </summary>
        private void EnsureDirectoriesExist()
        {
            Directory.CreateDirectory(_dataDirectory);
            Directory.CreateDirectory(_trainingDataDirectory);
            Directory.CreateDirectory(_lexiconDirectory);
            Directory.CreateDirectory(_modelsDirectory);
            Directory.CreateDirectory(_backupDirectory);
        }
        
        /// <summary>
        /// Save training data to binary file
        /// </summary>
        public bool SaveTrainingData(List<LinguisticMolecule> molecules, string fileName = "training_data.bin")
        {
            try
            {
                string filePath = Path.Combine(_trainingDataDirectory, fileName);
                
                // Create backup before saving
                CreateBackup(filePath);
                
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    var formatter = new BinaryFormatter();
                    formatter.Serialize(fileStream, molecules);
                }
                
                // Also save as JSON for readability
                string jsonPath = Path.ChangeExtension(filePath, ".json");
                SaveTrainingDataAsJson(molecules, jsonPath);
                
                return true;
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to save training data: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Load training data from binary file
        /// </summary>
        public List<LinguisticMolecule> LoadTrainingData(string fileName = "training_data.bin")
        {
            try
            {
                string filePath = Path.Combine(_trainingDataDirectory, fileName);
                
                if (!File.Exists(filePath))
                {
                    // Try to load from JSON if binary doesn't exist
                    string jsonPath = Path.ChangeExtension(filePath, ".json");
                    if (File.Exists(jsonPath))
                    {
                        return LoadTrainingDataFromJson(jsonPath);
                    }
                    return new List<LinguisticMolecule>();
                }
                
                using (var fileStream = new FileStream(filePath, FileMode.Open))
                {
                    var formatter = new BinaryFormatter();
                    var molecules = (List<LinguisticMolecule>)formatter.Deserialize(fileStream);
                    return molecules ?? new List<LinguisticMolecule>();
                }
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to load training data: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Save training data as JSON
        /// </summary>
        private void SaveTrainingDataAsJson(List<LinguisticMolecule> molecules, string filePath)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                string json = JsonSerializer.Serialize(molecules, options);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                // JSON saving is optional, don't throw if it fails
                Console.WriteLine($"Warning: Failed to save JSON backup: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Load training data from JSON
        /// </summary>
        private List<LinguisticMolecule> LoadTrainingDataFromJson(string filePath)
        {
            try
            {
                string json = File.ReadAllText(filePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                var molecules = JsonSerializer.Deserialize<List<LinguisticMolecule>>(json, options);
                return molecules ?? new List<LinguisticMolecule>();
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to load training data from JSON: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Add molecules to existing training data (incremental update)
        /// </summary>
        public bool AddToTrainingData(List<LinguisticMolecule> newMolecules, string fileName = "training_data.bin", bool preventDuplicates = true)
        {
            try
            {
                // Load existing data
                var existingMolecules = LoadTrainingData(fileName);
                
                // Filter duplicates if requested
                var moleculesToAdd = newMolecules;
                if (preventDuplicates)
                {
                    moleculesToAdd = FilterDuplicateMolecules(existingMolecules, newMolecules);
                }
                
                if (!moleculesToAdd.Any())
                {
                    return true; // No new molecules to add
                }
                
                // Add new molecules
                existingMolecules.AddRange(moleculesToAdd);
                
                // Save updated data
                return SaveTrainingData(existingMolecules, fileName);
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to add to training data: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Filter out duplicate molecules
        /// </summary>
        private List<LinguisticMolecule> FilterDuplicateMolecules(List<LinguisticMolecule> existing, List<LinguisticMolecule> newMolecules)
        {
            var uniqueNewMolecules = new List<LinguisticMolecule>();
            
            foreach (var newMolecule in newMolecules)
            {
                bool isDuplicate = false;
                string newText = newMolecule.GetText().ToLower().Trim();
                
                foreach (var existingMolecule in existing)
                {
                    string existingText = existingMolecule.GetText().ToLower().Trim();
                    
                    // Check for exact match or high similarity
                    if (newText == existingText || 
                        LinguisticModels.CalculateSemanticSimilarity(newText, existingText) > 0.9)
                    {
                        isDuplicate = true;
                        break;
                    }
                }
                
                if (!isDuplicate)
                {
                    uniqueNewMolecules.Add(newMolecule);
                }
            }
            
            return uniqueNewMolecules;
        }
        
        /// <summary>
        /// Save lexicon data
        /// </summary>
        public bool SaveLexicon(Dictionary<string, LexiconEntry> lexicon, string fileName = "lexicon.bin")
        {
            try
            {
                string filePath = Path.Combine(_lexiconDirectory, fileName);
                
                // Create backup
                CreateBackup(filePath);
                
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    var formatter = new BinaryFormatter();
                    formatter.Serialize(fileStream, lexicon);
                }
                
                // Also save as JSON
                string jsonPath = Path.ChangeExtension(filePath, ".json");
                SaveLexiconAsJson(lexicon, jsonPath);
                
                return true;
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to save lexicon: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Load lexicon data
        /// </summary>
        public Dictionary<string, LexiconEntry> LoadLexicon(string fileName = "lexicon.bin")
        {
            try
            {
                string filePath = Path.Combine(_lexiconDirectory, fileName);
                
                if (!File.Exists(filePath))
                {
                    // Try JSON
                    string jsonPath = Path.ChangeExtension(filePath, ".json");
                    if (File.Exists(jsonPath))
                    {
                        return LoadLexiconFromJson(jsonPath);
                    }
                    return new Dictionary<string, LexiconEntry>();
                }
                
                using (var fileStream = new FileStream(filePath, FileMode.Open))
                {
                    var formatter = new BinaryFormatter();
                    var lexicon = (Dictionary<string, LexiconEntry>)formatter.Deserialize(fileStream);
                    return lexicon ?? new Dictionary<string, LexiconEntry>();
                }
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to load lexicon: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Save lexicon as JSON
        /// </summary>
        private void SaveLexiconAsJson(Dictionary<string, LexiconEntry> lexicon, string filePath)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                string json = JsonSerializer.Serialize(lexicon, options);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Failed to save lexicon JSON backup: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Load lexicon from JSON
        /// </summary>
        private Dictionary<string, LexiconEntry> LoadLexiconFromJson(string filePath)
        {
            try
            {
                string json = File.ReadAllText(filePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                var lexicon = JsonSerializer.Deserialize<Dictionary<string, LexiconEntry>>(json, options);
                return lexicon ?? new Dictionary<string, LexiconEntry>();
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to load lexicon from JSON: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Save model configuration
        /// </summary>
        public bool SaveModelConfiguration(ModelConfiguration config, string fileName = "model_config.json")
        {
            try
            {
                string filePath = Path.Combine(_modelsDirectory, fileName);
                
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                string json = JsonSerializer.Serialize(config, options);
                File.WriteAllText(filePath, json);
                
                return true;
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to save model configuration: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Load model configuration
        /// </summary>
        public ModelConfiguration LoadModelConfiguration(string fileName = "model_config.json")
        {
            try
            {
                string filePath = Path.Combine(_modelsDirectory, fileName);
                
                if (!File.Exists(filePath))
                {
                    return new ModelConfiguration(); // Return default configuration
                }
                
                string json = File.ReadAllText(filePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                var config = JsonSerializer.Deserialize<ModelConfiguration>(json, options);
                return config ?? new ModelConfiguration();
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to load model configuration: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Import text from file
        /// </summary>
        public string ImportTextFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"File not found: {filePath}");
                }
                
                return File.ReadAllText(filePath);
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to import text file: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Export text to file
        /// </summary>
        public bool ExportTextFile(string text, string filePath)
        {
            try
            {
                // Ensure directory exists
                string directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                
                File.WriteAllText(filePath, text);
                return true;
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to export text file: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Get all training data files
        /// </summary>
        public List<string> GetTrainingDataFiles()
        {
            try
            {
                return Directory.GetFiles(_trainingDataDirectory, "*.bin")
                              .Select(Path.GetFileName)
                              .ToList();
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to get training data files: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Delete training data file
        /// </summary>
        public bool DeleteTrainingDataFile(string fileName)
        {
            try
            {
                string filePath = Path.Combine(_trainingDataDirectory, fileName);
                
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                
                // Also delete JSON version
                string jsonPath = Path.ChangeExtension(filePath, ".json");
                if (File.Exists(jsonPath))
                {
                    File.Delete(jsonPath);
                }
                
                return true;
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to delete training data file: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Create backup of a file
        /// </summary>
        private void CreateBackup(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string fileName = Path.GetFileName(filePath);
                    string backupFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_backup_{DateTime.Now:yyyyMMdd_HHmmss}{Path.GetExtension(fileName)}";
                    string backupPath = Path.Combine(_backupDirectory, backupFileName);
                    
                    File.Copy(filePath, backupPath);
                    
                    // Clean old backups (keep only last 10)
                    CleanOldBackups();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Failed to create backup: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Clean old backup files
        /// </summary>
        private void CleanOldBackups()
        {
            try
            {
                var backupFiles = Directory.GetFiles(_backupDirectory)
                                         .Select(f => new FileInfo(f))
                                         .OrderByDescending(f => f.CreationTime)
                                         .ToList();
                
                // Keep only the last 10 backup files
                foreach (var file in backupFiles.Skip(10))
                {
                    file.Delete();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Failed to clean old backups: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Get data directory path
        /// </summary>
        public string GetDataDirectory()
        {
            return _dataDirectory;
        }
        
        /// <summary>
        /// Get training data directory path
        /// </summary>
        public string GetTrainingDataDirectory()
        {
            return _trainingDataDirectory;
        }
        
        /// <summary>
        /// Get lexicon directory path
        /// </summary>
        public string GetLexiconDirectory()
        {
            return _lexiconDirectory;
        }
        
        /// <summary>
        /// Get models directory path
        /// </summary>
        public string GetModelsDirectory()
        {
            return _modelsDirectory;
        }
        
        /// <summary>
        /// Check if data exists
        /// </summary>
        public bool DataExists(string fileName = "training_data.bin")
        {
            string filePath = Path.Combine(_trainingDataDirectory, fileName);
            return File.Exists(filePath);
        }
        
        /// <summary>
        /// Get file size in bytes
        /// </summary>
        public long GetFileSize(string fileName, string subDirectory = "")
        {
            try
            {
                string directory = string.IsNullOrEmpty(subDirectory) ? _dataDirectory : Path.Combine(_dataDirectory, subDirectory);
                string filePath = Path.Combine(directory, fileName);
                
                if (File.Exists(filePath))
                {
                    return new FileInfo(filePath).Length;
                }
                
                return 0;
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to get file size: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Get total data size
        /// </summary>
        public long GetTotalDataSize()
        {
            try
            {
                long totalSize = 0;
                
                // Calculate size of all files in data directory
                var files = Directory.GetFiles(_dataDirectory, "*.*", SearchOption.AllDirectories);
                foreach (var file in files)
                {
                    totalSize += new FileInfo(file).Length;
                }
                
                return totalSize;
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to get total data size: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Compress old data files using real compression algorithm
        /// </summary>
        public bool CompressOldData()
        {
            try
            {
                // Find files older than 30 days
                var cutoffDate = DateTime.Now.AddDays(-30);
                var oldFiles = Directory.GetFiles(_dataDirectory, "*.*", SearchOption.AllDirectories)
                                    .Where(f => new FileInfo(f).CreationTime < cutoffDate)
                                    .ToList();
                
                if (!oldFiles.Any()) return true;
                
                // Create compressed archive for old files
                string archivePath = Path.Combine(_dataDirectory, $"archive_{DateTime.Now:yyyyMMdd}.zip");
                
                // Use GZip for .NET Framework 4.8.1 compatibility
                using (var fileStream = File.Create(archivePath))
                using (var gzipStream = new System.IO.Compression.GZipStream(fileStream, System.IO.Compression.CompressionMode.Compress))
                using (var writer = new StreamWriter(gzipStream))
                {
                    foreach (var file in oldFiles)
                    {
                        var fileInfo = new FileInfo(file);
                        writer.WriteLine($"File: {fileInfo.Name}");
                        writer.WriteLine($"Content: {File.ReadAllText(file)}");
                        writer.WriteLine("---");
                    }
                }
                
                // Delete original files after successful compression
                foreach (var file in oldFiles)
                {
                    File.Delete(file);
                }
                
                return true;
            }
            catch (Exception ex)
            {
                throw new FileManagerException($"Failed to compress old data: {ex.Message}", ex);
            }
        }
    }
    
    /// <summary>
    /// Custom exception for file manager errors
    /// </summary>
    public class FileManagerException : Exception
    {
        public FileManagerException(string message) : base(message) { }
        public FileManagerException(string message, Exception innerException) : base(message, innerException) { }
    }
    
    /// <summary>
    /// Lexicon entry for word information
    /// </summary>
    [Serializable]
    public class LexiconEntry
    {
        public string Token { get; set; } = string.Empty;
        public double Charge { get; set; }
        public double Mass { get; set; }
        public double Energy { get; set; }
        public double Spin { get; set; }
        public double Entropy { get; set; }
        public Dictionary<string, double> SenseProbabilities { get; set; } = new Dictionary<string, double>();
        public Language Language { get; set; }
        public AtomType Type { get; set; }
        public int Frequency { get; set; }
        public DateTime LastSeen { get; set; } = DateTime.Now;
        public List<string> Contexts { get; set; } = new List<string>();
    }
    
    /// <summary>
    /// Model configuration
    /// </summary>
    public class ModelConfiguration
    {
        public bool EnableQuantumProcessing { get; set; } = true;
        public bool EnableRelativisticProcessing { get; set; } = true;
        public bool EnableGoldenRatioOptimization { get; set; } = true;
        public bool EnableSpellCorrection { get; set; } = true;
        public double QuantumThreshold { get; set; } = 0.5;
        public double CorrectionThreshold { get; set; } = 0.7;
        public int MaxQuantumStates { get; set; } = 10;
        public double TargetGoldenRatio { get; set; } = GoldenRatioModels.Phi;
        public double GoldenRatioTolerance { get; set; } = 0.1;
        public bool PreventDuplicates { get; set; } = true;
        public bool AutoSave { get; set; } = true;
        public int MaxSuggestions { get; set; } = 5;
        public string DefaultLanguage { get; set; } = "Mixed";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime LastModified { get; set; } = DateTime.Now;
        public string Version { get; set; } = "1.0.0";
    }
}