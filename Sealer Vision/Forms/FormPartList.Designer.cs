namespace FAVIS
{
    partial class FormPartList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPartList));
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_ControlCode = new System.Windows.Forms.TextBox();
            this.textBox_PartlName = new System.Windows.Forms.TextBox();
            this.listView_PartList = new System.Windows.Forms.ListView();
            this.col_Index = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_PartName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_ControlCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.button_GoDown = new System.Windows.Forms.Button();
            this.button_GoUp = new System.Windows.Forms.Button();
            this.button_Delete_Part = new System.Windows.Forms.Button();
            this.button_Add_Part = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.label2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(29, 579);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 24);
            this.label2.TabIndex = 16;
            this.label2.Text = "Control code";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.label1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(29, 547);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 24);
            this.label1.TabIndex = 15;
            this.label1.Text = "Partl Name";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox_ControlCode
            // 
            this.textBox_ControlCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_ControlCode.Location = new System.Drawing.Point(135, 579);
            this.textBox_ControlCode.Name = "textBox_ControlCode";
            this.textBox_ControlCode.Size = new System.Drawing.Size(264, 24);
            this.textBox_ControlCode.TabIndex = 14;
            // 
            // textBox_PartlName
            // 
            this.textBox_PartlName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_PartlName.Location = new System.Drawing.Point(135, 547);
            this.textBox_PartlName.Name = "textBox_PartlName";
            this.textBox_PartlName.Size = new System.Drawing.Size(264, 24);
            this.textBox_PartlName.TabIndex = 13;
            // 
            // listView_PartList
            // 
            this.listView_PartList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_Index,
            this.col_PartName,
            this.col_ControlCode});
            this.listView_PartList.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView_PartList.FullRowSelect = true;
            this.listView_PartList.GridLines = true;
            this.listView_PartList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listView_PartList.HideSelection = false;
            this.listView_PartList.Location = new System.Drawing.Point(25, 24);
            this.listView_PartList.MultiSelect = false;
            this.listView_PartList.Name = "listView_PartList";
            this.listView_PartList.Size = new System.Drawing.Size(628, 510);
            this.listView_PartList.TabIndex = 12;
            this.listView_PartList.UseCompatibleStateImageBehavior = false;
            this.listView_PartList.View = System.Windows.Forms.View.Details;
            // 
            // col_Index
            // 
            this.col_Index.Text = "Index";
            this.col_Index.Width = 104;
            // 
            // col_PartName
            // 
            this.col_PartName.Text = "Part Name";
            this.col_PartName.Width = 280;
            // 
            // col_ControlCode
            // 
            this.col_ControlCode.Text = "Code";
            this.col_ControlCode.Width = 240;
            // 
            // button_GoDown
            // 
            this.button_GoDown.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_GoDown.Image = ((System.Drawing.Image)(resources.GetObject("button_GoDown.Image")));
            this.button_GoDown.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_GoDown.Location = new System.Drawing.Point(405, 577);
            this.button_GoDown.Name = "button_GoDown";
            this.button_GoDown.Size = new System.Drawing.Size(80, 31);
            this.button_GoDown.TabIndex = 20;
            this.button_GoDown.Text = "Down";
            this.button_GoDown.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_GoDown.UseVisualStyleBackColor = true;
            this.button_GoDown.Click += new System.EventHandler(this.button_GoDown_Click);
            // 
            // button_GoUp
            // 
            this.button_GoUp.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_GoUp.Image = ((System.Drawing.Image)(resources.GetObject("button_GoUp.Image")));
            this.button_GoUp.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_GoUp.Location = new System.Drawing.Point(405, 546);
            this.button_GoUp.Name = "button_GoUp";
            this.button_GoUp.Size = new System.Drawing.Size(80, 31);
            this.button_GoUp.TabIndex = 19;
            this.button_GoUp.Text = "UP";
            this.button_GoUp.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_GoUp.UseVisualStyleBackColor = true;
            this.button_GoUp.Click += new System.EventHandler(this.button_GoUp_Click);
            // 
            // button_Delete_Part
            // 
            this.button_Delete_Part.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Delete_Part.Image = ((System.Drawing.Image)(resources.GetObject("button_Delete_Part.Image")));
            this.button_Delete_Part.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_Delete_Part.Location = new System.Drawing.Point(572, 547);
            this.button_Delete_Part.Name = "button_Delete_Part";
            this.button_Delete_Part.Size = new System.Drawing.Size(81, 61);
            this.button_Delete_Part.TabIndex = 18;
            this.button_Delete_Part.Text = "DEL";
            this.button_Delete_Part.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_Delete_Part.UseVisualStyleBackColor = true;
            this.button_Delete_Part.Click += new System.EventHandler(this.button_Delete_Part_Click);
            // 
            // button_Add_Part
            // 
            this.button_Add_Part.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Add_Part.Image = ((System.Drawing.Image)(resources.GetObject("button_Add_Part.Image")));
            this.button_Add_Part.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_Add_Part.Location = new System.Drawing.Point(489, 547);
            this.button_Add_Part.Name = "button_Add_Part";
            this.button_Add_Part.Size = new System.Drawing.Size(81, 61);
            this.button_Add_Part.TabIndex = 17;
            this.button_Add_Part.Text = "ADD";
            this.button_Add_Part.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_Add_Part.UseVisualStyleBackColor = true;
            this.button_Add_Part.Click += new System.EventHandler(this.button_Add_Part_Click);
            // 
            // FormPartList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(679, 618);
            this.Controls.Add(this.button_GoDown);
            this.Controls.Add(this.button_GoUp);
            this.Controls.Add(this.button_Delete_Part);
            this.Controls.Add(this.button_Add_Part);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox_ControlCode);
            this.Controls.Add(this.textBox_PartlName);
            this.Controls.Add(this.listView_PartList);
            this.Name = "FormPartList";
            this.Text = "FormPartList";
            this.Load += new System.EventHandler(this.FormPartList_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_ControlCode;
        private System.Windows.Forms.TextBox textBox_PartlName;
        private System.Windows.Forms.ListView listView_PartList;
        private System.Windows.Forms.ColumnHeader col_Index;
        private System.Windows.Forms.ColumnHeader col_PartName;
        private System.Windows.Forms.ColumnHeader col_ControlCode;
        private System.Windows.Forms.Button button_GoDown;
        private System.Windows.Forms.Button button_GoUp;
        private System.Windows.Forms.Button button_Delete_Part;
        private System.Windows.Forms.Button button_Add_Part;
    }
}