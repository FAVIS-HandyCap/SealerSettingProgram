namespace FAVIS
{
    partial class FormToolEmpty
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormToolEmpty));
            this.pictureBox_Empty = new System.Windows.Forms.PictureBox();
            this.label_Empty = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Empty)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox_Empty
            // 
            this.pictureBox_Empty.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_Empty.Image")));
            this.pictureBox_Empty.Location = new System.Drawing.Point(220, 66);
            this.pictureBox_Empty.Name = "pictureBox_Empty";
            this.pictureBox_Empty.Size = new System.Drawing.Size(156, 158);
            this.pictureBox_Empty.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_Empty.TabIndex = 0;
            this.pictureBox_Empty.TabStop = false;
            // 
            // label_Empty
            // 
            this.label_Empty.AutoSize = true;
            this.label_Empty.Font = new System.Drawing.Font("Tahoma", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Empty.ForeColor = System.Drawing.Color.LightBlue;
            this.label_Empty.Location = new System.Drawing.Point(186, 241);
            this.label_Empty.Name = "label_Empty";
            this.label_Empty.Size = new System.Drawing.Size(231, 35);
            this.label_Empty.TabIndex = 1;
            this.label_Empty.Text = "Empty Tool Page";
            // 
            // FormToolEmpty
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(600, 350);
            this.Controls.Add(this.label_Empty);
            this.Controls.Add(this.pictureBox_Empty);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormToolEmpty";
            this.Text = "FormToolEmpty";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Empty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_Empty;
        private System.Windows.Forms.Label label_Empty;
    }
}