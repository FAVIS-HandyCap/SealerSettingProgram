namespace FAVIS
{
    partial class FormToolCrossSection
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormToolCrossSection));
            this.button_Apply = new System.Windows.Forms.Button();
            this.button_Run_CrossSection = new System.Windows.Forms.Button();
            this.label_ToolTitle_Pattern = new System.Windows.Forms.Label();
            this.ResultDisplay = new Cognex.VisionPro.CogRecordDisplay();
            this.buttonConfig = new System.Windows.Forms.Button();
            this.groupBox_Fixture = new System.Windows.Forms.GroupBox();
            this.comboBox_FixtureR = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.comboBox_FixtureY = new System.Windows.Forms.ComboBox();
            this.comboBox_FixtureX = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.buttonProfileRegion = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.comboMethod = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            //this.display3D = new Cognex.VisionPro3D.Cog3DDisplayV2WF();
            this.buttonDisplay3D = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ResultDisplay)).BeginInit();
            this.groupBox_Fixture.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button_Apply
            // 
            this.button_Apply.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Apply.Location = new System.Drawing.Point(423, 306);
            this.button_Apply.Name = "button_Apply";
            this.button_Apply.Size = new System.Drawing.Size(143, 32);
            this.button_Apply.TabIndex = 48;
            this.button_Apply.Text = "Apply";
            this.button_Apply.UseVisualStyleBackColor = true;
            this.button_Apply.Click += new System.EventHandler(this.button_Apply_Click);
            // 
            // button_Run_CrossSection
            // 
            this.button_Run_CrossSection.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Run_CrossSection.Location = new System.Drawing.Point(400, 79);
            this.button_Run_CrossSection.Name = "button_Run_CrossSection";
            this.button_Run_CrossSection.Size = new System.Drawing.Size(155, 30);
            this.button_Run_CrossSection.TabIndex = 47;
            this.button_Run_CrossSection.Text = "Profile Graph";
            this.button_Run_CrossSection.UseVisualStyleBackColor = true;
            this.button_Run_CrossSection.Click += new System.EventHandler(this.button_Run_CrossSection_Click);
            // 
            // label_ToolTitle_Pattern
            // 
            this.label_ToolTitle_Pattern.AutoSize = true;
            this.label_ToolTitle_Pattern.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ToolTitle_Pattern.Location = new System.Drawing.Point(5, 5);
            this.label_ToolTitle_Pattern.Name = "label_ToolTitle_Pattern";
            this.label_ToolTitle_Pattern.Size = new System.Drawing.Size(248, 18);
            this.label_ToolTitle_Pattern.TabIndex = 52;
            this.label_ToolTitle_Pattern.Text = "CrossSection Tool Configuration";
            this.label_ToolTitle_Pattern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ResultDisplay
            // 
            this.ResultDisplay.ColorMapLowerClipColor = System.Drawing.Color.Black;
            this.ResultDisplay.ColorMapLowerRoiLimit = 0D;
            this.ResultDisplay.ColorMapPredefined = Cognex.VisionPro.Display.CogDisplayColorMapPredefinedConstants.None;
            this.ResultDisplay.ColorMapUpperClipColor = System.Drawing.Color.Black;
            this.ResultDisplay.ColorMapUpperRoiLimit = 1D;
            this.ResultDisplay.DoubleTapZoomCycleLength = 2;
            this.ResultDisplay.DoubleTapZoomSensitivity = 2.5D;
            this.ResultDisplay.Location = new System.Drawing.Point(25, 14);
            this.ResultDisplay.MouseWheelMode = Cognex.VisionPro.Display.CogDisplayMouseWheelModeConstants.Zoom1;
            this.ResultDisplay.MouseWheelSensitivity = 1D;
            this.ResultDisplay.Name = "ResultDisplay";
            this.ResultDisplay.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("ResultDisplay.OcxState")));
            this.ResultDisplay.Size = new System.Drawing.Size(194, 139);
            this.ResultDisplay.TabIndex = 53;
            // 
            // buttonConfig
            // 
            this.buttonConfig.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonConfig.Location = new System.Drawing.Point(400, 48);
            this.buttonConfig.Name = "buttonConfig";
            this.buttonConfig.Size = new System.Drawing.Size(155, 30);
            this.buttonConfig.TabIndex = 54;
            this.buttonConfig.Text = "Config...";
            this.buttonConfig.UseVisualStyleBackColor = true;
            this.buttonConfig.Click += new System.EventHandler(this.buttonConfig_Click);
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
            this.groupBox_Fixture.Location = new System.Drawing.Point(387, 200);
            this.groupBox_Fixture.Name = "groupBox_Fixture";
            this.groupBox_Fixture.Size = new System.Drawing.Size(200, 101);
            this.groupBox_Fixture.TabIndex = 55;
            this.groupBox_Fixture.TabStop = false;
            // 
            // comboBox_FixtureR
            // 
            this.comboBox_FixtureR.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureR.FormattingEnabled = true;
            this.comboBox_FixtureR.Location = new System.Drawing.Point(75, 74);
            this.comboBox_FixtureR.Name = "comboBox_FixtureR";
            this.comboBox_FixtureR.Size = new System.Drawing.Size(112, 22);
            this.comboBox_FixtureR.TabIndex = 30;
            this.comboBox_FixtureR.Text = "Not Use";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(11, 77);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(62, 14);
            this.label10.TabIndex = 29;
            this.label10.Text = "Rotation";
            // 
            // comboBox_FixtureY
            // 
            this.comboBox_FixtureY.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureY.FormattingEnabled = true;
            this.comboBox_FixtureY.Location = new System.Drawing.Point(75, 51);
            this.comboBox_FixtureY.Name = "comboBox_FixtureY";
            this.comboBox_FixtureY.Size = new System.Drawing.Size(112, 22);
            this.comboBox_FixtureY.TabIndex = 28;
            // 
            // comboBox_FixtureX
            // 
            this.comboBox_FixtureX.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureX.FormattingEnabled = true;
            this.comboBox_FixtureX.Location = new System.Drawing.Point(75, 28);
            this.comboBox_FixtureX.Name = "comboBox_FixtureX";
            this.comboBox_FixtureX.Size = new System.Drawing.Size(112, 22);
            this.comboBox_FixtureX.TabIndex = 27;
            this.comboBox_FixtureX.SelectedIndexChanged += new System.EventHandler(this.comboBox_FixtureX_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(11, 54);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(14, 14);
            this.label9.TabIndex = 26;
            this.label9.Text = "Y";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(11, 31);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(15, 14);
            this.label8.TabIndex = 24;
            this.label8.Text = "X";
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.DimGray;
            this.label7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(0, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(201, 23);
            this.label7.TabIndex = 22;
            this.label7.Text = "Fixture";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonProfileRegion
            // 
            this.buttonProfileRegion.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonProfileRegion.Location = new System.Drawing.Point(400, 15);
            this.buttonProfileRegion.Name = "buttonProfileRegion";
            this.buttonProfileRegion.Size = new System.Drawing.Size(155, 30);
            this.buttonProfileRegion.TabIndex = 56;
            this.buttonProfileRegion.Text = "Profile Region";
            this.buttonProfileRegion.UseVisualStyleBackColor = true;
            this.buttonProfileRegion.Click += new System.EventHandler(this.buttonProfileRegion_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(405, 148);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 14);
            this.label1.TabIndex = 31;
            this.label1.Text = "Method";
            // 
            // comboMethod
            // 
            this.comboMethod.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboMethod.FormattingEnabled = true;
            this.comboMethod.Location = new System.Drawing.Point(401, 165);
            this.comboMethod.Name = "comboMethod";
            this.comboMethod.Size = new System.Drawing.Size(154, 22);
            this.comboMethod.TabIndex = 31;
            // 
            // panel1
            // 
            //this.panel1.Controls.Add(this.display3D);
            this.panel1.Controls.Add(this.ResultDisplay);
            this.panel1.Location = new System.Drawing.Point(3, 34);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(382, 312);
            this.panel1.TabIndex = 57;
            // 
            // display3D
            // 
            //this.display3D.AutoResolution = true;
            //this.display3D.DisplayMode = Cognex.VisionPro3D.DisplayModes.Surface;
            //this.display3D.DisplaySpaceName3D = ".";
            //this.display3D.EnableDrawing = false;
            //this.display3D.Location = new System.Drawing.Point(25, 166);
            //this.display3D.MouseCoordinatesTracked = false;
            //this.display3D.Name = "display3D";
            //this.display3D.Resolution = 0.1D;
            //this.display3D.Size = new System.Drawing.Size(178, 115);
            //this.display3D.TabIndex = 54;
            // 
            // buttonDisplay3D
            // 
            this.buttonDisplay3D.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDisplay3D.Location = new System.Drawing.Point(400, 111);
            this.buttonDisplay3D.Name = "buttonDisplay3D";
            this.buttonDisplay3D.Size = new System.Drawing.Size(155, 30);
            this.buttonDisplay3D.TabIndex = 58;
            this.buttonDisplay3D.Text = "3D view";
            this.buttonDisplay3D.UseVisualStyleBackColor = true;
            this.buttonDisplay3D.Click += new System.EventHandler(this.buttonDisplay3D_Click);
            // 
            // FormToolCrossSection
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(600, 350);
            this.Controls.Add(this.buttonDisplay3D);
            this.Controls.Add(this.comboMethod);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonProfileRegion);
            this.Controls.Add(this.groupBox_Fixture);
            this.Controls.Add(this.buttonConfig);
            this.Controls.Add(this.label_ToolTitle_Pattern);
            this.Controls.Add(this.button_Apply);
            this.Controls.Add(this.button_Run_CrossSection);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormToolCrossSection";
            this.Text = "FormToolDistance";
            this.Load += new System.EventHandler(this.FormToolCrossSection_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ResultDisplay)).EndInit();
            this.groupBox_Fixture.ResumeLayout(false);
            this.groupBox_Fixture.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button_Apply;
        private System.Windows.Forms.Button button_Run_CrossSection;
        private System.Windows.Forms.Label label_ToolTitle_Pattern;
        private Cognex.VisionPro.CogRecordDisplay ResultDisplay;
        private System.Windows.Forms.Button buttonConfig;
        private System.Windows.Forms.GroupBox groupBox_Fixture;
        private System.Windows.Forms.ComboBox comboBox_FixtureR;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox comboBox_FixtureY;
        private System.Windows.Forms.ComboBox comboBox_FixtureX;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button buttonProfileRegion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboMethod;
        private System.Windows.Forms.Panel panel1;
        //private Cognex.VisionPro3D.Cog3DDisplayV2WF display3D;
        private System.Windows.Forms.Button buttonDisplay3D;
    }
}