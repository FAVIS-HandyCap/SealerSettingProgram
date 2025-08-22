namespace FAVIS
{
    partial class FormToolColorHistogram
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormToolColorHistogram));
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
            this.groupSubColor = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonTrain = new System.Windows.Forms.Button();
            this.buttonColorRegion = new System.Windows.Forms.Button();
            this.textBlue = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.textGreen = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.textRed = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.cogDisplay1 = new Cognex.VisionPro.Display.CogDisplay();
            this.label2 = new System.Windows.Forms.Label();
            this.textTolerance = new System.Windows.Forms.TextBox();
            this.panelConvertColor.SuspendLayout();
            this.groupBox_Fixture.SuspendLayout();
            this.groupSubColor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cogDisplay1)).BeginInit();
            this.SuspendLayout();
            // 
            // label_ToolTitle_Pattern
            // 
            this.label_ToolTitle_Pattern.AutoSize = true;
            this.label_ToolTitle_Pattern.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ToolTitle_Pattern.Location = new System.Drawing.Point(5, 12);
            this.label_ToolTitle_Pattern.Name = "label_ToolTitle_Pattern";
            this.label_ToolTitle_Pattern.Size = new System.Drawing.Size(172, 18);
            this.label_ToolTitle_Pattern.TabIndex = 33;
            this.label_ToolTitle_Pattern.Text = "Color Histogram Tool";
            this.label_ToolTitle_Pattern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelConvertColor
            // 
            this.panelConvertColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelConvertColor.Controls.Add(this.textTolerance);
            this.panelConvertColor.Controls.Add(this.label2);
            this.panelConvertColor.Controls.Add(this.cogDisplay1);
            this.panelConvertColor.Controls.Add(this.buttonApplyColor);
            this.panelConvertColor.Controls.Add(this.groupBox_Fixture);
            this.panelConvertColor.Controls.Add(this.groupSubColor);
            this.panelConvertColor.Location = new System.Drawing.Point(8, 45);
            this.panelConvertColor.Name = "panelConvertColor";
            this.panelConvertColor.Size = new System.Drawing.Size(568, 293);
            this.panelConvertColor.TabIndex = 88;
            // 
            // buttonApplyColor
            // 
            this.buttonApplyColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonApplyColor.Location = new System.Drawing.Point(333, 233);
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
            this.groupBox_Fixture.Location = new System.Drawing.Point(14, 146);
            this.groupBox_Fixture.Name = "groupBox_Fixture";
            this.groupBox_Fixture.Size = new System.Drawing.Size(243, 130);
            this.groupBox_Fixture.TabIndex = 89;
            this.groupBox_Fixture.TabStop = false;
            // 
            // comboBox_FixtureR
            // 
            this.comboBox_FixtureR.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureR.FormattingEnabled = true;
            this.comboBox_FixtureR.Location = new System.Drawing.Point(80, 87);
            this.comboBox_FixtureR.Name = "comboBox_FixtureR";
            this.comboBox_FixtureR.Size = new System.Drawing.Size(115, 24);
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
            this.comboBox_FixtureY.Size = new System.Drawing.Size(115, 24);
            this.comboBox_FixtureY.TabIndex = 28;
            // 
            // comboBox_FixtureX
            // 
            this.comboBox_FixtureX.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureX.FormattingEnabled = true;
            this.comboBox_FixtureX.Location = new System.Drawing.Point(80, 35);
            this.comboBox_FixtureX.Name = "comboBox_FixtureX";
            this.comboBox_FixtureX.Size = new System.Drawing.Size(115, 24);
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
            this.label7.Size = new System.Drawing.Size(348, 23);
            this.label7.TabIndex = 22;
            this.label7.Text = "Fixture";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupSubColor
            // 
            this.groupSubColor.Controls.Add(this.label1);
            this.groupSubColor.Controls.Add(this.buttonTrain);
            this.groupSubColor.Controls.Add(this.buttonColorRegion);
            this.groupSubColor.Controls.Add(this.textBlue);
            this.groupSubColor.Controls.Add(this.label21);
            this.groupSubColor.Controls.Add(this.textGreen);
            this.groupSubColor.Controls.Add(this.label11);
            this.groupSubColor.Controls.Add(this.textRed);
            this.groupSubColor.Controls.Add(this.label19);
            this.groupSubColor.Location = new System.Drawing.Point(12, 8);
            this.groupSubColor.Name = "groupSubColor";
            this.groupSubColor.Size = new System.Drawing.Size(350, 132);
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
            this.label1.Size = new System.Drawing.Size(534, 23);
            this.label1.TabIndex = 76;
            this.label1.Text = "    Color Histogram";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonTrain
            // 
            this.buttonTrain.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTrain.Location = new System.Drawing.Point(193, 82);
            this.buttonTrain.Name = "buttonTrain";
            this.buttonTrain.Size = new System.Drawing.Size(147, 34);
            this.buttonTrain.TabIndex = 75;
            this.buttonTrain.Text = "Train color";
            this.buttonTrain.UseVisualStyleBackColor = true;
            this.buttonTrain.Click += new System.EventHandler(this.buttonColorHistogram_Click);
            // 
            // buttonColorRegion
            // 
            this.buttonColorRegion.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonColorRegion.Location = new System.Drawing.Point(192, 41);
            this.buttonColorRegion.Name = "buttonColorRegion";
            this.buttonColorRegion.Size = new System.Drawing.Size(148, 34);
            this.buttonColorRegion.TabIndex = 54;
            this.buttonColorRegion.Text = "Color Region";
            this.buttonColorRegion.UseVisualStyleBackColor = true;
            this.buttonColorRegion.Click += new System.EventHandler(this.buttonColorRegion_Click);
            // 
            // textBlue
            // 
            this.textBlue.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBlue.Location = new System.Drawing.Point(115, 89);
            this.textBlue.Name = "textBlue";
            this.textBlue.Size = new System.Drawing.Size(71, 23);
            this.textBlue.TabIndex = 68;
            // 
            // label21
            // 
            this.label21.BackColor = System.Drawing.Color.Blue;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label21.Location = new System.Drawing.Point(12, 89);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(97, 22);
            this.label21.TabIndex = 67;
            this.label21.Text = "Blue";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textGreen
            // 
            this.textGreen.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textGreen.Location = new System.Drawing.Point(115, 65);
            this.textGreen.Name = "textGreen";
            this.textGreen.Size = new System.Drawing.Size(71, 23);
            this.textGreen.TabIndex = 66;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Lime;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label11.Location = new System.Drawing.Point(12, 65);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(97, 22);
            this.label11.TabIndex = 65;
            this.label11.Text = "Green";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textRed
            // 
            this.textRed.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textRed.Location = new System.Drawing.Point(115, 41);
            this.textRed.Name = "textRed";
            this.textRed.Size = new System.Drawing.Size(71, 23);
            this.textRed.TabIndex = 64;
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
            // cogDisplay1
            // 
            this.cogDisplay1.ColorMapLowerClipColor = System.Drawing.Color.Black;
            this.cogDisplay1.ColorMapLowerRoiLimit = 0D;
            this.cogDisplay1.ColorMapPredefined = Cognex.VisionPro.Display.CogDisplayColorMapPredefinedConstants.None;
            this.cogDisplay1.ColorMapUpperClipColor = System.Drawing.Color.Black;
            this.cogDisplay1.ColorMapUpperRoiLimit = 1D;
            this.cogDisplay1.DoubleTapZoomCycleLength = 2;
            this.cogDisplay1.DoubleTapZoomSensitivity = 2.5D;
            this.cogDisplay1.Location = new System.Drawing.Point(368, 15);
            this.cogDisplay1.MouseWheelMode = Cognex.VisionPro.Display.CogDisplayMouseWheelModeConstants.Zoom1;
            this.cogDisplay1.MouseWheelSensitivity = 1D;
            this.cogDisplay1.Name = "cogDisplay1";
            this.cogDisplay1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("cogDisplay1.OcxState")));
            this.cogDisplay1.Size = new System.Drawing.Size(185, 125);
            this.cogDisplay1.TabIndex = 77;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(311, 184);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 16);
            this.label2.TabIndex = 90;
            this.label2.Text = "Tolerance";
            // 
            // textTolerance
            // 
            this.textTolerance.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textTolerance.Location = new System.Drawing.Point(388, 182);
            this.textTolerance.Name = "textTolerance";
            this.textTolerance.Size = new System.Drawing.Size(96, 23);
            this.textTolerance.TabIndex = 77;
            // 
            // FormToolColorHistogram
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(600, 350);
            this.Controls.Add(this.panelConvertColor);
            this.Controls.Add(this.label_ToolTitle_Pattern);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormToolColorHistogram";
            this.Text = "FormToolCalibration";
            this.Load += new System.EventHandler(this.FormColorConvert_Load);
            this.panelConvertColor.ResumeLayout(false);
            this.panelConvertColor.PerformLayout();
            this.groupBox_Fixture.ResumeLayout(false);
            this.groupBox_Fixture.PerformLayout();
            this.groupSubColor.ResumeLayout(false);
            this.groupSubColor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cogDisplay1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_ToolTitle_Pattern;
        private System.Windows.Forms.Panel panelConvertColor;
        private System.Windows.Forms.Button buttonApplyColor;
        private System.Windows.Forms.GroupBox groupSubColor;
        private System.Windows.Forms.Button buttonTrain;
        private System.Windows.Forms.Button buttonColorRegion;
        private System.Windows.Forms.TextBox textBlue;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox textGreen;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textRed;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.GroupBox groupBox_Fixture;
        private System.Windows.Forms.ComboBox comboBox_FixtureR;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox comboBox_FixtureY;
        private System.Windows.Forms.ComboBox comboBox_FixtureX;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label1;
        private Cognex.VisionPro.Display.CogDisplay cogDisplay1;
        private System.Windows.Forms.TextBox textTolerance;
        private System.Windows.Forms.Label label2;
    }
}