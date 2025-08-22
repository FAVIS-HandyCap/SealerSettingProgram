namespace FAVIS
{
    partial class FormToolBlob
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.button_Blob_Apply = new System.Windows.Forms.Button();
            this.button_Blob_Find = new System.Windows.Forms.Button();
            this.button_Blob_Region = new System.Windows.Forms.Button();
            this.textBox_Blob_ConnectivityMin = new System.Windows.Forms.TextBox();
            this.textBox_Blob_Threshold = new System.Windows.Forms.TextBox();
            this.comboBox_Blob_RegionType = new System.Windows.Forms.ComboBox();
            this.comboBox_Blob_Polarity = new System.Windows.Forms.ComboBox();
            this.label_ToolTitle_Pattern = new System.Windows.Forms.Label();
            this.groupBox_Fixture = new System.Windows.Forms.GroupBox();
            this.comboBox_FixtureR = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.comboBox_FixtureY = new System.Windows.Forms.ComboBox();
            this.comboBox_FixtureX = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox_Mode = new System.Windows.Forms.GroupBox();
            this.radioButton_InRangeNG = new System.Windows.Forms.RadioButton();
            this.radioButton_InRangeOK = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox_Blob_Min = new System.Windows.Forms.TextBox();
            this.textBox_Blob_Max = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.buttonSetOrigin = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.comboInputImage = new System.Windows.Forms.ComboBox();
            this.groupBox_Fixture.SuspendLayout();
            this.groupBox_Mode.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(17, 96);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(158, 23);
            this.label2.TabIndex = 12;
            this.label2.Text = "Polarity";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(17, 120);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(158, 23);
            this.label1.TabIndex = 13;
            this.label1.Text = "Threshold";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(17, 144);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(158, 23);
            this.label3.TabIndex = 14;
            this.label3.Text = "Connectivity min pixel";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DimGray;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(17, 72);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(158, 23);
            this.label4.TabIndex = 15;
            this.label4.Text = "Region Type";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button_Blob_Apply
            // 
            this.button_Blob_Apply.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Blob_Apply.Location = new System.Drawing.Point(478, 279);
            this.button_Blob_Apply.Name = "button_Blob_Apply";
            this.button_Blob_Apply.Size = new System.Drawing.Size(110, 45);
            this.button_Blob_Apply.TabIndex = 27;
            this.button_Blob_Apply.Text = "Apply";
            this.button_Blob_Apply.UseVisualStyleBackColor = true;
            this.button_Blob_Apply.Click += new System.EventHandler(this.button_Blob_Apply_Click);
            // 
            // button_Blob_Find
            // 
            this.button_Blob_Find.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Blob_Find.Location = new System.Drawing.Point(474, 104);
            this.button_Blob_Find.Name = "button_Blob_Find";
            this.button_Blob_Find.Size = new System.Drawing.Size(110, 39);
            this.button_Blob_Find.TabIndex = 26;
            this.button_Blob_Find.Text = "Find";
            this.button_Blob_Find.UseVisualStyleBackColor = true;
            this.button_Blob_Find.Click += new System.EventHandler(this.button_Blob_Find_Click);
            // 
            // button_Blob_Region
            // 
            this.button_Blob_Region.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Blob_Region.Location = new System.Drawing.Point(474, 65);
            this.button_Blob_Region.Name = "button_Blob_Region";
            this.button_Blob_Region.Size = new System.Drawing.Size(110, 39);
            this.button_Blob_Region.TabIndex = 25;
            this.button_Blob_Region.Text = "Search Region";
            this.button_Blob_Region.UseVisualStyleBackColor = true;
            this.button_Blob_Region.Click += new System.EventHandler(this.button_Blob_Region_Click);
            // 
            // textBox_Blob_ConnectivityMin
            // 
            this.textBox_Blob_ConnectivityMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Blob_ConnectivityMin.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Blob_ConnectivityMin.Location = new System.Drawing.Point(176, 144);
            this.textBox_Blob_ConnectivityMin.Name = "textBox_Blob_ConnectivityMin";
            this.textBox_Blob_ConnectivityMin.Size = new System.Drawing.Size(76, 23);
            this.textBox_Blob_ConnectivityMin.TabIndex = 29;
            this.textBox_Blob_ConnectivityMin.Text = "0";
            this.textBox_Blob_ConnectivityMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox_Blob_Threshold
            // 
            this.textBox_Blob_Threshold.BackColor = System.Drawing.Color.White;
            this.textBox_Blob_Threshold.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Blob_Threshold.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Blob_Threshold.Location = new System.Drawing.Point(176, 120);
            this.textBox_Blob_Threshold.Name = "textBox_Blob_Threshold";
            this.textBox_Blob_Threshold.Size = new System.Drawing.Size(76, 23);
            this.textBox_Blob_Threshold.TabIndex = 28;
            this.textBox_Blob_Threshold.Text = "0";
            this.textBox_Blob_Threshold.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // comboBox_Blob_RegionType
            // 
            this.comboBox_Blob_RegionType.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_Blob_RegionType.FormattingEnabled = true;
            this.comboBox_Blob_RegionType.Items.AddRange(new object[] {
            "Rectancle",
            "Circular Anulus"});
            this.comboBox_Blob_RegionType.Location = new System.Drawing.Point(176, 72);
            this.comboBox_Blob_RegionType.Name = "comboBox_Blob_RegionType";
            this.comboBox_Blob_RegionType.Size = new System.Drawing.Size(176, 24);
            this.comboBox_Blob_RegionType.TabIndex = 30;
            // 
            // comboBox_Blob_Polarity
            // 
            this.comboBox_Blob_Polarity.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_Blob_Polarity.FormattingEnabled = true;
            this.comboBox_Blob_Polarity.Items.AddRange(new object[] {
            "Dark blob",
            "Light blob"});
            this.comboBox_Blob_Polarity.Location = new System.Drawing.Point(176, 95);
            this.comboBox_Blob_Polarity.Name = "comboBox_Blob_Polarity";
            this.comboBox_Blob_Polarity.Size = new System.Drawing.Size(176, 24);
            this.comboBox_Blob_Polarity.TabIndex = 31;
            // 
            // label_ToolTitle_Pattern
            // 
            this.label_ToolTitle_Pattern.AutoSize = true;
            this.label_ToolTitle_Pattern.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ToolTitle_Pattern.Location = new System.Drawing.Point(5, 5);
            this.label_ToolTitle_Pattern.Name = "label_ToolTitle_Pattern";
            this.label_ToolTitle_Pattern.Size = new System.Drawing.Size(183, 18);
            this.label_ToolTitle_Pattern.TabIndex = 32;
            this.label_ToolTitle_Pattern.Text = "Blob Tool Configuration";
            this.label_ToolTitle_Pattern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.groupBox_Fixture.Location = new System.Drawing.Point(18, 187);
            this.groupBox_Fixture.Name = "groupBox_Fixture";
            this.groupBox_Fixture.Size = new System.Drawing.Size(234, 130);
            this.groupBox_Fixture.TabIndex = 34;
            this.groupBox_Fixture.TabStop = false;
            // 
            // comboBox_FixtureR
            // 
            this.comboBox_FixtureR.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureR.FormattingEnabled = true;
            this.comboBox_FixtureR.Location = new System.Drawing.Point(80, 87);
            this.comboBox_FixtureR.Name = "comboBox_FixtureR";
            this.comboBox_FixtureR.Size = new System.Drawing.Size(143, 24);
            this.comboBox_FixtureR.TabIndex = 30;
            this.comboBox_FixtureR.Text = "Not Use";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(14, 93);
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
            this.comboBox_FixtureY.Size = new System.Drawing.Size(143, 24);
            this.comboBox_FixtureY.TabIndex = 28;
            // 
            // comboBox_FixtureX
            // 
            this.comboBox_FixtureX.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_FixtureX.FormattingEnabled = true;
            this.comboBox_FixtureX.Location = new System.Drawing.Point(80, 35);
            this.comboBox_FixtureX.Name = "comboBox_FixtureX";
            this.comboBox_FixtureX.Size = new System.Drawing.Size(143, 24);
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
            this.label7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(0, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(234, 23);
            this.label7.TabIndex = 22;
            this.label7.Text = "Fixture";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox_Mode
            // 
            this.groupBox_Mode.Controls.Add(this.radioButton_InRangeNG);
            this.groupBox_Mode.Controls.Add(this.radioButton_InRangeOK);
            this.groupBox_Mode.Controls.Add(this.label6);
            this.groupBox_Mode.Location = new System.Drawing.Point(268, 246);
            this.groupBox_Mode.Name = "groupBox_Mode";
            this.groupBox_Mode.Size = new System.Drawing.Size(187, 76);
            this.groupBox_Mode.TabIndex = 33;
            this.groupBox_Mode.TabStop = false;
            // 
            // radioButton_InRangeNG
            // 
            this.radioButton_InRangeNG.AutoSize = true;
            this.radioButton_InRangeNG.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton_InRangeNG.Location = new System.Drawing.Point(16, 50);
            this.radioButton_InRangeNG.Name = "radioButton_InRangeNG";
            this.radioButton_InRangeNG.Size = new System.Drawing.Size(168, 20);
            this.radioButton_InRangeNG.TabIndex = 23;
            this.radioButton_InRangeNG.Text = "OK when Out of range";
            this.radioButton_InRangeNG.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton_InRangeNG.UseVisualStyleBackColor = true;
            // 
            // radioButton_InRangeOK
            // 
            this.radioButton_InRangeOK.AutoSize = true;
            this.radioButton_InRangeOK.Checked = true;
            this.radioButton_InRangeOK.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton_InRangeOK.Location = new System.Drawing.Point(16, 26);
            this.radioButton_InRangeOK.Name = "radioButton_InRangeOK";
            this.radioButton_InRangeOK.Size = new System.Drawing.Size(143, 20);
            this.radioButton_InRangeOK.TabIndex = 22;
            this.radioButton_InRangeOK.TabStop = true;
            this.radioButton_InRangeOK.Text = "OK when In-range";
            this.radioButton_InRangeOK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton_InRangeOK.UseVisualStyleBackColor = true;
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
            // textBox_Blob_Min
            // 
            this.textBox_Blob_Min.BackColor = System.Drawing.Color.YellowGreen;
            this.textBox_Blob_Min.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Blob_Min.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Blob_Min.Location = new System.Drawing.Point(328, 172);
            this.textBox_Blob_Min.Name = "textBox_Blob_Min";
            this.textBox_Blob_Min.Size = new System.Drawing.Size(125, 30);
            this.textBox_Blob_Min.TabIndex = 35;
            this.textBox_Blob_Min.Text = "20";
            this.textBox_Blob_Min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox_Blob_Max
            // 
            this.textBox_Blob_Max.BackColor = System.Drawing.Color.YellowGreen;
            this.textBox_Blob_Max.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Blob_Max.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Blob_Max.Location = new System.Drawing.Point(328, 204);
            this.textBox_Blob_Max.Name = "textBox_Blob_Max";
            this.textBox_Blob_Max.Size = new System.Drawing.Size(125, 30);
            this.textBox_Blob_Max.TabIndex = 36;
            this.textBox_Blob_Max.Text = "500";
            this.textBox_Blob_Max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.DimGray;
            this.label5.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(269, 172);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 30);
            this.label5.TabIndex = 37;
            this.label5.Text = "Min";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.DimGray;
            this.label11.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(269, 204);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(59, 30);
            this.label11.TabIndex = 38;
            this.label11.Text = "Max";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonSetOrigin
            // 
            this.buttonSetOrigin.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSetOrigin.Location = new System.Drawing.Point(474, 143);
            this.buttonSetOrigin.Name = "buttonSetOrigin";
            this.buttonSetOrigin.Size = new System.Drawing.Size(110, 41);
            this.buttonSetOrigin.TabIndex = 39;
            this.buttonSetOrigin.Text = "Set Origin";
            this.buttonSetOrigin.UseVisualStyleBackColor = true;
            this.buttonSetOrigin.Click += new System.EventHandler(this.buttonSetOrigin_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(17, 41);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(87, 16);
            this.label12.TabIndex = 31;
            this.label12.Text = "Input Image";
            // 
            // comboInputImage
            // 
            this.comboInputImage.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboInputImage.FormattingEnabled = true;
            this.comboInputImage.Location = new System.Drawing.Point(112, 38);
            this.comboInputImage.Name = "comboInputImage";
            this.comboInputImage.Size = new System.Drawing.Size(128, 24);
            this.comboInputImage.TabIndex = 31;
            // 
            // FormToolBlob
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(600, 350);
            this.Controls.Add(this.comboInputImage);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.buttonSetOrigin);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox_Blob_Max);
            this.Controls.Add(this.textBox_Blob_Min);
            this.Controls.Add(this.groupBox_Fixture);
            this.Controls.Add(this.groupBox_Mode);
            this.Controls.Add(this.label_ToolTitle_Pattern);
            this.Controls.Add(this.comboBox_Blob_Polarity);
            this.Controls.Add(this.comboBox_Blob_RegionType);
            this.Controls.Add(this.textBox_Blob_ConnectivityMin);
            this.Controls.Add(this.textBox_Blob_Threshold);
            this.Controls.Add(this.button_Blob_Apply);
            this.Controls.Add(this.button_Blob_Find);
            this.Controls.Add(this.button_Blob_Region);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormToolBlob";
            this.Text = "FormToolBlob";
            this.Load += new System.EventHandler(this.FormToolBlob_Load);
            this.groupBox_Fixture.ResumeLayout(false);
            this.groupBox_Fixture.PerformLayout();
            this.groupBox_Mode.ResumeLayout(false);
            this.groupBox_Mode.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button_Blob_Apply;
        private System.Windows.Forms.Button button_Blob_Find;
        private System.Windows.Forms.Button button_Blob_Region;
        private System.Windows.Forms.TextBox textBox_Blob_ConnectivityMin;
        private System.Windows.Forms.TextBox textBox_Blob_Threshold;
        private System.Windows.Forms.ComboBox comboBox_Blob_RegionType;
        private System.Windows.Forms.ComboBox comboBox_Blob_Polarity;
        private System.Windows.Forms.Label label_ToolTitle_Pattern;
        private System.Windows.Forms.GroupBox groupBox_Fixture;
        private System.Windows.Forms.ComboBox comboBox_FixtureR;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox comboBox_FixtureY;
        private System.Windows.Forms.ComboBox comboBox_FixtureX;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox_Mode;
        private System.Windows.Forms.RadioButton radioButton_InRangeNG;
        private System.Windows.Forms.RadioButton radioButton_InRangeOK;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox_Blob_Min;
        private System.Windows.Forms.TextBox textBox_Blob_Max;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button buttonSetOrigin;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox comboInputImage;
    }
}