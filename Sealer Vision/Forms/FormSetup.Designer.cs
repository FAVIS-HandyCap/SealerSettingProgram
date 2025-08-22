using Cognex.VisionPro.Display;

namespace FAVIS
{
    partial class FormSetup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSetup));
            System.Windows.Forms.ListViewGroup listViewGroup1 = new System.Windows.Forms.ListViewGroup("OK", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup2 = new System.Windows.Forms.ListViewGroup("NG", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("");
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem("");
            this.cogDisplayStatusBarV21 = new Cognex.VisionPro.CogDisplayStatusBarV2();
            this.cogDisplayToolbarV21 = new Cognex.VisionPro.CogDisplayToolbarV2();
            this.timer_Live = new System.Windows.Forms.Timer(this.components);
            this.panel_Camera = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.textNgPercent = new System.Windows.Forms.TextBox();
            this.buttonApply = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textOverflowFrame = new System.Windows.Forms.TextBox();
            this.buttonApplyExposure = new System.Windows.Forms.Button();
            this.buttonApplyCamera = new System.Windows.Forms.Button();
            this.label_Light_Title = new System.Windows.Forms.Label();
            this.label_Exposure = new System.Windows.Forms.Label();
            this.textBox_Exposure = new System.Windows.Forms.TextBox();
            this.button_SaveImage = new System.Windows.Forms.Button();
            this.label_Camera_Title = new System.Windows.Forms.Label();
            this.button_LoadImage = new System.Windows.Forms.Button();
            this.comboBox_Camera = new System.Windows.Forms.ComboBox();
            this.checkedListBox_Light = new System.Windows.Forms.CheckedListBox();
            this.pictureBox_Tool = new System.Windows.Forms.PictureBox();
            this.panel_Inspection = new System.Windows.Forms.Panel();
            this.button_InspectionGoDown = new System.Windows.Forms.Button();
            this.label_Inspection_Code = new System.Windows.Forms.Label();
            this.button_InspectionGoUp = new System.Windows.Forms.Button();
            this.label_Inspection_Name = new System.Windows.Forms.Label();
            this.textBox_Inspection_Code = new System.Windows.Forms.TextBox();
            this.button_Inspection_Delete = new System.Windows.Forms.Button();
            this.textBox_Inspection_Name = new System.Windows.Forms.TextBox();
            this.button_Inspection_Add = new System.Windows.Forms.Button();
            this.panel_Tool = new System.Windows.Forms.Panel();
            this.button_ToolGoDown = new System.Windows.Forms.Button();
            this.button_ToolGoUp = new System.Windows.Forms.Button();
            this.button_Tool_Delete = new System.Windows.Forms.Button();
            this.button_Tool_Add = new System.Windows.Forms.Button();
            this.textBox_Tool_Name = new System.Windows.Forms.TextBox();
            this.comboBox_Tool_Type = new System.Windows.Forms.ComboBox();
            this.label_Tool_Name = new System.Windows.Forms.Label();
            this.label_Tool_Type = new System.Windows.Forms.Label();
            this.panel_Model = new System.Windows.Forms.Panel();
            this.label_ModelCode_Title = new System.Windows.Forms.Label();
            this.label_ModelName_Title = new System.Windows.Forms.Label();
            this.label_Model_Code = new System.Windows.Forms.Label();
            this.button_Model = new System.Windows.Forms.Button();
            this.label_Model_Name = new System.Windows.Forms.Label();
            this.label_FormTitle = new System.Windows.Forms.Label();
            this.listView_InspectionList = new System.Windows.Forms.ListView();
            this.col_InspectionUsed = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_InspectionNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_InspectionName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_InspectionCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_InspectionDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listView_ToolList = new System.Windows.Forms.ListView();
            this.col_ToolUsed = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_ToolIndex = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_ToolType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_ToolName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_ToolDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label_Inspection_Title = new System.Windows.Forms.Label();
            this.label_Tool_Title = new System.Windows.Forms.Label();
            this.panel_CogDisplay = new System.Windows.Forms.Panel();
            this.checkBox_3D = new System.Windows.Forms.CheckBox();
            this.cogDisplay_Setup = new Cognex.VisionPro.CogRecordDisplay();
            this.toolStrip_MainToolBar = new System.Windows.Forms.ToolStrip();
            this.tSB_ManualRun = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tSB_Live = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsB_LiveStop = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tSB_Grab = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.lstbox_SelectPath = new System.Windows.Forms.ListView();
            this.filename = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.button_RefreshTree = new System.Windows.Forms.Button();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.checkBox_OnlyNg = new System.Windows.Forms.CheckBox();
            this.comboBox_LastHour = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.labelDate = new System.Windows.Forms.Label();
            this.buttonToday = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.panel_FileLoading = new System.Windows.Forms.Panel();
            this.btnAllRun = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.panel_Camera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Tool)).BeginInit();
            this.panel_Inspection.SuspendLayout();
            this.panel_Tool.SuspendLayout();
            this.panel_Model.SuspendLayout();
            this.panel_CogDisplay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cogDisplay_Setup)).BeginInit();
            this.toolStrip_MainToolBar.SuspendLayout();
            this.panel_FileLoading.SuspendLayout();
            this.SuspendLayout();
            // 
            // cogDisplayStatusBarV21
            // 
            this.cogDisplayStatusBarV21.BackColor = System.Drawing.SystemColors.Control;
            this.cogDisplayStatusBarV21.CoordinateSpaceName = "*\\#";
            this.cogDisplayStatusBarV21.CoordinateSpaceName3D = "*\\#";
            this.cogDisplayStatusBarV21.Location = new System.Drawing.Point(62, 428);
            this.cogDisplayStatusBarV21.Name = "cogDisplayStatusBarV21";
            this.cogDisplayStatusBarV21.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cogDisplayStatusBarV21.ShowZoomPane = false;
            this.cogDisplayStatusBarV21.Size = new System.Drawing.Size(329, 24);
            this.cogDisplayStatusBarV21.TabIndex = 1;
            this.cogDisplayStatusBarV21.TabStop = false;
            this.cogDisplayStatusBarV21.Use3DCoordinateSpaceTree = false;
            // 
            // cogDisplayToolbarV21
            // 
            this.cogDisplayToolbarV21.BackColor = System.Drawing.SystemColors.Control;
            this.cogDisplayToolbarV21.Location = new System.Drawing.Point(393, 428);
            this.cogDisplayToolbarV21.Name = "cogDisplayToolbarV21";
            this.cogDisplayToolbarV21.Size = new System.Drawing.Size(199, 24);
            this.cogDisplayToolbarV21.TabIndex = 2;
            this.cogDisplayToolbarV21.TabStop = false;
            // 
            // timer_Live
            // 
            this.timer_Live.Interval = 50;
            this.timer_Live.Tick += new System.EventHandler(this.timer_Live_Tick);
            // 
            // panel_Camera
            // 
            this.panel_Camera.BackColor = System.Drawing.Color.Black;
            this.panel_Camera.Controls.Add(this.label3);
            this.panel_Camera.Controls.Add(this.textNgPercent);
            this.panel_Camera.Controls.Add(this.buttonApply);
            this.panel_Camera.Controls.Add(this.label1);
            this.panel_Camera.Controls.Add(this.textOverflowFrame);
            this.panel_Camera.Controls.Add(this.buttonApplyExposure);
            this.panel_Camera.Controls.Add(this.buttonApplyCamera);
            this.panel_Camera.Controls.Add(this.label_Light_Title);
            this.panel_Camera.Controls.Add(this.label_Exposure);
            this.panel_Camera.Controls.Add(this.textBox_Exposure);
            this.panel_Camera.Controls.Add(this.button_SaveImage);
            this.panel_Camera.Controls.Add(this.label_Camera_Title);
            this.panel_Camera.Controls.Add(this.button_LoadImage);
            this.panel_Camera.Controls.Add(this.comboBox_Camera);
            this.panel_Camera.Controls.Add(this.checkedListBox_Light);
            this.panel_Camera.Location = new System.Drawing.Point(650, 102);
            this.panel_Camera.Name = "panel_Camera";
            this.panel_Camera.Size = new System.Drawing.Size(136, 766);
            this.panel_Camera.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DarkSlateGray;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(11, 664);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 23);
            this.label3.TabIndex = 30;
            this.label3.Text = "NG percent(%)";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Visible = false;
            // 
            // textNgPercent
            // 
            this.textNgPercent.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textNgPercent.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textNgPercent.Location = new System.Drawing.Point(11, 689);
            this.textNgPercent.Name = "textNgPercent";
            this.textNgPercent.Size = new System.Drawing.Size(111, 23);
            this.textNgPercent.TabIndex = 29;
            this.textNgPercent.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textNgPercent.Visible = false;
            // 
            // buttonApply
            // 
            this.buttonApply.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonApply.Location = new System.Drawing.Point(9, 718);
            this.buttonApply.Name = "buttonApply";
            this.buttonApply.Size = new System.Drawing.Size(115, 23);
            this.buttonApply.TabIndex = 28;
            this.buttonApply.Text = "Apply";
            this.buttonApply.UseVisualStyleBackColor = true;
            this.buttonApply.Visible = false;
            this.buttonApply.Click += new System.EventHandler(this.buttonApply_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkSlateGray;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 608);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 23);
            this.label1.TabIndex = 27;
            this.label1.Text = "Overflow frame";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Visible = false;
            // 
            // textOverflowFrame
            // 
            this.textOverflowFrame.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textOverflowFrame.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textOverflowFrame.Location = new System.Drawing.Point(12, 633);
            this.textOverflowFrame.Name = "textOverflowFrame";
            this.textOverflowFrame.Size = new System.Drawing.Size(111, 23);
            this.textOverflowFrame.TabIndex = 26;
            this.textOverflowFrame.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textOverflowFrame.Visible = false;
            // 
            // buttonApplyExposure
            // 
            this.buttonApplyExposure.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonApplyExposure.Location = new System.Drawing.Point(10, 211);
            this.buttonApplyExposure.Name = "buttonApplyExposure";
            this.buttonApplyExposure.Size = new System.Drawing.Size(115, 23);
            this.buttonApplyExposure.TabIndex = 20;
            this.buttonApplyExposure.Text = "Apply";
            this.buttonApplyExposure.UseVisualStyleBackColor = true;
            this.buttonApplyExposure.Click += new System.EventHandler(this.buttonApplyExposure_Click);
            // 
            // buttonApplyCamera
            // 
            this.buttonApplyCamera.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonApplyCamera.Location = new System.Drawing.Point(10, 107);
            this.buttonApplyCamera.Name = "buttonApplyCamera";
            this.buttonApplyCamera.Size = new System.Drawing.Size(115, 23);
            this.buttonApplyCamera.TabIndex = 19;
            this.buttonApplyCamera.Text = "Apply";
            this.buttonApplyCamera.UseVisualStyleBackColor = true;
            this.buttonApplyCamera.Click += new System.EventHandler(this.buttonApplyCamera_Click);
            // 
            // label_Light_Title
            // 
            this.label_Light_Title.BackColor = System.Drawing.Color.DarkSlateGray;
            this.label_Light_Title.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Light_Title.ForeColor = System.Drawing.Color.White;
            this.label_Light_Title.Location = new System.Drawing.Point(12, 270);
            this.label_Light_Title.Name = "label_Light_Title";
            this.label_Light_Title.Size = new System.Drawing.Size(111, 22);
            this.label_Light_Title.TabIndex = 13;
            this.label_Light_Title.Text = "Light";
            this.label_Light_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_Light_Title.Visible = false;
            // 
            // label_Exposure
            // 
            this.label_Exposure.BackColor = System.Drawing.Color.DarkSlateGray;
            this.label_Exposure.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Exposure.ForeColor = System.Drawing.Color.White;
            this.label_Exposure.Location = new System.Drawing.Point(12, 162);
            this.label_Exposure.Name = "label_Exposure";
            this.label_Exposure.Size = new System.Drawing.Size(111, 23);
            this.label_Exposure.TabIndex = 11;
            this.label_Exposure.Text = "Exposure";
            this.label_Exposure.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox_Exposure
            // 
            this.textBox_Exposure.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textBox_Exposure.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Exposure.Location = new System.Drawing.Point(12, 187);
            this.textBox_Exposure.Name = "textBox_Exposure";
            this.textBox_Exposure.Size = new System.Drawing.Size(111, 23);
            this.textBox_Exposure.TabIndex = 4;
            this.textBox_Exposure.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textBox_Exposure.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_Exposure_KeyPress);
            // 
            // button_SaveImage
            // 
            this.button_SaveImage.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_SaveImage.Location = new System.Drawing.Point(12, 507);
            this.button_SaveImage.Name = "button_SaveImage";
            this.button_SaveImage.Size = new System.Drawing.Size(111, 38);
            this.button_SaveImage.TabIndex = 18;
            this.button_SaveImage.Text = "Save Master Image";
            this.button_SaveImage.UseVisualStyleBackColor = true;
            this.button_SaveImage.Click += new System.EventHandler(this.button_SaveImage_Click);
            // 
            // label_Camera_Title
            // 
            this.label_Camera_Title.BackColor = System.Drawing.Color.DarkSlateGray;
            this.label_Camera_Title.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Camera_Title.ForeColor = System.Drawing.Color.White;
            this.label_Camera_Title.Location = new System.Drawing.Point(12, 57);
            this.label_Camera_Title.Name = "label_Camera_Title";
            this.label_Camera_Title.Size = new System.Drawing.Size(111, 23);
            this.label_Camera_Title.TabIndex = 9;
            this.label_Camera_Title.Text = "Camera #";
            this.label_Camera_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button_LoadImage
            // 
            this.button_LoadImage.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_LoadImage.Location = new System.Drawing.Point(13, 436);
            this.button_LoadImage.Name = "button_LoadImage";
            this.button_LoadImage.Size = new System.Drawing.Size(111, 38);
            this.button_LoadImage.TabIndex = 17;
            this.button_LoadImage.Text = "Load Master Image";
            this.button_LoadImage.UseVisualStyleBackColor = true;
            this.button_LoadImage.Click += new System.EventHandler(this.button_LoadImage_Click);
            // 
            // comboBox_Camera
            // 
            this.comboBox_Camera.BackColor = System.Drawing.Color.WhiteSmoke;
            this.comboBox_Camera.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_Camera.ForeColor = System.Drawing.Color.Black;
            this.comboBox_Camera.FormattingEnabled = true;
            this.comboBox_Camera.Location = new System.Drawing.Point(12, 82);
            this.comboBox_Camera.Name = "comboBox_Camera";
            this.comboBox_Camera.Size = new System.Drawing.Size(111, 24);
            this.comboBox_Camera.TabIndex = 3;
            this.comboBox_Camera.SelectedIndexChanged += new System.EventHandler(this.comboBox_Camera_SelectedIndexChanged);
            // 
            // checkedListBox_Light
            // 
            this.checkedListBox_Light.BackColor = System.Drawing.Color.DimGray;
            this.checkedListBox_Light.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkedListBox_Light.ForeColor = System.Drawing.Color.White;
            this.checkedListBox_Light.FormattingEnabled = true;
            this.checkedListBox_Light.Location = new System.Drawing.Point(12, 294);
            this.checkedListBox_Light.Name = "checkedListBox_Light";
            this.checkedListBox_Light.Size = new System.Drawing.Size(111, 100);
            this.checkedListBox_Light.TabIndex = 5;
            this.checkedListBox_Light.Visible = false;
            this.checkedListBox_Light.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.checkedListBox_Light_ItemCheck);
            // 
            // pictureBox_Tool
            // 
            this.pictureBox_Tool.BackColor = System.Drawing.Color.Silver;
            this.pictureBox_Tool.Location = new System.Drawing.Point(790, 518);
            this.pictureBox_Tool.Name = "pictureBox_Tool";
            this.pictureBox_Tool.Size = new System.Drawing.Size(600, 350);
            this.pictureBox_Tool.TabIndex = 8;
            this.pictureBox_Tool.TabStop = false;
            // 
            // panel_Inspection
            // 
            this.panel_Inspection.BackColor = System.Drawing.Color.Silver;
            this.panel_Inspection.Controls.Add(this.button_InspectionGoDown);
            this.panel_Inspection.Controls.Add(this.label_Inspection_Code);
            this.panel_Inspection.Controls.Add(this.button_InspectionGoUp);
            this.panel_Inspection.Controls.Add(this.label_Inspection_Name);
            this.panel_Inspection.Controls.Add(this.textBox_Inspection_Code);
            this.panel_Inspection.Controls.Add(this.button_Inspection_Delete);
            this.panel_Inspection.Controls.Add(this.textBox_Inspection_Name);
            this.panel_Inspection.Controls.Add(this.button_Inspection_Add);
            this.panel_Inspection.Location = new System.Drawing.Point(94, 445);
            this.panel_Inspection.Name = "panel_Inspection";
            this.panel_Inspection.Size = new System.Drawing.Size(553, 65);
            this.panel_Inspection.TabIndex = 11;
            this.panel_Inspection.TabStop = true;
            // 
            // button_InspectionGoDown
            // 
            this.button_InspectionGoDown.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_InspectionGoDown.Image = ((System.Drawing.Image)(resources.GetObject("button_InspectionGoDown.Image")));
            this.button_InspectionGoDown.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_InspectionGoDown.Location = new System.Drawing.Point(298, 33);
            this.button_InspectionGoDown.Name = "button_InspectionGoDown";
            this.button_InspectionGoDown.Size = new System.Drawing.Size(80, 27);
            this.button_InspectionGoDown.TabIndex = 7;
            this.button_InspectionGoDown.Text = "Down";
            this.button_InspectionGoDown.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_InspectionGoDown.UseVisualStyleBackColor = true;
            this.button_InspectionGoDown.Click += new System.EventHandler(this.button_InspectionGoDown_Click);
            // 
            // label_Inspection_Code
            // 
            this.label_Inspection_Code.BackColor = System.Drawing.Color.DimGray;
            this.label_Inspection_Code.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Inspection_Code.ForeColor = System.Drawing.Color.White;
            this.label_Inspection_Code.Location = new System.Drawing.Point(8, 34);
            this.label_Inspection_Code.Name = "label_Inspection_Code";
            this.label_Inspection_Code.Size = new System.Drawing.Size(65, 23);
            this.label_Inspection_Code.TabIndex = 5;
            this.label_Inspection_Code.Text = "Code";
            this.label_Inspection_Code.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button_InspectionGoUp
            // 
            this.button_InspectionGoUp.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_InspectionGoUp.Image = ((System.Drawing.Image)(resources.GetObject("button_InspectionGoUp.Image")));
            this.button_InspectionGoUp.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_InspectionGoUp.Location = new System.Drawing.Point(298, 7);
            this.button_InspectionGoUp.Name = "button_InspectionGoUp";
            this.button_InspectionGoUp.Size = new System.Drawing.Size(80, 27);
            this.button_InspectionGoUp.TabIndex = 6;
            this.button_InspectionGoUp.Text = "UP";
            this.button_InspectionGoUp.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_InspectionGoUp.UseVisualStyleBackColor = true;
            this.button_InspectionGoUp.Click += new System.EventHandler(this.button_InspectionGoUp_Click);
            // 
            // label_Inspection_Name
            // 
            this.label_Inspection_Name.BackColor = System.Drawing.Color.DimGray;
            this.label_Inspection_Name.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Inspection_Name.ForeColor = System.Drawing.Color.White;
            this.label_Inspection_Name.Location = new System.Drawing.Point(8, 10);
            this.label_Inspection_Name.Name = "label_Inspection_Name";
            this.label_Inspection_Name.Size = new System.Drawing.Size(65, 23);
            this.label_Inspection_Name.TabIndex = 4;
            this.label_Inspection_Name.Text = "Name";
            this.label_Inspection_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox_Inspection_Code
            // 
            this.textBox_Inspection_Code.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Inspection_Code.Location = new System.Drawing.Point(75, 34);
            this.textBox_Inspection_Code.Name = "textBox_Inspection_Code";
            this.textBox_Inspection_Code.Size = new System.Drawing.Size(206, 21);
            this.textBox_Inspection_Code.TabIndex = 3;
            this.textBox_Inspection_Code.Text = "I_Code";
            this.textBox_Inspection_Code.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_Inspection_Code_KeyPress);
            // 
            // button_Inspection_Delete
            // 
            this.button_Inspection_Delete.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Inspection_Delete.Image = ((System.Drawing.Image)(resources.GetObject("button_Inspection_Delete.Image")));
            this.button_Inspection_Delete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_Inspection_Delete.Location = new System.Drawing.Point(459, 7);
            this.button_Inspection_Delete.Name = "button_Inspection_Delete";
            this.button_Inspection_Delete.Size = new System.Drawing.Size(74, 53);
            this.button_Inspection_Delete.TabIndex = 1;
            this.button_Inspection_Delete.Text = "DEL";
            this.button_Inspection_Delete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_Inspection_Delete.UseVisualStyleBackColor = true;
            this.button_Inspection_Delete.Click += new System.EventHandler(this.button_Inspection_Delete_Click);
            // 
            // textBox_Inspection_Name
            // 
            this.textBox_Inspection_Name.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Inspection_Name.Location = new System.Drawing.Point(75, 10);
            this.textBox_Inspection_Name.Name = "textBox_Inspection_Name";
            this.textBox_Inspection_Name.Size = new System.Drawing.Size(206, 21);
            this.textBox_Inspection_Name.TabIndex = 2;
            this.textBox_Inspection_Name.Text = "I_Name";
            // 
            // button_Inspection_Add
            // 
            this.button_Inspection_Add.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Inspection_Add.Image = ((System.Drawing.Image)(resources.GetObject("button_Inspection_Add.Image")));
            this.button_Inspection_Add.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_Inspection_Add.Location = new System.Drawing.Point(384, 7);
            this.button_Inspection_Add.Name = "button_Inspection_Add";
            this.button_Inspection_Add.Size = new System.Drawing.Size(74, 53);
            this.button_Inspection_Add.TabIndex = 0;
            this.button_Inspection_Add.Text = "ADD";
            this.button_Inspection_Add.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_Inspection_Add.UseVisualStyleBackColor = true;
            this.button_Inspection_Add.Click += new System.EventHandler(this.button_Inspection_Add_Click);
            // 
            // panel_Tool
            // 
            this.panel_Tool.BackColor = System.Drawing.Color.Silver;
            this.panel_Tool.Controls.Add(this.button_ToolGoDown);
            this.panel_Tool.Controls.Add(this.button_ToolGoUp);
            this.panel_Tool.Controls.Add(this.button_Tool_Delete);
            this.panel_Tool.Controls.Add(this.button_Tool_Add);
            this.panel_Tool.Controls.Add(this.textBox_Tool_Name);
            this.panel_Tool.Controls.Add(this.comboBox_Tool_Type);
            this.panel_Tool.Controls.Add(this.label_Tool_Name);
            this.panel_Tool.Controls.Add(this.label_Tool_Type);
            this.panel_Tool.Location = new System.Drawing.Point(94, 802);
            this.panel_Tool.Name = "panel_Tool";
            this.panel_Tool.Size = new System.Drawing.Size(553, 66);
            this.panel_Tool.TabIndex = 12;
            this.panel_Tool.TabStop = true;
            // 
            // button_ToolGoDown
            // 
            this.button_ToolGoDown.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_ToolGoDown.Image = ((System.Drawing.Image)(resources.GetObject("button_ToolGoDown.Image")));
            this.button_ToolGoDown.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_ToolGoDown.Location = new System.Drawing.Point(298, 33);
            this.button_ToolGoDown.Name = "button_ToolGoDown";
            this.button_ToolGoDown.Size = new System.Drawing.Size(80, 27);
            this.button_ToolGoDown.TabIndex = 12;
            this.button_ToolGoDown.Text = "Down";
            this.button_ToolGoDown.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_ToolGoDown.UseVisualStyleBackColor = true;
            this.button_ToolGoDown.Click += new System.EventHandler(this.button_ToolGoDown_Click);
            // 
            // button_ToolGoUp
            // 
            this.button_ToolGoUp.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_ToolGoUp.Image = ((System.Drawing.Image)(resources.GetObject("button_ToolGoUp.Image")));
            this.button_ToolGoUp.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_ToolGoUp.Location = new System.Drawing.Point(298, 7);
            this.button_ToolGoUp.Name = "button_ToolGoUp";
            this.button_ToolGoUp.Size = new System.Drawing.Size(80, 27);
            this.button_ToolGoUp.TabIndex = 11;
            this.button_ToolGoUp.Text = "UP";
            this.button_ToolGoUp.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_ToolGoUp.UseVisualStyleBackColor = true;
            this.button_ToolGoUp.Click += new System.EventHandler(this.button_ToolGoUp_Click);
            // 
            // button_Tool_Delete
            // 
            this.button_Tool_Delete.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Tool_Delete.Image = ((System.Drawing.Image)(resources.GetObject("button_Tool_Delete.Image")));
            this.button_Tool_Delete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_Tool_Delete.Location = new System.Drawing.Point(459, 7);
            this.button_Tool_Delete.Name = "button_Tool_Delete";
            this.button_Tool_Delete.Size = new System.Drawing.Size(74, 53);
            this.button_Tool_Delete.TabIndex = 10;
            this.button_Tool_Delete.Text = "DEL";
            this.button_Tool_Delete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_Tool_Delete.UseVisualStyleBackColor = true;
            this.button_Tool_Delete.Click += new System.EventHandler(this.button_Tool_Delete_Click);
            // 
            // button_Tool_Add
            // 
            this.button_Tool_Add.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Tool_Add.Image = ((System.Drawing.Image)(resources.GetObject("button_Tool_Add.Image")));
            this.button_Tool_Add.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button_Tool_Add.Location = new System.Drawing.Point(384, 7);
            this.button_Tool_Add.Name = "button_Tool_Add";
            this.button_Tool_Add.Size = new System.Drawing.Size(74, 53);
            this.button_Tool_Add.TabIndex = 9;
            this.button_Tool_Add.Text = "ADD";
            this.button_Tool_Add.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button_Tool_Add.UseVisualStyleBackColor = true;
            this.button_Tool_Add.Click += new System.EventHandler(this.button_Tool_Add_Click);
            // 
            // textBox_Tool_Name
            // 
            this.textBox_Tool_Name.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Tool_Name.Location = new System.Drawing.Point(74, 34);
            this.textBox_Tool_Name.Name = "textBox_Tool_Name";
            this.textBox_Tool_Name.Size = new System.Drawing.Size(220, 21);
            this.textBox_Tool_Name.TabIndex = 8;
            this.textBox_Tool_Name.Text = "T_Name";
            // 
            // comboBox_Tool_Type
            // 
            this.comboBox_Tool_Type.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_Tool_Type.FormattingEnabled = true;
            this.comboBox_Tool_Type.Location = new System.Drawing.Point(74, 9);
            this.comboBox_Tool_Type.Name = "comboBox_Tool_Type";
            this.comboBox_Tool_Type.Size = new System.Drawing.Size(220, 21);
            this.comboBox_Tool_Type.TabIndex = 7;
            // 
            // label_Tool_Name
            // 
            this.label_Tool_Name.BackColor = System.Drawing.Color.DimGray;
            this.label_Tool_Name.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Tool_Name.ForeColor = System.Drawing.Color.White;
            this.label_Tool_Name.Location = new System.Drawing.Point(8, 34);
            this.label_Tool_Name.Name = "label_Tool_Name";
            this.label_Tool_Name.Size = new System.Drawing.Size(65, 23);
            this.label_Tool_Name.TabIndex = 6;
            this.label_Tool_Name.Text = "Name";
            this.label_Tool_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Tool_Type
            // 
            this.label_Tool_Type.BackColor = System.Drawing.Color.DimGray;
            this.label_Tool_Type.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Tool_Type.ForeColor = System.Drawing.Color.White;
            this.label_Tool_Type.Location = new System.Drawing.Point(8, 10);
            this.label_Tool_Type.Name = "label_Tool_Type";
            this.label_Tool_Type.Size = new System.Drawing.Size(65, 23);
            this.label_Tool_Type.TabIndex = 5;
            this.label_Tool_Type.Text = "Type";
            this.label_Tool_Type.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel_Model
            // 
            this.panel_Model.BackColor = System.Drawing.Color.White;
            this.panel_Model.Controls.Add(this.label_ModelCode_Title);
            this.panel_Model.Controls.Add(this.label_ModelName_Title);
            this.panel_Model.Controls.Add(this.label_Model_Code);
            this.panel_Model.Controls.Add(this.button_Model);
            this.panel_Model.Controls.Add(this.label_Model_Name);
            this.panel_Model.Location = new System.Drawing.Point(0, 59);
            this.panel_Model.Name = "panel_Model";
            this.panel_Model.Size = new System.Drawing.Size(786, 40);
            this.panel_Model.TabIndex = 13;
            // 
            // label_ModelCode_Title
            // 
            this.label_ModelCode_Title.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label_ModelCode_Title.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ModelCode_Title.ForeColor = System.Drawing.Color.White;
            this.label_ModelCode_Title.Location = new System.Drawing.Point(308, 4);
            this.label_ModelCode_Title.Name = "label_ModelCode_Title";
            this.label_ModelCode_Title.Size = new System.Drawing.Size(107, 31);
            this.label_ModelCode_Title.TabIndex = 4;
            this.label_ModelCode_Title.Text = "Model Code";
            this.label_ModelCode_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_ModelName_Title
            // 
            this.label_ModelName_Title.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label_ModelName_Title.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ModelName_Title.ForeColor = System.Drawing.Color.White;
            this.label_ModelName_Title.Location = new System.Drawing.Point(6, 4);
            this.label_ModelName_Title.Name = "label_ModelName_Title";
            this.label_ModelName_Title.Size = new System.Drawing.Size(107, 31);
            this.label_ModelName_Title.TabIndex = 3;
            this.label_ModelName_Title.Text = "Model Name";
            this.label_ModelName_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Model_Code
            // 
            this.label_Model_Code.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.label_Model_Code.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Model_Code.ForeColor = System.Drawing.Color.White;
            this.label_Model_Code.Location = new System.Drawing.Point(415, 4);
            this.label_Model_Code.Name = "label_Model_Code";
            this.label_Model_Code.Size = new System.Drawing.Size(185, 31);
            this.label_Model_Code.TabIndex = 2;
            this.label_Model_Code.Text = "Model Code";
            this.label_Model_Code.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button_Model
            // 
            this.button_Model.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Model.Image = ((System.Drawing.Image)(resources.GetObject("button_Model.Image")));
            this.button_Model.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_Model.Location = new System.Drawing.Point(604, 3);
            this.button_Model.Name = "button_Model";
            this.button_Model.Size = new System.Drawing.Size(177, 34);
            this.button_Model.TabIndex = 0;
            this.button_Model.Text = "Load Model...";
            this.button_Model.UseVisualStyleBackColor = true;
            this.button_Model.Click += new System.EventHandler(this.button_Model_Click);
            // 
            // label_Model_Name
            // 
            this.label_Model_Name.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.label_Model_Name.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Model_Name.ForeColor = System.Drawing.Color.White;
            this.label_Model_Name.Location = new System.Drawing.Point(113, 4);
            this.label_Model_Name.Name = "label_Model_Name";
            this.label_Model_Name.Size = new System.Drawing.Size(185, 31);
            this.label_Model_Name.TabIndex = 1;
            this.label_Model_Name.Text = "Model Name";
            this.label_Model_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_FormTitle
            // 
            this.label_FormTitle.AutoSize = true;
            this.label_FormTitle.BackColor = System.Drawing.Color.Transparent;
            this.label_FormTitle.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_FormTitle.ForeColor = System.Drawing.Color.Goldenrod;
            this.label_FormTitle.Location = new System.Drawing.Point(2, 12);
            this.label_FormTitle.Name = "label_FormTitle";
            this.label_FormTitle.Size = new System.Drawing.Size(214, 29);
            this.label_FormTitle.TabIndex = 14;
            this.label_FormTitle.Text = "Inspection setup";
            this.label_FormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // listView_InspectionList
            // 
            this.listView_InspectionList.BackColor = System.Drawing.Color.White;
            this.listView_InspectionList.CheckBoxes = true;
            this.listView_InspectionList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_InspectionUsed,
            this.col_InspectionNumber,
            this.col_InspectionName,
            this.col_InspectionCode,
            this.col_InspectionDescription});
            this.listView_InspectionList.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView_InspectionList.GridLines = true;
            this.listView_InspectionList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listView_InspectionList.HideSelection = false;
            this.listView_InspectionList.Location = new System.Drawing.Point(94, 130);
            this.listView_InspectionList.Name = "listView_InspectionList";
            this.listView_InspectionList.Size = new System.Drawing.Size(553, 313);
            this.listView_InspectionList.TabIndex = 2;
            this.listView_InspectionList.UseCompatibleStateImageBehavior = false;
            this.listView_InspectionList.View = System.Windows.Forms.View.Details;
            this.listView_InspectionList.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.listView_InspectionList_ItemChecked);
            this.listView_InspectionList.Click += new System.EventHandler(this.listView_InspectionList_Click);
            // 
            // col_InspectionUsed
            // 
            this.col_InspectionUsed.Text = "Use";
            this.col_InspectionUsed.Width = 35;
            // 
            // col_InspectionNumber
            // 
            this.col_InspectionNumber.Text = "Index";
            this.col_InspectionNumber.Width = 45;
            // 
            // col_InspectionName
            // 
            this.col_InspectionName.Text = "Inspection Name";
            this.col_InspectionName.Width = 200;
            // 
            // col_InspectionCode
            // 
            this.col_InspectionCode.Text = "Inspection Code";
            this.col_InspectionCode.Width = 120;
            // 
            // col_InspectionDescription
            // 
            this.col_InspectionDescription.Text = "Remark";
            this.col_InspectionDescription.Width = 150;
            // 
            // listView_ToolList
            // 
            this.listView_ToolList.BackColor = System.Drawing.Color.White;
            this.listView_ToolList.CheckBoxes = true;
            this.listView_ToolList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_ToolUsed,
            this.col_ToolIndex,
            this.col_ToolType,
            this.col_ToolName,
            this.col_ToolDescription});
            this.listView_ToolList.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView_ToolList.GridLines = true;
            this.listView_ToolList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listView_ToolList.HideSelection = false;
            this.listView_ToolList.Location = new System.Drawing.Point(94, 540);
            this.listView_ToolList.Name = "listView_ToolList";
            this.listView_ToolList.Size = new System.Drawing.Size(553, 261);
            this.listView_ToolList.TabIndex = 8;
            this.listView_ToolList.UseCompatibleStateImageBehavior = false;
            this.listView_ToolList.View = System.Windows.Forms.View.Details;
            this.listView_ToolList.SelectedIndexChanged += new System.EventHandler(this.listView_ToolList_SelectedIndexChanged);
            // 
            // col_ToolUsed
            // 
            this.col_ToolUsed.Text = "Use";
            this.col_ToolUsed.Width = 35;
            // 
            // col_ToolIndex
            // 
            this.col_ToolIndex.Text = "Index";
            this.col_ToolIndex.Width = 45;
            // 
            // col_ToolType
            // 
            this.col_ToolType.Text = "Tool Type";
            this.col_ToolType.Width = 200;
            // 
            // col_ToolName
            // 
            this.col_ToolName.Text = "Tool Name";
            this.col_ToolName.Width = 120;
            // 
            // col_ToolDescription
            // 
            this.col_ToolDescription.Text = "Remark";
            this.col_ToolDescription.Width = 150;
            // 
            // label_Inspection_Title
            // 
            this.label_Inspection_Title.BackColor = System.Drawing.Color.OliveDrab;
            this.label_Inspection_Title.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Inspection_Title.ForeColor = System.Drawing.Color.White;
            this.label_Inspection_Title.Location = new System.Drawing.Point(93, 102);
            this.label_Inspection_Title.Name = "label_Inspection_Title";
            this.label_Inspection_Title.Size = new System.Drawing.Size(554, 26);
            this.label_Inspection_Title.TabIndex = 19;
            this.label_Inspection_Title.Text = "  Inspection List";
            this.label_Inspection_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_Tool_Title
            // 
            this.label_Tool_Title.BackColor = System.Drawing.Color.OliveDrab;
            this.label_Tool_Title.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Tool_Title.ForeColor = System.Drawing.Color.White;
            this.label_Tool_Title.Location = new System.Drawing.Point(94, 513);
            this.label_Tool_Title.Name = "label_Tool_Title";
            this.label_Tool_Title.Size = new System.Drawing.Size(553, 26);
            this.label_Tool_Title.TabIndex = 20;
            this.label_Tool_Title.Text = " Tool List";
            this.label_Tool_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel_CogDisplay
            // 
            this.panel_CogDisplay.AllowDrop = true;
            this.panel_CogDisplay.Controls.Add(this.checkBox_3D);
            this.panel_CogDisplay.Controls.Add(this.cogDisplay_Setup);
            this.panel_CogDisplay.Controls.Add(this.cogDisplayToolbarV21);
            this.panel_CogDisplay.Controls.Add(this.cogDisplayStatusBarV21);
            this.panel_CogDisplay.Location = new System.Drawing.Point(790, 59);
            this.panel_CogDisplay.Name = "panel_CogDisplay";
            this.panel_CogDisplay.Size = new System.Drawing.Size(600, 455);
            this.panel_CogDisplay.TabIndex = 21;
            this.panel_CogDisplay.DragDrop += new System.Windows.Forms.DragEventHandler(this.panel_CogDisplay_DragDrop);
            this.panel_CogDisplay.DragEnter += new System.Windows.Forms.DragEventHandler(this.panel_CogDisplay_DragEnter);
            // 
            // checkBox_3D
            // 
            this.checkBox_3D.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.checkBox_3D.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox_3D.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.checkBox_3D.Location = new System.Drawing.Point(3, 432);
            this.checkBox_3D.Name = "checkBox_3D";
            this.checkBox_3D.Size = new System.Drawing.Size(53, 20);
            this.checkBox_3D.TabIndex = 7;
            this.checkBox_3D.Text = "3D";
            this.checkBox_3D.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox_3D.UseVisualStyleBackColor = false;
            this.checkBox_3D.CheckedChanged += new System.EventHandler(this.checkBox_3D_CheckedChanged);
            // 
            // cogDisplay_Setup
            // 
            this.cogDisplay_Setup.ColorMapLowerClipColor = System.Drawing.Color.Black;
            this.cogDisplay_Setup.ColorMapLowerRoiLimit = 0D;
            this.cogDisplay_Setup.ColorMapPredefined = Cognex.VisionPro.Display.CogDisplayColorMapPredefinedConstants.None;
            this.cogDisplay_Setup.ColorMapUpperClipColor = System.Drawing.Color.Black;
            this.cogDisplay_Setup.ColorMapUpperRoiLimit = 1D;
            this.cogDisplay_Setup.DoubleTapZoomCycleLength = 2;
            this.cogDisplay_Setup.DoubleTapZoomSensitivity = 2.5D;
            this.cogDisplay_Setup.Location = new System.Drawing.Point(3, 4);
            this.cogDisplay_Setup.MouseWheelMode = Cognex.VisionPro.Display.CogDisplayMouseWheelModeConstants.Zoom1;
            this.cogDisplay_Setup.MouseWheelSensitivity = 1D;
            this.cogDisplay_Setup.Name = "cogDisplay_Setup";
            this.cogDisplay_Setup.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("cogDisplay_Setup.OcxState")));
            this.cogDisplay_Setup.Size = new System.Drawing.Size(597, 422);
            this.cogDisplay_Setup.TabIndex = 3;
            this.cogDisplay_Setup.DoubleClick += new System.EventHandler(this.cogDisplay_Setup_DoubleClick);
            // 
            // toolStrip_MainToolBar
            // 
            this.toolStrip_MainToolBar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.toolStrip_MainToolBar.AutoSize = false;
            this.toolStrip_MainToolBar.BackColor = System.Drawing.Color.White;
            this.toolStrip_MainToolBar.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStrip_MainToolBar.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStrip_MainToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip_MainToolBar.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip_MainToolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tSB_ManualRun,
            this.toolStripSeparator3,
            this.tSB_Live,
            this.toolStripSeparator1,
            this.tsB_LiveStop,
            this.toolStripSeparator4,
            this.tSB_Grab,
            this.toolStripSeparator5});
            this.toolStrip_MainToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow;
            this.toolStrip_MainToolBar.Location = new System.Drawing.Point(2, 102);
            this.toolStrip_MainToolBar.Name = "toolStrip_MainToolBar";
            this.toolStrip_MainToolBar.Size = new System.Drawing.Size(89, 766);
            this.toolStrip_MainToolBar.TabIndex = 22;
            // 
            // tSB_ManualRun
            // 
            this.tSB_ManualRun.AutoSize = false;
            this.tSB_ManualRun.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tSB_ManualRun.Image = global::FAVIS.Properties.Resources.Start;
            this.tSB_ManualRun.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tSB_ManualRun.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSB_ManualRun.Name = "tSB_ManualRun";
            this.tSB_ManualRun.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tSB_ManualRun.Size = new System.Drawing.Size(60, 50);
            this.tSB_ManualRun.Text = "Run";
            this.tSB_ManualRun.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tSB_ManualRun.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
            this.tSB_ManualRun.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.tSB_ManualRun.ToolTipText = "Auto Run";
            this.tSB_ManualRun.Click += new System.EventHandler(this.tSB_ManualRun_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(87, 6);
            // 
            // tSB_Live
            // 
            this.tSB_Live.AutoSize = false;
            this.tSB_Live.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tSB_Live.Image = global::FAVIS.Properties.Resources.Live;
            this.tSB_Live.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tSB_Live.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSB_Live.Name = "tSB_Live";
            this.tSB_Live.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tSB_Live.Size = new System.Drawing.Size(60, 50);
            this.tSB_Live.Text = "Live";
            this.tSB_Live.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tSB_Live.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
            this.tSB_Live.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.tSB_Live.Click += new System.EventHandler(this.tSB_Live_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(87, 6);
            // 
            // tsB_LiveStop
            // 
            this.tsB_LiveStop.AutoSize = false;
            this.tsB_LiveStop.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsB_LiveStop.Image = global::FAVIS.Properties.Resources.Live_Stop;
            this.tsB_LiveStop.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsB_LiveStop.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsB_LiveStop.Name = "tsB_LiveStop";
            this.tsB_LiveStop.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tsB_LiveStop.Size = new System.Drawing.Size(60, 50);
            this.tsB_LiveStop.Text = "LiveStop";
            this.tsB_LiveStop.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsB_LiveStop.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
            this.tsB_LiveStop.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.tsB_LiveStop.Click += new System.EventHandler(this.tsB_LiveStop_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(87, 6);
            // 
            // tSB_Grab
            // 
            this.tSB_Grab.AutoSize = false;
            this.tSB_Grab.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tSB_Grab.Image = global::FAVIS.Properties.Resources.Camera;
            this.tSB_Grab.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tSB_Grab.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSB_Grab.Name = "tSB_Grab";
            this.tSB_Grab.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tSB_Grab.Size = new System.Drawing.Size(60, 50);
            this.tSB_Grab.Text = "Grab";
            this.tSB_Grab.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tSB_Grab.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
            this.tSB_Grab.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.tSB_Grab.ToolTipText = "I/O Test";
            this.tSB_Grab.Click += new System.EventHandler(this.tSB_Grab_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(87, 6);
            // 
            // lstbox_SelectPath
            // 
            this.lstbox_SelectPath.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.filename});
            this.lstbox_SelectPath.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            listViewGroup1.Header = "OK";
            listViewGroup1.Name = "ListGruop_OK";
            listViewGroup2.Header = "NG";
            listViewGroup2.Name = "ListGruop_NG";
            this.lstbox_SelectPath.Groups.AddRange(new System.Windows.Forms.ListViewGroup[] {
            listViewGroup1,
            listViewGroup2});
            this.lstbox_SelectPath.HideSelection = false;
            listViewItem1.Group = listViewGroup1;
            listViewItem2.Group = listViewGroup2;
            this.lstbox_SelectPath.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2});
            this.lstbox_SelectPath.Location = new System.Drawing.Point(1396, 289);
            this.lstbox_SelectPath.MultiSelect = false;
            this.lstbox_SelectPath.Name = "lstbox_SelectPath";
            this.lstbox_SelectPath.Size = new System.Drawing.Size(338, 525);
            this.lstbox_SelectPath.TabIndex = 67;
            this.lstbox_SelectPath.UseCompatibleStateImageBehavior = false;
            this.lstbox_SelectPath.View = System.Windows.Forms.View.Details;
            this.lstbox_SelectPath.SelectedIndexChanged += new System.EventHandler(this.lstbox_SelectPath_SelectedIndexChanged);
            // 
            // filename
            // 
            this.filename.Text = "file name";
            this.filename.Width = 600;
            // 
            // button_RefreshTree
            // 
            this.button_RefreshTree.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_RefreshTree.Location = new System.Drawing.Point(1634, 66);
            this.button_RefreshTree.Name = "button_RefreshTree";
            this.button_RefreshTree.Size = new System.Drawing.Size(95, 28);
            this.button_RefreshTree.TabIndex = 71;
            this.button_RefreshTree.Text = "Refresh";
            this.button_RefreshTree.UseVisualStyleBackColor = true;
            this.button_RefreshTree.Click += new System.EventHandler(this.button_RefreshTree_Click);
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(1396, 63);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(338, 224);
            this.treeView1.TabIndex = 72;
            this.treeView1.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.treeView1_BeforeExpand);
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            // 
            // checkBox_OnlyNg
            // 
            this.checkBox_OnlyNg.AutoSize = true;
            this.checkBox_OnlyNg.Location = new System.Drawing.Point(1585, 296);
            this.checkBox_OnlyNg.Name = "checkBox_OnlyNg";
            this.checkBox_OnlyNg.Size = new System.Drawing.Size(42, 16);
            this.checkBox_OnlyNg.TabIndex = 82;
            this.checkBox_OnlyNg.Text = "NG";
            this.checkBox_OnlyNg.UseVisualStyleBackColor = true;
            this.checkBox_OnlyNg.CheckedChanged += new System.EventHandler(this.checkBox_OnlyNg_CheckedChanged);
            // 
            // comboBox_LastHour
            // 
            this.comboBox_LastHour.FormattingEnabled = true;
            this.comboBox_LastHour.Location = new System.Drawing.Point(1494, 293);
            this.comboBox_LastHour.Name = "comboBox_LastHour";
            this.comboBox_LastHour.Size = new System.Drawing.Size(38, 20);
            this.comboBox_LastHour.TabIndex = 81;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(1538, 297);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(31, 12);
            this.label13.TabIndex = 80;
            this.label13.Text = "Hour";
            // 
            // labelDate
            // 
            this.labelDate.BackColor = System.Drawing.Color.Transparent;
            this.labelDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelDate.Location = new System.Drawing.Point(1399, 295);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(97, 14);
            this.labelDate.TabIndex = 79;
            this.labelDate.Text = "[--------]";
            this.labelDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonToday
            // 
            this.buttonToday.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonToday.Location = new System.Drawing.Point(1634, 293);
            this.buttonToday.Name = "buttonToday";
            this.buttonToday.Size = new System.Drawing.Size(97, 21);
            this.buttonToday.TabIndex = 77;
            this.buttonToday.Text = "Refresh";
            this.buttonToday.UseVisualStyleBackColor = true;
            this.buttonToday.Click += new System.EventHandler(this.buttonToday_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(53, 10);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(82, 18);
            this.label14.TabIndex = 0;
            this.label14.Text = "Loading...";
            // 
            // panel_FileLoading
            // 
            this.panel_FileLoading.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_FileLoading.Controls.Add(this.label14);
            this.panel_FileLoading.Location = new System.Drawing.Point(1453, 451);
            this.panel_FileLoading.Name = "panel_FileLoading";
            this.panel_FileLoading.Size = new System.Drawing.Size(186, 41);
            this.panel_FileLoading.TabIndex = 78;
            this.panel_FileLoading.Visible = false;
            // 
            // btnAllRun
            // 
            this.btnAllRun.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAllRun.Location = new System.Drawing.Point(1401, 820);
            this.btnAllRun.Name = "btnAllRun";
            this.btnAllRun.Size = new System.Drawing.Size(95, 28);
            this.btnAllRun.TabIndex = 83;
            this.btnAllRun.Text = "Run";
            this.btnAllRun.UseVisualStyleBackColor = true;
            this.btnAllRun.Click += new System.EventHandler(this.btnAllRun_Click);
            // 
            // btnStop
            // 
            this.btnStop.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStop.Location = new System.Drawing.Point(1502, 820);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(95, 28);
            this.btnStop.TabIndex = 84;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // FormSetup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1738, 872);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnAllRun);
            this.Controls.Add(this.checkBox_OnlyNg);
            this.Controls.Add(this.comboBox_LastHour);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.labelDate);
            this.Controls.Add(this.buttonToday);
            this.Controls.Add(this.panel_FileLoading);
            this.Controls.Add(this.button_RefreshTree);
            this.Controls.Add(this.treeView1);
            this.Controls.Add(this.lstbox_SelectPath);
            this.Controls.Add(this.toolStrip_MainToolBar);
            this.Controls.Add(this.panel_CogDisplay);
            this.Controls.Add(this.label_Tool_Title);
            this.Controls.Add(this.label_Inspection_Title);
            this.Controls.Add(this.listView_ToolList);
            this.Controls.Add(this.panel_Camera);
            this.Controls.Add(this.listView_InspectionList);
            this.Controls.Add(this.label_FormTitle);
            this.Controls.Add(this.panel_Model);
            this.Controls.Add(this.panel_Tool);
            this.Controls.Add(this.panel_Inspection);
            this.Controls.Add(this.pictureBox_Tool);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Setup";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormSetup_FormClosing);
            this.Load += new System.EventHandler(this.FormSetup_Load);
            this.panel_Camera.ResumeLayout(false);
            this.panel_Camera.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Tool)).EndInit();
            this.panel_Inspection.ResumeLayout(false);
            this.panel_Inspection.PerformLayout();
            this.panel_Tool.ResumeLayout(false);
            this.panel_Tool.PerformLayout();
            this.panel_Model.ResumeLayout(false);
            this.panel_CogDisplay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cogDisplay_Setup)).EndInit();
            this.toolStrip_MainToolBar.ResumeLayout(false);
            this.toolStrip_MainToolBar.PerformLayout();
            this.panel_FileLoading.ResumeLayout(false);
            this.panel_FileLoading.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion


        private Cognex.VisionPro.CogDisplayStatusBarV2 cogDisplayStatusBarV21;
        private Cognex.VisionPro.CogDisplayToolbarV2 cogDisplayToolbarV21;
        private System.Windows.Forms.Timer timer_Live;
        private System.Windows.Forms.Panel panel_Camera;
        private System.Windows.Forms.PictureBox pictureBox_Tool;
        private System.Windows.Forms.Panel panel_Inspection;
        private System.Windows.Forms.Panel panel_Tool;
        private System.Windows.Forms.Label label_Exposure;
        private System.Windows.Forms.TextBox textBox_Exposure;
        private System.Windows.Forms.Label label_Camera_Title;
        private System.Windows.Forms.ComboBox comboBox_Camera;
        private System.Windows.Forms.CheckedListBox checkedListBox_Light;
        private System.Windows.Forms.Panel panel_Model;
        private System.Windows.Forms.Button button_Model;
        private System.Windows.Forms.Label label_Model_Name;
        private System.Windows.Forms.Label label_FormTitle;
        private System.Windows.Forms.ListView listView_InspectionList;
        private System.Windows.Forms.ListView listView_ToolList;
        private System.Windows.Forms.ColumnHeader col_InspectionUsed;
        private System.Windows.Forms.ColumnHeader col_InspectionName;
        private System.Windows.Forms.ColumnHeader col_InspectionCode;
        private System.Windows.Forms.ColumnHeader col_InspectionDescription;
        private System.Windows.Forms.Label label_Light_Title;
        private System.Windows.Forms.Button button_SaveImage;
        private System.Windows.Forms.Button button_LoadImage;
        private System.Windows.Forms.ColumnHeader col_ToolUsed;
        private System.Windows.Forms.ColumnHeader col_ToolName;
        private System.Windows.Forms.ColumnHeader col_ToolType;
        private System.Windows.Forms.ColumnHeader col_ToolDescription;
        private System.Windows.Forms.ColumnHeader col_InspectionNumber;
        private System.Windows.Forms.Label label_Inspection_Code;
        private System.Windows.Forms.Label label_Inspection_Name;
        private System.Windows.Forms.TextBox textBox_Inspection_Code;
        private System.Windows.Forms.TextBox textBox_Inspection_Name;
        private System.Windows.Forms.Button button_Inspection_Delete;
        private System.Windows.Forms.Button button_Inspection_Add;
        private System.Windows.Forms.Button button_InspectionGoDown;
        private System.Windows.Forms.Button button_InspectionGoUp;
        private System.Windows.Forms.Label label_Model_Code;
        private System.Windows.Forms.Label label_Tool_Name;
        private System.Windows.Forms.Label label_Tool_Type;
        private System.Windows.Forms.Label label_Inspection_Title;
        private System.Windows.Forms.Label label_Tool_Title;
        private System.Windows.Forms.Label label_ModelCode_Title;
        private System.Windows.Forms.Label label_ModelName_Title;
        private System.Windows.Forms.Panel panel_CogDisplay;
        private System.Windows.Forms.Button button_ToolGoDown;
        private System.Windows.Forms.Button button_ToolGoUp;
        private System.Windows.Forms.Button button_Tool_Delete;
        private System.Windows.Forms.Button button_Tool_Add;
        private System.Windows.Forms.TextBox textBox_Tool_Name;
        private System.Windows.Forms.ComboBox comboBox_Tool_Type;
        private System.Windows.Forms.ColumnHeader col_ToolIndex;
        private System.Windows.Forms.ToolStrip toolStrip_MainToolBar;
        private System.Windows.Forms.ToolStripButton tSB_ManualRun;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton tSB_Live;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsB_LiveStop;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton tSB_Grab;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.Button buttonApplyExposure;
        private System.Windows.Forms.Button buttonApplyCamera;
        public Cognex.VisionPro.CogRecordDisplay cogDisplay_Setup;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textNgPercent;
        private System.Windows.Forms.Button buttonApply;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textOverflowFrame;
        private System.Windows.Forms.CheckBox checkBox_3D;
        private System.Windows.Forms.ListView lstbox_SelectPath;
        private System.Windows.Forms.ColumnHeader filename;
        private System.Windows.Forms.Button button_RefreshTree;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.CheckBox checkBox_OnlyNg;
        private System.Windows.Forms.ComboBox comboBox_LastHour;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.Button buttonToday;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel panel_FileLoading;
        private System.Windows.Forms.Button btnAllRun;
        private System.Windows.Forms.Button btnStop;
    }
}