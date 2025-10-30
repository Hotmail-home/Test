using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;
using System.Reflection;
using AtomicLinguisticSystem.Models;

namespace AtomicLinguisticSystem.Utils
{
    /// <summary>
    /// Professional configuration manager for the Atomic Linguistic System
    /// Provides thread-safe configuration management with validation and persistence
    /// </summary>
    public sealed class ConfigManager : IDisposable
    {
        #region Constants

        private const string DEFAULT_CONFIG_FILE = "config.json";
        private const string BACKUP_CONFIG_FILE = "config.backup.json";
        private const int MAX_CONFIG_SIZE_BYTES = 1024 * 1024; // 1MB

        #endregion

        #region Private Fields

        private readonly string _configFilePath;
        private readonly string _backupFilePath;
        private readonly object _lockObject = new object();
        private readonly Logger _logger;

        private ALSConfiguration _configuration;
        private bool _isDisposed;
        private DateTime _lastSaveTime;

        #endregion

        #region Events

        /// <summary>
        /// Occurs when configuration changes
        /// </summary>
        public event EventHandler<ConfigurationChangedEventArgs> ConfigurationChanged;

        #endregion

        #region Constructor

        /// <summary>
        /// Initialize ConfigManager with specified configuration file
        /// </summary>
        /// <param name="configFilePath">Path to configuration file</param>
        public ConfigManager(string configFilePath = DEFAULT_CONFIG_FILE)
        {
            _configFilePath = configFilePath;
            _backupFilePath = Path.Combine(Path.GetDirectoryName(configFilePath) ?? ".", BACKUP_CONFIG_FILE);
            _logger = new Logger("ConfigManager");

            _configuration = LoadConfiguration();
            _lastSaveTime = DateTime.Now;

            _logger.LogInformation("ConfigManager", $"ConfigManager initialized with config file: {_configFilePath}");
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the current configuration
        /// </summary>
        public ALSConfiguration Configuration
        {
            get
            {
                lock (_lockObject)
                {
                    return _configuration.Clone();
                }
            }
        }

        /// <summary>
        /// Gets the configuration file path
        /// </summary>
        public string ConfigFilePath => _configFilePath;

        /// <summary>
        /// Gets the last save time
        /// </summary>
        public DateTime LastSaveTime => _lastSaveTime;

        #endregion

        #region Public Methods

        /// <summary>
        /// Get configuration value by property name
        /// </summary>
        /// <typeparam name="T">Property type</typeparam>
        /// <param name="propertyName">Property name</param>
        /// <param name="defaultValue">Default value if property not found</param>
        /// <returns>Property value</returns>
        public T GetValue<T>(string propertyName, T defaultValue = default(T))
        {
            try
            {
                lock (_lockObject)
                {
                    var property = typeof(ALSConfiguration).GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
                    if (property != null && property.CanRead)
                    {
                        return (T)property.GetValue(_configuration);
                    }

                    _logger.LogWarning("ConfigManager", $"Property '{propertyName}' not found in configuration");
                    return defaultValue;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("ConfigManager", $"Failed to get property '{propertyName}': {ex.Message}", ex);
                return defaultValue;
            }
        }

        /// <summary>
        /// Get configuration value by property name (alias for GetValue)
        /// </summary>
        /// <typeparam name="T">Property type</typeparam>
        /// <param name="propertyName">Property name</param>
        /// <param name="defaultValue">Default value if property not found</param>
        /// <returns>Property value</returns>
        public T GetProperty<T>(string propertyName, T defaultValue = default(T))
        {
            return GetValue<T>(propertyName, defaultValue);
        }

        /// <summary>
        /// Set configuration value by property name
        /// </summary>
        /// <typeparam name="T">Property type</typeparam>
        /// <param name="propertyName">Property name</param>
        /// <param name="value">New value</param>
        /// <returns>True if successful</returns>
        public bool SetValue<T>(string propertyName, T value)
        {
            try
            {
                lock (_lockObject)
                {
                    var property = typeof(ALSConfiguration).GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
                    if (property != null && property.CanWrite)
                    {
                        var oldValue = property.GetValue(_configuration);
                        property.SetValue(_configuration, value);
                        _configuration.LastModified = DateTime.Now;

                        if (SaveConfigurationInternal())
                        {
                            _logger.LogInformation("ConfigManager", $"Property '{propertyName}' updated from '{oldValue}' to '{value}'");
                            ConfigurationChanged?.Invoke(this, new ConfigurationChangedEventArgs(propertyName, oldValue, value));
                            return true;
                        }

                        // Revert if save failed
                        property.SetValue(_configuration, oldValue);
                        return false;
                    }

                    _logger.LogWarning("ConfigManager", $"Property '{propertyName}' not found or is read-only");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("ConfigManager", $"Failed to set property '{propertyName}': {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Update entire configuration
        /// </summary>
        /// <param name="newConfiguration">New configuration</param>
        /// <returns>True if successful</returns>
        public bool UpdateConfiguration(ALSConfiguration newConfiguration)
        {
            if (newConfiguration == null)
            {
                _logger.LogError("ConfigManager", "Cannot update configuration with null value");
                return false;
            }

            try
            {
                lock (_lockObject)
                {
                    var oldConfig = _configuration.Clone();
                    _configuration = newConfiguration.Clone();
                    _configuration.LastModified = DateTime.Now;

                    if (SaveConfigurationInternal())
                    {
                        _logger.LogInformation("ConfigManager", "Configuration updated successfully");
                        ConfigurationChanged?.Invoke(this, new ConfigurationChangedEventArgs(oldConfig, _configuration));
                        return true;
                    }

                    // Revert if save failed
                    _configuration = oldConfig;
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("ConfigManager", $"Failed to update configuration: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Save configuration to file
        /// </summary>
        /// <returns>True if successful</returns>
        public bool SaveConfiguration()
        {
            lock (_lockObject)
            {
                return SaveConfigurationInternal();
            }
        }

        /// <summary>
        /// Reload configuration from file
        /// </summary>
        /// <returns>True if successful</returns>
        public bool ReloadConfiguration()
        {
            try
            {
                lock (_lockObject)
                {
                    var oldConfig = _configuration.Clone();
                    _configuration = LoadConfiguration();

                    _logger.LogInformation("ConfigManager", "Configuration reloaded successfully");
                    ConfigurationChanged?.Invoke(this, new ConfigurationChangedEventArgs(oldConfig, _configuration));
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("ConfigManager", $"Failed to reload configuration: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Reset configuration to defaults
        /// </summary>
        /// <returns>True if successful</returns>
        public bool ResetToDefaults()
        {
            try
            {
                var defaultConfig = CreateDefaultConfiguration();
                return UpdateConfiguration(defaultConfig);
            }
            catch (Exception ex)
            {
                _logger.LogError("ConfigManager", $"Failed to reset configuration: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Validate current configuration
        /// </summary>
        /// <returns>List of validation errors</returns>
        public List<string> ValidateConfiguration()
        {
            var errors = new List<string>();

            try
            {
                lock (_lockObject)
                {
                    // Validate threshold values
                    ValidateThreshold(_configuration.QuantumThreshold, "QuantumThreshold", errors);
                    ValidateThreshold(_configuration.CorrectionThreshold, "CorrectionThreshold", errors);
                    ValidateThreshold(_configuration.InteractionThreshold, "InteractionThreshold", errors);

                    // Validate numeric limits
                    ValidatePositive(_configuration.MaxQuantumStates, "MaxQuantumStates", errors);
                    ValidatePositive(_configuration.MaxSuggestions, "MaxSuggestions", errors);
                    ValidatePositive(_configuration.MaxLogEntries, "MaxLogEntries", errors);
                    ValidatePositive(_configuration.MaxConcurrentProcesses, "MaxConcurrentProcesses", errors);
                    ValidateNonNegative(_configuration.CacheSize, "CacheSize", errors);
                    ValidatePositive(_configuration.MemoryLimit, "MemoryLimit", errors);

                    // Validate golden ratio settings
                    ValidatePositive(_configuration.TargetGoldenRatio, "TargetGoldenRatio", errors);
                    ValidateNonNegative(_configuration.GoldenRatioTolerance, "GoldenRatioTolerance", errors);

                    // Validate file paths
                    ValidateRequired(_configuration.DataDirectory, "DataDirectory", errors);
                    ValidateRequired(_configuration.LogDirectory, "LogDirectory", errors);

                    // Validate network settings
                    ValidatePositive(_configuration.RequestTimeout, "RequestTimeout", errors);
                    ValidatePositive(_configuration.MaxConcurrentRequests, "MaxConcurrentRequests", errors);

                    // Validate time settings
                    ValidatePositive(_configuration.BackupInterval, "BackupInterval", errors);
                    ValidatePositive(_configuration.LogRetentionDays, "LogRetentionDays", errors);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("ConfigManager", $"Configuration validation failed: {ex.Message}", ex);
                errors.Add($"Validation error: {ex.Message}");
            }

            return errors;
        }

        /// <summary>
        /// Export configuration to file
        /// </summary>
        /// <param name="filePath">Export file path</param>
        /// <returns>True if successful</returns>
        public async Task<bool> ExportConfigurationAsync(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    _logger.LogError("ConfigManager", "Export file path cannot be null or empty");
                    return false;
                }

                ALSConfiguration configToExport;
                lock (_lockObject)
                {
                    configToExport = _configuration.Clone();
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                };

                var json = JsonSerializer.Serialize(configToExport, options);
                await FileHelper.WriteAllTextAsync(filePath, json);

                _logger.LogInformation("ConfigManager", $"Configuration exported to {filePath}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("ConfigManager", $"Failed to export configuration: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Import configuration from file
        /// </summary>
        /// <param name="filePath">Import file path</param>
        /// <returns>True if successful</returns>
        public async Task<bool> ImportConfigurationAsync(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    _logger.LogError("ConfigManager", $"Configuration file not found: {filePath}");
                    return false;
                }

                var json = await FileHelper.ReadAllTextAsync(filePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var importedConfig = JsonSerializer.Deserialize<ALSConfiguration>(json, options);
                if (importedConfig != null)
                {
                    importedConfig.LastModified = DateTime.Now;
                    return UpdateConfiguration(importedConfig);
                }

                _logger.LogError("ConfigManager", "Failed to deserialize imported configuration");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError("ConfigManager", $"Failed to import configuration: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Create backup of current configuration
        /// </summary>
        /// <returns>True if successful</returns>
        public bool CreateBackup()
        {
            try
            {
                return ExportConfigurationAsync(_backupFilePath).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _logger.LogError("ConfigManager", $"Failed to create backup: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Restore configuration from backup
        /// </summary>
        /// <returns>True if successful</returns>
        public bool RestoreFromBackup()
        {
            try
            {
                if (File.Exists(_backupFilePath))
                {
                    return ImportConfigurationAsync(_backupFilePath).GetAwaiter().GetResult();
                }

                _logger.LogWarning("ConfigManager", "Backup file not found");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError("ConfigManager", $"Failed to restore from backup: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Get configuration summary
        /// </summary>
        /// <returns>Configuration summary</returns>
        public ConfigurationSummary GetSummary()
        {
            lock (_lockObject)
            {
                return new ConfigurationSummary
                {
                    Version = _configuration.Version,
                    CreatedAt = _configuration.CreatedAt,
                    LastModified = _configuration.LastModified,
                    ConfigurationId = _configuration.ConfigurationId,
                    FilePath = _configFilePath,
                    HasBackup = File.Exists(_backupFilePath),
                    IsValid = ValidateConfiguration().Count == 0,
                    ProcessingEnabled = _configuration.EnableQuantumProcessing || _configuration.EnableRelativisticProcessing,
                    LoggingEnabled = _configuration.EnableFileLogging || _configuration.EnableConsoleLogging,
                    BackupEnabled = _configuration.EnableBackup,
                    ExperimentalFeatures = _configuration.EnableExperimentalFeatures
                };
            }
        }

        /// <summary>
        /// Static initialization method
        /// </summary>
        public static void Initialize()
        {
            // Create default instance if needed
            _ = new ConfigManager();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Load configuration from file
        /// </summary>
        private ALSConfiguration LoadConfiguration()
        {
            try
            {
                if (File.Exists(_configFilePath))
                {
                    var fileInfo = new FileInfo(_configFilePath);
                    if (fileInfo.Length > MAX_CONFIG_SIZE_BYTES)
                    {
                        _logger.LogWarning("ConfigManager", $"Configuration file too large: {fileInfo.Length} bytes");
                        return CreateDefaultConfiguration();
                    }

                    var json = File.ReadAllText(_configFilePath);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        WriteIndented = true
                    };

                    var config = JsonSerializer.Deserialize<ALSConfiguration>(json, options);
                    if (config != null)
                    {
                        // Validate loaded configuration
                        var errors = ValidateConfigurationInternal(config);
                        if (errors.Count > 0)
                        {
                            _logger.LogWarning("ConfigManager", $"Loaded configuration has {errors.Count} validation errors");
                            foreach (var error in errors)
                            {
                                _logger.LogWarning("ConfigManager", $"Validation error: {error}");
                            }
                        }

                        return config;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("ConfigManager", $"Failed to load configuration: {ex.Message}", ex);
            }

            _logger.LogInformation("ConfigManager", "Using default configuration");
            return CreateDefaultConfiguration();
        }

        /// <summary>
        /// Save configuration to file (internal method)
        /// </summary>
        private bool SaveConfigurationInternal()
        {
            try
            {
                // Create backup before saving
                if (File.Exists(_configFilePath))
                {
                    File.Copy(_configFilePath, _backupFilePath, true);
                }

                _configuration.LastModified = DateTime.Now;

                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                };

                var json = JsonSerializer.Serialize(_configuration, options);
                File.WriteAllText(_configFilePath, json);

                _lastSaveTime = DateTime.Now;
                _logger.LogInformation("ConfigManager", "Configuration saved successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("ConfigManager", $"Failed to save configuration: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Create default configuration
        /// </summary>
        private ALSConfiguration CreateDefaultConfiguration()
        {
            return new ALSConfiguration
            {
                // Processing settings
                EnableQuantumProcessing = true,
                EnableRelativisticProcessing = true,
                EnableGoldenRatioOptimization = true,
                EnableSpellCorrection = true,

                // Thresholds and limits
                QuantumThreshold = 0.5,
                CorrectionThreshold = 0.7,
                InteractionThreshold = 0.3,
                MaxQuantumStates = 10,
                MaxInteractionDistance = 10,
                MaxSuggestions = 5,
                MaxLogEntries = 10000,

                // Golden ratio settings
                TargetGoldenRatio = 1.618033988749895,
                GoldenRatioTolerance = 0.1,
                MaxOptimizationIterations = 100,

                // Training settings
                PreventDuplicates = true,
                AutoSave = true,
                IncrementalTraining = true,
                MaxTrainingFileSize = 100 * 1024 * 1024, // 100MB

                // Language settings
                DefaultLanguage = "Mixed",
                SupportedLanguages = new List<string> { "Arabic", "English", "French", "German", "Spanish", "Chinese", "Mixed" },
                EnableAutoLanguageDetection = true,

                // File paths
                DataDirectory = "Data",
                LogDirectory = "Logs",
                BackupDirectory = "Data/Backup",
                TempDirectory = "Data/Temp",

                // UI settings
                Theme = "Default",
                FontSize = 12,
                FontFamily = "Segoe UI",
                EnableAnimations = true,
                AutoRefreshInterval = 5000, // 5 seconds

                // Performance settings
                MaxConcurrentProcesses = 4,
                CacheSize = 1000,
                EnableCaching = true,
                MemoryLimit = 1024 * 1024 * 1024, // 1GB

                // Logging settings
                LogLevel = "Information",
                EnableFileLogging = true,
                EnableConsoleLogging = true,
                LogRetentionDays = 30,

                // Network settings
                EnableWebScraping = true,
                RequestTimeout = 30000, // 30 seconds
                MaxConcurrentRequests = 5,
                UserAgent = "AtomicLinguisticSystem/1.0",

                // Security settings
                EnableEncryption = false,
                EncryptionKey = "",
                EnableBackup = true,
                BackupInterval = 24, // hours

                // Advanced settings
                EnableExperimentalFeatures = false,
                DebugMode = false,
                ProfilingEnabled = false,

                // Metadata
                Version = "1.0.0",
                CreatedAt = DateTime.Now,
                LastModified = DateTime.Now,
                ConfigurationId = Guid.NewGuid().ToString()
            };
        }

        /// <summary>
        /// Validate configuration object
        /// </summary>
        private List<string> ValidateConfigurationInternal(ALSConfiguration config)
        {
            var errors = new List<string>();

            ValidateThreshold(config.QuantumThreshold, "QuantumThreshold", errors);
            ValidateThreshold(config.CorrectionThreshold, "CorrectionThreshold", errors);
            ValidateThreshold(config.InteractionThreshold, "InteractionThreshold", errors);

            ValidatePositive(config.MaxQuantumStates, "MaxQuantumStates", errors);
            ValidatePositive(config.MaxSuggestions, "MaxSuggestions", errors);
            ValidatePositive(config.MaxLogEntries, "MaxLogEntries", errors);
            ValidatePositive(config.MaxConcurrentProcesses, "MaxConcurrentProcesses", errors);
            ValidateNonNegative(config.CacheSize, "CacheSize", errors);
            ValidatePositive(config.MemoryLimit, "MemoryLimit", errors);

            ValidatePositive(config.TargetGoldenRatio, "TargetGoldenRatio", errors);
            ValidateNonNegative(config.GoldenRatioTolerance, "GoldenRatioTolerance", errors);

            ValidateRequired(config.DataDirectory, "DataDirectory", errors);
            ValidateRequired(config.LogDirectory, "LogDirectory", errors);

            ValidatePositive(config.RequestTimeout, "RequestTimeout", errors);
            ValidatePositive(config.MaxConcurrentRequests, "MaxConcurrentRequests", errors);

            ValidatePositive(config.BackupInterval, "BackupInterval", errors);
            ValidatePositive(config.LogRetentionDays, "LogRetentionDays", errors);

            return errors;
        }

        /// <summary>
        /// Validate threshold value (0-1)
        /// </summary>
        private void ValidateThreshold(double value, string name, List<string> errors)
        {
            if (value < 0 || value > 1)
            {
                errors.Add($"{name} must be between 0 and 1 (current: {value})");
            }
        }

        /// <summary>
        /// Validate positive value
        /// </summary>
        private void ValidatePositive(double value, string name, List<string> errors)
        {
            if (value <= 0)
            {
                errors.Add($"{name} must be greater than 0 (current: {value})");
            }
        }

        /// <summary>
        /// Validate non-negative value
        /// </summary>
        private void ValidateNonNegative(double value, string name, List<string> errors)
        {
            if (value < 0)
            {
                errors.Add($"{name} must be non-negative (current: {value})");
            }
        }

        /// <summary>
        /// Validate positive integer value
        /// </summary>
        private void ValidatePositive(int value, string name, List<string> errors)
        {
            if (value <= 0)
            {
                errors.Add($"{name} must be greater than 0 (current: {value})");
            }
        }

        /// <summary>
        /// Validate non-negative integer value
        /// </summary>
        private void ValidateNonNegative(int value, string name, List<string> errors)
        {
            if (value < 0)
            {
                errors.Add($"{name} must be non-negative (current: {value})");
            }
        }

        /// <summary>
        /// Validate required string value
        /// </summary>
        private void ValidateRequired(string value, string name, List<string> errors)
        {
            if (string.IsNullOrEmpty(value))
            {
                errors.Add($"{name} cannot be null or empty");
            }
        }

        #endregion

        #region IDisposable Implementation

        /// <summary>
        /// Dispose configuration manager resources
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
                    // Save configuration before disposal
                    SaveConfigurationInternal();

                    // Dispose logger
                    _logger?.Dispose();

                    _isDisposed = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during ConfigManager disposal: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Finalizer
        /// </summary>
        ~ConfigManager()
        {
            Dispose(false);
        }

        #endregion
    }

    #region Supporting Classes

    /// <summary>
    /// Configuration change event arguments
    /// </summary>
    public sealed class ConfigurationChangedEventArgs : EventArgs
    {
        public string PropertyName { get; }
        public object OldValue { get; }
        public object NewValue { get; }

        public ConfigurationChangedEventArgs(string propertyName, object oldValue, object newValue)
        {
            PropertyName = propertyName;
            OldValue = oldValue;
            NewValue = newValue;
        }

        public ConfigurationChangedEventArgs(ALSConfiguration oldConfig, ALSConfiguration newConfig)
        {
            PropertyName = "FullConfiguration";
            OldValue = oldConfig;
            NewValue = newConfig;
        }
    }

    /// <summary>
    /// Configuration summary information
    /// </summary>
    public sealed class ConfigurationSummary
    {
        public string Version { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
        public string ConfigurationId { get; set; }
        public string FilePath { get; set; }
        public bool HasBackup { get; set; }
        public bool IsValid { get; set; }
        public bool ProcessingEnabled { get; set; }
        public bool LoggingEnabled { get; set; }
        public bool BackupEnabled { get; set; }
        public bool ExperimentalFeatures { get; set; }
    }

    #endregion
}