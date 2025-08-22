namespace FAVIS
{
    partial class FormStart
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormStart));
            this.pBar_Loading = new System.Windows.Forms.ProgressBar();
            this.lbl_Title = new System.Windows.Forms.Label();
            this.lbl_Version = new System.Windows.Forms.Label();
            this.lbl_Status = new System.Windows.Forms.Label();
            this.lbl_Percent = new System.Windows.Forms.Label();
            this.tmr_Start = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // pBar_Loading
            // 
            this.pBar_Loading.Location = new System.Drawing.Point(52, 208);
            this.pBar_Loading.Name = "pBar_Loading";
            this.pBar_Loading.Size = new System.Drawing.Size(587, 24);
            this.pBar_Loading.TabIndex = 0;
            // 
            // lbl_Title
            // 
            this.lbl_Title.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Title.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Title.ForeColor = System.Drawing.Color.Firebrick;
            this.lbl_Title.Location = new System.Drawing.Point(12, 53);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(668, 71);
            this.lbl_Title.TabIndex = 1;
            this.lbl_Title.Text = "This Project Title";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Version
            // 
            this.lbl_Version.AutoSize = true;
            this.lbl_Version.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Version.Font = new System.Drawing.Font("Tahoma", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Version.ForeColor = System.Drawing.Color.Gray;
            this.lbl_Version.Location = new System.Drawing.Point(552, 159);
            this.lbl_Version.Name = "lbl_Version";
            this.lbl_Version.Size = new System.Drawing.Size(85, 16);
            this.lbl_Version.TabIndex = 2;
            this.lbl_Version.Text = "Ver.xx.xx.xx";
            this.lbl_Version.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lbl_Version.Visible = false;
            // 
            // lbl_Status
            // 
            this.lbl_Status.AutoSize = true;
            this.lbl_Status.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Status.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Status.ForeColor = System.Drawing.Color.Gray;
            this.lbl_Status.Location = new System.Drawing.Point(55, 187);
            this.lbl_Status.Name = "lbl_Status";
            this.lbl_Status.Size = new System.Drawing.Size(121, 16);
            this.lbl_Status.TabIndex = 3;
            this.lbl_Status.Text = "Loading Program....";
            // 
            // lbl_Percent
            // 
            this.lbl_Percent.AutoSize = true;
            this.lbl_Percent.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Percent.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Percent.Location = new System.Drawing.Point(56, 235);
            this.lbl_Percent.Name = "lbl_Percent";
            this.lbl_Percent.Size = new System.Drawing.Size(31, 16);
            this.lbl_Percent.TabIndex = 4;
            this.lbl_Percent.Text = "0 %";
            this.lbl_Percent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tmr_Start
            // 
            this.tmr_Start.Tick += new System.EventHandler(this.tmr_Start_Tick);
            // 
            // FormStart
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(692, 420);
            this.Controls.Add(this.lbl_Percent);
            this.Controls.Add(this.lbl_Status);
            this.Controls.Add(this.lbl_Version);
            this.Controls.Add(this.lbl_Title);
            this.Controls.Add(this.pBar_Loading);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormStart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Program Start";
            this.Load += new System.EventHandler(this.FormStart_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar pBar_Loading;
        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.Label lbl_Version;
        private System.Windows.Forms.Label lbl_Percent;
        private System.Windows.Forms.Timer tmr_Start;
        public System.Windows.Forms.Label lbl_Status;
    }
}