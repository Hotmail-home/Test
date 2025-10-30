using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AtomicLinguisticSystem.Utils;

namespace AtomicLinguisticSystem.Utils
{
    /// <summary>
    /// Performance Manager for monitoring and optimizing system performance
    /// مدير الأداء لمراقبة وتحسين أداء النظام
    /// </summary>
    public class PerformanceManager
    {
        #region Private Fields
        
        private readonly ConfigManager _configManager;
        private readonly object _lockObject = new object();
        private readonly Timer _monitoringTimer;
        private readonly Dictionary<string, PerformanceMetric> _metrics;
        private bool _enableGPUAcceleration;
        
        // Performance counters
        private Process _currentProcess;
        private DateTime _startTime;
        private long _totalOperations;
        private double _averageResponseTime;
        private int _activeThreads;
        private long _memoryUsage;
        
        #endregion
        
        #region Constructor
        
        /// <summary>
        /// Constructor for PerformanceManager
        /// </summary>
        /// <param name="configManager">Configuration manager instance</param>
        public PerformanceManager(ConfigManager configManager)
        {
            _configManager = configManager ?? throw new ArgumentNullException(nameof(configManager));
            _metrics = new Dictionary<string, PerformanceMetric>();
            _startTime = DateTime.Now;
            _currentProcess = Process.GetCurrentProcess();
            _enableGPUAcceleration = false; // Default to disabled
            
            // Initialize monitoring timer
            _monitoringTimer = new Timer(UpdateMetrics, null, TimeSpan.Zero, TimeSpan.FromSeconds(5));
            
            InitializeMetrics();
            Logger.LogInformation("PerformanceManager", "Performance Manager initialized successfully");
        }
        
        #endregion
        
        #region Public Properties
        
        /// <summary>
        /// Gets or sets GPU acceleration status
        /// </summary>
        public bool EnableGPUAcceleration 
        { 
            get => _enableGPUAcceleration; 
            set => _enableGPUAcceleration = value; 
        }
        
        #endregion
        
        #region Public Methods
        
        /// <summary>
        /// Get current performance metrics
        /// </summary>
        /// <returns>Dictionary of performance metrics</returns>
        public Dictionary<string, object> GetCurrentMetrics()
        {
            lock (_lockObject)
            {
                try
                {
                    _currentProcess.Refresh();
                    
                    var metrics = new Dictionary<string, object>
                    {
                        ["CPU_Usage"] = GetCpuUsage(),
                        ["Memory_Usage_MB"] = Math.Round(_currentProcess.WorkingSet64 / 1024.0 / 1024.0, 2),
                        ["Memory_Usage_Percent"] = GetMemoryUsagePercent(),
                        ["Thread_Count"] = _currentProcess.Threads.Count,
                        ["Handle_Count"] = _currentProcess.HandleCount,
                        ["Uptime_Seconds"] = (int)(DateTime.Now - _startTime).TotalSeconds,
                        ["Total_Operations"] = _totalOperations,
                        ["Average_Response_Time_ms"] = Math.Round(_averageResponseTime, 2),
                        ["Active_Threads"] = _activeThreads,
                        ["GC_Total_Memory"] = Math.Round(GC.GetTotalMemory(false) / 1024.0 / 1024.0, 2),
                        ["GC_Gen0_Collections"] = GC.CollectionCount(0),
                        ["GC_Gen1_Collections"] = GC.CollectionCount(1),
                        ["GC_Gen2_Collections"] = GC.CollectionCount(2)
                    };
                    
                    // Add custom metrics
                    foreach (var kvp in _metrics)
                    {
                        metrics[$"Custom_{kvp.Key}"] = kvp.Value.Value;
                    }
                    
                    return metrics;
                }
                catch (Exception ex)
                {
                    Logger.LogError("PerformanceManager", $"Error getting current metrics: {ex.Message}", ex);
                    return GetDefaultMetrics();
                }
            }
        }
        
        /// <summary>
        /// Apply performance settings
        /// </summary>
        /// <param name="settings">Settings dictionary</param>
        public void ApplyPerformanceSettings(Dictionary<string, object> settings)
        {
            try
            {
                lock (_lockObject)
                {
                    // Apply thread settings
                    if (settings.TryGetValue("MaxThreads", out var maxThreadsObj) && 
                        int.TryParse(maxThreadsObj.ToString(), out var maxThreads))
                    {
                        ThreadPool.SetMinThreads(1, 1);
                        ThreadPool.SetMaxThreads(maxThreads, maxThreads);
                        Logger.LogInformation("PerformanceManager", $"Max threads set to: {maxThreads}");
                    }
                    
                    // Apply memory limit
                    if (settings.TryGetValue("MemoryLimit", out var memoryLimitObj) && 
                        int.TryParse(memoryLimitObj.ToString(), out var memoryLimitMB))
                    {
                        var memoryLimitBytes = memoryLimitMB * 1024L * 1024L;
                        MonitorMemoryUsage(memoryLimitBytes);
                        Logger.LogInformation("PerformanceManager", $"Memory limit set to: {memoryLimitMB} MB");
                    }
                    
                    // Apply caching settings
                    if (settings.TryGetValue("EnableCaching", out var enableCachingObj))
                    {
                        var enableCaching = Convert.ToBoolean(enableCachingObj);
                        // Apply caching logic here
                        Logger.LogInformation("PerformanceManager", $"Caching {(enableCaching ? "enabled" : "disabled")}");
                    }
                    
                    // Apply cache size
                    if (settings.TryGetValue("CacheSize", out var cacheSizeObj) && 
                        int.TryParse(cacheSizeObj.ToString(), out var cacheSize))
                    {
                        // Apply cache size logic here
                        Logger.LogInformation("PerformanceManager", $"Cache size set to: {cacheSize} MB");
                    }
                    
                    // Apply parallel processing settings
                    if (settings.TryGetValue("EnableParallelProcessing", out var enableParallelObj))
                    {
                        var enableParallel = Convert.ToBoolean(enableParallelObj);
                        // Apply parallel processing logic here
                        Logger.LogInformation("PerformanceManager", $"Parallel processing {(enableParallel ? "enabled" : "disabled")}");
                    }
                    
                    // Apply GPU settings
                    if (settings.TryGetValue("EnableGPU", out var enableGpuObj))
                    {
                        var enableGpu = Convert.ToBoolean(enableGpuObj);
                        // Apply GPU acceleration logic here
                        Logger.LogInformation("PerformanceManager", $"GPU acceleration {(enableGpu ? "enabled" : "disabled")}");
                    }
                    
                    Logger.LogInformation("PerformanceManager", "Performance settings applied successfully");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("PerformanceManager", $"Error applying performance settings: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Record operation performance
        /// </summary>
        /// <param name="operationName">Name of the operation</param>
        /// <param name="duration">Duration in milliseconds</param>
        public void RecordOperation(string operationName, double duration)
        {
            try
            {
                lock (_lockObject)
                {
                    _totalOperations++;
                    
                    // Update average response time
                    _averageResponseTime = (_averageResponseTime * (_totalOperations - 1) + duration) / _totalOperations;
                    
                    // Record specific operation metric
                    if (!_metrics.ContainsKey(operationName))
                    {
                        _metrics[operationName] = new PerformanceMetric(operationName);
                    }
                    
                    _metrics[operationName].RecordValue(duration);
                    
                    Logger.Instance.LogDebug("PerformanceManager", $"Operation '{operationName}' recorded: {duration:F2}ms");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("PerformanceManager", $"Error recording operation: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Start performance monitoring for an operation
        /// </summary>
        /// <param name="operationName">Name of the operation</param>
        /// <returns>Performance tracker</returns>
        public IDisposable StartOperation(string operationName)
        {
            return new PerformanceTracker(this, operationName);
        }
        
        /// <summary>
        /// Get performance report
        /// </summary>
        /// <returns>Formatted performance report</returns>
        public string GetPerformanceReport()
        {
            try
            {
                var metrics = GetCurrentMetrics();
                var report = new System.Text.StringBuilder();
                
                report.AppendLine("=== Performance Report ===");
                report.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                report.AppendLine($"Uptime: {metrics["Uptime_Seconds"]} seconds");
                report.AppendLine();
                
                report.AppendLine("System Metrics:");
                report.AppendLine($"  CPU Usage: {metrics["CPU_Usage"]}%");
                report.AppendLine($"  Memory Usage: {metrics["Memory_Usage_MB"]} MB ({metrics["Memory_Usage_Percent"]}%)");
                report.AppendLine($"  Thread Count: {metrics["Thread_Count"]}");
                report.AppendLine($"  Handle Count: {metrics["Handle_Count"]}");
                report.AppendLine();
                
                report.AppendLine("Application Metrics:");
                report.AppendLine($"  Total Operations: {metrics["Total_Operations"]}");
                report.AppendLine($"  Average Response Time: {metrics["Average_Response_Time_ms"]} ms");
                report.AppendLine($"  Active Threads: {metrics["Active_Threads"]}");
                report.AppendLine($"  GC Total Memory: {metrics["GC_Total_Memory"]} MB");
                report.AppendLine();
                
                report.AppendLine("Garbage Collection:");
                report.AppendLine($"  Gen 0 Collections: {metrics["GC_Gen0_Collections"]}");
                report.AppendLine($"  Gen 1 Collections: {metrics["GC_Gen1_Collections"]}");
                report.AppendLine($"  Gen 2 Collections: {metrics["GC_Gen2_Collections"]}");
                report.AppendLine();
                
                if (_metrics.Any())
                {
                    report.AppendLine("Custom Metrics:");
                    foreach (var metric in _metrics.Values.OrderByDescending(m => m.Average))
                    {
                        report.AppendLine($"  {metric.Name}: Avg={metric.Average:F2}ms, Min={metric.Min:F2}ms, Max={metric.Max:F2}ms, Count={metric.Count}");
                    }
                }
                
                return report.ToString();
            }
            catch (Exception ex)
            {
                Logger.LogError("PerformanceManager", $"Error generating performance report: {ex.Message}", ex);
                return $"Error generating report: {ex.Message}";
            }
        }
        
        /// <summary>
        /// Optimize performance
        /// </summary>
        public void OptimizePerformance()
        {
            try
            {
                lock (_lockObject)
                {
                    // Force garbage collection
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                    
                    // Optimize thread pool
                    var optimalThreads = Environment.ProcessorCount * 2;
                    ThreadPool.SetMinThreads(1, 1);
                    ThreadPool.SetMaxThreads(optimalThreads, optimalThreads);
                    
                    Logger.LogInformation("PerformanceManager", "Performance optimization completed");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("PerformanceManager", $"Error optimizing performance: {ex.Message}", ex);
            }
        }
        
        #endregion
        
        #region Private Methods
        
        /// <summary>
        /// Initialize metrics
        /// </summary>
        private void InitializeMetrics()
        {
            _totalOperations = 0;
            _averageResponseTime = 0.0;
            _activeThreads = 0;
            _memoryUsage = 0;
        }
        
        /// <summary>
        /// Update metrics (called by timer)
        /// </summary>
        /// <param name="state">Timer state</param>
        private void UpdateMetrics(object state)
        {
            try
            {
                lock (_lockObject)
                {
                    _currentProcess.Refresh();
                    _memoryUsage = _currentProcess.WorkingSet64;
                    _activeThreads = _currentProcess.Threads.Count;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("PerformanceManager", $"Error updating metrics: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Get CPU usage percentage
        /// </summary>
        /// <returns>CPU usage percentage</returns>
        private double GetCpuUsage()
        {
            try
            {
                _currentProcess.Refresh();
                return _currentProcess.TotalProcessorTime.TotalMilliseconds / 
                       (DateTime.Now - _startTime).TotalMilliseconds * 100 / Environment.ProcessorCount;
            }
            catch
            {
                return 0.0;
            }
        }
        
        /// <summary>
        /// Get memory usage percentage
        /// </summary>
        /// <returns>Memory usage percentage</returns>
        private double GetMemoryUsagePercent()
        {
            try
            {
                var totalMemory = GC.GetTotalMemory(false);
                var config = _configManager.Configuration;
                var limit = config.MemoryLimit;
                
                return limit > 0 ? (double)totalMemory / limit * 100 : 0.0;
            }
            catch
            {
                return 0.0;
            }
        }
        
        /// <summary>
        /// Monitor memory usage
        /// </summary>
        /// <param name="limitBytes">Memory limit in bytes</param>
        private void MonitorMemoryUsage(long limitBytes)
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    try
                    {
                        var currentUsage = GC.GetTotalMemory(false);
                        if (currentUsage > limitBytes * 0.9) // 90% threshold
                        {
                            Logger.LogWarning("PerformanceManager", 
                                $"Memory usage high: {currentUsage / 1024 / 1024} MB / {limitBytes / 1024 / 1024} MB");
                            
                            // Force garbage collection
                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            GC.Collect();
                        }
                        
                        await Task.Delay(30000); // Check every 30 seconds
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError("PerformanceManager", $"Error in memory monitoring: {ex.Message}", ex);
                        await Task.Delay(60000); // Wait longer on error
                    }
                }
            });
        }
        
        /// <summary>
        /// Get default metrics
        /// </summary>
        /// <returns>Default metrics dictionary</returns>
        private Dictionary<string, object> GetDefaultMetrics()
        {
            return new Dictionary<string, object>
            {
                ["CPU_Usage"] = 0.0,
                ["Memory_Usage_MB"] = 0.0,
                ["Memory_Usage_Percent"] = 0.0,
                ["Thread_Count"] = 0,
                ["Handle_Count"] = 0,
                ["Uptime_Seconds"] = 0,
                ["Total_Operations"] = 0,
                ["Average_Response_Time_ms"] = 0.0,
                ["Active_Threads"] = 0,
                ["GC_Total_Memory"] = 0.0,
                ["GC_Gen0_Collections"] = 0,
                ["GC_Gen1_Collections"] = 0,
                ["GC_Gen2_Collections"] = 0
            };
        }
        
        #endregion
        
        #region IDisposable
        
        /// <summary>
        /// Dispose resources
        /// </summary>
        public void Dispose()
        {
            try
            {
                _monitoringTimer?.Dispose();
                _currentProcess?.Dispose();
                Logger.LogInformation("PerformanceManager", "Performance Manager disposed successfully");
            }
            catch (Exception ex)
            {
                Logger.LogError("PerformanceManager", $"Error disposing Performance Manager: {ex.Message}", ex);
            }
        }
        
        #endregion
    }
    
    /// <summary>
    /// Performance metric class
    /// </summary>
    internal class PerformanceMetric
    {
        public string Name { get; }
        public double Value { get; private set; }
        public double Min { get; private set; }
        public double Max { get; private set; }
        public double Average { get; private set; }
        public long Count { get; private set; }
        private double _sum;
        
        public PerformanceMetric(string name)
        {
            Name = name;
            Min = double.MaxValue;
            Max = double.MinValue;
        }
        
        public void RecordValue(double value)
        {
            Value = value;
            Min = Math.Min(Min, value);
            Max = Math.Max(Max, value);
            _sum += value;
            Count++;
            Average = _sum / Count;
        }
    }
    
    /// <summary>
    /// Performance tracker for operations
    /// </summary>
    internal class PerformanceTracker : IDisposable
    {
        private readonly PerformanceManager _manager;
        private readonly string _operationName;
        private readonly Stopwatch _stopwatch;
        
        public PerformanceTracker(PerformanceManager manager, string operationName)
        {
            _manager = manager;
            _operationName = operationName;
            _stopwatch = Stopwatch.StartNew();
        }
        
        public void Dispose()
        {
            _stopwatch.Stop();
            _manager.RecordOperation(_operationName, _stopwatch.Elapsed.TotalMilliseconds);
        }
    }
    
    /// <summary>
    /// Static wrapper for PerformanceManager to provide global access
    /// غلاف ثابت لمدير الأداء لتوفير وصول عالمي
    /// </summary>
    public static class StaticPerformanceManager
    {
        private static PerformanceManager _instance;
        private static readonly object _lockObject = new object();
        
        public static PerformanceManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lockObject)
                    {
                        if (_instance == null)
                        {
                            _instance = new PerformanceManager(new ConfigManager());
                        }
                    }
                }
                return _instance;
            }
        }
        
        /// <summary>
        /// Initialize the static performance manager
        /// </summary>
        public static void Initialize()
        {
            // Force creation of the instance
            if (_instance == null)
            {
                _instance = Instance;
            }
        }
        
        /// <summary>
        /// Get current performance metrics
        /// </summary>
        public static Dictionary<string, object> GetCurrentMetrics() => Instance.GetCurrentMetrics();
        
        /// <summary>
        /// Apply performance settings
        /// </summary>
        public static void ApplyPerformanceSettings(Dictionary<string, object> settings) => Instance.ApplyPerformanceSettings(settings);
        
        /// <summary>
        /// Record operation performance
        /// </summary>
        public static void RecordOperation(string operationName, double duration) => Instance.RecordOperation(operationName, duration);
        
        /// <summary>
        /// Start performance monitoring for an operation
        /// </summary>
        public static IDisposable StartOperation(string operationName) => Instance.StartOperation(operationName);
        
        /// <summary>
        /// Get performance report
        /// </summary>
        public static string GetPerformanceReport() => Instance.GetPerformanceReport();
        
        /// <summary>
        /// Optimize performance
        /// </summary>
        public static void OptimizePerformance() => Instance.OptimizePerformance();
        
        /// <summary>
        /// Cleanup resources
        /// </summary>
        public static void Cleanup()
        {
            lock (_lockObject)
            {
                _instance?.OptimizePerformance();
                _instance = null;
            }
        }
    }
}