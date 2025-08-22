namespace FAVIS
{
    partial class FormToolSmRayHeight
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
            this.button_Apply = new System.Windows.Forms.Button();
            this.button_Find = new System.Windows.Forms.Button();
            this.button_Region = new System.Windows.Forms.Button();
            this.textBox_Blob_Threshold = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textHeightZero = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textHeightMax = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.TabConfig = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label11 = new System.Windows.Forms.Label();
            this.textMorphologyCount = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.textConnectivityMin = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBlobMax = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.textBlobMin = new System.Windows.Forms.TextBox();
            this.chkDilate = new System.Windows.Forms.CheckBox();
            this.TabConfig.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label_ToolTitle_Pattern
            // 
            this.label_ToolTitle_Pattern.AutoSize = true;
            this.label_ToolTitle_Pattern.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ToolTitle_Pattern.Location = new System.Drawing.Point(12, 9);
            this.label_ToolTitle_Pattern.Name = "label_ToolTitle_Pattern";
            this.label_ToolTitle_Pattern.Size = new System.Drawing.Size(255, 18);
            this.label_ToolTitle_Pattern.TabIndex = 5;
            this.label_ToolTitle_Pattern.Text = "SmRay Height Tool Configuration";
            this.label_ToolTitle_Pattern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button_Apply
            // 
            this.button_Apply.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Apply.Location = new System.Drawing.Point(463, 279);
            this.button_Apply.Name = "button_Apply";
            this.button_Apply.Size = new System.Drawing.Size(110, 36);
            this.button_Apply.TabIndex = 26;
            this.button_Apply.Text = "Apply";
            this.button_Apply.UseVisualStyleBackColor = true;
            this.button_Apply.Click += new System.EventHandler(this.button_Apply_Click);
            // 
            // button_Find
            // 
            this.button_Find.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Find.Location = new System.Drawing.Point(463, 105);
            this.button_Find.Name = "button_Find";
            this.button_Find.Size = new System.Drawing.Size(110, 36);
            this.button_Find.TabIndex = 25;
            this.button_Find.Text = "Find";
            this.button_Find.UseVisualStyleBackColor = true;
            this.button_Find.Click += new System.EventHandler(this.button_Find_Click);
            // 
            // button_Region
            // 
            this.button_Region.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Region.Location = new System.Drawing.Point(463, 60);
            this.button_Region.Name = "button_Region";
            this.button_Region.Size = new System.Drawing.Size(110, 39);
            this.button_Region.TabIndex = 27;
            this.button_Region.Text = "Search Region";
            this.button_Region.UseVisualStyleBackColor = true;
            this.button_Region.Click += new System.EventHandler(this.button_Region_Click);
            // 
            // textBox_Blob_Threshold
            // 
            this.textBox_Blob_Threshold.BackColor = System.Drawing.Color.White;
            this.textBox_Blob_Threshold.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Blob_Threshold.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Blob_Threshold.Location = new System.Drawing.Point(192, 30);
            this.textBox_Blob_Threshold.Name = "textBox_Blob_Threshold";
            this.textBox_Blob_Threshold.Size = new System.Drawing.Size(134, 23);
            this.textBox_Blob_Threshold.TabIndex = 30;
            this.textBox_Blob_Threshold.Text = "0";
            this.textBox_Blob_Threshold.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(33, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 23);
            this.label1.TabIndex = 29;
            this.label1.Text = "Blob Threshold";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textHeightZero
            // 
            this.textHeightZero.BackColor = System.Drawing.Color.White;
            this.textHeightZero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textHeightZero.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textHeightZero.Location = new System.Drawing.Point(192, 189);
            this.textHeightZero.Name = "textHeightZero";
            this.textHeightZero.Size = new System.Drawing.Size(134, 23);
            this.textHeightZero.TabIndex = 35;
            this.textHeightZero.Text = "0";
            this.textHeightZero.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(33, 189);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(157, 23);
            this.label3.TabIndex = 34;
            this.label3.Text = "Height Min Value";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textHeightMax
            // 
            this.textHeightMax.BackColor = System.Drawing.Color.White;
            this.textHeightMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textHeightMax.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textHeightMax.Location = new System.Drawing.Point(192, 216);
            this.textHeightMax.Name = "textHeightMax";
            this.textHeightMax.Size = new System.Drawing.Size(134, 23);
            this.textHeightMax.TabIndex = 37;
            this.textHeightMax.Text = "0";
            this.textHeightMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DimGray;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(33, 216);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(157, 23);
            this.label4.TabIndex = 36;
            this.label4.Text = "Height Max Value";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TabConfig
            // 
            this.TabConfig.Controls.Add(this.tabPage1);
            this.TabConfig.Location = new System.Drawing.Point(12, 42);
            this.TabConfig.Name = "TabConfig";
            this.TabConfig.SelectedIndex = 0;
            this.TabConfig.Size = new System.Drawing.Size(440, 296);
            this.TabConfig.TabIndex = 42;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.chkDilate);
            this.tabPage1.Controls.Add(this.label11);
            this.tabPage1.Controls.Add(this.textMorphologyCount);
            this.tabPage1.Controls.Add(this.label12);
            this.tabPage1.Controls.Add(this.textConnectivityMin);
            this.tabPage1.Controls.Add(this.label8);
            this.tabPage1.Controls.Add(this.textBlobMax);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.textBlobMin);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.textBox_Blob_Threshold);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.textHeightMax);
            this.tabPage1.Controls.Add(this.textHeightZero);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(432, 270);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "RunParam";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.DimGray;
            this.label11.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(33, 134);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(157, 23);
            this.label11.TabIndex = 48;
            this.label11.Text = "Morpology Count";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textMorphologyCount
            // 
            this.textMorphologyCount.BackColor = System.Drawing.Color.White;
            this.textMorphologyCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textMorphologyCount.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textMorphologyCount.Location = new System.Drawing.Point(192, 134);
            this.textMorphologyCount.Name = "textMorphologyCount";
            this.textMorphologyCount.Size = new System.Drawing.Size(134, 23);
            this.textMorphologyCount.TabIndex = 49;
            this.textMorphologyCount.Text = "0";
            this.textMorphologyCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.DimGray;
            this.label12.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(33, 108);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(157, 23);
            this.label12.TabIndex = 46;
            this.label12.Text = "Connectivity Min";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textConnectivityMin
            // 
            this.textConnectivityMin.BackColor = System.Drawing.Color.White;
            this.textConnectivityMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textConnectivityMin.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textConnectivityMin.Location = new System.Drawing.Point(192, 108);
            this.textConnectivityMin.Name = "textConnectivityMin";
            this.textConnectivityMin.Size = new System.Drawing.Size(134, 23);
            this.textConnectivityMin.TabIndex = 47;
            this.textConnectivityMin.Text = "0";
            this.textConnectivityMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.DimGray;
            this.label8.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(33, 82);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(157, 23);
            this.label8.TabIndex = 44;
            this.label8.Text = "Blob Max";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBlobMax
            // 
            this.textBlobMax.BackColor = System.Drawing.Color.White;
            this.textBlobMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBlobMax.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBlobMax.Location = new System.Drawing.Point(192, 82);
            this.textBlobMax.Name = "textBlobMax";
            this.textBlobMax.Size = new System.Drawing.Size(134, 23);
            this.textBlobMax.TabIndex = 45;
            this.textBlobMax.Text = "0";
            this.textBlobMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.DimGray;
            this.label7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(33, 56);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(157, 23);
            this.label7.TabIndex = 42;
            this.label7.Text = "Blob Min";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBlobMin
            // 
            this.textBlobMin.BackColor = System.Drawing.Color.White;
            this.textBlobMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBlobMin.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBlobMin.Location = new System.Drawing.Point(192, 56);
            this.textBlobMin.Name = "textBlobMin";
            this.textBlobMin.Size = new System.Drawing.Size(134, 23);
            this.textBlobMin.TabIndex = 43;
            this.textBlobMin.Text = "0";
            this.textBlobMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chkDilate
            // 
            this.chkDilate.AutoSize = true;
            this.chkDilate.Location = new System.Drawing.Point(192, 162);
            this.chkDilate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkDilate.Name = "chkDilate";
            this.chkDilate.Size = new System.Drawing.Size(81, 16);
            this.chkDilate.TabIndex = 51;
            this.chkDilate.Text = "Ues Dilate";
            this.chkDilate.UseVisualStyleBackColor = true;
            // 
            // FormToolSmRayHeight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 350);
            this.ControlBox = false;
            this.Controls.Add(this.TabConfig);
            this.Controls.Add(this.button_Region);
            this.Controls.Add(this.button_Apply);
            this.Controls.Add(this.button_Find);
            this.Controls.Add(this.label_ToolTitle_Pattern);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormToolSmRayHeight";
            this.Text = "FormToolSmRayHeight";
            this.TabConfig.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_ToolTitle_Pattern;
        private System.Windows.Forms.Button button_Apply;
        private System.Windows.Forms.Button button_Find;
        private System.Windows.Forms.Button button_Region;
        private System.Windows.Forms.TextBox textBox_Blob_Threshold;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textHeightZero;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textHeightMax;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TabControl TabConfig;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBlobMax;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBlobMin;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textMorphologyCount;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox textConnectivityMin;
        private System.Windows.Forms.CheckBox chkDilate;
    }
}