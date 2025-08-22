namespace FAVIS
{
    partial class FormToolPattern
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormToolPattern));
            this.cogDisplay_Pattern1 = new Cognex.VisionPro.Display.CogDisplay();
            this.cogDisplay_Pattern2 = new Cognex.VisionPro.Display.CogDisplay();
            this.cogDisplay_Pattern3 = new Cognex.VisionPro.Display.CogDisplay();
            this.cogDisplay_Pattern4 = new Cognex.VisionPro.Display.CogDisplay();
            this.label_ToolTitle_Pattern = new System.Windows.Forms.Label();
            this.label_SubPattern_Selected = new System.Windows.Forms.Label();
            this.button_Pattern_TrainRegion = new System.Windows.Forms.Button();
            this.button_Pattern_Train = new System.Windows.Forms.Button();
            this.button_Pattern_Delete = new System.Windows.Forms.Button();
            this.button_Pattern_MaskEdit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_Pattern_Threshold = new System.Windows.Forms.TextBox();
            this.textBox_Pattern_AngleLow = new System.Windows.Forms.TextBox();
            this.textBox_Pattern_AngleHigh = new System.Windows.Forms.TextBox();
            this.textBox_Pattern_ScaleLow = new System.Windows.Forms.TextBox();
            this.textBox_Pattern_ScaleHigh = new System.Windows.Forms.TextBox();
            this.groupBox_Mode = new System.Windows.Forms.GroupBox();
            this.radioButton_FoundNG = new System.Windows.Forms.RadioButton();
            this.radioButton_FoundOK = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.button_Pattern_SearchRegion = new System.Windows.Forms.Button();
            this.button_Pattern_Find = new System.Windows.Forms.Button();
            this.button_Pattern_Apply = new System.Windows.Forms.Button();
            this.groupBox_Fixture = new System.Windows.Forms.GroupBox();
            this.comboBox_FixtureR = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.comboBox_FixtureY = new System.Windows.Forms.ComboBox();
            this.comboBox_FixtureX = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.buttonSetOrigin = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.cogDisplay_Pattern1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cogDisplay_Pattern2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cogDisplay_Pattern3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cogDisplay_Pattern4)).BeginInit();
            this.groupBox_Mode.SuspendLayout();
            this.groupBox_Fixture.SuspendLayout();
            this.SuspendLayout();
            // 
            // cogDisplay_Pattern1
            // 
            this.cogDisplay_Pattern1.ColorMapLowerClipColor = System.Drawing.Color.Black;
            this.cogDisplay_Pattern1.ColorMapLowerRoiLimit = 0D;
            this.cogDisplay_Pattern1.ColorMapPredefined = Cognex.VisionPro.Display.CogDisplayColorMapPredefinedConstants.None;
            this.cogDisplay_Pattern1.ColorMapUpperClipColor = System.Drawing.Color.Black;
            this.cogDisplay_Pattern1.ColorMapUpperRoiLimit = 1D;
            this.cogDisplay_Pattern1.Location = new System.Drawing.Point(9, 29);
            this.cogDisplay_Pattern1.MouseWheelMode = Cognex.VisionPro.Display.CogDisplayMouseWheelModeConstants.Zoom1;
            this.cogDisplay_Pattern1.MouseWheelSensitivity = 1D;
            this.cogDisplay_Pattern1.Name = "cogDisplay_Pattern1";
            this.cogDisplay_Pattern1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("cogDisplay_Pattern1.OcxState")));
            this.cogDisplay_Pattern1.Size = new System.Drawing.Size(118, 112);
            this.cogDisplay_Pattern1.TabIndex = 0;
            // 
            // cogDisplay_Pattern2
            // 
            this.cogDisplay_Pattern2.ColorMapLowerClipColor = System.Drawing.Color.Black;
            this.cogDisplay_Pattern2.ColorMapLowerRoiLimit = 0D;
            this.cogDisplay_Pattern2.ColorMapPredefined = Cognex.VisionPro.Display.CogDisplayColorMapPredefinedConstants.None;
            this.cogDisplay_Pattern2.ColorMapUpperClipColor = System.Drawing.Color.Black;
            this.cogDisplay_Pattern2.ColorMapUpperRoiLimit = 1D;
            this.cogDisplay_Pattern2.Location = new System.Drawing.Point(130, 29);
            this.cogDisplay_Pattern2.MouseWheelMode = Cognex.VisionPro.Display.CogDisplayMouseWheelModeConstants.Zoom1;
            this.cogDisplay_Pattern2.MouseWheelSensitivity = 1D;
            this.cogDisplay_Pattern2.Name = "cogDisplay_Pattern2";
            this.cogDisplay_Pattern2.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("cogDisplay_Pattern2.OcxState")));
            this.cogDisplay_Pattern2.Size = new System.Drawing.Size(118, 112);
            this.cogDisplay_Pattern2.TabIndex = 1;
            // 
            // cogDisplay_Pattern3
            // 
            this.cogDisplay_Pattern3.ColorMapLowerClipColor = System.Drawing.Color.Black;
            this.cogDisplay_Pattern3.ColorMapLowerRoiLimit = 0D;
            this.cogDisplay_Pattern3.ColorMapPredefined = Cognex.VisionPro.Display.CogDisplayColorMapPredefinedConstants.None;
            this.cogDisplay_Pattern3.ColorMapUpperClipColor = System.Drawing.Color.Black;
            this.cogDisplay_Pattern3.ColorMapUpperRoiLimit = 1D;
            this.cogDisplay_Pattern3.Location = new System.Drawing.Point(251, 29);
            this.cogDisplay_Pattern3.MouseWheelMode = Cognex.VisionPro.Display.CogDisplayMouseWheelModeConstants.Zoom1;
            this.cogDisplay_Pattern3.MouseWheelSensitivity = 1D;
            this.cogDisplay_Pattern3.Name = "cogDisplay_Pattern3";
            this.cogDisplay_Pattern3.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("cogDisplay_Pattern3.OcxState")));
            this.cogDisplay_Pattern3.Size = new System.Drawing.Size(118, 112);
            this.cogDisplay_Pattern3.TabIndex = 2;
            // 
            // cogDisplay_Pattern4
            // 
            this.cogDisplay_Pattern4.ColorMapLowerClipColor = System.Drawing.Color.Black;
            this.cogDisplay_Pattern4.ColorMapLowerRoiLimit = 0D;
            this.cogDisplay_Pattern4.ColorMapPredefined = Cognex.VisionPro.Display.CogDisplayColorMapPredefinedConstants.None;
            this.cogDisplay_Pattern4.ColorMapUpperClipColor = System.Drawing.Color.Black;
            this.cogDisplay_Pattern4.ColorMapUpperRoiLimit = 1D;
            this.cogDisplay_Pattern4.Location = new System.Drawing.Point(372, 29);
            this.cogDisplay_Pattern4.MouseWheelMode = Cognex.VisionPro.Display.CogDisplayMouseWheelModeConstants.Zoom1;
            this.cogDisplay_Pattern4.MouseWheelSensitivity = 1D;
            this.cogDisplay_Pattern4.Name = "cogDisplay_Pattern4";
            this.cogDisplay_Pattern4.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("cogDisplay_Pattern4.OcxState")));
            this.cogDisplay_Pattern4.Size = new System.Drawing.Size(118, 112);
            this.cogDisplay_Pattern4.TabIndex = 3;
            // 
            // label_ToolTitle_Pattern
            // 
            this.label_ToolTitle_Pattern.AutoSize = true;
            this.label_ToolTitle_Pattern.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ToolTitle_Pattern.Location = new System.Drawing.Point(5, 5);
            this.label_ToolTitle_Pattern.Name = "label_ToolTitle_Pattern";
            this.label_ToolTitle_Pattern.Size = new System.Drawing.Size(206, 18);
            this.label_ToolTitle_Pattern.TabIndex = 4;
            this.label_ToolTitle_Pattern.Text = "Pattern Tool Configuration";
            this.label_ToolTitle_Pattern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_SubPattern_Selected
            // 
            this.label_SubPattern_Selected.BackColor = System.Drawing.Color.Lime;
            this.label_SubPattern_Selected.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_SubPattern_Selected.Location = new System.Drawing.Point(6, 27);
            this.label_SubPattern_Selected.Name = "label_SubPattern_Selected";
            this.label_SubPattern_Selected.Size = new System.Drawing.Size(124, 130);
            this.label_SubPattern_Selected.TabIndex = 5;
            this.label_SubPattern_Selected.Text = "Selected";
            this.label_SubPattern_Selected.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // button_Pattern_TrainRegion
            // 
            this.button_Pattern_TrainRegion.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Pattern_TrainRegion.Location = new System.Drawing.Point(495, 56);
            this.button_Pattern_TrainRegion.Name = "button_Pattern_TrainRegion";
            this.button_Pattern_TrainRegion.Size = new System.Drawing.Size(95, 28);
            this.button_Pattern_TrainRegion.TabIndex = 6;
            this.button_Pattern_TrainRegion.Text = "Train Region";
            this.button_Pattern_TrainRegion.UseVisualStyleBackColor = true;
            this.button_Pattern_TrainRegion.Click += new System.EventHandler(this.button_Pattern_TrainRegion_Click);
            // 
            // button_Pattern_Train
            // 
            this.button_Pattern_Train.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Pattern_Train.Location = new System.Drawing.Point(495, 86);
            this.button_Pattern_Train.Name = "button_Pattern_Train";
            this.button_Pattern_Train.Size = new System.Drawing.Size(95, 28);
            this.button_Pattern_Train.TabIndex = 7;
            this.button_Pattern_Train.Text = "Train";
            this.button_Pattern_Train.UseVisualStyleBackColor = true;
            this.button_Pattern_Train.Click += new System.EventHandler(this.button_Pattern_Train_Click);
            // 
            // button_Pattern_Delete
            // 
            this.button_Pattern_Delete.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Pattern_Delete.Location = new System.Drawing.Point(495, 116);
            this.button_Pattern_Delete.Name = "button_Pattern_Delete";
            this.button_Pattern_Delete.Size = new System.Drawing.Size(95, 28);
            this.button_Pattern_Delete.TabIndex = 8;
            this.button_Pattern_Delete.Text = "Delete";
            this.button_Pattern_Delete.UseVisualStyleBackColor = true;
            this.button_Pattern_Delete.Click += new System.EventHandler(this.button_Pattern_Delete_Click);
            // 
            // button_Pattern_MaskEdit
            // 
            this.button_Pattern_MaskEdit.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Pattern_MaskEdit.Location = new System.Drawing.Point(495, 26);
            this.button_Pattern_MaskEdit.Name = "button_Pattern_MaskEdit";
            this.button_Pattern_MaskEdit.Size = new System.Drawing.Size(95, 28);
            this.button_Pattern_MaskEdit.TabIndex = 9;
            this.button_Pattern_MaskEdit.Text = "Masking";
            this.button_Pattern_MaskEdit.UseVisualStyleBackColor = true;
            this.button_Pattern_MaskEdit.Click += new System.EventHandler(this.button_Pattern_MaskEdit_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(253, 239);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 23);
            this.label1.TabIndex = 10;
            this.label1.Text = "Threshold";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(253, 191);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 23);
            this.label2.TabIndex = 11;
            this.label2.Text = "Angle";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(253, 215);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 23);
            this.label3.TabIndex = 12;
            this.label3.Text = "Scale";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DimGray;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(329, 167);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 23);
            this.label4.TabIndex = 13;
            this.label4.Text = "Low";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.DimGray;
            this.label5.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(385, 167);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 23);
            this.label5.TabIndex = 14;
            this.label5.Text = "High";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBox_Pattern_Threshold
            // 
            this.textBox_Pattern_Threshold.BackColor = System.Drawing.Color.YellowGreen;
            this.textBox_Pattern_Threshold.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Pattern_Threshold.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Pattern_Threshold.Location = new System.Drawing.Point(329, 239);
            this.textBox_Pattern_Threshold.Name = "textBox_Pattern_Threshold";
            this.textBox_Pattern_Threshold.Size = new System.Drawing.Size(111, 23);
            this.textBox_Pattern_Threshold.TabIndex = 15;
            this.textBox_Pattern_Threshold.Text = "0.5";
            this.textBox_Pattern_Threshold.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox_Pattern_AngleLow
            // 
            this.textBox_Pattern_AngleLow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Pattern_AngleLow.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Pattern_AngleLow.Location = new System.Drawing.Point(329, 191);
            this.textBox_Pattern_AngleLow.Name = "textBox_Pattern_AngleLow";
            this.textBox_Pattern_AngleLow.Size = new System.Drawing.Size(55, 23);
            this.textBox_Pattern_AngleLow.TabIndex = 16;
            this.textBox_Pattern_AngleLow.Text = "0.0";
            this.textBox_Pattern_AngleLow.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox_Pattern_AngleHigh
            // 
            this.textBox_Pattern_AngleHigh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Pattern_AngleHigh.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Pattern_AngleHigh.Location = new System.Drawing.Point(385, 191);
            this.textBox_Pattern_AngleHigh.Name = "textBox_Pattern_AngleHigh";
            this.textBox_Pattern_AngleHigh.Size = new System.Drawing.Size(55, 23);
            this.textBox_Pattern_AngleHigh.TabIndex = 17;
            this.textBox_Pattern_AngleHigh.Text = "0.0";
            this.textBox_Pattern_AngleHigh.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox_Pattern_ScaleLow
            // 
            this.textBox_Pattern_ScaleLow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Pattern_ScaleLow.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Pattern_ScaleLow.Location = new System.Drawing.Point(329, 215);
            this.textBox_Pattern_ScaleLow.Name = "textBox_Pattern_ScaleLow";
            this.textBox_Pattern_ScaleLow.Size = new System.Drawing.Size(55, 23);
            this.textBox_Pattern_ScaleLow.TabIndex = 18;
            this.textBox_Pattern_ScaleLow.Text = "1.0";
            this.textBox_Pattern_ScaleLow.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox_Pattern_ScaleHigh
            // 
            this.textBox_Pattern_ScaleHigh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Pattern_ScaleHigh.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Pattern_ScaleHigh.Location = new System.Drawing.Point(385, 215);
            this.textBox_Pattern_ScaleHigh.Name = "textBox_Pattern_ScaleHigh";
            this.textBox_Pattern_ScaleHigh.Size = new System.Drawing.Size(55, 23);
            this.textBox_Pattern_ScaleHigh.TabIndex = 19;
            this.textBox_Pattern_ScaleHigh.Text = "1.0";
            this.textBox_Pattern_ScaleHigh.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // groupBox_Mode
            // 
            this.groupBox_Mode.Controls.Add(this.radioButton_FoundNG);
            this.groupBox_Mode.Controls.Add(this.radioButton_FoundOK);
            this.groupBox_Mode.Controls.Add(this.label6);
            this.groupBox_Mode.Location = new System.Drawing.Point(253, 268);
            this.groupBox_Mode.Name = "groupBox_Mode";
            this.groupBox_Mode.Size = new System.Drawing.Size(187, 73);
            this.groupBox_Mode.TabIndex = 21;
            this.groupBox_Mode.TabStop = false;
            // 
            // radioButton_FoundNG
            // 
            this.radioButton_FoundNG.AutoSize = true;
            this.radioButton_FoundNG.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton_FoundNG.Location = new System.Drawing.Point(16, 48);
            this.radioButton_FoundNG.Name = "radioButton_FoundNG";
            this.radioButton_FoundNG.Size = new System.Drawing.Size(150, 20);
            this.radioButton_FoundNG.TabIndex = 23;
            this.radioButton_FoundNG.Text = "OK when Not Found";
            this.radioButton_FoundNG.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton_FoundNG.UseVisualStyleBackColor = true;
            // 
            // radioButton_FoundOK
            // 
            this.radioButton_FoundOK.AutoSize = true;
            this.radioButton_FoundOK.Checked = true;
            this.radioButton_FoundOK.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton_FoundOK.Location = new System.Drawing.Point(16, 26);
            this.radioButton_FoundOK.Name = "radioButton_FoundOK";
            this.radioButton_FoundOK.Size = new System.Drawing.Size(124, 20);
            this.radioButton_FoundOK.TabIndex = 22;
            this.radioButton_FoundOK.TabStop = true;
            this.radioButton_FoundOK.Text = "OK when Found";
            this.radioButton_FoundOK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton_FoundOK.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.DimGray;
            this.label6.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(-1, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(188, 23);
            this.label6.TabIndex = 21;
            this.label6.Text = "Decision Mode";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button_Pattern_SearchRegion
            // 
            this.button_Pattern_SearchRegion.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Pattern_SearchRegion.Location = new System.Drawing.Point(480, 168);
            this.button_Pattern_SearchRegion.Name = "button_Pattern_SearchRegion";
            this.button_Pattern_SearchRegion.Size = new System.Drawing.Size(110, 35);
            this.button_Pattern_SearchRegion.TabIndex = 22;
            this.button_Pattern_SearchRegion.Text = "Search Region";
            this.button_Pattern_SearchRegion.UseVisualStyleBackColor = true;
            this.button_Pattern_SearchRegion.Click += new System.EventHandler(this.button_Pattern_SearchRegion_Click);
            // 
            // button_Pattern_Find
            // 
            this.button_Pattern_Find.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Pattern_Find.Location = new System.Drawing.Point(480, 203);
            this.button_Pattern_Find.Name = "button_Pattern_Find";
            this.button_Pattern_Find.Size = new System.Drawing.Size(110, 33);
            this.button_Pattern_Find.TabIndex = 23;
            this.button_Pattern_Find.Text = "Find";
            this.button_Pattern_Find.UseVisualStyleBackColor = true;
            this.button_Pattern_Find.Click += new System.EventHandler(this.button_Pattern_Find_Click);
            // 
            // button_Pattern_Apply
            // 
            this.button_Pattern_Apply.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Pattern_Apply.Location = new System.Drawing.Point(480, 300);
            this.button_Pattern_Apply.Name = "button_Pattern_Apply";
            this.button_Pattern_Apply.Size = new System.Drawing.Size(110, 36);
            this.button_Pattern_Apply.TabIndex = 24;
            this.button_Pattern_Apply.Text = "Apply";
            this.button_Pattern_Apply.UseVisualStyleBackColor = true;
            this.button_Pattern_Apply.Click += new System.EventHandler(this.button_Pattern_Apply_Click);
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
            this.groupBox_Fixture.Location = new System.Drawing.Point(9, 167);
            this.groupBox_Fixture.Name = "groupBox_Fixture";
            this.groupBox_Fixture.Size = new System.Drawing.Size(234, 116);
            this.groupBox_Fixture.TabIndex = 25;
            this.groupBox_Fixture.TabStop = false;
            // 
            // comboBox_FixtureR
            // 
            this.comboBox_FixtureR.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureR.FormattingEnabled = true;
            this.comboBox_FixtureR.Location = new System.Drawing.Point(80, 83);
            this.comboBox_FixtureR.Name = "comboBox_FixtureR";
            this.comboBox_FixtureR.Size = new System.Drawing.Size(143, 24);
            this.comboBox_FixtureR.TabIndex = 30;
            this.comboBox_FixtureR.Text = "Not Use";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(14, 86);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(64, 16);
            this.label10.TabIndex = 29;
            this.label10.Text = "Rotation";
            // 
            // comboBox_FixtureY
            // 
            this.comboBox_FixtureY.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureY.FormattingEnabled = true;
            this.comboBox_FixtureY.Location = new System.Drawing.Point(80, 58);
            this.comboBox_FixtureY.Name = "comboBox_FixtureY";
            this.comboBox_FixtureY.Size = new System.Drawing.Size(143, 24);
            this.comboBox_FixtureY.TabIndex = 28;
            // 
            // comboBox_FixtureX
            // 
            this.comboBox_FixtureX.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureX.FormattingEnabled = true;
            this.comboBox_FixtureX.Location = new System.Drawing.Point(80, 33);
            this.comboBox_FixtureX.Name = "comboBox_FixtureX";
            this.comboBox_FixtureX.Size = new System.Drawing.Size(143, 24);
            this.comboBox_FixtureX.TabIndex = 27;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(14, 61);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(17, 16);
            this.label9.TabIndex = 26;
            this.label9.Text = "Y";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(14, 36);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(17, 16);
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
            this.label7.Size = new System.Drawing.Size(234, 23);
            this.label7.TabIndex = 22;
            this.label7.Text = "Fixture";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonSetOrigin
            // 
            this.buttonSetOrigin.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSetOrigin.Location = new System.Drawing.Point(480, 236);
            this.buttonSetOrigin.Name = "buttonSetOrigin";
            this.buttonSetOrigin.Size = new System.Drawing.Size(110, 34);
            this.buttonSetOrigin.TabIndex = 40;
            this.buttonSetOrigin.Text = "Set Origin";
            this.buttonSetOrigin.UseVisualStyleBackColor = true;
            this.buttonSetOrigin.Click += new System.EventHandler(this.buttonSetOrigin_Click);
            // 
            // FormToolPattern
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(600, 350);
            this.ControlBox = false;
            this.Controls.Add(this.buttonSetOrigin);
            this.Controls.Add(this.groupBox_Fixture);
            this.Controls.Add(this.button_Pattern_Apply);
            this.Controls.Add(this.button_Pattern_Find);
            this.Controls.Add(this.button_Pattern_SearchRegion);
            this.Controls.Add(this.groupBox_Mode);
            this.Controls.Add(this.textBox_Pattern_ScaleHigh);
            this.Controls.Add(this.textBox_Pattern_ScaleLow);
            this.Controls.Add(this.textBox_Pattern_AngleHigh);
            this.Controls.Add(this.textBox_Pattern_AngleLow);
            this.Controls.Add(this.textBox_Pattern_Threshold);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_Pattern_MaskEdit);
            this.Controls.Add(this.button_Pattern_Delete);
            this.Controls.Add(this.button_Pattern_Train);
            this.Controls.Add(this.button_Pattern_TrainRegion);
            this.Controls.Add(this.label_ToolTitle_Pattern);
            this.Controls.Add(this.cogDisplay_Pattern4);
            this.Controls.Add(this.cogDisplay_Pattern3);
            this.Controls.Add(this.cogDisplay_Pattern2);
            this.Controls.Add(this.cogDisplay_Pattern1);
            this.Controls.Add(this.label_SubPattern_Selected);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormToolPattern";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "FormToolPattern";
            this.Load += new System.EventHandler(this.FormToolPattern_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cogDisplay_Pattern1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cogDisplay_Pattern2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cogDisplay_Pattern3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cogDisplay_Pattern4)).EndInit();
            this.groupBox_Mode.ResumeLayout(false);
            this.groupBox_Mode.PerformLayout();
            this.groupBox_Fixture.ResumeLayout(false);
            this.groupBox_Fixture.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Cognex.VisionPro.Display.CogDisplay cogDisplay_Pattern1;
        private Cognex.VisionPro.Display.CogDisplay cogDisplay_Pattern2;
        private Cognex.VisionPro.Display.CogDisplay cogDisplay_Pattern3;
        private Cognex.VisionPro.Display.CogDisplay cogDisplay_Pattern4;
        private System.Windows.Forms.Label label_ToolTitle_Pattern;
        private System.Windows.Forms.Label label_SubPattern_Selected;
        private System.Windows.Forms.Button button_Pattern_TrainRegion;
        private System.Windows.Forms.Button button_Pattern_Train;
        private System.Windows.Forms.Button button_Pattern_Delete;
        private System.Windows.Forms.Button button_Pattern_MaskEdit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox_Pattern_Threshold;
        private System.Windows.Forms.TextBox textBox_Pattern_AngleLow;
        private System.Windows.Forms.TextBox textBox_Pattern_AngleHigh;
        private System.Windows.Forms.TextBox textBox_Pattern_ScaleLow;
        private System.Windows.Forms.TextBox textBox_Pattern_ScaleHigh;
        private System.Windows.Forms.GroupBox groupBox_Mode;
        private System.Windows.Forms.RadioButton radioButton_FoundNG;
        private System.Windows.Forms.RadioButton radioButton_FoundOK;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button_Pattern_SearchRegion;
        private System.Windows.Forms.Button button_Pattern_Find;
        private System.Windows.Forms.Button button_Pattern_Apply;
        private System.Windows.Forms.GroupBox groupBox_Fixture;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboBox_FixtureR;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox comboBox_FixtureY;
        private System.Windows.Forms.ComboBox comboBox_FixtureX;
        private System.Windows.Forms.Button buttonSetOrigin;
    }
}