namespace AtomicLinguisticSystem
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabTraining = new System.Windows.Forms.TabPage();
            this.groupBoxTrainingInput = new System.Windows.Forms.GroupBox();
            this.btnPasteText = new System.Windows.Forms.Button();
            this.btnOpenFile = new System.Windows.Forms.Button();
            this.rtbTrainingText = new System.Windows.Forms.RichTextBox();
            this.groupBoxTrainingControls = new System.Windows.Forms.GroupBox();
            this.btnSaveTraining = new System.Windows.Forms.Button();
            this.btnTrain = new System.Windows.Forms.Button();
            this.progressBarTraining = new System.Windows.Forms.ProgressBar();
            this.lblTrainingStatus = new System.Windows.Forms.Label();
            this.tabTesting = new System.Windows.Forms.TabPage();
            this.groupBoxQuestion = new System.Windows.Forms.GroupBox();
            this.txtQuestion = new System.Windows.Forms.TextBox();
            this.btnAsk = new System.Windows.Forms.Button();
            this.groupBoxAnswer = new System.Windows.Forms.GroupBox();
            this.rtbAnswer = new System.Windows.Forms.RichTextBox();
            this.groupBoxModelInfo = new System.Windows.Forms.GroupBox();
            this.lblModelStatus = new System.Windows.Forms.Label();
            this.lblTrainingDataCount = new System.Windows.Forms.Label();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileSave = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsClearTraining = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsExportModel = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelpAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControlMain.SuspendLayout();
            this.tabTraining.SuspendLayout();
            this.groupBoxTrainingInput.SuspendLayout();
            this.groupBoxTrainingControls.SuspendLayout();
            this.tabTesting.SuspendLayout();
            this.groupBoxQuestion.SuspendLayout();
            this.groupBoxAnswer.SuspendLayout();
            this.groupBoxModelInfo.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlMain.Controls.Add(this.tabTraining);
            this.tabControlMain.Controls.Add(this.tabTesting);
            this.tabControlMain.Location = new System.Drawing.Point(12, 31);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1160, 610);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabTraining
            // 
            this.tabTraining.Controls.Add(this.groupBoxTrainingInput);
            this.tabTraining.Controls.Add(this.groupBoxTrainingControls);
            this.tabTraining.Location = new System.Drawing.Point(4, 22);
            this.tabTraining.Name = "tabTraining";
            this.tabTraining.Padding = new System.Windows.Forms.Padding(3);
            this.tabTraining.Size = new System.Drawing.Size(1152, 584);
            this.tabTraining.TabIndex = 0;
            this.tabTraining.Text = "التدريب";
            this.tabTraining.UseVisualStyleBackColor = true;
            // 
            // groupBoxTrainingInput
            // 
            this.groupBoxTrainingInput.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxTrainingInput.Controls.Add(this.btnPasteText);
            this.groupBoxTrainingInput.Controls.Add(this.btnOpenFile);
            this.groupBoxTrainingInput.Controls.Add(this.rtbTrainingText);
            this.groupBoxTrainingInput.Location = new System.Drawing.Point(10, 10);
            this.groupBoxTrainingInput.Name = "groupBoxTrainingInput";
            this.groupBoxTrainingInput.Size = new System.Drawing.Size(1130, 400);
            this.groupBoxTrainingInput.TabIndex = 0;
            this.groupBoxTrainingInput.TabStop = false;
            this.groupBoxTrainingInput.Text = "مصدر بيانات التدريب";
            // 
            // btnPasteText
            // 
            this.btnPasteText.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPasteText.Location = new System.Drawing.Point(1030, 25);
            this.btnPasteText.Name = "btnPasteText";
            this.btnPasteText.Size = new System.Drawing.Size(90, 30);
            this.btnPasteText.TabIndex = 2;
            this.btnPasteText.Text = "لصق نص";
            this.btnPasteText.UseVisualStyleBackColor = true;
            this.btnPasteText.Click += new System.EventHandler(this.btnPasteText_Click);
            // 
            // btnOpenFile
            // 
            this.btnOpenFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenFile.Location = new System.Drawing.Point(930, 25);
            this.btnOpenFile.Name = "btnOpenFile";
            this.btnOpenFile.Size = new System.Drawing.Size(90, 30);
            this.btnOpenFile.TabIndex = 1;
            this.btnOpenFile.Text = "فتح ملف";
            this.btnOpenFile.UseVisualStyleBackColor = true;
            this.btnOpenFile.Click += new System.EventHandler(this.btnOpenFile_Click);
            // 
            // rtbTrainingText
            // 
            this.rtbTrainingText.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbTrainingText.Location = new System.Drawing.Point(10, 65);
            this.rtbTrainingText.Name = "rtbTrainingText";
            this.rtbTrainingText.Size = new System.Drawing.Size(1110, 320);
            this.rtbTrainingText.TabIndex = 0;
            this.rtbTrainingText.Text = "";
            this.toolTip.SetToolTip(this.rtbTrainingText, "أدخل أو الصق النص هنا للتدريب");
            // 
            // groupBoxTrainingControls
            // 
            this.groupBoxTrainingControls.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxTrainingControls.Controls.Add(this.btnSaveTraining);
            this.groupBoxTrainingControls.Controls.Add(this.btnTrain);
            this.groupBoxTrainingControls.Controls.Add(this.progressBarTraining);
            this.groupBoxTrainingControls.Controls.Add(this.lblTrainingStatus);
            this.groupBoxTrainingControls.Location = new System.Drawing.Point(10, 420);
            this.groupBoxTrainingControls.Name = "groupBoxTrainingControls";
            this.groupBoxTrainingControls.Size = new System.Drawing.Size(1130, 150);
            this.groupBoxTrainingControls.TabIndex = 1;
            this.groupBoxTrainingControls.TabStop = false;
            this.groupBoxTrainingControls.Text = "عناصر التحكم في التدريب";
            // 
            // btnSaveTraining
            // 
            this.btnSaveTraining.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveTraining.Enabled = false;
            this.btnSaveTraining.Location = new System.Drawing.Point(930, 110);
            this.btnSaveTraining.Name = "btnSaveTraining";
            this.btnSaveTraining.Size = new System.Drawing.Size(190, 30);
            this.btnSaveTraining.TabIndex = 3;
            this.btnSaveTraining.Text = "حفظ بيانات التدريب";
            this.btnSaveTraining.UseVisualStyleBackColor = true;
            this.btnSaveTraining.Click += new System.EventHandler(this.btnSaveTraining_Click);
            // 
            // btnTrain
            // 
            this.btnTrain.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTrain.Enabled = false;
            this.btnTrain.Location = new System.Drawing.Point(10, 110);
            this.btnTrain.Name = "btnTrain";
            this.btnTrain.Size = new System.Drawing.Size(150, 30);
            this.btnTrain.TabIndex = 2;
            this.btnTrain.Text = "بدء التدريب";
            this.btnTrain.UseVisualStyleBackColor = true;
            this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);
            // 
            // progressBarTraining
            // 
            this.progressBarTraining.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBarTraining.Location = new System.Drawing.Point(10, 70);
            this.progressBarTraining.Name = "progressBarTraining";
            this.progressBarTraining.Size = new System.Drawing.Size(1110, 25);
            this.progressBarTraining.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBarTraining.TabIndex = 1;
            // 
            // lblTrainingStatus
            // 
            this.lblTrainingStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrainingStatus.AutoSize = true;
            this.lblTrainingStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrainingStatus.ForeColor = System.Drawing.Color.Blue;
            this.lblTrainingStatus.Location = new System.Drawing.Point(10, 30);
            this.lblTrainingStatus.Name = "lblTrainingStatus";
            this.lblTrainingStatus.Size = new System.Drawing.Size(169, 15);
            this.lblTrainingStatus.TabIndex = 0;
            this.lblTrainingStatus.Text = "الحالة: في انتظار بيانات التدريب";
            // 
            // tabTesting
            // 
            this.tabTesting.Controls.Add(this.groupBoxQuestion);
            this.tabTesting.Controls.Add(this.groupBoxAnswer);
            this.tabTesting.Controls.Add(this.groupBoxModelInfo);
            this.tabTesting.Location = new System.Drawing.Point(4, 22);
            this.tabTesting.Name = "tabTesting";
            this.tabTesting.Padding = new System.Windows.Forms.Padding(3);
            this.tabTesting.Size = new System.Drawing.Size(1152, 584);
            this.tabTesting.TabIndex = 1;
            this.tabTesting.Text = "الاختبار";
            this.tabTesting.UseVisualStyleBackColor = true;
            // 
            // groupBoxQuestion
            // 
            this.groupBoxQuestion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxQuestion.Controls.Add(this.txtQuestion);
            this.groupBoxQuestion.Controls.Add(this.btnAsk);
            this.groupBoxQuestion.Location = new System.Drawing.Point(10, 10);
            this.groupBoxQuestion.Name = "groupBoxQuestion";
            this.groupBoxQuestion.Size = new System.Drawing.Size(1130, 120);
            this.groupBoxQuestion.TabIndex = 0;
            this.groupBoxQuestion.TabStop = false;
            this.groupBoxQuestion.Text = "السؤال";
            // 
            // txtQuestion
            // 
            this.txtQuestion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtQuestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuestion.Location = new System.Drawing.Point(10, 30);
            this.txtQuestion.Multiline = true;
            this.txtQuestion.Name = "txtQuestion";
            this.txtQuestion.Size = new System.Drawing.Size(1030, 50);
            this.txtQuestion.TabIndex = 0;
            this.txtQuestion.TextChanged += new System.EventHandler(this.txtQuestion_TextChanged);
            this.toolTip.SetToolTip(this.txtQuestion, "أدخل سؤالك أو استفسارك هنا");
            // 
            // btnAsk
            // 
            this.btnAsk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAsk.Enabled = false;
            this.btnAsk.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAsk.Location = new System.Drawing.Point(1050, 30);
            this.btnAsk.Name = "btnAsk";
            this.btnAsk.Size = new System.Drawing.Size(70, 50);
            this.btnAsk.TabIndex = 1;
            this.btnAsk.Text = "سؤال";
            this.btnAsk.UseVisualStyleBackColor = true;
            this.btnAsk.Click += new System.EventHandler(this.btnAsk_Click);
            // 
            // groupBoxAnswer
            // 
            this.groupBoxAnswer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxAnswer.Controls.Add(this.rtbAnswer);
            this.groupBoxAnswer.Location = new System.Drawing.Point(10, 140);
            this.groupBoxAnswer.Name = "groupBoxAnswer";
            this.groupBoxAnswer.Size = new System.Drawing.Size(1130, 350);
            this.groupBoxAnswer.TabIndex = 1;
            this.groupBoxAnswer.TabStop = false;
            this.groupBoxAnswer.Text = "الإجابة";
            // 
            // rtbAnswer
            // 
            this.rtbAnswer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbAnswer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbAnswer.Location = new System.Drawing.Point(10, 25);
            this.rtbAnswer.Name = "rtbAnswer";
            this.rtbAnswer.ReadOnly = true;
            this.rtbAnswer.Size = new System.Drawing.Size(1110, 310);
            this.rtbAnswer.TabIndex = 0;
            this.rtbAnswer.Text = "";
            // 
            // groupBoxModelInfo
            // 
            this.groupBoxModelInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxModelInfo.Controls.Add(this.lblModelStatus);
            this.groupBoxModelInfo.Controls.Add(this.lblTrainingDataCount);
            this.groupBoxModelInfo.Location = new System.Drawing.Point(10, 500);
            this.groupBoxModelInfo.Name = "groupBoxModelInfo";
            this.groupBoxModelInfo.Size = new System.Drawing.Size(1130, 70);
            this.groupBoxModelInfo.TabIndex = 2;
            this.groupBoxModelInfo.TabStop = false;
            this.groupBoxModelInfo.Text = "معلومات النموذج";
            // 
            // lblModelStatus
            // 
            this.lblModelStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblModelStatus.AutoSize = true;
            this.lblModelStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModelStatus.ForeColor = System.Drawing.Color.Green;
            this.lblModelStatus.Location = new System.Drawing.Point(10, 45);
            this.lblModelStatus.Name = "lblModelStatus";
            this.lblModelStatus.Size = new System.Drawing.Size(139, 15);
            this.lblModelStatus.TabIndex = 1;
            this.lblModelStatus.Text = "حالة النموذج: جاهز";
            // 
            // lblTrainingDataCount
            // 
            this.lblTrainingDataCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrainingDataCount.AutoSize = true;
            this.lblTrainingDataCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrainingDataCount.Location = new System.Drawing.Point(10, 20);
            this.lblTrainingDataCount.Name = "lblTrainingDataCount";
            this.lblTrainingDataCount.Size = new System.Drawing.Size(155, 15);
            this.lblTrainingDataCount.TabIndex = 0;
            this.lblTrainingDataCount.Text = "عدد بيانات التدريب: 0 عنصر";
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.openFileDialog.Title = "اختر ملف نصي للتدريب";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.Filter = "Training data (*.trn)|*.trn|All files (*.*)|*.*";
            this.saveFileDialog.Title = "حفظ بيانات التدريب";
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuTools,
            this.menuHelp});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1184, 24);
            this.menuStrip.TabIndex = 1;
            this.menuStrip.Text = "menuStrip1";
            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFileOpen,
            this.menuFileSave,
            this.menuFileExit});
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(37, 20);
            this.menuFile.Text = "ملف";
            // 
            // menuFileOpen
            // 
            this.menuFileOpen.Name = "menuFileOpen";
            this.menuFileOpen.Size = new System.Drawing.Size(133, 22);
            this.menuFileOpen.Text = "فتح ملف";
            this.menuFileOpen.Click += new System.EventHandler(this.menuFileOpen_Click);
            // 
            // menuFileSave
            // 
            this.menuFileSave.Name = "menuFileSave";
            this.menuFileSave.Size = new System.Drawing.Size(133, 22);
            this.menuFileSave.Text = "حفظ";
            this.menuFileSave.Click += new System.EventHandler(this.menuFileSave_Click);
            // 
            // menuFileExit
            // 
            this.menuFileExit.Name = "menuFileExit";
            this.menuFileExit.Size = new System.Drawing.Size(133, 22);
            this.menuFileExit.Text = "خروج";
            this.menuFileExit.Click += new System.EventHandler(this.menuFileExit_Click);
            // 
            // menuTools
            // 
            this.menuTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolsClearTraining,
            this.menuToolsExportModel});
            this.menuTools.Name = "menuTools";
            this.menuTools.Size = new System.Drawing.Size(48, 20);
            this.menuTools.Text = "أدوات";
            // 
            // menuToolsClearTraining
            // 
            this.menuToolsClearTraining.Name = "menuToolsClearTraining";
            this.menuToolsClearTraining.Size = new System.Drawing.Size(158, 22);
            this.menuToolsClearTraining.Text = "مسح بيانات التدريب";
            this.menuToolsClearTraining.Click += new System.EventHandler(this.menuToolsClearTraining_Click);
            // 
            // menuToolsExportModel
            // 
            this.menuToolsExportModel.Name = "menuToolsExportModel";
            this.menuToolsExportModel.Size = new System.Drawing.Size(158, 22);
            this.menuToolsExportModel.Text = "تصدير النموذج";
            this.menuToolsExportModel.Click += new System.EventHandler(this.menuToolsExportModel_Click);
            // 
            // menuHelp
            // 
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuHelpAbout});
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Size = new System.Drawing.Size(43, 20);
            this.menuHelp.Text = "مساعدة";
            // 
            // menuHelpAbout
            // 
            this.menuHelpAbout.Name = "menuHelpAbout";
            this.menuHelp.Size = new System.Drawing.Size(107, 22);
            this.menuHelpAbout.Text = "حول";
            this.menuHelpAbout.Click += new System.EventHandler(this.menuHelpAbout_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 652);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1184, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(39, 17);
            this.statusLabel.Text = "جاهز";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 674);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Atomic Linguistic System - النظام الذري اللغوي";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControlMain.ResumeLayout(false);
            this.tabTraining.ResumeLayout(false);
            this.groupBoxTrainingInput.ResumeLayout(false);
            this.groupBoxTrainingControls.ResumeLayout(false);
            this.groupBoxTrainingControls.PerformLayout();
            this.tabTesting.ResumeLayout(false);
            this.groupBoxQuestion.ResumeLayout(false);
            this.groupBoxQuestion.PerformLayout();
            this.groupBoxAnswer.ResumeLayout(false);
            this.groupBoxModelInfo.ResumeLayout(false);
            this.groupBoxModelInfo.PerformLayout();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabTraining;
        private System.Windows.Forms.TabPage tabTesting;
        private System.Windows.Forms.GroupBox groupBoxTrainingInput;
        private System.Windows.Forms.Button btnPasteText;
        private System.Windows.Forms.Button btnOpenFile;
        private System.Windows.Forms.RichTextBox rtbTrainingText;
        private System.Windows.Forms.GroupBox groupBoxTrainingControls;
        private System.Windows.Forms.Button btnSaveTraining;
        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.ProgressBar progressBarTraining;
        private System.Windows.Forms.Label lblTrainingStatus;
        private System.Windows.Forms.GroupBox groupBoxQuestion;
        private System.Windows.Forms.TextBox txtQuestion;
        private System.Windows.Forms.Button btnAsk;
        private System.Windows.Forms.GroupBox groupBoxAnswer;
        private System.Windows.Forms.RichTextBox rtbAnswer;
        private System.Windows.Forms.GroupBox groupBoxModelInfo;
        private System.Windows.Forms.Label lblModelStatus;
        private System.Windows.Forms.Label lblTrainingDataCount;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuFileOpen;
        private System.Windows.Forms.ToolStripMenuItem menuFileSave;
        private System.Windows.Forms.ToolStripMenuItem menuFileExit;
        private System.Windows.Forms.ToolStripMenuItem menuTools;
        private System.Windows.Forms.ToolStripMenuItem menuToolsClearTraining;
        private System.Windows.Forms.ToolStripMenuItem menuToolsExportModel;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuHelpAbout;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}