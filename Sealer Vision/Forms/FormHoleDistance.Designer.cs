namespace FAVIS
{
    partial class FormHoleDistance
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
            this.label_ToolTitle_Pattern = new System.Windows.Forms.Label();
            this.button_ShowLine = new System.Windows.Forms.Button();
            this.button_CalculateResolution = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label_Calibration_Data1 = new System.Windows.Forms.Label();
            this.textActual = new System.Windows.Forms.TextBox();
            this.label_Calibration_Data2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.comboCamera = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.textHoleDistance = new System.Windows.Forms.TextBox();
            this.buttonSetZeroBody = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonManualRun = new System.Windows.Forms.Button();
            this.labelResultDistance = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label_ToolTitle_Pattern
            // 
            this.label_ToolTitle_Pattern.AutoSize = true;
            this.label_ToolTitle_Pattern.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ToolTitle_Pattern.Location = new System.Drawing.Point(5, 5);
            this.label_ToolTitle_Pattern.Name = "label_ToolTitle_Pattern";
            this.label_ToolTitle_Pattern.Size = new System.Drawing.Size(114, 18);
            this.label_ToolTitle_Pattern.TabIndex = 33;
            this.label_ToolTitle_Pattern.Text = "Hole Distance";
            this.label_ToolTitle_Pattern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button_ShowLine
            // 
            this.button_ShowLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_ShowLine.Location = new System.Drawing.Point(51, 70);
            this.button_ShowLine.Name = "button_ShowLine";
            this.button_ShowLine.Size = new System.Drawing.Size(114, 26);
            this.button_ShowLine.TabIndex = 34;
            this.button_ShowLine.Text = "Lines";
            this.button_ShowLine.UseVisualStyleBackColor = true;
            this.button_ShowLine.Click += new System.EventHandler(this.button_ShowLine_Click);
            // 
            // button_CalculateResolution
            // 
            this.button_CalculateResolution.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_CalculateResolution.Location = new System.Drawing.Point(53, 150);
            this.button_CalculateResolution.Name = "button_CalculateResolution";
            this.button_CalculateResolution.Size = new System.Drawing.Size(114, 26);
            this.button_CalculateResolution.TabIndex = 35;
            this.button_CalculateResolution.Text = "Calculate";
            this.button_CalculateResolution.UseVisualStyleBackColor = true;
            this.button_CalculateResolution.Click += new System.EventHandler(this.button_CalculateResolution_Click);
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.SystemColors.Control;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(43, 99);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(136, 20);
            this.label11.TabIndex = 40;
            this.label11.Text = "Actual Dist(mm)";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Calibration_Data1
            // 
            this.label_Calibration_Data1.BackColor = System.Drawing.Color.Gainsboro;
            this.label_Calibration_Data1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Calibration_Data1.ForeColor = System.Drawing.Color.Black;
            this.label_Calibration_Data1.Location = new System.Drawing.Point(43, 180);
            this.label_Calibration_Data1.Name = "label_Calibration_Data1";
            this.label_Calibration_Data1.Size = new System.Drawing.Size(141, 25);
            this.label_Calibration_Data1.TabIndex = 41;
            this.label_Calibration_Data1.Text = "Cam1(mm/pixel) : 0.000";
            this.label_Calibration_Data1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textActual
            // 
            this.textActual.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textActual.Location = new System.Drawing.Point(65, 122);
            this.textActual.Name = "textActual";
            this.textActual.Size = new System.Drawing.Size(89, 21);
            this.textActual.TabIndex = 42;
            this.textActual.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textActual_KeyPress);
            // 
            // label_Calibration_Data2
            // 
            this.label_Calibration_Data2.BackColor = System.Drawing.Color.Gainsboro;
            this.label_Calibration_Data2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Calibration_Data2.ForeColor = System.Drawing.Color.Black;
            this.label_Calibration_Data2.Location = new System.Drawing.Point(43, 205);
            this.label_Calibration_Data2.Name = "label_Calibration_Data2";
            this.label_Calibration_Data2.Size = new System.Drawing.Size(141, 25);
            this.label_Calibration_Data2.TabIndex = 47;
            this.label_Calibration_Data2.Text = "Cam2(mm/pixel) : 0.000";
            this.label_Calibration_Data2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button_ShowLine);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label_Calibration_Data2);
            this.groupBox1.Controls.Add(this.comboCamera);
            this.groupBox1.Controls.Add(this.button_CalculateResolution);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label_Calibration_Data1);
            this.groupBox1.Controls.Add(this.textActual);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(41, 48);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(221, 255);
            this.groupBox1.TabIndex = 48;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Pixel Resolution";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.Control;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(42, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 20);
            this.label1.TabIndex = 48;
            this.label1.Text = "Camera #";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboCamera
            // 
            this.comboCamera.FormattingEnabled = true;
            this.comboCamera.Items.AddRange(new object[] {
            "1",
            "2"});
            this.comboCamera.Location = new System.Drawing.Point(107, 37);
            this.comboCamera.Name = "comboCamera";
            this.comboCamera.Size = new System.Drawing.Size(58, 23);
            this.comboCamera.TabIndex = 49;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.textHoleDistance);
            this.groupBox2.Controls.Add(this.buttonSetZeroBody);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(299, 50);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(260, 157);
            this.groupBox2.TabIndex = 49;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Master Body";
            // 
            // textHoleDistance
            // 
            this.textHoleDistance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textHoleDistance.Location = new System.Drawing.Point(147, 51);
            this.textHoleDistance.Name = "textHoleDistance";
            this.textHoleDistance.Size = new System.Drawing.Size(92, 21);
            this.textHoleDistance.TabIndex = 48;
            this.textHoleDistance.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textHoleDistance_KeyPress);
            // 
            // buttonSetZeroBody
            // 
            this.buttonSetZeroBody.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSetZeroBody.Location = new System.Drawing.Point(45, 97);
            this.buttonSetZeroBody.Name = "buttonSetZeroBody";
            this.buttonSetZeroBody.Size = new System.Drawing.Size(169, 38);
            this.buttonSetZeroBody.TabIndex = 34;
            this.buttonSetZeroBody.Text = "Set Master Body";
            this.buttonSetZeroBody.UseVisualStyleBackColor = true;
            this.buttonSetZeroBody.Click += new System.EventHandler(this.buttonSetZeroBody_Click);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.Control;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(17, 49);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 20);
            this.label4.TabIndex = 40;
            this.label4.Text = "Hole distance(mm)";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonManualRun
            // 
            this.buttonManualRun.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonManualRun.Location = new System.Drawing.Point(347, 232);
            this.buttonManualRun.Name = "buttonManualRun";
            this.buttonManualRun.Size = new System.Drawing.Size(169, 38);
            this.buttonManualRun.TabIndex = 49;
            this.buttonManualRun.Text = "Manual Run";
            this.buttonManualRun.UseVisualStyleBackColor = true;
            this.buttonManualRun.Click += new System.EventHandler(this.buttonManualRun_Click);
            // 
            // labelResultDistance
            // 
            this.labelResultDistance.BackColor = System.Drawing.SystemColors.Control;
            this.labelResultDistance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelResultDistance.ForeColor = System.Drawing.Color.Black;
            this.labelResultDistance.Location = new System.Drawing.Point(354, 278);
            this.labelResultDistance.Name = "labelResultDistance";
            this.labelResultDistance.Size = new System.Drawing.Size(184, 25);
            this.labelResultDistance.TabIndex = 50;
            this.labelResultDistance.Text = "Hole Distance(mm) : 0.000";
            this.labelResultDistance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FormHoleDistance
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(600, 350);
            this.Controls.Add(this.labelResultDistance);
            this.Controls.Add(this.buttonManualRun);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label_ToolTitle_Pattern);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormHoleDistance";
            this.Text = "FormToolCalibration";
            this.Load += new System.EventHandler(this.FormHoleDistance_Load);
            this.Shown += new System.EventHandler(this.FormHoleDistance_Shown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_ToolTitle_Pattern;
        private System.Windows.Forms.Button button_ShowLine;
        private System.Windows.Forms.Button button_CalculateResolution;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label_Calibration_Data1;
        private System.Windows.Forms.TextBox textActual;
        private System.Windows.Forms.Label label_Calibration_Data2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboCamera;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox textHoleDistance;
        private System.Windows.Forms.Button buttonSetZeroBody;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonManualRun;
        private System.Windows.Forms.Label labelResultDistance;
    }
}