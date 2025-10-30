using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;
using AtomicLinguisticSystem.Core;
using AtomicLinguisticSystem.Models;
using AtomicLinguisticSystem.Utils;

namespace AtomicLinguisticSystem
{
    /// <summary>
    /// MainForm - النموذج الرئيسي للتطبيق
    /// </summary>
    public partial class MainForm : Form
    {
        #region Private Fields
        
        private AdvancedAtomicLinguisticModel _linguisticModel;
        private List<string> _trainingData;
        private string _trainingDataPath;
        private bool _isModelTrained;
        private readonly object _lockObject = new object();
        
        #endregion

        #region Constructor
        
        /// <summary>
        /// Constructor
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            InitializeModel();
            LoadTrainingData();
        }
        
        #endregion

        #region Initialization Methods
        
        /// <summary>
        /// Initialize the linguistic model
        /// </summary>
        private void InitializeModel()
        {
            try
            {
                _linguisticModel = new AdvancedAtomicLinguisticModel();
                _trainingData = new List<string>();
                _isModelTrained = false;
                
                UpdateUI();
                Logger.LogInformation("MainForm", "Linguistic model initialized successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل في تهيئة النموذج: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.LogError("MainForm", $"Failed to initialize model: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Load training data automatically on startup
        /// </summary>
        private void LoadTrainingData()
        {
            try
            {
                _trainingDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "training.trn");
                
                if (File.Exists(_trainingDataPath))
                {
                    var data = File.ReadAllText(_trainingDataPath);
                    if (!string.IsNullOrEmpty(data))
                    {
                        _trainingData = new List<string>(data.Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries));
                        _isModelTrained = true;
                        
                        UpdateUI();
                        UpdateStatus("تم تحميل بيانات التدريب تلقائياً");
                        Logger.LogInformation("MainForm", $"Loaded {_trainingData.Count} training items");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("MainForm", $"Failed to load training data: {ex.Message}", ex);
            }
        }
        
        #endregion

        #region Event Handlers - Training Tab
        
        /// <summary>
        /// Handle paste text button click
        /// </summary>
        private void btnPasteText_Click(object sender, EventArgs e)
        {
            try
            {
                if (Clipboard.ContainsText())
                {
                    rtbTrainingText.Text = Clipboard.GetText();
                    UpdateTrainingStatus("تم لصق النص بنجاح");
                    UpdateUI();
                }
                else
                {
                    MessageBox.Show("لا يوجد نص في الحافظة", "تنبيه", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل في لصق النص: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.LogError("MainForm", $"Failed to paste text: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Handle open file button click
        /// </summary>
        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var text = File.ReadAllText(openFileDialog.FileName);
                    rtbTrainingText.Text = text;
                    UpdateTrainingStatus($"تم تحميل الملف: {Path.GetFileName(openFileDialog.FileName)}");
                    UpdateUI();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل في فتح الملف: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.LogError("MainForm", $"Failed to open file: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Handle train button click
        /// </summary>
        private async void btnTrain_Click(object sender, EventArgs e)
        {
            // Get training text safely
            string trainingText = "";
            if (rtbTrainingText.InvokeRequired)
            {
                trainingText = await Task.FromResult(rtbTrainingText.Text);
            }
            else
            {
                trainingText = rtbTrainingText.Text;
            }
            
            if (string.IsNullOrWhiteSpace(trainingText))
            {
                MessageBox.Show("الرجاء إدخال نص للتدريب أولاً", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            try
            {
                DisableTrainingControls();
                UpdateTrainingStatus("جاري التدريب...");
                
                // Run training in background
                await Task.Run(() => PerformTraining(trainingText));
                
                _isModelTrained = true;
                UpdateTrainingStatus("اكتمل التدريب بنجاح!");
                
                // Update UI safely
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(UpdateUI));
                }
                else
                {
                    UpdateUI();
                }
                
                MessageBox.Show("تم تدريب النموذج بنجاح!", "نجاح", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                UpdateTrainingStatus($"فشل التدريب: {ex.Message}");
                MessageBox.Show($"فشل في تدريب النموذج: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.LogError("MainForm", $"Training failed: {ex.Message}", ex);
            }
            finally
            {
                EnableTrainingControls();
            }
        }
        
        /// <summary>
        /// Handle save training button click
        /// </summary>
        private void btnSaveTraining_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_isModelTrained)
                {
                    MessageBox.Show("الرجاء تدريب النموذج أولاً", "تنبيه", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Ensure directory exists
                var directory = Path.GetDirectoryName(_trainingDataPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                
                // Save training data
                var data = string.Join("\n\n", _trainingData);
                File.WriteAllText(_trainingDataPath, data);
                
                UpdateTrainingStatus("تم حفظ بيانات التدريب بنجاح");
                UpdateStatus("تم حفظ بيانات التدريب");
                
                MessageBox.Show("تم حفظ بيانات التدريب بنجاح!", "نجاح", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل في حفظ بيانات التدريب: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.LogError("MainForm", $"Failed to save training data: {ex.Message}", ex);
            }
        }
        
        #endregion

        #region Event Handlers - Testing Tab
        
        /// <summary>
        /// Handle ask button click
        /// </summary>
        private async void btnAsk_Click(object sender, EventArgs e)
        {
            // Get question text
            string questionText = txtQuestion.Text;
            
            if (string.IsNullOrWhiteSpace(questionText))
            {
                MessageBox.Show("الرجاء إدخال سؤال", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (!_isModelTrained)
            {
                MessageBox.Show("الرجاء تدريب النموذج أولاً", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tabControlMain.SelectedTab = tabTraining;
                return;
            }
            
            try
            {
                btnAsk.Enabled = false;
                
                // Update answer text box safely
                if (rtbAnswer.InvokeRequired)
                {
                    rtbAnswer.Invoke(new Action(() => rtbAnswer.Text = "جاري البحث عن إجابة..."));
                }
                else
                {
                    rtbAnswer.Text = "جاري البحث عن إجابة...";
                }
                
                UpdateStatus("جاري معالجة السؤال");
                
                // Process question in background
                var answer = await Task.Run(() => ProcessQuestion(questionText));
                
                // Update answer text box safely
                if (rtbAnswer.InvokeRequired)
                {
                    rtbAnswer.Invoke(new Action(() => rtbAnswer.Text = answer));
                }
                else
                {
                    rtbAnswer.Text = answer;
                }
                
                UpdateStatus("تمت معالجة السؤال بنجاح");
            }
            catch (Exception ex)
            {
                var errorMessage = $"حدث خطأ: {ex.Message}";
                
                // Update answer text box safely
                if (rtbAnswer.InvokeRequired)
                {
                    rtbAnswer.Invoke(new Action(() => rtbAnswer.Text = errorMessage));
                }
                else
                {
                    rtbAnswer.Text = errorMessage;
                }
                
                MessageBox.Show($"فشل في معالجة السؤال: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.LogError("MainForm", $"Failed to process question: {ex.Message}", ex);
            }
            finally
            {
                // Re-enable button based on current state
                if (_isModelTrained && !string.IsNullOrWhiteSpace(txtQuestion.Text))
                {
                    if (btnAsk.InvokeRequired)
                    {
                        btnAsk.Invoke(new Action(() => btnAsk.Enabled = true));
                    }
                    else
                    {
                        btnAsk.Enabled = true;
                    }
                }
            }
        }
        
        #endregion

        #region Event Handlers - Menu
        
        /// <summary>
        /// Handle file open menu
        /// </summary>
        private void menuFileOpen_Click(object sender, EventArgs e)
        {
            btnOpenFile_Click(sender, e);
        }
        
        /// <summary>
        /// Handle file save menu
        /// </summary>
        private void menuFileSave_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(saveFileDialog.FileName, rtbTrainingText.Text);
                    UpdateStatus($"تم حفظ الملف: {Path.GetFileName(saveFileDialog.FileName)}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"فشل في حفظ الملف: {ex.Message}", "خطأ", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        /// <summary>
        /// Handle exit menu
        /// </summary>
        private void menuFileExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        /// <summary>
        /// Handle clear training menu
        /// </summary>
        private void menuToolsClearTraining_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل أنت متأكد من مسح بيانات التدريب؟", "تأكيد", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    lock (_lockObject)
                    {
                        _trainingData.Clear();
                        _isModelTrained = false;
                        rtbTrainingText.Clear();
                        rtbAnswer.Clear();
                    }
                    
                    // Delete training file if exists
                    if (File.Exists(_trainingDataPath))
                    {
                        File.Delete(_trainingDataPath);
                    }
                    
                    UpdateUI();
                    UpdateStatus("تم مسح بيانات التدريب");
                    MessageBox.Show("تم مسح بيانات التدريب بنجاح", "نجاح", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"فشل في مسح بيانات التدريب: {ex.Message}", "خطأ", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        /// <summary>
        /// Handle export model menu
        /// </summary>
        private void menuToolsExportModel_Click(object sender, EventArgs e)
        {
            if (!_isModelTrained)
            {
                MessageBox.Show("الرجاء تدريب النموذج أولاً", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            MessageBox.Show("تصدير النموذج - هذه الميزة قيد التطوير", "معلومات", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
        /// <summary>
        /// Handle about menu
        /// </summary>
        private void menuHelpAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Atomic Linguistic System v1.0\n\n" +
                "نظام ذري لغوي متقدم للمعالجة الطبيعية للغة\n" +
                "يدعم اللغتين العربية والإنجليزية\n\n" +
                "المميزات:\n" +
                "• معالجة نصوص متقدمة\n" +
                "• تحليل كمومي للغة\n" +
                "• تدريب تلقائي\n" +
                "• حفظ تلقائي للبيانات\n\n" +
                "© 2024 Atomic Linguistic System",
                "حول البرنامج",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        
        #endregion

        #region Form Events
        
        /// <summary>
        /// Handle form load event
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                UpdateUI();
                UpdateStatus("التطبيق جاهز للاستخدام");
                
                if (_isModelTrained)
                {
                    UpdateStatus("تم تحميل بيانات التدريب - النموذج جاهز للاختبار");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("MainForm", $"Form load error: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// Handle form closing event
        /// </summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // Auto-save training data if model is trained
                if (_isModelTrained && _trainingData.Count > 0)
                {
                    var directory = Path.GetDirectoryName(_trainingDataPath);
                    if (!Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }
                    
                    var data = string.Join("\n\n", _trainingData);
                    File.WriteAllText(_trainingDataPath, data);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("MainForm", $"Auto-save failed: {ex.Message}", ex);
            }
        }
        
        #endregion

        #region Private Methods - Training
        
        /// <summary>
        /// Perform training on the given text
        /// </summary>
        private void PerformTraining(string text)
        {
            try
            {
                // Split text into paragraphs/sentences for training
                var paragraphs = text.Split(new[] { "\n\n", "\r\n\r\n", "\n", "\r\n" }, 
                    StringSplitOptions.RemoveEmptyEntries);
                
                lock (_lockObject)
                {
                    _trainingData.Clear();
                    _trainingData.AddRange(paragraphs);
                }
                
                // Process each paragraph through the linguistic model
                for (int i = 0; i < paragraphs.Length; i++)
                {
                    var paragraph = paragraphs[i].Trim();
                    if (!string.IsNullOrWhiteSpace(paragraph))
                    {
                        // Process through quantum field
                        var result = _linguisticModel.ProcessTextToQuantumField(paragraph);
                        
                        // Update progress using Invoke to ensure thread safety
                        var progress = (int)((i + 1.0) / paragraphs.Length * 100);
                        
                        if (progressBarTraining.InvokeRequired)
                        {
                            progressBarTraining.Invoke(new Action(() => progressBarTraining.Value = progress));
                        }
                        else
                        {
                            progressBarTraining.Value = progress;
                        }
                        
                        var statusText = $"جاري التدريب... {progress}%";
                        if (lblTrainingStatus.InvokeRequired)
                        {
                            lblTrainingStatus.Invoke(new Action(() => UpdateTrainingStatus(statusText)));
                        }
                        else
                        {
                            UpdateTrainingStatus(statusText);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل في عملية التدريب: {ex.Message}", ex);
            }
        }
        
        #endregion

        #region Private Methods - Testing
        
        /// <summary>
        /// Process a question and return an answer
        /// </summary>
        private string ProcessQuestion(string question)
        {
            try
            {
                // Process question through quantum field
                var quantumResult = _linguisticModel.ProcessTextToQuantumField(question);
                
                // Find relevant information in training data
                var relevantData = FindRelevantData(question);
                
                // Generate answer based on quantum processing and relevant data
                var answer = GenerateAnswer(question, relevantData, quantumResult);
                
                return answer;
            }
            catch (Exception ex)
            {
                return $"عذراً، حدث خطأ في معالجة سؤالك: {ex.Message}";
            }
        }
        
        /// <summary>
        /// Find relevant data from training based on question
        /// </summary>
        private List<string> FindRelevantData(string question)
        {
            var relevantData = new List<string>();
            var questionWords = question.ToLower().Split(new[] { ' ', '\t', ',', '.', '؟', '?' }, 
                StringSplitOptions.RemoveEmptyEntries);
            
            lock (_lockObject)
            {
                foreach (var data in _trainingData)
                {
                    var dataWords = data.ToLower().Split(new[] { ' ', '\t', ',', '.', '\n', '\r' }, 
                        StringSplitOptions.RemoveEmptyEntries);
                    
                    // Calculate similarity
                    var commonWords = 0;
                    foreach (var qWord in questionWords)
                    {
                        // Use LINQ Contains with StringComparison
                        if (dataWords.Any(word => string.Equals(word, qWord, StringComparison.OrdinalIgnoreCase)))
                            commonWords++;
                    }
                    
                    // If enough common words, consider it relevant
                    if (commonWords >= Math.Max(1, questionWords.Length * 0.2))
                    {
                        relevantData.Add(data);
                    }
                }
            }
            
            return relevantData;
        }
        
        /// <summary>
        /// Generate answer based on question, relevant data, and quantum processing
        /// </summary>
        private string GenerateAnswer(string question, List<string> relevantData, QuantumFieldResult quantumResult)
        {
            if (relevantData.Count == 0)
            {
                return "عذراً، لم أجد معلومات ذات صلة بسؤالك في بيانات التدريب. يرجى التأكد من وجود المعلومات المطلوبة أو إعادة صياغة السؤال.";
            }
            
            // Simple answer generation - in a real system, this would be more sophisticated
            var answer = "بناءً على بيانات التدريب المتاحة:\n\n";
            
            // Add most relevant data
            var mostRelevant = relevantData[0];
            if (mostRelevant.Length > 500)
            {
                mostRelevant = mostRelevant.Substring(0, 500) + "...";
            }
            
            answer += mostRelevant + "\n\n";
            
            // Add quantum processing information
            if (quantumResult != null)
            {
                answer += $"معلومات المعالجة الكمومية:\n";
                answer += $"- مستوى التماسك: {quantumResult.CoherenceLevel:F2}\n";
                answer += $"- قوة الحقل: {quantumResult.FieldStrength:F2}\n";
                answer += $"- عدد الجسيمات: {quantumResult.Particles?.Count ?? 0}\n";
            }
            
            if (relevantData.Count > 1)
            {
                answer += $"\nملاحظة: تم العثور على {relevantData.Count} معلومات ذات صلة إضافية.";
            }
            
            return answer;
        }
        
        #endregion

        #region UI Update Methods
        
        /// <summary>
        /// Update UI based on current state
        /// </summary>
        private void UpdateUI()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(UpdateUI));
                return;
            }
            
            // Update training controls
            btnTrain.Enabled = !string.IsNullOrWhiteSpace(rtbTrainingText.Text);
            btnSaveTraining.Enabled = _isModelTrained;
            
            // Update testing controls - only check if model is trained
            // The question text check will be handled in btnAsk_Click
            btnAsk.Enabled = _isModelTrained;
            
            // Update model info
            lblTrainingDataCount.Text = $"عدد بيانات التدريب: {_trainingData.Count} عنصر";
            lblModelStatus.Text = _isModelTrained ? "حالة النموذج: مدرب وجاهز" : "حالة النموذج: غير مدرب";
            lblModelStatus.ForeColor = _isModelTrained ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }
        
        /// <summary>
        /// Update training status
        /// </summary>
        private void UpdateTrainingStatus(string status)
        {
            if (lblTrainingStatus.InvokeRequired)
            {
                lblTrainingStatus.Invoke(new Action(() => lblTrainingStatus.Text = $"الحالة: {status}"));
            }
            else
            {
                lblTrainingStatus.Text = $"الحالة: {status}";
            }
        }
        
        /// <summary>
        /// Update status bar
        /// </summary>
        private void UpdateStatus(string status)
        {
            if (statusStrip.InvokeRequired)
            {
                statusStrip.Invoke(new Action(() => statusLabel.Text = status));
            }
            else
            {
                statusLabel.Text = status;
            }
        }
        
        /// <summary>
        /// Disable training controls during training
        /// </summary>
        private void DisableTrainingControls()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(DisableTrainingControls));
                return;
            }
            
            btnTrain.Enabled = false;
            btnPasteText.Enabled = false;
            btnOpenFile.Enabled = false;
            rtbTrainingText.Enabled = false;
            progressBarTraining.Value = 0;
        }
        
        /// <summary>
        /// Enable training controls after training
        /// </summary>
        private void EnableTrainingControls()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(EnableTrainingControls));
                return;
            }
            
            btnPasteText.Enabled = true;
            btnOpenFile.Enabled = true;
            rtbTrainingText.Enabled = true;
            progressBarTraining.Value = 100;
        }
        
        /// <summary>
        /// Handle question text change
        /// </summary>
        private void txtQuestion_TextChanged(object sender, EventArgs e)
        {
            // Update ask button based on model status and question text
            if (_isModelTrained)
            {
                btnAsk.Enabled = !string.IsNullOrWhiteSpace(txtQuestion.Text);
            }
            else
            {
                btnAsk.Enabled = false;
            }
        }
        
        #endregion
    }
}