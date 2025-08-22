namespace FAVIS
{
    partial class FormToolCalibration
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
            this.button_Calibration_Region = new System.Windows.Forms.Button();
            this.button_Calibration_Execute = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.textBox_Calibration_Distance = new System.Windows.Forms.TextBox();
            this.label_Calibration_Data = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label_ToolTitle_Pattern
            // 
            this.label_ToolTitle_Pattern.AutoSize = true;
            this.label_ToolTitle_Pattern.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ToolTitle_Pattern.Location = new System.Drawing.Point(5, 5);
            this.label_ToolTitle_Pattern.Name = "label_ToolTitle_Pattern";
            this.label_ToolTitle_Pattern.Size = new System.Drawing.Size(233, 18);
            this.label_ToolTitle_Pattern.TabIndex = 33;
            this.label_ToolTitle_Pattern.Text = "Calibration Tool Configuration";
            this.label_ToolTitle_Pattern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button_Calibration_Region
            // 
            this.button_Calibration_Region.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Calibration_Region.Location = new System.Drawing.Point(61, 74);
            this.button_Calibration_Region.Name = "button_Calibration_Region";
            this.button_Calibration_Region.Size = new System.Drawing.Size(136, 75);
            this.button_Calibration_Region.TabIndex = 34;
            this.button_Calibration_Region.Text = "Show Line";
            this.button_Calibration_Region.UseVisualStyleBackColor = true;
            // 
            // button_Calibration_Execute
            // 
            this.button_Calibration_Execute.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Calibration_Execute.Location = new System.Drawing.Point(399, 74);
            this.button_Calibration_Execute.Name = "button_Calibration_Execute";
            this.button_Calibration_Execute.Size = new System.Drawing.Size(136, 75);
            this.button_Calibration_Execute.TabIndex = 35;
            this.button_Calibration_Execute.Text = "Execute";
            this.button_Calibration_Execute.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.DimGray;
            this.label11.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(208, 74);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(180, 31);
            this.label11.TabIndex = 40;
            this.label11.Text = "Real Distance [mm]";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox_Calibration_Distance
            // 
            this.textBox_Calibration_Distance.BackColor = System.Drawing.Color.YellowGreen;
            this.textBox_Calibration_Distance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Calibration_Distance.Font = new System.Drawing.Font("Tahoma", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Calibration_Distance.Location = new System.Drawing.Point(208, 106);
            this.textBox_Calibration_Distance.Name = "textBox_Calibration_Distance";
            this.textBox_Calibration_Distance.Size = new System.Drawing.Size(180, 43);
            this.textBox_Calibration_Distance.TabIndex = 39;
            this.textBox_Calibration_Distance.Text = "500";
            this.textBox_Calibration_Distance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label_Calibration_Data
            // 
            this.label_Calibration_Data.BackColor = System.Drawing.Color.Gainsboro;
            this.label_Calibration_Data.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Calibration_Data.ForeColor = System.Drawing.Color.Black;
            this.label_Calibration_Data.Location = new System.Drawing.Point(61, 171);
            this.label_Calibration_Data.Name = "label_Calibration_Data";
            this.label_Calibration_Data.Size = new System.Drawing.Size(474, 47);
            this.label_Calibration_Data.TabIndex = 41;
            this.label_Calibration_Data.Text = "Real Distance [mm]";
            this.label_Calibration_Data.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormToolCalibration
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(600, 350);
            this.Controls.Add(this.label_Calibration_Data);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.textBox_Calibration_Distance);
            this.Controls.Add(this.button_Calibration_Execute);
            this.Controls.Add(this.button_Calibration_Region);
            this.Controls.Add(this.label_ToolTitle_Pattern);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormToolCalibration";
            this.Text = "FormToolCalibration";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_ToolTitle_Pattern;
        private System.Windows.Forms.Button button_Calibration_Region;
        private System.Windows.Forms.Button button_Calibration_Execute;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBox_Calibration_Distance;
        private System.Windows.Forms.Label label_Calibration_Data;
    }
}