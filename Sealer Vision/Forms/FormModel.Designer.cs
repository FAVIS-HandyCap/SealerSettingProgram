namespace FAVIS
{
    partial class FormModel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormModel));
            this.button_Load = new System.Windows.Forms.Button();
            this.button_Add = new System.Windows.Forms.Button();
            this.button_Delete = new System.Windows.Forms.Button();
            this.button_Close = new System.Windows.Forms.Button();
            this.listView_Model = new System.Windows.Forms.ListView();
            this.col_ModelIndex = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_ModelName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_ModelCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panel_Model_Title = new System.Windows.Forms.Panel();
            this.textBox_ModelName = new System.Windows.Forms.TextBox();
            this.textBox_ModelCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button_PartList = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button_Load
            // 
            this.button_Load.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Load.Image = ((System.Drawing.Image)(resources.GetObject("button_Load.Image")));
            this.button_Load.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_Load.Location = new System.Drawing.Point(623, 141);
            this.button_Load.Name = "button_Load";
            this.button_Load.Size = new System.Drawing.Size(153, 59);
            this.button_Load.TabIndex = 1;
            this.button_Load.Text = "Load";
            this.button_Load.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_Load.UseVisualStyleBackColor = true;
            this.button_Load.Click += new System.EventHandler(this.button_Load_Click);
            // 
            // button_Add
            // 
            this.button_Add.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Add.Image = ((System.Drawing.Image)(resources.GetObject("button_Add.Image")));
            this.button_Add.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_Add.Location = new System.Drawing.Point(431, 544);
            this.button_Add.Name = "button_Add";
            this.button_Add.Size = new System.Drawing.Size(153, 59);
            this.button_Add.TabIndex = 2;
            this.button_Add.Text = "Add";
            this.button_Add.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_Add.UseVisualStyleBackColor = true;
            this.button_Add.Click += new System.EventHandler(this.button_Add_Click);
            // 
            // button_Delete
            // 
            this.button_Delete.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Delete.Image = ((System.Drawing.Image)(resources.GetObject("button_Delete.Image")));
            this.button_Delete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_Delete.Location = new System.Drawing.Point(623, 269);
            this.button_Delete.Name = "button_Delete";
            this.button_Delete.Size = new System.Drawing.Size(153, 59);
            this.button_Delete.TabIndex = 3;
            this.button_Delete.Text = "Delete";
            this.button_Delete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_Delete.UseVisualStyleBackColor = true;
            this.button_Delete.Click += new System.EventHandler(this.button_Delete_Click);
            // 
            // button_Close
            // 
            this.button_Close.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Close.Image = ((System.Drawing.Image)(resources.GetObject("button_Close.Image")));
            this.button_Close.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_Close.Location = new System.Drawing.Point(623, 25);
            this.button_Close.Name = "button_Close";
            this.button_Close.Size = new System.Drawing.Size(153, 63);
            this.button_Close.TabIndex = 4;
            this.button_Close.Text = "Close";
            this.button_Close.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_Close.UseVisualStyleBackColor = true;
            this.button_Close.Click += new System.EventHandler(this.button_Close_Click);
            // 
            // listView_Model
            // 
            this.listView_Model.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_ModelIndex,
            this.col_ModelName,
            this.col_ModelCode});
            this.listView_Model.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView_Model.FullRowSelect = true;
            this.listView_Model.GridLines = true;
            this.listView_Model.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listView_Model.HideSelection = false;
            this.listView_Model.Location = new System.Drawing.Point(1, 11);
            this.listView_Model.MultiSelect = false;
            this.listView_Model.Name = "listView_Model";
            this.listView_Model.Size = new System.Drawing.Size(600, 510);
            this.listView_Model.TabIndex = 5;
            this.listView_Model.UseCompatibleStateImageBehavior = false;
            this.listView_Model.View = System.Windows.Forms.View.Details;
            this.listView_Model.SelectedIndexChanged += new System.EventHandler(this.listView_Model_SelectedIndexChanged);
            // 
            // col_ModelIndex
            // 
            this.col_ModelIndex.Text = "Index";
            this.col_ModelIndex.Width = 147;
            // 
            // col_ModelName
            // 
            this.col_ModelName.Text = "Name";
            this.col_ModelName.Width = 209;
            // 
            // col_ModelCode
            // 
            this.col_ModelCode.Text = "Code";
            this.col_ModelCode.Width = 192;
            // 
            // panel_Model_Title
            // 
            this.panel_Model_Title.BackColor = System.Drawing.Color.Goldenrod;
            this.panel_Model_Title.Location = new System.Drawing.Point(1, 0);
            this.panel_Model_Title.Name = "panel_Model_Title";
            this.panel_Model_Title.Size = new System.Drawing.Size(793, 10);
            this.panel_Model_Title.TabIndex = 6;
            // 
            // textBox_ModelName
            // 
            this.textBox_ModelName.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_ModelName.Location = new System.Drawing.Point(182, 542);
            this.textBox_ModelName.Name = "textBox_ModelName";
            this.textBox_ModelName.Size = new System.Drawing.Size(238, 31);
            this.textBox_ModelName.TabIndex = 7;
            // 
            // textBox_ModelCode
            // 
            this.textBox_ModelCode.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_ModelCode.Location = new System.Drawing.Point(182, 573);
            this.textBox_ModelCode.Name = "textBox_ModelCode";
            this.textBox_ModelCode.Size = new System.Drawing.Size(238, 31);
            this.textBox_ModelCode.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(21, 542);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 30);
            this.label1.TabIndex = 9;
            this.label1.Text = "Model Name";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.label2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(21, 573);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(159, 30);
            this.label2.TabIndex = 10;
            this.label2.Text = "Model Code";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button_PartList
            // 
            this.button_PartList.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_PartList.Image = ((System.Drawing.Image)(resources.GetObject("button_PartList.Image")));
            this.button_PartList.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_PartList.Location = new System.Drawing.Point(623, 395);
            this.button_PartList.Name = "button_PartList";
            this.button_PartList.Size = new System.Drawing.Size(153, 57);
            this.button_PartList.TabIndex = 11;
            this.button_PartList.Text = "   Part List...";
            this.button_PartList.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_PartList.UseVisualStyleBackColor = true;
            this.button_PartList.Click += new System.EventHandler(this.button_PartList_Click);
            // 
            // FormModel
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.CadetBlue;
            this.ClientSize = new System.Drawing.Size(794, 623);
            this.Controls.Add(this.button_PartList);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox_ModelCode);
            this.Controls.Add(this.textBox_ModelName);
            this.Controls.Add(this.panel_Model_Title);
            this.Controls.Add(this.listView_Model);
            this.Controls.Add(this.button_Close);
            this.Controls.Add(this.button_Delete);
            this.Controls.Add(this.button_Add);
            this.Controls.Add(this.button_Load);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormModel";
            this.Text = "Model List";
            this.Load += new System.EventHandler(this.FormModel_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_Load;
        private System.Windows.Forms.Button button_Add;
        private System.Windows.Forms.Button button_Delete;
        private System.Windows.Forms.Button button_Close;
        private System.Windows.Forms.ListView listView_Model;
        private System.Windows.Forms.ColumnHeader col_ModelIndex;
        private System.Windows.Forms.ColumnHeader col_ModelName;
        private System.Windows.Forms.ColumnHeader col_ModelCode;
        private System.Windows.Forms.Panel panel_Model_Title;
        private System.Windows.Forms.TextBox textBox_ModelName;
        private System.Windows.Forms.TextBox textBox_ModelCode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button_PartList;
    }
}