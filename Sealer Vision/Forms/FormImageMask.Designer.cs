namespace FAVIS
{
    partial class FormImageMask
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
            this.cogImageMaskEditV2 = new Cognex.VisionPro.CogImageMaskEditV2();
            this.buttonApply = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cogImageMaskEditV2
            // 
            this.cogImageMaskEditV2.Location = new System.Drawing.Point(4, 4);
            this.cogImageMaskEditV2.Name = "cogImageMaskEditV2";
            this.cogImageMaskEditV2.Size = new System.Drawing.Size(991, 750);
            this.cogImageMaskEditV2.TabIndex = 0;
            this.cogImageMaskEditV2.Load += new System.EventHandler(this.cogImageMaskEditV2_Load);
            // 
            // buttonApply
            // 
            this.buttonApply.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonApply.Location = new System.Drawing.Point(414, 765);
            this.buttonApply.Name = "buttonApply";
            this.buttonApply.Size = new System.Drawing.Size(158, 38);
            this.buttonApply.TabIndex = 1;
            this.buttonApply.Text = "Apply";
            this.buttonApply.UseVisualStyleBackColor = true;
            this.buttonApply.Click += new System.EventHandler(this.buttonApply_Click);
            // 
            // FormImageMask
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1007, 815);
            this.Controls.Add(this.buttonApply);
            this.Controls.Add(this.cogImageMaskEditV2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormImageMask";
            this.Text = "FormImageMask";
            this.Load += new System.EventHandler(this.FormImageMask_Load);
            this.ResumeLayout(false);

        }

        #endregion

        public Cognex.VisionPro.CogImageMaskEditV2 cogImageMaskEditV2;
        private System.Windows.Forms.Button buttonApply;

    }
}