using System;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;
using System.Runtime.InteropServices;
using System.Diagnostics;
using AtomicLinguisticSystem.Utils;
using AtomicLinguisticSystem.Core;

namespace AtomicLinguisticSystem
{
    /// <summary>
    /// Advanced Atomic Linguistic System Main Entry Point
    /// Professional implementation with comprehensive error handling and system initialization
    /// </summary>
    internal static class Program
    {
        #region Native Methods for System Optimization
        
        [DllImport("kernel32.dll")]
        private static extern bool SetProcessWorkingSetSize(IntPtr hProcess, int dwMinimumWorkingSetSize, int dwMaximumWorkingSetSize);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetCurrentProcess();

        #endregion

        #region Constants

        private const string APPLICATION_NAME = "Atomic Linguistic System";
        private const string APPLICATION_VERSION = "1.0.0.0";
        private const int MIN_WORKING_SET = 50 * 1024 * 1024; // 50MB
        private const int MAX_WORKING_SET = 500 * 1024 * 1024; // 500MB

        #endregion

        #region Main Entry Point

        /// <summary>
        /// The main entry point for the application
        /// Professional initialization with comprehensive system setup
        /// </summary>
        [STAThread]
        private static void Main()
        {
            try
            {
                // Initialize system components
                InitializeSystemEnvironment();
                
                // Configure application culture and globalization
                ConfigureApplicationCulture();
                
                // Set up application properties
                ConfigureApplicationProperties();
                
                // Initialize logging system
                InitializeLoggingSystem();
                
                // Optimize process performance
                OptimizeProcessPerformance();
                
                // Validate system requirements
                ValidateSystemRequirements();
                
                // Initialize core systems
                InitializeCoreSystems();
                
                // Run the main application
                RunApplication();
            }
            catch (Exception ex) when (!(ex is OutOfMemoryException))
            {
                HandleCriticalError(ex, "Application Startup Failed");
            }
            catch (OutOfMemoryException ex)
            {
                HandleOutOfMemoryError(ex);
            }
        }

        #endregion

        #region System Initialization Methods

        /// <summary>
        /// Initialize system environment and configure runtime settings
        /// </summary>
        private static void InitializeSystemEnvironment()
        {
            // Set high priority for better performance
            Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.High;
            
            // Configure garbage collection for optimal performance
            GCSettings.LatencyMode = GCLatencyMode.SustainedLowLatency;
            
            // Set up exception handling
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        /// <summary>
        /// Configure application culture and globalization settings
        /// </summary>
        private static void ConfigureApplicationCulture()
        {
            var culture = CultureInfo.InvariantCulture;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            
            // Configure culture-specific settings
            culture.NumberFormat.NumberDecimalSeparator = ".";
            culture.NumberFormat.NumberGroupSeparator = ",";
            culture.DateTimeFormat.ShortDatePattern = "yyyy-MM-dd";
            culture.DateTimeFormat.LongDatePattern = "dddd, MMMM dd, yyyy";
        }

        /// <summary>
        /// Configure application properties and visual settings
        /// </summary>
        private static void ConfigureApplicationProperties()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            
            // Configure application-wide properties
            Application.CurrentCulture = CultureInfo.InvariantCulture;
            Application.SafeTopLevelCaptionFormat = $"{APPLICATION_NAME} v{APPLICATION_VERSION}";
        }

        /// <summary>
        /// Initialize the logging system with advanced configuration
        /// </summary>
        private static void InitializeLoggingSystem()
        {
            try
            {
                Logger.Initialize();
                Logger.LogInformation($"{APPLICATION_NAME} v{APPLICATION_VERSION} starting up");
                Logger.LogInformation($"Operating System: {Environment.OSVersion}");
                Logger.LogInformation($"Processor Count: {Environment.ProcessorCount}");
                Logger.LogInformation($"Working Set: {Environment.WorkingSet / 1024 / 1024} MB");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to initialize logging system: {ex.Message}",
                    "Logging System Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Optimize process performance and memory management
        /// </summary>
        private static void OptimizeProcessPerformance()
        {
            try
            {
                var process = GetCurrentProcess();
                SetProcessWorkingSetSize(process, MIN_WORKING_SET, MAX_WORKING_SET);
                
                // Configure process optimization
                Process.GetCurrentProcess().PriorityBoostEnabled = true;
                
                Logger.LogInformation("Process performance optimization completed");
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Process optimization failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Validate system requirements and dependencies
        /// </summary>
        private static void ValidateSystemRequirements()
        {
            var requiredMemory = 1024 * 1024 * 1024; // 1GB
            var availableMemory = GC.GetTotalMemory(false);
            
            if (availableMemory < requiredMemory)
            {
                throw new InvalidOperationException(
                    $"Insufficient memory. Required: {requiredMemory / 1024 / 1024}MB, Available: {availableMemory / 1024 / 1024}MB");
            }
            
            if (Environment.ProcessorCount < 2)
            {
                Logger.LogWarning("System has less than 2 processor cores. Performance may be degraded.");
            }
            
            Logger.LogInformation("System requirements validation completed");
        }

        /// <summary>
        /// Initialize core system components
        /// </summary>
        private static void InitializeCoreSystems()
        {
            try
            {
                // Initialize configuration manager
                ConfigManager.Initialize();
                
                // Initialize performance manager
                PerformanceManager.Initialize();
                
                // Initialize core atomic linguistic system
                AdvancedAtomicLinguisticSystem.Initialize();
                
                Logger.LogInformation("Core systems initialization completed");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to initialize core systems: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Run the main application form
        /// </summary>
        private static void RunApplication()
        {
            try
            {
                Logger.LogInformation("Starting main application form");
                
                using (var mainForm = new MainForm())
                {
                    Application.Run(mainForm);
                }
                
                Logger.LogInformation("Application shutdown completed successfully");
            }
            catch (Exception ex)
            {
                Logger.LogError($"Application runtime error: {ex.Message}", ex);
                throw;
            }
        }

        #endregion

        #region Error Handling Methods

        /// <summary>
        /// Handle critical application errors with comprehensive reporting
        /// </summary>
        /// <param name="ex">The exception that occurred</param>
        /// <param name="context">Context description of where the error occurred</param>
        private static void HandleCriticalError(Exception ex, string context)
        {
            try
            {
                Logger.LogError($"Critical error in {context}: {ex.Message}", ex);
                
                var errorDetails = $"{context}\n\nError: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}";
                
                if (ex.InnerException != null)
                {
                    errorDetails += $"\n\nInner Exception: {ex.InnerException.Message}";
                }
                
                MessageBox.Show(
                    errorDetails,
                    $"{APPLICATION_NAME} - Critical Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch
            {
                // Last resort error handling
                MessageBox.Show(
                    $"A critical error occurred: {ex.Message}",
                    "Critical Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handle out of memory errors with specialized recovery
        /// </summary>
        /// <param name="ex">The out of memory exception</param>
        private static void HandleOutOfMemoryError(OutOfMemoryException ex)
        {
            try
            {
                // Force garbage collection
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                
                Logger.LogError("Out of memory error occurred", ex);
                
                MessageBox.Show(
                    "The system has run out of memory. Please close other applications and restart.",
                    "Out of Memory",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Critical);
            }
            catch
            {
                MessageBox.Show(
                    "Critical memory error. Please restart the application.",
                    "Memory Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handle unhandled thread exceptions
        /// </summary>
        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            Logger.LogError("Unhandled thread exception", e.Exception);
            HandleCriticalError(e.Exception, "Thread Exception");
        }

        /// <summary>
        /// Handle unhandled domain exceptions
        /// </summary>
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            Logger.LogError("Unhandled domain exception", ex);
            HandleCriticalError(ex, "Domain Exception");
        }

        #endregion
    }
}