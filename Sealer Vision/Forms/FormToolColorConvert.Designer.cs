namespace FAVIS
{
    partial class FormColorConvert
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
            this.panelConvertColor = new System.Windows.Forms.Panel();
            this.buttonApplyColor = new System.Windows.Forms.Button();
            this.groupBox_Fixture = new System.Windows.Forms.GroupBox();
            this.comboBox_FixtureR = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.comboBox_FixtureY = new System.Windows.Forms.ComboBox();
            this.comboBox_FixtureX = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.checkUseSubColor = new System.Windows.Forms.CheckBox();
            this.groupSubColor = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonColorHistogram = new System.Windows.Forms.Button();
            this.label25 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.buttonColorRegion = new System.Windows.Forms.Button();
            this.label23 = new System.Windows.Forms.Label();
            this.textBlueMax = new System.Windows.Forms.TextBox();
            this.textGreenMax = new System.Windows.Forms.TextBox();
            this.textRedMax = new System.Windows.Forms.TextBox();
            this.textBlueMin = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.textGreenMin = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.textRedMin = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.comboSubColor = new System.Windows.Forms.ComboBox();
            this.label20 = new System.Windows.Forms.Label();
            this.panelConvertColor.SuspendLayout();
            this.groupBox_Fixture.SuspendLayout();
            this.groupSubColor.SuspendLayout();
            this.SuspendLayout();
            // 
            // label_ToolTitle_Pattern
            // 
            this.label_ToolTitle_Pattern.AutoSize = true;
            this.label_ToolTitle_Pattern.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ToolTitle_Pattern.Location = new System.Drawing.Point(5, 12);
            this.label_ToolTitle_Pattern.Name = "label_ToolTitle_Pattern";
            this.label_ToolTitle_Pattern.Size = new System.Drawing.Size(153, 18);
            this.label_ToolTitle_Pattern.TabIndex = 33;
            this.label_ToolTitle_Pattern.Text = "Color Convert Tool";
            this.label_ToolTitle_Pattern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelConvertColor
            // 
            this.panelConvertColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelConvertColor.Controls.Add(this.buttonApplyColor);
            this.panelConvertColor.Controls.Add(this.groupBox_Fixture);
            this.panelConvertColor.Controls.Add(this.checkUseSubColor);
            this.panelConvertColor.Controls.Add(this.groupSubColor);
            this.panelConvertColor.Controls.Add(this.comboSubColor);
            this.panelConvertColor.Controls.Add(this.label20);
            this.panelConvertColor.Location = new System.Drawing.Point(8, 45);
            this.panelConvertColor.Name = "panelConvertColor";
            this.panelConvertColor.Size = new System.Drawing.Size(568, 293);
            this.panelConvertColor.TabIndex = 88;
            // 
            // buttonApplyColor
            // 
            this.buttonApplyColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonApplyColor.Location = new System.Drawing.Point(394, 215);
            this.buttonApplyColor.Name = "buttonApplyColor";
            this.buttonApplyColor.Size = new System.Drawing.Size(151, 41);
            this.buttonApplyColor.TabIndex = 79;
            this.buttonApplyColor.Text = "Apply";
            this.buttonApplyColor.UseVisualStyleBackColor = true;
            this.buttonApplyColor.Click += new System.EventHandler(this.buttonApplyColor_Click);
            // 
            // groupBox_Fixture
            // 
            this.groupBox_Fixture.Controls.Add(this.comboBox_FixtureR);
            this.groupBox_Fixture.Controls.Add(this.label10);
            this.groupBox_Fixture.Controls.Add(this.comboBox_FixtureY);
            this.groupBox_Fixture.Controls.Add(this.comboBox_FixtureX);
            this.groupBox_Fixture.Controls.Add(this.label9);
            this.groupBox_Fixture.Controls.Add(this.label8);
            this.groupBox_Fixture.Controls.Add(this.label7);
            this.groupBox_Fixture.Location = new System.Drawing.Point(321, 56);
            this.groupBox_Fixture.Name = "groupBox_Fixture";
            this.groupBox_Fixture.Size = new System.Drawing.Size(228, 130);
            this.groupBox_Fixture.TabIndex = 89;
            this.groupBox_Fixture.TabStop = false;
            // 
            // comboBox_FixtureR
            // 
            this.comboBox_FixtureR.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureR.FormattingEnabled = true;
            this.comboBox_FixtureR.Location = new System.Drawing.Point(80, 87);
            this.comboBox_FixtureR.Name = "comboBox_FixtureR";
            this.comboBox_FixtureR.Size = new System.Drawing.Size(138, 24);
            this.comboBox_FixtureR.TabIndex = 30;
            this.comboBox_FixtureR.Text = "Not Use";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(14, 91);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(64, 16);
            this.label10.TabIndex = 29;
            this.label10.Text = "Rotation";
            // 
            // comboBox_FixtureY
            // 
            this.comboBox_FixtureY.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureY.FormattingEnabled = true;
            this.comboBox_FixtureY.Location = new System.Drawing.Point(80, 61);
            this.comboBox_FixtureY.Name = "comboBox_FixtureY";
            this.comboBox_FixtureY.Size = new System.Drawing.Size(138, 24);
            this.comboBox_FixtureY.TabIndex = 28;
            // 
            // comboBox_FixtureX
            // 
            this.comboBox_FixtureX.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureX.FormattingEnabled = true;
            this.comboBox_FixtureX.Location = new System.Drawing.Point(80, 35);
            this.comboBox_FixtureX.Name = "comboBox_FixtureX";
            this.comboBox_FixtureX.Size = new System.Drawing.Size(138, 24);
            this.comboBox_FixtureX.TabIndex = 27;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(14, 66);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(17, 16);
            this.label9.TabIndex = 26;
            this.label9.Text = "Y";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(14, 38);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(17, 16);
            this.label8.TabIndex = 24;
            this.label8.Text = "X";
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.DimGray;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(0, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(234, 23);
            this.label7.TabIndex = 22;
            this.label7.Text = "Fixture";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkUseSubColor
            // 
            this.checkUseSubColor.AutoSize = true;
            this.checkUseSubColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkUseSubColor.Location = new System.Drawing.Point(28, 23);
            this.checkUseSubColor.Name = "checkUseSubColor";
            this.checkUseSubColor.Size = new System.Drawing.Size(81, 17);
            this.checkUseSubColor.TabIndex = 64;
            this.checkUseSubColor.Text = "Sub Color";
            this.checkUseSubColor.UseVisualStyleBackColor = true;
            this.checkUseSubColor.CheckedChanged += new System.EventHandler(this.checkUseSubColor_CheckedChanged);
            // 
            // groupSubColor
            // 
            this.groupSubColor.Controls.Add(this.label1);
            this.groupSubColor.Controls.Add(this.buttonColorHistogram);
            this.groupSubColor.Controls.Add(this.label25);
            this.groupSubColor.Controls.Add(this.label24);
            this.groupSubColor.Controls.Add(this.buttonColorRegion);
            this.groupSubColor.Controls.Add(this.label23);
            this.groupSubColor.Controls.Add(this.textBlueMax);
            this.groupSubColor.Controls.Add(this.textGreenMax);
            this.groupSubColor.Controls.Add(this.textRedMax);
            this.groupSubColor.Controls.Add(this.textBlueMin);
            this.groupSubColor.Controls.Add(this.label21);
            this.groupSubColor.Controls.Add(this.textGreenMin);
            this.groupSubColor.Controls.Add(this.label11);
            this.groupSubColor.Controls.Add(this.textRedMin);
            this.groupSubColor.Controls.Add(this.label19);
            this.groupSubColor.Location = new System.Drawing.Point(13, 49);
            this.groupSubColor.Name = "groupSubColor";
            this.groupSubColor.Size = new System.Drawing.Size(295, 207);
            this.groupSubColor.TabIndex = 63;
            this.groupSubColor.TabStop = false;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(-1, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(296, 23);
            this.label1.TabIndex = 76;
            this.label1.Text = "    Set Color ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonColorHistogram
            // 
            this.buttonColorHistogram.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonColorHistogram.Location = new System.Drawing.Point(146, 146);
            this.buttonColorHistogram.Name = "buttonColorHistogram";
            this.buttonColorHistogram.Size = new System.Drawing.Size(140, 43);
            this.buttonColorHistogram.TabIndex = 75;
            this.buttonColorHistogram.Text = "Color Histogram";
            this.buttonColorHistogram.UseVisualStyleBackColor = true;
            this.buttonColorHistogram.Click += new System.EventHandler(this.buttonColorHistogram_Click);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(184, 106);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(22, 19);
            this.label25.TabIndex = 74;
            this.label25.Text = "~";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(184, 77);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(22, 19);
            this.label24.TabIndex = 73;
            this.label24.Text = "~";
            // 
            // buttonColorRegion
            // 
            this.buttonColorRegion.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonColorRegion.Location = new System.Drawing.Point(12, 146);
            this.buttonColorRegion.Name = "buttonColorRegion";
            this.buttonColorRegion.Size = new System.Drawing.Size(125, 43);
            this.buttonColorRegion.TabIndex = 54;
            this.buttonColorRegion.Text = "Color Region";
            this.buttonColorRegion.UseVisualStyleBackColor = true;
            this.buttonColorRegion.Click += new System.EventHandler(this.buttonColorRegion_Click);
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(184, 47);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(22, 19);
            this.label23.TabIndex = 72;
            this.label23.Text = "~";
            // 
            // textBlueMax
            // 
            this.textBlueMax.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBlueMax.Location = new System.Drawing.Point(212, 103);
            this.textBlueMax.Name = "textBlueMax";
            this.textBlueMax.Size = new System.Drawing.Size(52, 23);
            this.textBlueMax.TabIndex = 71;
            // 
            // textGreenMax
            // 
            this.textGreenMax.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textGreenMax.Location = new System.Drawing.Point(212, 74);
            this.textGreenMax.Name = "textGreenMax";
            this.textGreenMax.Size = new System.Drawing.Size(52, 23);
            this.textGreenMax.TabIndex = 70;
            // 
            // textRedMax
            // 
            this.textRedMax.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textRedMax.Location = new System.Drawing.Point(212, 43);
            this.textRedMax.Name = "textRedMax";
            this.textRedMax.Size = new System.Drawing.Size(52, 23);
            this.textRedMax.TabIndex = 69;
            // 
            // textBlueMin
            // 
            this.textBlueMin.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBlueMin.Location = new System.Drawing.Point(123, 103);
            this.textBlueMin.Name = "textBlueMin";
            this.textBlueMin.Size = new System.Drawing.Size(52, 23);
            this.textBlueMin.TabIndex = 68;
            // 
            // label21
            // 
            this.label21.BackColor = System.Drawing.Color.Blue;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label21.Location = new System.Drawing.Point(12, 101);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(97, 22);
            this.label21.TabIndex = 67;
            this.label21.Text = "Blue";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textGreenMin
            // 
            this.textGreenMin.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textGreenMin.Location = new System.Drawing.Point(123, 74);
            this.textGreenMin.Name = "textGreenMin";
            this.textGreenMin.Size = new System.Drawing.Size(52, 23);
            this.textGreenMin.TabIndex = 66;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Lime;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label11.Location = new System.Drawing.Point(12, 72);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(97, 22);
            this.label11.TabIndex = 65;
            this.label11.Text = "Green";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textRedMin
            // 
            this.textRedMin.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textRedMin.Location = new System.Drawing.Point(123, 43);
            this.textRedMin.Name = "textRedMin";
            this.textRedMin.Size = new System.Drawing.Size(52, 23);
            this.textRedMin.TabIndex = 64;
            // 
            // label19
            // 
            this.label19.BackColor = System.Drawing.Color.Red;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label19.Location = new System.Drawing.Point(12, 41);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(97, 22);
            this.label19.TabIndex = 63;
            this.label19.Text = "Red";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboSubColor
            // 
            this.comboSubColor.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboSubColor.FormattingEnabled = true;
            this.comboSubColor.Items.AddRange(new object[] {
            "Color[1]",
            "Color[2]",
            "Color[3]",
            "Color[4]",
            "Color[5]",
            "Color[6]",
            "Color[7]",
            "Color[8]"});
            this.comboSubColor.Location = new System.Drawing.Point(115, 19);
            this.comboSubColor.Name = "comboSubColor";
            this.comboSubColor.Size = new System.Drawing.Size(107, 24);
            this.comboSubColor.TabIndex = 45;
            this.comboSubColor.SelectedIndexChanged += new System.EventHandler(this.comboSubColor_SelectedIndexChanged);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.Red;
            this.label20.Location = new System.Drawing.Point(77, 70);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(77, 18);
            this.label20.TabIndex = 73;
            this.label20.Text = "Not Use";
            // 
            // FormColorConvert
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(600, 350);
            this.Controls.Add(this.panelConvertColor);
            this.Controls.Add(this.label_ToolTitle_Pattern);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormColorConvert";
            this.Text = "FormToolCalibration";
            this.Load += new System.EventHandler(this.FormColorConvert_Load);
            this.panelConvertColor.ResumeLayout(false);
            this.panelConvertColor.PerformLayout();
            this.groupBox_Fixture.ResumeLayout(false);
            this.groupBox_Fixture.PerformLayout();
            this.groupSubColor.ResumeLayout(false);
            this.groupSubColor.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_ToolTitle_Pattern;
        private System.Windows.Forms.Panel panelConvertColor;
        private System.Windows.Forms.Button buttonApplyColor;
        private System.Windows.Forms.CheckBox checkUseSubColor;
        private System.Windows.Forms.GroupBox groupSubColor;
        private System.Windows.Forms.Button buttonColorHistogram;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Button buttonColorRegion;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox textBlueMax;
        private System.Windows.Forms.TextBox textGreenMax;
        private System.Windows.Forms.TextBox textRedMax;
        private System.Windows.Forms.TextBox textBlueMin;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox textGreenMin;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textRedMin;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.ComboBox comboSubColor;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.GroupBox groupBox_Fixture;
        private System.Windows.Forms.ComboBox comboBox_FixtureR;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox comboBox_FixtureY;
        private System.Windows.Forms.ComboBox comboBox_FixtureX;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label1;
    }
}