namespace filtering_program
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.InputPanel = new System.Windows.Forms.Panel();
            this.inputLevelTag = new System.Windows.Forms.Label();
            this.InputLevel = new System.Windows.Forms.TrackBar();
            this.MonitorButton = new System.Windows.Forms.Button();
            this.ConnectButton = new System.Windows.Forms.Button();
            this.RecButton = new System.Windows.Forms.Button();
            this.processingStatus = new System.Windows.Forms.ProgressBar();
            this.ProcessingPanel = new System.Windows.Forms.Panel();
            this.LearningFactorLabel = new System.Windows.Forms.Label();
            this.LearningFactorInput = new System.Windows.Forms.TextBox();
            this.LowCutLabel = new System.Windows.Forms.Label();
            this.HighCutLabel = new System.Windows.Forms.Label();
            this.HighCutInput = new System.Windows.Forms.TextBox();
            this.FilterOrderInput = new System.Windows.Forms.TextBox();
            this.CutoffFrequencyLabel = new System.Windows.Forms.Label();
            this.FilterOrderLabel = new System.Windows.Forms.Label();
            this.FilterSelectLabel = new System.Windows.Forms.Label();
            this.CutoffInput = new System.Windows.Forms.TextBox();
            this.FilterSelect = new System.Windows.Forms.ComboBox();
            this.OutputPanel = new System.Windows.Forms.Panel();
            this.SignalSpectrePlot = new OxyPlot.WindowsForms.PlotView();
            this.HelpProvider = new System.Windows.Forms.HelpProvider();
            this.InfoBox = new System.Windows.Forms.RichTextBox();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.InputPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.InputLevel)).BeginInit();
            this.ProcessingPanel.SuspendLayout();
            this.OutputPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // InputPanel
            // 
            this.InputPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.InputPanel.Controls.Add(this.inputLevelTag);
            this.InputPanel.Controls.Add(this.InputLevel);
            this.InputPanel.Controls.Add(this.MonitorButton);
            this.InputPanel.Controls.Add(this.ConnectButton);
            this.InputPanel.Controls.Add(this.RecButton);
            this.InputPanel.Location = new System.Drawing.Point(1, 1);
            this.InputPanel.Name = "InputPanel";
            this.InputPanel.Size = new System.Drawing.Size(265, 331);
            this.InputPanel.TabIndex = 0;
            // 
            // inputLevelTag
            // 
            this.inputLevelTag.AutoSize = true;
            this.inputLevelTag.Location = new System.Drawing.Point(217, 268);
            this.inputLevelTag.Name = "inputLevelTag";
            this.inputLevelTag.Size = new System.Drawing.Size(36, 16);
            this.inputLevelTag.TabIndex = 4;
            this.inputLevelTag.Text = "AMP";
            // 
            // InputLevel
            // 
            this.InputLevel.BackColor = System.Drawing.SystemColors.Control;
            this.InputLevel.LargeChange = 1;
            this.InputLevel.Location = new System.Drawing.Point(197, 11);
            this.InputLevel.Name = "InputLevel";
            this.InputLevel.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.InputLevel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.InputLevel.RightToLeftLayout = true;
            this.HelpProvider.SetShowHelp(this.InputLevel, true);
            this.InputLevel.Size = new System.Drawing.Size(56, 254);
            this.InputLevel.TabIndex = 3;
            this.InputLevel.Value = 7;
            this.InputLevel.Scroll += new System.EventHandler(this.InputLevel_Scroll);
            // 
            // MonitorButton
            // 
            this.MonitorButton.BackColor = System.Drawing.Color.SkyBlue;
            this.MonitorButton.Enabled = false;
            this.MonitorButton.Location = new System.Drawing.Point(3, 110);
            this.MonitorButton.Name = "MonitorButton";
            this.MonitorButton.Size = new System.Drawing.Size(123, 109);
            this.MonitorButton.TabIndex = 0;
            this.MonitorButton.Text = "MONITOR";
            this.MonitorButton.UseVisualStyleBackColor = false;
            this.MonitorButton.Click += new System.EventHandler(this.ToggleMonitor_Click_1);
            // 
            // ConnectButton
            // 
            this.ConnectButton.BackColor = System.Drawing.Color.Lime;
            this.ConnectButton.Location = new System.Drawing.Point(3, 3);
            this.ConnectButton.Name = "ConnectButton";
            this.ConnectButton.Size = new System.Drawing.Size(123, 113);
            this.ConnectButton.TabIndex = 2;
            this.ConnectButton.Text = "CONNECT";
            this.ConnectButton.UseVisualStyleBackColor = false;
            this.ConnectButton.Click += new System.EventHandler(this.ToggleConnect_Click);
            // 
            // RecButton
            // 
            this.RecButton.BackColor = System.Drawing.Color.Crimson;
            this.RecButton.Enabled = false;
            this.RecButton.Location = new System.Drawing.Point(3, 211);
            this.RecButton.Name = "RecButton";
            this.RecButton.Size = new System.Drawing.Size(123, 117);
            this.RecButton.TabIndex = 1;
            this.RecButton.Text = "REC";
            this.RecButton.UseVisualStyleBackColor = false;
            this.RecButton.Click += new System.EventHandler(this.RecButton_Click);
            // 
            // processingStatus
            // 
            this.processingStatus.Location = new System.Drawing.Point(203, 307);
            this.processingStatus.Name = "processingStatus";
            this.processingStatus.Size = new System.Drawing.Size(148, 21);
            this.processingStatus.TabIndex = 1;
            // 
            // ProcessingPanel
            // 
            this.ProcessingPanel.Controls.Add(this.LearningFactorLabel);
            this.ProcessingPanel.Controls.Add(this.LearningFactorInput);
            this.ProcessingPanel.Controls.Add(this.LowCutLabel);
            this.ProcessingPanel.Controls.Add(this.HighCutLabel);
            this.ProcessingPanel.Controls.Add(this.HighCutInput);
            this.ProcessingPanel.Controls.Add(this.FilterOrderInput);
            this.ProcessingPanel.Controls.Add(this.CutoffFrequencyLabel);
            this.ProcessingPanel.Controls.Add(this.FilterOrderLabel);
            this.ProcessingPanel.Controls.Add(this.FilterSelectLabel);
            this.ProcessingPanel.Controls.Add(this.CutoffInput);
            this.ProcessingPanel.Controls.Add(this.FilterSelect);
            this.ProcessingPanel.Location = new System.Drawing.Point(272, 1);
            this.ProcessingPanel.Name = "ProcessingPanel";
            this.ProcessingPanel.Size = new System.Drawing.Size(178, 331);
            this.ProcessingPanel.TabIndex = 2;
            // 
            // LearningFactorLabel
            // 
            this.LearningFactorLabel.AutoSize = true;
            this.LearningFactorLabel.Location = new System.Drawing.Point(0, 108);
            this.LearningFactorLabel.Name = "LearningFactorLabel";
            this.LearningFactorLabel.Size = new System.Drawing.Size(100, 16);
            this.LearningFactorLabel.TabIndex = 10;
            this.LearningFactorLabel.Text = "Learning Factor";
            this.LearningFactorLabel.Visible = false;
            // 
            // LearningFactorInput
            // 
            this.LearningFactorInput.Location = new System.Drawing.Point(0, 127);
            this.LearningFactorInput.Name = "LearningFactorInput";
            this.LearningFactorInput.Size = new System.Drawing.Size(100, 22);
            this.LearningFactorInput.TabIndex = 9;
            this.LearningFactorInput.Visible = false;
            // 
            // LowCutLabel
            // 
            this.LowCutLabel.AutoSize = true;
            this.LowCutLabel.Location = new System.Drawing.Point(0, 61);
            this.LowCutLabel.Name = "LowCutLabel";
            this.LowCutLabel.Size = new System.Drawing.Size(66, 16);
            this.LowCutLabel.TabIndex = 8;
            this.LowCutLabel.Text = "Hz low cut";
            this.LowCutLabel.Visible = false;
            // 
            // HighCutLabel
            // 
            this.HighCutLabel.AutoSize = true;
            this.HighCutLabel.Location = new System.Drawing.Point(0, 108);
            this.HighCutLabel.Name = "HighCutLabel";
            this.HighCutLabel.Size = new System.Drawing.Size(71, 16);
            this.HighCutLabel.TabIndex = 7;
            this.HighCutLabel.Text = "Hz high cut";
            this.HighCutLabel.Visible = false;
            // 
            // HighCutInput
            // 
            this.HighCutInput.Location = new System.Drawing.Point(0, 125);
            this.HighCutInput.Name = "HighCutInput";
            this.HighCutInput.Size = new System.Drawing.Size(100, 22);
            this.HighCutInput.TabIndex = 6;
            this.HighCutInput.Visible = false;
            // 
            // FilterOrderInput
            // 
            this.FilterOrderInput.Location = new System.Drawing.Point(0, 80);
            this.FilterOrderInput.Name = "FilterOrderInput";
            this.FilterOrderInput.Size = new System.Drawing.Size(100, 22);
            this.FilterOrderInput.TabIndex = 5;
            this.FilterOrderInput.Visible = false;
            // 
            // CutoffFrequencyLabel
            // 
            this.CutoffFrequencyLabel.AutoSize = true;
            this.CutoffFrequencyLabel.Location = new System.Drawing.Point(0, 61);
            this.CutoffFrequencyLabel.Name = "CutoffFrequencyLabel";
            this.CutoffFrequencyLabel.Size = new System.Drawing.Size(98, 16);
            this.CutoffFrequencyLabel.TabIndex = 4;
            this.CutoffFrequencyLabel.Text = "Cutoff freq in Hz";
            // 
            // FilterOrderLabel
            // 
            this.FilterOrderLabel.AutoSize = true;
            this.FilterOrderLabel.Location = new System.Drawing.Point(3, 61);
            this.FilterOrderLabel.Name = "FilterOrderLabel";
            this.FilterOrderLabel.Size = new System.Drawing.Size(73, 16);
            this.FilterOrderLabel.TabIndex = 3;
            this.FilterOrderLabel.Text = "Filter Order";
            this.FilterOrderLabel.Visible = false;
            // 
            // FilterSelectLabel
            // 
            this.FilterSelectLabel.AutoSize = true;
            this.FilterSelectLabel.Location = new System.Drawing.Point(0, 8);
            this.FilterSelectLabel.Name = "FilterSelectLabel";
            this.FilterSelectLabel.Size = new System.Drawing.Size(162, 16);
            this.FilterSelectLabel.TabIndex = 2;
            this.FilterSelectLabel.Text = "Select the filtering method:";
            // 
            // CutoffInput
            // 
            this.CutoffInput.Location = new System.Drawing.Point(0, 80);
            this.CutoffInput.Name = "CutoffInput";
            this.CutoffInput.Size = new System.Drawing.Size(100, 22);
            this.CutoffInput.TabIndex = 1;
            // 
            // FilterSelect
            // 
            this.FilterSelect.AllowDrop = true;
            this.FilterSelect.FormattingEnabled = true;
            this.FilterSelect.Location = new System.Drawing.Point(0, 27);
            this.FilterSelect.Name = "FilterSelect";
            this.FilterSelect.Size = new System.Drawing.Size(165, 24);
            this.FilterSelect.TabIndex = 0;
            this.FilterSelect.SelectedIndexChanged += new System.EventHandler(this.FilterSelect_SelectedIndexChanged);
            // 
            // OutputPanel
            // 
            this.OutputPanel.Controls.Add(this.SignalSpectrePlot);
            this.OutputPanel.Controls.Add(this.processingStatus);
            this.OutputPanel.Location = new System.Drawing.Point(443, 1);
            this.OutputPanel.Name = "OutputPanel";
            this.OutputPanel.Size = new System.Drawing.Size(354, 331);
            this.OutputPanel.TabIndex = 3;
            // 
            // SignalSpectrePlot
            // 
            this.SignalSpectrePlot.Location = new System.Drawing.Point(3, 11);
            this.SignalSpectrePlot.Name = "SignalSpectrePlot";
            this.SignalSpectrePlot.PanCursor = System.Windows.Forms.Cursors.Hand;
            this.SignalSpectrePlot.Size = new System.Drawing.Size(342, 273);
            this.SignalSpectrePlot.TabIndex = 2;
            this.SignalSpectrePlot.Text = "FFT";
            this.SignalSpectrePlot.ZoomHorizontalCursor = System.Windows.Forms.Cursors.SizeWE;
            this.SignalSpectrePlot.ZoomRectangleCursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.SignalSpectrePlot.ZoomVerticalCursor = System.Windows.Forms.Cursors.SizeNS;
            // 
            // InfoBox
            // 
            this.InfoBox.Location = new System.Drawing.Point(1, 338);
            this.InfoBox.Name = "InfoBox";
            this.InfoBox.Size = new System.Drawing.Size(796, 120);
            this.InfoBox.TabIndex = 4;
            this.InfoBox.Text = "";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.saveFileDialog1_FileOk);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.InfoBox);
            this.Controls.Add(this.OutputPanel);
            this.Controls.Add(this.ProcessingPanel);
            this.Controls.Add(this.InputPanel);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.InputPanel.ResumeLayout(false);
            this.InputPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.InputLevel)).EndInit();
            this.ProcessingPanel.ResumeLayout(false);
            this.ProcessingPanel.PerformLayout();
            this.OutputPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel InputPanel;
        private System.Windows.Forms.ProgressBar processingStatus;
        private System.Windows.Forms.Panel ProcessingPanel;
        private System.Windows.Forms.Panel OutputPanel;
        private System.Windows.Forms.ComboBox FilterSelect;
        private System.Windows.Forms.Button MonitorButton;
        private System.Windows.Forms.Button RecButton;
        private System.Windows.Forms.Button ConnectButton;
        private System.Windows.Forms.HelpProvider HelpProvider;
        private System.Windows.Forms.RichTextBox InfoBox;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.TrackBar InputLevel;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Windows.Forms.Label inputLevelTag;
        private System.Windows.Forms.Label FilterSelectLabel;
        private System.Windows.Forms.TextBox CutoffInput;
        private System.Windows.Forms.Label CutoffFrequencyLabel;
        private System.Windows.Forms.Label FilterOrderLabel;
        private System.Windows.Forms.TextBox FilterOrderInput;
        private System.Windows.Forms.Label LowCutLabel;
        private System.Windows.Forms.Label HighCutLabel;
        private System.Windows.Forms.TextBox HighCutInput;
        private System.Windows.Forms.Label LearningFactorLabel;
        private System.Windows.Forms.TextBox LearningFactorInput;
        private OxyPlot.WindowsForms.PlotView SignalSpectrePlot;
    }
}

