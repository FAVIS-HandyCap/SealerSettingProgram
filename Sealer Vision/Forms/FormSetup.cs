using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading;


using Cognex.VisionPro.PixelMap;
using Cognex.VisionPro.Implementation;
using Cognex.VisionPro;
using Cognex.VisionPro3D;

using System.Windows.Forms;
using System.Runtime.InteropServices;   //win32 api 사용을 위해
using Advantech;
using uEye;
using Cognex.VisionPro.Display;
using System.Reflection;
using System.Threading.Tasks;

namespace FAVIS
{
    public partial class FormSetup : Form
    {

        // win 32 api import and define setparent api
        [DllImport("user32.dll")]
        public extern static int SetParent(IntPtr child, IntPtr parent);

        // 셋업창에서 선택한 각각의 항목의 인덱스 및 문자열을 가진 변수들
        public string m_SelectedModelName;         //모델 이름
        public string m_SelectedModelCode;         //모델 코드

        public int iSelectedInspectionNo_OnSetup;           //인스펙션 번호
        public string strSelectedInspectionName_OnSetup;    //인스펙션 이름
        public string strSelectedInspectionCode_OnSetup;    //인스펙션 코드

        public int iSelectedToolNo_OnSetup;             //툴 번호 (툴 전체 리스트 상의 인덱스번호)
        public string strSelectedToolType_OnSetup;      //툴 타입
        public string iSelectedToolName_OnSetup;        //툴 이름
        public int iSelectedToolEachNo_OnSetup;         //개별툴 번호 (선택된 툴 종류내의 번호, 예를들어 툴타입이 패턴이고 개별툴 번호가 1 이면.. 2번째 패턴)

        // 툴 선택에 따른 설정 창 변경을 위한 세부 폼 정보
        public int gCurrentToolForm;

        //20220506 long ==================================
        enum gForm { EMPTY, PATTERN, BLOB, CALIPER, DISTANCE, CALIBRATION, CROSSSECTION, ID, COLOR_CONVERT, COLOR_HISTOGRAM, SMRAY_HEIGHT, SMRAY_HEIGHT2 };   // 0,1,2 ...

        private FormToolEmpty frmToolEmpty = new FormToolEmpty();
        private FormToolPattern frmToolPattern = new FormToolPattern();
        private FormToolBlob frmToolBlob = new FormToolBlob();
        private FormToolCaliper frmToolCaliper = new FormToolCaliper();
        private FormToolDistance frmToolDistance = new FormToolDistance();
        private FormToolCalibration frmToolCalibration = new FormToolCalibration();
        private FormToolCrossSection frmToolCrossSection = new FormToolCrossSection();
        private FormToolID frmToolID = new FormToolID();
        private FormColorConvert frmToolColorConvert = new FormColorConvert();
        private FormToolColorHistogram frmToolColorHistogram = new FormToolColorHistogram();
        private FormToolSmRayHeight frmToolSmRayHeight = new FormToolSmRayHeight();
        private FormToolSmRayHeight2 frmToolSmRayHeight2 = new FormToolSmRayHeight2(); //20220506 long ==================================
        private FormHoleDistance frmHoleDistance = new FormHoleDistance();


        public CModel m_Model = null;
        public CInspect m_SelectedInspect = null;
        public CTool m_SelectedTool = null;


        public int m_SelectedInspectindex;
        public int m_SelectedToolindex;
        public string m_strUser;
        public bool m_bApplyMask;

        //20221224 Kang edit
        private CLog m_Log = new CLog();
        private DateTime m_SelectedDateTime;

        private ICogImage m_OrigianlImage = null;

        private Cog3DDisplayV2WF cog3DDisplay = new Cog3DDisplayV2WF();
        private Image_3D m_3DImage = new Image_3D();

        private CogImage16Range m_Cog16RangeImage = new CogImage16Range();

        public bool m_bLive = false;

        private TreeNode m_Root;
        private string m_strSelectedTreeview = "";
        private int m_nLastHours = 1;

        public string mstr_DirPath = "";
        public string mstr_FullPath = "";

        private bool m_TestRun = false;

        List<string> LoadDirPath = new List<string>();

        public FormSetup()
        {
            InitializeComponent();

            //FormToolEmpty frmToolFixturePattern = new FormToolEmpty();
            SetParent(frmToolEmpty.Handle, this.pictureBox_Tool.Handle);
            frmToolEmpty.StartPosition = FormStartPosition.Manual;
            frmToolEmpty.Location = new Point(0, 0);

            //FormToolPattern frmToolPattern = new FormToolPattern();
            SetParent(frmToolPattern.Handle, this.pictureBox_Tool.Handle);
            frmToolPattern.StartPosition = FormStartPosition.Manual;
            frmToolPattern.Location = new Point(0, 0);

            //FormToolBlob frmToolBlob = new FormToolBlob();
            SetParent(frmToolBlob.Handle, this.pictureBox_Tool.Handle);
            frmToolBlob.StartPosition = FormStartPosition.Manual;
            frmToolBlob.Location = new Point(0, 0);

            SetParent(frmToolCaliper.Handle, this.pictureBox_Tool.Handle);
            frmToolCaliper.StartPosition = FormStartPosition.Manual;
            frmToolCaliper.Location = new Point(0, 0);

            SetParent(frmToolDistance.Handle, this.pictureBox_Tool.Handle);
            frmToolDistance.StartPosition = FormStartPosition.Manual;
            frmToolDistance.Location = new Point(0, 0);

            SetParent(frmToolCalibration.Handle, this.pictureBox_Tool.Handle);
            frmToolCalibration.StartPosition = FormStartPosition.Manual;
            frmToolCalibration.Location = new Point(0, 0);

            SetParent(frmToolID.Handle, this.pictureBox_Tool.Handle);
            frmToolID.StartPosition = FormStartPosition.Manual;
            frmToolID.Location = new Point(0, 0);

            SetParent(frmToolCrossSection.Handle, this.pictureBox_Tool.Handle);
            frmToolCrossSection.StartPosition = FormStartPosition.Manual;
            frmToolCrossSection.Location = new Point(0, 0);

            SetParent(frmHoleDistance.Handle, this.pictureBox_Tool.Handle);
            frmHoleDistance.StartPosition = FormStartPosition.Manual;
            frmHoleDistance.Location = new Point(0, 0);

            SetParent(frmToolColorConvert.Handle, this.pictureBox_Tool.Handle);
            frmToolColorConvert.StartPosition = FormStartPosition.Manual;
            frmToolColorConvert.Location = new Point(0, 0);

            SetParent(frmToolColorHistogram.Handle, this.pictureBox_Tool.Handle);
            frmToolColorHistogram.StartPosition = FormStartPosition.Manual;
            frmToolColorHistogram.Location = new Point(0, 0);

            SetParent(frmToolSmRayHeight.Handle, this.pictureBox_Tool.Handle);
            frmToolSmRayHeight.StartPosition = FormStartPosition.Manual;
            frmToolSmRayHeight.Location = new Point(0, 0);

            //20220506 long ==================================
            SetParent(frmToolSmRayHeight2.Handle, this.pictureBox_Tool.Handle);
            frmToolSmRayHeight2.StartPosition = FormStartPosition.Manual;
            frmToolSmRayHeight2.Location = new Point(0, 0);

        }

        private void FormSetup_Load(object sender, EventArgs e)
        {
            cogDisplay_Setup.BackColor = System.Drawing.Color.DimGray;


            cogDisplayStatusBarV21.Display = cogDisplay_Setup;
            cogDisplayToolbarV21.Display = cogDisplay_Setup;

            for (int i = 0; i < CONSTANT.MAX_CAMERA; i++)
            {
                comboBox_Camera.Items.Add("Camera " + (i + 1));
            }

            for (int i = 0; i < CONSTANT.MAX_LIGHT; i++)
            {
                checkedListBox_Light.Items.Add("Light " + (i + 1));
            }


            // 툴 선택 콤보박스 내용 초기화
            for (int i = 0; i < TOOL_TYPE.TotalNum; i++)
            {
                comboBox_Tool_Type.Items.Add(TOOL_TYPE.Name[i]);
            }


            //툴 설정 창 비워진 폼으로 보여주기
            frmToolEmpty.Show();
            gCurrentToolForm = (int)gForm.EMPTY;      // gCurrentForm = 0

            // 폼 보여주기 초기화
            Form_Init();
            this.panel_CogDisplay.Controls.Add(cog3DDisplay);
            cogDisplay_Setup.AutoFit = true;
            cog3DDisplay.Name = "cog3DDisplay";
            cog3DDisplay.Width = cogDisplay_Setup.Width;
            cog3DDisplay.Height = cogDisplay_Setup.Height;
            cog3DDisplay.Top = cogDisplay_Setup.Top;
            cog3DDisplay.Left = cogDisplay_Setup.Left;
            cog3DDisplay.Location = cogDisplay_Setup.Location;
            cog3DDisplay.Visible = true;
            cog3DDisplay.BackColor = System.Drawing.Color.Blue;
            cog3DDisplay.FitView();
            cog3DDisplay.Visible = false;


            for (int i = 0; i < 24; i++)
            {
                comboBox_LastHour.Items.Add((i + 1).ToString());
            }
            comboBox_LastHour.SelectedIndex = 0;

            Init_Treeview();

        }

        private void Form_Init()
        {
            // Inspection ListView init
            listView_InspectionList.View = View.Details;
            listView_InspectionList.CheckBoxes = true;
            listView_InspectionList.GridLines = true;
            listView_InspectionList.Sorting = SortOrder.None;
            listView_InspectionList.FullRowSelect = true;
            listView_InspectionList.MultiSelect = false;
            listView_InspectionList.HideSelection = true;



            textBox_Inspection_Name.Text = "";
            textBox_Inspection_Code.Text = "";


            // Tool ListView init
            listView_ToolList.View = View.Details;
            listView_ToolList.CheckBoxes = true;
            listView_ToolList.GridLines = true;
            listView_ToolList.Sorting = SortOrder.None;
            listView_ToolList.FullRowSelect = true;
            listView_ToolList.MultiSelect = false;
            listView_ToolList.HideSelection = true;

            textBox_Tool_Name.Text = "";


        }

        private void FormSetup_FormClosing(object sender, FormClosingEventArgs e)
        {

            if (Program.MainForm.m_frmSetup != null)
            {
                Program.MainForm.m_frmSetup.Hide();
                e.Cancel = true;
            }
        }

        public void GrabImage(bool bClear = true)
        {
            if (bClear == true)
            {
                cogDisplay_Setup.Image = null;
            }

            int camid = comboBox_Camera.SelectedIndex;

            if (camid < 0)
            {
                return;
            }

            ICogImage img = Program.MainForm.m_CamManager.Acquire(camid);

            if (camid == 0)
            {
                // Add the range image and the scanRegionInSSN to the defects display
                ICogRecord recordDefects = new CogRecord("Image",
                                             typeof(CogImage16Range),
                                             CogRecordUsageConstants.Input,
                                             false,
                                             img,
                                             "Image");

                cogDisplay_Setup.Record = recordDefects;
                //cogDisplay_Setup.Fit(true);


                ////////////////////////////////////
                // Pixel Map Tool
                ////////////////////////////////////
                // Run Pixel Map tool to convert the range image to CogImage8Grey
                //CogPixelMapTool pixelMapTool = new CogPixelMapTool();
                //pixelMapTool.InputImage = img;
                //pixelMapTool.Run();

                //cogDisplay_Setup.Image = pixelMapTool.OutputImage;
                //cogDisplay_Setup.Fit(true);
            }
            else
            {
                cogDisplay_Setup.Image = img;
                //cogDisplay_Setup.Fit(true);
            }
        }



        private void timer_Live_Tick(object sender, EventArgs e)
        {
            //GrabImage(false);

            // SmartRay 라이브 돌리는 부분
            //CxSmartRay sr = (CxSmartRay)Program.MainForm.m_CamManager.Camera(0);

            //if (sr == null)
            //{
            //    return;
            //}

            //if (sr.GetBufferCount() > 0)
            //{
            //    cogDisplay_Setup.Image = sr.GetProfileImage().CopyBase(CogImageCopyModeConstants.CopyPixels);
            //}
        }

        private void Do_Live()
        {
            CGocator gocam = (CGocator)Program.MainForm.m_CamManager.Camera(0);

            while (m_bLive == true)
            {
                Thread.Sleep(100);
                Application.DoEvents();

                m_3DImage = gocam.Acquire_3DImage();

                if (m_3DImage != null)
                {
                    cogDisplay_Setup.Image = m_3DImage.Heightmap;

                    cog3DDisplay.Clear();

                    Cog3DRangeImageGraphic rImgG = new Cog3DRangeImageGraphic(m_3DImage.RangeImage);

                    cog3DDisplay.Add(rImgG);

                    cog3DDisplay.FitView();
                }
            }
        }

        private void button_LoadImage_Click(object sender, EventArgs e)
        {
            cogDisplay_Setup.Image = null;

            if (m_SelectedInspect == null)
            {
                return;
            }

            int index = comboBox_Camera.SelectedIndex;

            if (index < 0)
            {
                return;
            }

            cogDisplay_Setup.InteractiveGraphics.Clear();
            cogDisplay_Setup.StaticGraphics.Clear();

            cogDisplay_Setup.Image = m_SelectedInspect.Load_MasterImage();

        }

        private void button_SaveImage_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to save master image?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            {
                return;
            }

            if (m_SelectedInspect == null)
            {
                return;
            }

            int index = comboBox_Camera.SelectedIndex;

            if (index < 0)
            {
                return;
            }

            m_SelectedInspect.Save_MasterImage(cogDisplay_Setup.Image);

            //if (cogDisplay_Setup.Image.ToString() == "Cognex.VisionPro.CogImage16Range")
            //{
            //    m_SelectedInspect.Save_MasterImage((ICogImage)cogDisplay_Setup.Record.Content);
            //}
            //else
            //{
            //    m_SelectedInspect.Save_MasterImage(cogDisplay_Setup.Image);
            //}
        }

        private void button_Model_Click(object sender, EventArgs e)
        {
            // 폼 중복 실행 방지를 위해 열린 폼 이름으로 비교
            foreach (Form frm in Application.OpenForms)
            {
                if (frm.Name == "FormModel")
                {
                    frm.Activate();
                    return;
                }
            }

            FormModel frmModel = new FormModel();
            frmModel.StartPosition = FormStartPosition.CenterScreen;
            frmModel.ShowDialog();

            listView_InspectionList.Items.Clear();
            listView_ToolList.Items.Clear();

            m_SelectedInspect = null;
            m_SelectedTool = null;

            DistroyAllForms();
            frmToolEmpty.Show();
            gCurrentToolForm = (int)gForm.EMPTY;

            if (m_SelectedModelName != null && m_SelectedModelCode != null)
            {
                label_Model_Name.Text = m_SelectedModelName;
                label_Model_Code.Text = m_SelectedModelCode;

                Program.MainForm.lb_SelectModelName.Text = m_SelectedModelName;
                Program.MainForm.lb_SelectModelCode.Text = m_SelectedModelCode;

                // 해당 모델 정보 로드 & 보여주기
                LoadModel();


            }
        }

        //private void LoadModel()
        //{
        //    if (m_Model != null)
        //    {
        //        m_Model = null;
        //        GC.Collect();
        //    }

        //    // 새로운 모델 생성
        //    m_Model = new CModel(m_SelectedModelCode);

        //    m_Model.Load_Inspection();

        //    string[] arrData = new string[3];
        //    ListViewItem itm;

        //    listView_InspectionList.Items.Clear();
        //    for (int i = 0; i < (m_Model).Get_InspectionCount(); i++)
        //    {
        //        //add items to ListView
        //        arrData[0] = (i+1).ToString();             // index
        //        arrData[1] = (m_Model).m_strName;      // name
        //        arrData[2] = (m_Model).m_strCode;      //  code

        //        itm = new ListViewItem(arrData);
        //        listView_InspectionList.Items.Add(itm);
        //    }


        //}

        private void LoadModel()
        {
            if (m_Model != null)
            {
                m_Model = null;
                GC.Collect();
                // action 20190521
                GC.WaitForPendingFinalizers();
            }

            // 새로운 모델 생성
            m_Model = new CModel_Sealer(m_SelectedModelCode);

            // 해당모델에 대한 Inspection 로드
            m_Model.Load_Inspection();

            CInspect objInspect = null;
            string strName, strCode;

            for (int i = 0; i < m_Model.Get_InspectionCount(); i++)
            {
                objInspect = m_Model.Get_Inspection(i);

                strName = objInspect.GetName();
                strCode = objInspect.GetCode();

                // 검사 리스트뷰에 추가
                this.AddInspection(strName, strCode);

            }
        }



        private void button_Inspection_Add_Click(object sender, EventArgs e)
        {
            if (m_Model == null)
            {
                MessageBox.Show("No model!");
                return;
            }

            if (textBox_Inspection_Name.Text == "" || textBox_Inspection_Code.Text == "")
            {
                MessageBox.Show("Empty name or code is not acceptable.", "Important Note", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                return;
            }

            ListView.ListViewItemCollection listitemcoll = listView_InspectionList.Items;
            bool bOverlap = false;

            foreach (ListViewItem listitems in listitemcoll)
            {
                if (listitems.SubItems[2].Text == textBox_Inspection_Name.Text)
                {
                    bOverlap = true;
                }
            }

            foreach (ListViewItem listitems in listitemcoll)
            {
                if (listitems.SubItems[3].Text == textBox_Inspection_Code.Text)
                {
                    bOverlap = true;
                }
            }

            if (bOverlap)
            {
                MessageBox.Show("Inspection Name or Code is Already Used.", "Important Notice", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else
            {
                //string strPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_SelectedModelName + "\\" + comboPartList.SelectedItem + "\\" + "\\Inspect_List.ini";

                string strPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_SelectedModelCode;
                m_Model.SetConfigPath(strPath);

                // Inspection 실제 리스트에 추가
                (m_Model).Add_Inspection(textBox_Inspection_Name.Text, textBox_Inspection_Code.Text);

                // Display 리스트 추가
                this.AddInspection(textBox_Inspection_Name.Text, textBox_Inspection_Code.Text);

                textBox_Inspection_Name.Text = "";
                textBox_Inspection_Code.Text = "";
            }
        }

        private void button_Inspection_Delete_Click(object sender, EventArgs e)
        {
            int selectedcount = 0;
            int selectedindex = -1;

            selectedcount = listView_InspectionList.SelectedItems.Count;

            if (selectedcount > 0)
            {
                DialogResult diaResult = MessageBox.Show("Delete inspection ?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (diaResult == DialogResult.Yes)
                {
                    selectedindex = listView_InspectionList.SelectedItems[0].Index;

                    // 실제 메모리 리스트 지우기
                    m_Model.Remove_Inspection(listView_InspectionList.Items[selectedindex].SubItems[2].Text);

                    // 디스플레이 리스트 지우기
                    listView_InspectionList.SelectedItems[0].Remove();

                    ListView.ListViewItemCollection listitemcoll = listView_InspectionList.Items;

                    int i = 0;

                    foreach (ListViewItem listitems in listitemcoll)
                    {
                        i = i + 1;
                        listitems.SubItems[1].Text = i.ToString();
                    }
                }

            }

        }


        private void AddInspection(string strName, string strCode)
        {
            int totalcount;
            DateTime dtNow;
            string[] arrData = new string[5];
            ListViewItem itm;

            totalcount = listView_InspectionList.Items.Count + 1;
            dtNow = DateTime.Now;

            //add items to ListView
            arrData[1] = totalcount.ToString();             // index
            arrData[2] = strName;      // name
            arrData[3] = strCode;      // code
            arrData[4] = dtNow.ToString();
            itm = new ListViewItem(arrData);

            // 체크박스 => 검사 사용여부
            itm.Checked = m_Model.Get_Inspection_ByName(strName).IsUsed();



            listView_InspectionList.Items.Add(itm);



        }

        private void AddTool(string strType, string strName, bool bClicked)
        {
            int totalcount;
            DateTime dtNow;
            string[] arrData = new string[5];
            ListViewItem itm;

            totalcount = listView_ToolList.Items.Count + 1;
            dtNow = DateTime.Now;

            //add items to ListView
            arrData[1] = totalcount.ToString();             // index
            arrData[2] = strType;      // tool type
            arrData[3] = strName;      // tool name
            arrData[4] = dtNow.ToString();
            itm = new ListViewItem(arrData);


            m_SelectedTool = m_SelectedInspect.Get_Tool_ByName(strName);
            m_SelectedToolindex = totalcount - 1;
            // 체크박스 => 검사 사용여부
            this.listView_ToolList.ItemChecked -= new System.Windows.Forms.ItemCheckedEventHandler(this.listView_ToolList_ItemChecked);
            itm.Checked = m_SelectedInspect.Get_Tool_ByName(strName).IsUsed();

            listView_ToolList.Items.Add(itm);

            //listView_ToolList.Items[listView_ToolList.Items.Count - 1].Checked = m_SelectedInspect.Get_Tool_ByName(strName).IsUsed();
            this.listView_ToolList.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.listView_ToolList_ItemChecked);





        }

        private void MoveTool(int index, ListViewItem originalItem)
        {
            // 제거
            listView_ToolList.SelectedItems[0].Remove();

            // 추가
            listView_ToolList.Items.Insert(index, originalItem);

            // 번호 재 기입
            ListView.ListViewItemCollection listitemcoll = listView_ToolList.Items;
            int i = 0;
            foreach (ListViewItem listitems in listitemcoll)
            {
                i = i + 1;
                listitems.SubItems[1].Text = i.ToString();
            }

            originalItem.Selected = true;
            originalItem.Focused = true;

            listView_ToolList.Focus();

        }

        private void MoveInspection(int index, ListViewItem originalItem)
        {
            // 제거
            listView_InspectionList.SelectedItems[0].Remove();

            // 추가
            listView_InspectionList.Items.Insert(index, originalItem);

            // 번호 재 기입
            ListView.ListViewItemCollection listitemcoll = listView_InspectionList.Items;
            int i = 0;
            foreach (ListViewItem listitems in listitemcoll)
            {
                i = i + 1;
                listitems.SubItems[1].Text = i.ToString();
            }

            originalItem.Selected = true;
            originalItem.Focused = true;

            listView_InspectionList.Focus();
        }

        private void button_InspectionGoUp_Click(object sender, EventArgs e)
        {
            if (listView_InspectionList.SelectedItems.Count > 0)
            {
                ListViewItem originalItem = (ListViewItem)listView_InspectionList.SelectedItems[0].Clone();
                int index = listView_InspectionList.SelectedItems[0].Index;

                if (index > 0)
                {
                    m_Model.m_InspectionList.Reverse(index - 1, 2);
                    m_Model.Write_Inspection_List();

                    index--;
                    MoveInspection(index, originalItem);

                }
            }

        }

        private void button_InspectionGoDown_Click(object sender, EventArgs e)
        {
            if (listView_InspectionList.SelectedItems.Count > 0)
            {
                ListViewItem originalItem = (ListViewItem)listView_InspectionList.SelectedItems[0].Clone();
                int index = listView_InspectionList.SelectedItems[0].Index;

                if (index < listView_InspectionList.Items.Count - 1)
                {
                    m_Model.m_InspectionList.Reverse(index, 2);
                    m_Model.Write_Inspection_List();

                    index++;
                    MoveInspection(index, originalItem);



                }
            }

        }



        private void panel_CogDisplay_DragDrop(object sender, DragEventArgs e)
        {

            String[] filename = (String[])e.Data.GetData(DataFormats.FileDrop, false);
            String lStr_Extension = "";

            if (filename != null)
            {
                foreach (String lStr_FileName in filename)
                    lStr_Extension = lStr_FileName.ToUpper();

                if (lStr_Extension.Substring(lStr_Extension.Length - 4) == ".BMP")
                {
                    CImageFile ImageFile = new CImageFile();
                    cogDisplay_Setup.Image = ImageFile.Load_ImageFile(lStr_Extension);

                    cogDisplay_Setup.StaticGraphics.Clear();
                    cogDisplay_Setup.InteractiveGraphics.Clear();

                    cogDisplay_Setup.AutoFit = true;
                }
            }


        }

        private void panel_CogDisplay_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.All;
        }



        private void button_Tool_Add_Click(object sender, EventArgs e)
        {
            if (m_SelectedInspect == null)
            {
                MessageBox.Show("No selected inspection!");
                return;
            }

            if (comboBox_Tool_Type.SelectedIndex == -1 || textBox_Tool_Name.Text == "")
            {
                MessageBox.Show("Empty Type or Name is not acceptable.", "Important Notice", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                return;
            }

            ListView.ListViewItemCollection listitemcoll = listView_ToolList.Items;
            bool bOverlap = false;

            foreach (ListViewItem listitems in listitemcoll)
            {
                if (listitems.SubItems[3].Text == textBox_Tool_Name.Text)
                {
                    bOverlap = true;
                }
            }

            if (bOverlap)
            {
                MessageBox.Show("Tool Name is Already Used.", "Important Notice", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else
            {


                if (listView_InspectionList.SelectedItems.Count <= 0)
                {
                    MessageBox.Show("No Selected Part!");
                    return;
                }

                // 파트리스트를 붙여서 경로를 바꾸어줌
                //string strPart = listView_InspectionList.SelectedItems[0].SubItems[1].Text;

                string strPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_SelectedModelCode + "\\" + m_SelectedInspect.m_strInspect;
                m_SelectedInspect.SetConfigPath(strPath);


                // 실제 Tool 리스트에 추가
                if (m_SelectedInspect.AddTool(comboBox_Tool_Type.SelectedIndex, textBox_Tool_Name.Text) == true)
                {
                    // Display 리스트 추가
                    this.AddTool(comboBox_Tool_Type.GetItemText(comboBox_Tool_Type.SelectedItem), textBox_Tool_Name.Text, true);
                }
                else
                {
                    MessageBox.Show("Failed to Add tool.", "Important Notice", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                    return;
                }

                comboBox_Tool_Type.SelectedIndex = -1;
                textBox_Tool_Name.Text = "";
            }
        }

        private void button_ToolGoUp_Click(object sender, EventArgs e)
        {
            if (listView_ToolList.SelectedItems.Count > 0)
            {
                ListViewItem originalItem = (ListViewItem)listView_ToolList.SelectedItems[0].Clone();
                int index = listView_ToolList.SelectedItems[0].Index;

                if (index > 0)
                {
                    m_SelectedInspect.m_ToolList.Reverse(index - 1, 2);
                    m_SelectedInspect.Write_Tool_List();

                    index--;
                    MoveTool(index, originalItem);
                }
            }
        }

        private void button_ToolGoDown_Click(object sender, EventArgs e)
        {
            if (listView_ToolList.SelectedItems.Count > 0)
            {
                ListViewItem originalItem = (ListViewItem)listView_ToolList.SelectedItems[0].Clone();
                int index = listView_ToolList.SelectedItems[0].Index;

                if (index < listView_ToolList.Items.Count - 1)
                {
                    m_SelectedInspect.m_ToolList.Reverse(index, 2);
                    m_SelectedInspect.Write_Tool_List();

                    index++;
                    MoveTool(index, originalItem);
                }
            }
        }


        private void DistroyAllForms()
        {
            frmToolEmpty.Visible = false;
            frmToolPattern.Visible = false;
            frmToolBlob.Visible = false;
            frmToolCaliper.Visible = false;
            frmToolDistance.Visible = false;
            frmToolCalibration.Visible = false;
            frmToolCrossSection.Visible = false;
            frmToolColorConvert.Visible = false;
            frmToolColorHistogram.Visible = false;
            frmToolSmRayHeight.Visible = false;
            frmToolSmRayHeight2.Visible = false;
        }


        private void listView_ToolList_SelectedIndexChanged(object sender, EventArgs e)
        {

            foreach (ListViewItem item in listView_ToolList.Items)
            {
                if (item.Selected == true)
                {
                    item.BackColor = SystemColors.Highlight;

                    m_SelectedTool = m_SelectedInspect.Get_Tool_ByName(item.SubItems[3].Text);
                    m_SelectedToolindex = listView_ToolList.Items[0].Index;



                }
                else
                {
                    item.BackColor = SystemColors.Window;
                }
            }


            //선택된 툴에맞는 설정 창 보여주기
            if (listView_ToolList.SelectedItems.Count > 0)
            {

                iSelectedToolNo_OnSetup = listView_ToolList.SelectedItems[0].Index;
                strSelectedToolType_OnSetup = listView_ToolList.SelectedItems[0].SubItems[2].Text;

                switch (strSelectedToolType_OnSetup)
                {
                    case "Pattern":
                        if (gCurrentToolForm != (int)gForm.PATTERN)
                        {
                            DistroyAllForms();

#if false
                            frmToolPattern.Show();

                            // 선택된 패턴툴로 정보 갱신
                            frmToolPattern.UpdateDisplay();
#else

                            frmToolPattern.Visible = true;
                            frmToolPattern.TopLevel = false;

                            pictureBox_Tool.Controls.Clear();
                            pictureBox_Tool.Controls.Add(frmToolPattern);

                            // 선택된 패턴툴로 정보 갱신
                            frmToolPattern.UpdateDisplay();

#endif
                            gCurrentToolForm = (int)gForm.PATTERN;
                        }
                        break;

                    case "Blob":
                        if (gCurrentToolForm != (int)gForm.BLOB)
                        {
                            DistroyAllForms();
                            frmToolBlob.Show();
                            gCurrentToolForm = (int)gForm.BLOB;

                            // 선택된 툴로 정보 갱신
                            frmToolBlob.UpdateDisplay();
                        }
                        break;
                    case "ID":
                        if (gCurrentToolForm != (int)gForm.ID)
                        {
                            DistroyAllForms();
                            frmToolID.Show();
                            gCurrentToolForm = (int)gForm.ID;

                            // 선택된 패턴툴로 정보 갱신
                            frmToolID.UpdateDisplay();
                        }
                        break;
                    case "Caliper":
                        if (gCurrentToolForm != (int)gForm.CALIPER)
                        {
                            DistroyAllForms();
                            frmToolCaliper.Show();
                            gCurrentToolForm = (int)gForm.CALIPER;
                        }
                        break;

                    case "Distance":
                        if (gCurrentToolForm != (int)gForm.DISTANCE)
                        {
                            DistroyAllForms();
                            frmToolDistance.Show();
                            gCurrentToolForm = (int)gForm.DISTANCE;
                        }
                        break;

                    case "Calibration":
                        if (gCurrentToolForm != (int)gForm.CALIBRATION)
                        {
                            DistroyAllForms();
                            frmToolCalibration.Show();
                            gCurrentToolForm = (int)gForm.CALIBRATION;
                        }
                        break;

                    case "CrossSection":
                        if (gCurrentToolForm != (int)gForm.CROSSSECTION)
                        {
                            DistroyAllForms();
                            frmToolCrossSection.Show();
                            gCurrentToolForm = (int)gForm.CROSSSECTION;

                            frmToolCrossSection.UpdateDisplay();
                        }
                        break;

                    case "Color_Convert":
                        if (gCurrentToolForm != (int)gForm.COLOR_CONVERT)
                        {
                            DistroyAllForms();
                            frmToolColorConvert.Show();
                            gCurrentToolForm = (int)gForm.COLOR_CONVERT;

                            frmToolColorConvert.UpdateDisplay();
                        }
                        break;

                    case "Color_Histogram":
                        if (gCurrentToolForm != (int)gForm.COLOR_HISTOGRAM)
                        {
                            DistroyAllForms();
                            frmToolColorHistogram.Show();
                            gCurrentToolForm = (int)gForm.COLOR_HISTOGRAM;

                            frmToolColorHistogram.UpdateDisplay();
                        }
                        break;

                    case "SmRay_Height":
                        if (gCurrentToolForm != (int)gForm.SMRAY_HEIGHT)
                        {
                            DistroyAllForms();
                            frmToolSmRayHeight.Show();
                            frmToolSmRayHeight.Refresh(); //20220506 long ==================================
                            gCurrentToolForm = (int)gForm.SMRAY_HEIGHT;

                            frmToolSmRayHeight.UpdateDisplay();
                        }
                        break;

                    //20220506 long ==================================
                    case "SmRay_Height2":
                        if (gCurrentToolForm != (int)gForm.SMRAY_HEIGHT2)
                        {
                            DistroyAllForms();
                            frmToolSmRayHeight2.Show();
                            frmToolSmRayHeight2.Refresh(); //20220506 long ==================================
                            gCurrentToolForm = (int)gForm.SMRAY_HEIGHT2;

                            frmToolSmRayHeight2.UpdateDisplay();
                        }
                        break;
                    //20220506 long ==================================


                    default:
                        if (gCurrentToolForm != (int)gForm.EMPTY)
                        {
                            DistroyAllForms();
                            frmToolEmpty.Show();
                            gCurrentToolForm = (int)gForm.EMPTY;
                        }
                        break;
                }
            }
            else
            {
                if (gCurrentToolForm != (int)gForm.EMPTY)
                {
                    DistroyAllForms();
                    frmToolEmpty.Show();
                    gCurrentToolForm = (int)gForm.EMPTY;
                }
            }

        }

        private void button_Tool_Delete_Click(object sender, EventArgs e)
        {
            int selectedcount = 0;
            int selectedindex = -1;

            selectedcount = listView_ToolList.SelectedItems.Count;

            if (selectedcount > 0)
            {
                DialogResult diaResult = MessageBox.Show("Delete Tool ?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (diaResult == DialogResult.Yes)
                {
                    selectedindex = listView_ToolList.SelectedItems[0].Index;

                    // 실제 메모리 리스트 지우기
                    m_SelectedInspect.Remove_Tool(listView_ToolList.Items[selectedindex].SubItems[3].Text);

                    // 디스플레이 지우기
                    listView_ToolList.SelectedItems[0].Remove();

                    ListView.ListViewItemCollection listitemcoll = listView_ToolList.Items;

                    int i = 0;

                    foreach (ListViewItem listitems in listitemcoll)
                    {
                        i = i + 1;
                        listitems.SubItems[1].Text = i.ToString();
                    }
                }

            }
        }

        /// <summary>
        /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /// // Inspection 선택
        /// </summary>

        private void listView_InspectionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            //m_SelectedInspectindex = 0;
            //m_SelectedToolindex = 0;

            //foreach (ListViewItem item in listView_InspectionList.Items)
            //{
            //    if (item.Selected == true)
            //    {
            //        item.BackColor = SystemColors.Highlight;

            //        m_SelectedInspect = m_Model.Get_Inspection_ByName(item.SubItems[2].Text);

            //        UpdateControl_InspectionList(m_SelectedInspect);
            //        UpdateControl_ToolList(m_SelectedInspect);
            //    }
            //    else
            //    {
            //        item.BackColor = SystemColors.Window;
            //    }
            //}

        }

        private void listView_InspectionList_Click(object sender, EventArgs e)
        {
            m_SelectedInspectindex = 0;
            m_SelectedToolindex = 0;

            foreach (ListViewItem item in listView_InspectionList.Items)
            {
                if (item.Selected == true)
                {
                    item.BackColor = SystemColors.Highlight;
                    
                    m_SelectedInspect = m_Model.Get_Inspection_ByName(item.SubItems[2].Text);
                    m_SelectedInspectindex = Convert.ToInt32(item.SubItems[1].Text);

                    UpdateControl_InspectionList(m_SelectedInspect);
                    UpdateControl_ToolList(m_SelectedInspect);

                    buttonToday_Click(null, null);
                }
                else
                {
                    item.BackColor = SystemColors.Window;
                }
            }



        }


        private void UpdateControl_InspectionList(CInspect inspect)
        {
            comboBox_Camera.SelectedIndex = -1;
            textBox_Exposure.Text = "";


            if (inspect == null)
            {
                return;
            }

            if (inspect.m_CamParam.CamID != CONSTANT.NOT_DEFINE)
            {
                if (inspect.m_CamParam.CamID >= CONSTANT.MAX_CAMERA)
                {
                    inspect.m_CamParam.CamID = 0;
                }

                this.comboBox_Camera.SelectedIndex = inspect.m_CamParam.CamID;
                this.textBox_Exposure.Text = inspect.m_CamParam.Exposure.ToString();
            }

            for (int i = 0; i < CONSTANT.MAX_LIGHT; i++)
            {
                if (inspect.m_CamParam.Light_Use[i] == true)
                {
                    checkedListBox_Light.SetItemChecked(i, true);
                }
                else
                {
                    checkedListBox_Light.SetItemChecked(i, false);
                }
            }

            CInspect_Sealer inspect_P = (CInspect_Sealer)inspect;

            textOverflowFrame.Text = inspect_P.m_nOverflow.ToString();
            textNgPercent.Text = inspect_P.m_fNgPercent.ToString();
        }

        private void UpdateControl_ToolList(CInspect inspect)
        {
            listView_ToolList.Items.Clear();

            DistroyAllForms();
            frmToolEmpty.Show();
            gCurrentToolForm = (int)gForm.EMPTY;

            if (inspect == null)
            {
                return;
            }

            CTool tool = null;

            for (int i = 0; i < inspect.Get_ToolCount(); i++)
            {
                tool = inspect.Get_Tool(i);

                this.AddTool(TOOL_TYPE.Name[tool.GetToolType()], tool.GetName(), false);
            }
        }

        private void comboBox_Camera_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (m_SelectedInspect == null)
            //{
            //    return;
            //}

            //int index = comboBox_Camera.SelectedIndex;

            //if (index < 0)
            //{
            //    return;
            //}

            //m_SelectedInspect.m_CamParam.CamID = index;
            //m_SelectedInspect.Save_Camera_Param();


        }

        private void buttonApplyCamera_Click(object sender, EventArgs e)
        {
            if (m_SelectedInspect == null)
            {
                return;
            }

            int index = comboBox_Camera.SelectedIndex;

            if (index < 0)
            {
                return;
            }

            m_SelectedInspect.m_CamParam.CamID = index;
            m_SelectedInspect.Save_Camera_Param();

        }


        private void textBox_Exposure_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (m_SelectedInspect == null)
            {
                return;
            }


            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {

                //try
                //{
                //    m_SelectedInspect.m_CamParam.Exposure = Convert.ToDouble(textBox_Exposure.Text);

                //    Program.MainForm.m_CamManager.Set_Exposure(comboBox_Camera.SelectedIndex, m_SelectedInspect.m_CamParam.Exposure);

                //    m_SelectedInspect.Save_Camera_Param();
                //}
                //catch
                //{
                //    MessageBox.Show("Invalid value!");
                //}
            }
        }


        private void buttonApplyExposure_Click(object sender, EventArgs e)
        {
            if (m_SelectedInspect == null)
            {
                return;
            }

            m_SelectedInspect.m_CamParam.Exposure = Convert.ToDouble(textBox_Exposure.Text);

            Program.MainForm.m_CamManager.Set_Exposure(comboBox_Camera.SelectedIndex, m_SelectedInspect.m_CamParam.Exposure);

            m_SelectedInspect.Save_Camera_Param();
        }


        private void checkedListBox_Light_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (m_SelectedInspect == null)
            {
                return;
            }

            if (e.NewValue == CheckState.Checked)
            {
                m_SelectedInspect.m_CamParam.Light_Use[e.Index] = true;
            }
            else
            {
                m_SelectedInspect.m_CamParam.Light_Use[e.Index] = false;
            }

            m_SelectedInspect.Save_Camera_Param();
        }

        private void textBox_Inspection_Code_KeyPress(object sender, KeyPressEventArgs e)
        {

            // 숫자와 Backspace만 눌려짐
            //if (!(char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back)))
            //{
            //    e.Handled = true;
            //}                      
        }




        private void listView_InspectionList_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            //if (MessageBox.Show("Do you want to apply?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            //{
            //    return;
            //}
            if (m_SelectedInspect == null)
            {
                return;
            }

            listView_InspectionList.Items[e.Item.Index].Selected = true;

            m_SelectedInspect.SetUse(e.Item.Checked);
            m_SelectedInspect.SaveParam();
        }

        private void listView_ToolList_ItemChecked(object sender, ItemCheckedEventArgs e)
        {

            if (m_SelectedTool == null)
            {
                return;
            }


            if (listView_ToolList.Items[m_SelectedToolindex].Checked != m_SelectedTool.m_bUse)
            {
                m_SelectedTool.SetUse(listView_ToolList.Items[m_SelectedToolindex].Checked);
                m_SelectedTool.SaveParam();
            }


        }

        private void listView_ToolList_DoubleClick(object sender, EventArgs e)
        {
            //foreach (ListViewItem item in listView_ToolList.SelectedItems)
            //{
            //    string mainText = item.Text;
            //    bool isChecked = item.Checked;

            //    m_SelectedTool.SetUse(isChecked);
            //    m_SelectedTool.SaveParam();
            //    Console.WriteLine(m_SelectedTool.m_strConfigPath + "  " + $"선택된 행: {mainText}, 체크 여부: {isChecked} ");
            //}

        }



        private void tSB_Grab_Click(object sender, EventArgs e)
        {
            string strnow;

            if (m_SelectedInspect == null)
            {
                return;
            }

            int camid = comboBox_Camera.SelectedIndex;

            if (camid < 0)
            {
                return;
            }

            cogDisplay_Setup.Image = null;
            cogDisplay_Setup.InteractiveGraphics.Clear();
            cogDisplay_Setup.StaticGraphics.Clear();

#if false
            ICogImage img = m_SelectedInspect.AcquireImage();
            cogDisplay_Setup.Image = img;
#else
            //CxSmartRay SmRay = (CxSmartRay)Program.MainForm.m_CamManager.Camera(0);
            //SmRay.Grab();

            //20221224 Kang edit
            CGocator gocam = (CGocator)Program.MainForm.m_CamManager.Camera(camid);

            if (gocam.IsConnected() == false)
            {
                return;
            }

            gocam.StartSensor();

            strnow = DateTime.Now.ToString("HH:mm:ss.fff");
            m_Log.Write("CamStartTime" + strnow, 3);
            int timeout = 200;

            while (timeout-- > 0)
            {
                Thread.Sleep(1);
                Application.DoEvents();

                if (gocam.GetQueueCount() > 0)
                {
                    strnow = DateTime.Now.ToString("HH:mm:ss.fff");
                    m_Log.Write("CamEndTime" + strnow, 3);
                    break;
                }
            }

            gocam.StopSensor();

            m_3DImage = gocam.Acquire_3DImage();

            if (m_3DImage != null)
            {
                cogDisplay_Setup.Image = m_3DImage.Heightmap;

                if (m_3DImage.RangeImage != null)
                {
                    cog3DDisplay.Clear();

                    Cog3DRangeImageGraphic rImgG = new Cog3DRangeImageGraphic((CogImage16Range)m_3DImage.RangeImage);

                    cog3DDisplay.Add(rImgG);

                    cog3DDisplay.FitView();
                }
            }

#endif
            if (cogDisplay_Setup.Image != null)
            {
                m_OrigianlImage = cogDisplay_Setup.Image.CopyBase(CogImageCopyModeConstants.CopyPixels);
            }

        }

        private void tSB_Live_Click(object sender, EventArgs e)
        {
            //tSB_Live.Enabled = false;

            //timer_Live.Start();

            //CxSmartRay SmRay = (CxSmartRay)Program.MainForm.m_CamManager.Camera(0);
            //SmRay.Live();

            //20221224 Kang Edit
            if (m_SelectedInspect == null)
            {
                return;
            }

            int camid = comboBox_Camera.SelectedIndex;

            if (camid < 0)
            {
                return;
            }

            cogDisplay_Setup.InteractiveGraphics.Clear();
            cogDisplay_Setup.StaticGraphics.Clear();

            tSB_Live.Enabled = false;

            CGocator gocam = (CGocator)Program.MainForm.m_CamManager.Camera(camid);

            if (gocam.IsConnected() == false)
            {
                MessageBox.Show("Sensor is disconneted!!");
                return;
            }

            gocam.Flush();
            gocam.StartSensor();

            Thread Thread_Live = new Thread(new ThreadStart(Do_Live));

            m_bLive = true;
            Thread_Live.Start();

        }

        private void tsB_LiveStop_Click(object sender, EventArgs e)
        {
            //tSB_Live.Enabled = true;

            //CxSmartRay SmRay = (CxSmartRay)Program.MainForm.m_CamManager.Camera(0);
            //SmRay.Stop();

            //SmRay.LaserOnOff(false);

            //timer_Live.Stop();

            //20221224 Kang edit
            if (m_SelectedInspect == null)
            {
                return;
            }

            int camid = comboBox_Camera.SelectedIndex;

            if (camid < 0)
            {
                return;
            }

            m_bLive = false;

            CGocator gocam = (CGocator)Program.MainForm.m_CamManager.Camera(camid);
            gocam.StopSensor();

            tSB_Live.Enabled = true;
        }

        private void tSB_ManualRun_Click(object sender, EventArgs e)
        {
            if (m_SelectedInspect == null)
            {
                MessageBox.Show("No selected Inspection!");
                return;
            }

            cogDisplay_Setup.InteractiveGraphics.Clear();
            cogDisplay_Setup.StaticGraphics.Clear();


            m_SelectedInspect.m_Display = cogDisplay_Setup;
            m_SelectedInspect.m_Display.DrawingEnabled = false;
            m_SelectedInspect.Run(cogDisplay_Setup.Image);
            m_SelectedInspect.m_Display.DrawingEnabled = true;
        }

        private void comboPartList_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (m_Model == null)
            //{
            //    return;
            //}

            //if (comboPartList.SelectedIndex < 0)
            //{
            //    return;
            //}

            //string szPartName = ((CModel_CPM)m_Model).Get_PartName(comboPartList.SelectedIndex);
            //if (szPartName == null)
            //{
            //    MessageBox.Show("No Part List!");
            //    return;
            //}



            //// 파트 이름을 붙여서 config path 바꿈
            //m_Model.SetConfigPath(Application.StartupPath + "\\CONFIG\\MODEL\\" + m_SelectedModelCode + "\\" + szPartName);

            //// 해당모델의 해당 파트에 대한 Inspection 로드 (새로 정의한 함수)
            ////((CModel_CPM)m_Model).Load_Inspection(szPartName);
            //m_Model.Load_Inspection();

            //CInspect objInspect = null;
            //string strName, strCode;

            //listView_InspectionList.Items.Clear();
            //listView_ToolList.Items.Clear();

            //for (int i = 0; i < m_Model.Get_InspectionCount(); i++)
            //{
            //    objInspect = m_Model.Get_Inspection(i);

            //    strName = objInspect.GetName();
            //    strCode = objInspect.GetCode();

            //    // 검사 리스트뷰에 추가
            //    this.AddInspection(strName, strCode);

            //}
        }
        /*
                private void listViewPartList_SelectedIndexChanged(object sender, EventArgs e)
                {
                    if (m_Model == null)
                    {
                        return;
                    }


                    if (listViewPartList.SelectedItems.Count <= 0)
                    {
                        return;
                    }

                    foreach (ListViewItem item in listViewPartList.Items)
                    {
                        if (item.Selected == true)
                        {
                            item.BackColor = SystemColors.Highlight;
                        }
                        else
                        {
                            item.BackColor = SystemColors.Window;
                        }
                    }






                    //string szPartName = ((CModel_CPM)m_Model).Get_PartName(listViewPartList.SelectedItems[0].Index);
                    //if (szPartName == null)
                    //{
                    //    MessageBox.Show("No Part List!");
                    //    return;
                    //}



                    // 파트 이름을 붙여서 config path 바꿈
                    m_Model.SetConfigPath(Application.StartupPath + "\\CONFIG\\MODEL\\" + m_SelectedModelCode); // + "\\" + szPartName);

                    // 해당모델의 해당 파트에 대한 Inspection 로드 (새로 정의한 함수)
                    //((CModel_CPM)m_Model).Load_Inspection(szPartName);
                    m_Model.Load_Inspection();

                    CInspect objInspect = null;
                    string strName, strCode;

                    listView_InspectionList.Items.Clear();
                    listView_ToolList.Items.Clear();

                    for (int i = 0; i < m_Model.Get_InspectionCount(); i++)
                    {
                        objInspect = m_Model.Get_Inspection(i);

                        strName = objInspect.GetName();
                        strCode = objInspect.GetCode();

                        // 검사 리스트뷰에 추가
                        this.AddInspection(strName, strCode);

                    }
                }
        */

        private void cogDisplay_Setup_DoubleClick(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();

            dlg.DefaultExt = "bmp";
            //dlg.Filter = "bmp Files(*.bmp) | *.bmp | cdb Files(*.cdb) | *.cdb";
            dlg.Filter = "All Files(*.*) | *.*";

            dlg.ShowDialog();

            if (dlg.FileName.Length > 0)
            {
                CImageFile ImageFile = new CImageFile();

                cogDisplay_Setup.Image = ImageFile.Load_ImageFile(dlg.FileName);

            }

            cogDisplay_Setup.StaticGraphics.Clear();
            cogDisplay_Setup.InteractiveGraphics.Clear();

            cogDisplay_Setup.AutoFit = true;
        }

        private void buttonApply_Click(object sender, EventArgs e)
        {
            if (m_SelectedInspect == null)
            {
                return;
            }

            int index = comboBox_Camera.SelectedIndex;

            if (index < 0)
            {
                return;
            }

            CInspect_Sealer inspect = (CInspect_Sealer)m_SelectedInspect;

            inspect.m_nOverflow = Convert.ToInt16(textOverflowFrame.Text);
            inspect.m_fNgPercent = Convert.ToDouble(textNgPercent.Text);

            m_SelectedInspect.SaveParam();
        }

        private void checkBox_3D_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_3D.Checked == true)
            {
                cog3DDisplay.Visible = true;
                cogDisplay_Setup.Visible = false;

                try
                {
                    cog3DDisplay.Clear();

                    //create graphic wrapper for the range image with its grey overlay
                    Cog3DRangeImageGraphic rImgG = new Cog3DRangeImageGraphic((CogImage16Range)cogDisplay_Setup.Image);

                    //add it to the display
                    cog3DDisplay.Add(rImgG);
                    //cog3DDisplay.ResetView();
                    cog3DDisplay.FitView();
                }
                catch
                {

                }

            }
            else
            {
                cog3DDisplay.Visible = false;
                cogDisplay_Setup.Visible = true;
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (treeView1.SelectedNode == null)
            {
                m_strSelectedTreeview = "";
                return;
            }
            if (treeView1.SelectedNode.FullPath.Length < treeView1.Nodes[0].Text.Length + 1)
            {
                m_strSelectedTreeview = "";
                return;
            }

            m_strSelectedTreeview = treeView1.SelectedNode.FullPath.Substring(treeView1.Nodes[0].Text.Length + 1, treeView1.SelectedNode.FullPath.Length - (treeView1.Nodes[0].Text.Length + 1));

            try
            {
                int index = m_strSelectedTreeview.IndexOf("favis_RawImage");

                string strTemp = m_strSelectedTreeview.Substring(index + 15);

                if (strTemp.Length == 10)
                {
                    labelDate.Text = "[" + m_strSelectedTreeview.Substring(m_strSelectedTreeview.Length - 10) + "]";
                }
                else
                {
                    labelDate.Text = "[--------]";
                }

                buttonToday_Click(null,null);
            }
            catch
            {
                labelDate.Text = "[--------]";
            }

            //MessageBox.Show(m_strSelectedTreeview);
            //buttonToday_Click(this, null);
        }

        private void treeView1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            try
            {

                if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Text.Equals("\\"))
                {
                    e.Node.Nodes.Clear();

                    string path = e.Node.FullPath.Substring(e.Node.FullPath.IndexOf("\\") + 1);

                    string[] directories = Directory.GetDirectories(path);    // 현재 경로에서 존재하고 있는 폴더들을 하위 노드에 추가
                    foreach (string directory in directories)
                    {
                        if (directory.Contains("favis_RawImage") == true)
                        {

                            TreeNode newNode = e.Node.Nodes.Add(directory.Substring(directory.LastIndexOf("\\") + 1));

                            newNode.Nodes.Add("\\");
                        }

                    }
                }
            }
            catch //(Exception ex)
            {
                //Console.WriteLine("treeView1_BeforeExpand : " + ex.Message);
            }
        }

        private void button_RefreshTree_Click(object sender, EventArgs e)
        {
            Init_Treeview();
        }

        private void Init_Treeview()
        {
            if (treeView1.Nodes.Count > 0)
            {
                treeView1.Nodes.Clear();
            }

            m_Root = treeView1.Nodes.Add("FAVIS");

            string[] drives = Directory.GetLogicalDrives();    // 모든 논리적으로 구분되어 있는 드라이브들을 읽어들임

            foreach (string drive in drives)
            {
                DriveInfo di = new DriveInfo(drive);

                if (di.IsReady)        // 드라이브가 준비되었는지 여부 판단. 이 조건으로 CD R/W 드라이브 등을 제외시킴.
                {
                    TreeNode node = m_Root.Nodes.Add(drive);
                    node.Nodes.Add("\\");    // 파일 경로 사이사이에 "\"를 추가함.
                }
            }

        }

        private void buttonToday_Click(object sender, EventArgs e)
        {
            LoadDirPath.Clear();
            m_nLastHours = comboBox_LastHour.Items.Count - 1;

            panel_FileLoading.Visible = true;

            this.lstbox_SelectPath.Items.Clear();
            Thread_Today();
            //Thread Thread_Load = new Thread(new ThreadStart(Thread_Today));
            //Thread_Load.Start();

        }

        private void Thread_Today()
        {
            FolderBrowserDialog FolderDir = new FolderBrowserDialog();


            // Create directory 날짜폴더
            //string strDate = DateTime.Today.ToString("yyyy-MM-dd");

            DateTime dateTimeNow = DateTime.Now;

            string lstr_Date = String.Format("{0:0000}", dateTimeNow.Year);
            lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Month);
            lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Day);
            try
            {
                int index = m_strSelectedTreeview.IndexOf("favis_RawImage");
                lstr_Date = m_strSelectedTreeview.Substring(index + 15, 10);

                FolderDir.SelectedPath = Program.MainForm.m_strDrive + ":\\favis_RawImage\\" + lstr_Date + "\\OK\\" + m_SelectedModelName;

                this.lstbox_SelectPath.Items.Clear();

                DirectoryInfo di = new DirectoryInfo(FolderDir.SelectedPath);
                if (di.Exists == true)
                {
                    int year = Convert.ToInt32(lstr_Date.Substring(0, 4));
                    int month = Convert.ToInt32(lstr_Date.Substring(5, 2));
                    int day = Convert.ToInt32(lstr_Date.Substring(8, 2));

                    if (year == dateTimeNow.Year && month == dateTimeNow.Month && day == dateTimeNow.Day)
                    {
                        //오늘이면 현재 날짜 기준으로
                        m_SelectedDateTime = new DateTime(year, month, day, dateTimeNow.Hour, dateTimeNow.Minute, dateTimeNow.Second);
                    }
                    else
                    {
                        // 오늘이 아니면 23:59:59을 기준으로 (가장 최근이므로)
                        m_SelectedDateTime = new DateTime(year, month, day, 23, 59, 59);
                    }

                    ResultImageFileOpen(FolderDir.SelectedPath);
                    mstr_DirPath = FolderDir.SelectedPath;
                }
                FolderDir.SelectedPath = Program.MainForm.m_strDrive + ":\\favis_RawImage\\" + lstr_Date + "\\NG\\" + m_SelectedModelName;

                di = new DirectoryInfo(FolderDir.SelectedPath);
                if (di.Exists == true)
                {
                    int year = Convert.ToInt32(lstr_Date.Substring(0, 4));
                    int month = Convert.ToInt32(lstr_Date.Substring(5, 2));
                    int day = Convert.ToInt32(lstr_Date.Substring(8, 2));

                    if (year == dateTimeNow.Year && month == dateTimeNow.Month && day == dateTimeNow.Day)
                    {
                        //오늘이면 현재 날짜 기준으로
                        m_SelectedDateTime = new DateTime(year, month, day, dateTimeNow.Hour, dateTimeNow.Minute, dateTimeNow.Second);
                    }
                    else
                    {
                        // 오늘이 아니면 23:59:59을 기준으로 (가장 최근이므로)
                        m_SelectedDateTime = new DateTime(year, month, day, 23, 59, 59);
                    }

                    ResultImageFileOpen(FolderDir.SelectedPath);
                    mstr_DirPath = FolderDir.SelectedPath;
                }
            }
            catch
            {

            }

            panel_FileLoading.Visible = false;
        }

        private void ResultImageFileOpen(string pstr_DirPath)
        {
            DirectoryInfo Dir = new DirectoryInfo(pstr_DirPath);
            if (m_SelectedInspect == null) return;
            if (m_SelectedInspect.GetName() == null)
            {
                return;
            }
            FileInfo[] fileArray = Dir.GetFiles("*" + m_SelectedInspect.GetName()+"_" + "*", SearchOption.AllDirectories);


            for (int i = 0; i < fileArray.Length; i++)
            {

                FileInfo f = fileArray[i];

                DateTime createdDateTime = f.LastWriteTime;
                TimeSpan span = m_SelectedDateTime - createdDateTime;  //createdDateTime.Subtract(currentTime);

                if (checkBox_OnlyNg.Checked == true)
                {
                    if (f.Name.IndexOf("_NG", 0) <= 0)
                    {
                        continue;
                    }
                }
                if (checkBox_OnlyNg.Checked == false)
                {
                    if (f.Name.IndexOf("_OK", 0) <= 0)
                    {
                        continue;
                    }
                }

                if (span.Hours < m_nLastHours)
                {
                    IstFileOpen(f.Name, f.FullName);
                   
                }



                //Application.DoEvents();
            }
        }

        private void lstbox_SelectPath_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbox_SelectPath.SelectedItems.Count <= 0)
            {
                return;
            }
            ManualRun_ForSelectPath();

            //Thread Thread_Exe = new Thread(new ThreadStart(ManualRun_ForSelectPath));

            //CheckForIllegalCrossThreadCalls = false;

            //Thread_Exe.Start();
        }



        private void ManualRun_ForSelectPath()
        {
            try
            {
                //lock (this)
                {
                    if (this.lstbox_SelectPath.SelectedItems.Count > 0)
                    {
                        int index = lstbox_SelectPath.SelectedItems[0].Index;

                        mstr_FullPath = LoadDirPath[index];

                        CImageFile f = new CImageFile();
                        this.cogDisplay_Setup.Image = null;
                        this.cogDisplay_Setup.Image = f.Load_ImageFile(mstr_FullPath);

                        if(cogDisplay_Setup.Image != null)
                        {
                            this.cogDisplay_Setup.DrawingEnabled = false;
                            Manual_Run(this.cogDisplay_Setup.Image);
                            this.cogDisplay_Setup.DrawingEnabled = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private bool Manual_Run(ICogImage image)
        {
            if (m_SelectedInspect == null)
            {
                MessageBox.Show("No selected Inspection!");
                return false;
            }


            cogDisplay_Setup.InteractiveGraphics.Clear();
            cogDisplay_Setup.StaticGraphics.Clear();


            m_SelectedInspect.m_Display = cogDisplay_Setup;

            bool bResult = m_SelectedInspect.Run(image);
            //m_SelectedInspect.Run(cogDisplay_Setup.Image);
            return bResult;

        }

        private void IstFileOpen(string strFilename, string strFileFullname)
        {
            if (m_Model == null)
            {
                return;
            }

            if (m_SelectedInspect == null)
            {
                return;
            }

            if (strFilename.IndexOf(".png", 0) > 0)
            {
                int first_index = -1;
                int second_index = -1;
                int third_index = -1;

                //int index = strFilename.IndexOf("[" + m_Model.m_strCode, 0);
                //if (index > -1)
                {
                    first_index = strFilename.IndexOf("_", 0);

                    if (first_index > -1)
                    {
                        if (m_Model.m_strCode == "" && m_SelectedInspect.m_strCode == "")
                        {
                            //MessageBox.Show("Select Model and Inspection!");
                        }
                        else
                        {
                            //string strModel = strFilename.Substring(index + 1, lastindex - (index + 1));
                            //string strModel = strFilename.Substring(0, first_index);

                            //second_index = strFilename.IndexOf("_", first_index+1);
                            //third_index = strFilename.IndexOf("[", first_index+second_index);

                            //string strPart = SelectPar;

                            ////if (strFilename.Contains(m_SelectedInspect.m_strCode) == true && strModel == m_Model.m_strCode && strFilename.Contains(m_SelectedInspect.m_strPartName) == true)
                            //if (strFilename.Contains(m_SelectedInspect.m_strCode) == true && strModel == m_Model.m_strCode && strPart == m_SelectedInspect.m_strPartName)
                            //{

                            // OK / NG  모두 표시
                            if (checkBox_OnlyNg.Checked == false)
                            {

                                this.lstbox_SelectPath.Items.Add(strFilename);

                                int ln_tempListCount = this.lstbox_SelectPath.Items.Count;

                                if (strFilename.IndexOf("_OK", 0) > 0)
                                {
                                    this.lstbox_SelectPath.Items[ln_tempListCount - 1].Group = this.lstbox_SelectPath.Groups[0];
                                    LoadDirPath.Add(strFileFullname);
                                }
                                else if (strFilename.IndexOf("_NG", 0) > 0)
                                {
                                    this.lstbox_SelectPath.Items[ln_tempListCount - 1].Group = this.lstbox_SelectPath.Groups[1];
                                    LoadDirPath.Add(strFileFullname);
                                }
                            }
                            // NG 만 표시
                            else
                            {
                                if (strFilename.IndexOf("_NG", 0) > 0)
                                {
                                    this.lstbox_SelectPath.Items.Add(strFilename);

                                    int ln_tempListCount = this.lstbox_SelectPath.Items.Count;

                                    this.lstbox_SelectPath.Items[ln_tempListCount - 1].Group = this.lstbox_SelectPath.Groups[1];
                                    LoadDirPath.Add(strFileFullname);
                                }
                            }

                            //}
                        }
                    }
                }

            }
        }

        private void checkBox_OnlyNg_CheckedChanged(object sender, EventArgs e)
        {
            buttonToday_Click(null,null);
        }

        private async void btnAllRun_Click(object sender, EventArgs e)
        {
            int nInspCount = 0;
            m_TestRun = true;
            this.cogDisplay_Setup.AutoFit = true;

            CImageFile f = new CImageFile();
            var count = this.lstbox_SelectPath.Items.Count;
            CogStopwatch cs = new CogStopwatch();
            ICogImage[] arrImage = new ICogImage[count + 1];
      
            Parallel.For(0, count, (i, LoopState) =>
            {
                mstr_FullPath = LoadDirPath[i];
                arrImage[i] = f.Load_FastCogImage(mstr_FullPath);
            });
            cs.Start();

                for (int i = 0; i < count; i++)
                {
                    if (arrImage[i] != null)
                    {
                        this.cogDisplay_Setup.DrawingEnabled = false;
                        this.cogDisplay_Setup.Image = arrImage[i];
                        bool bResult = Manual_Run(arrImage[i]);
                        this.cogDisplay_Setup.DrawingEnabled = true;

                        nInspCount = i + 1;
                        Thread.Sleep(1);
                        if (m_TestRun == false || !bResult)
                        {
                        MessageBox.Show("Inspection Result NG!!!");
                            break;
                        }
                    }
                }

            MessageBox.Show("Inspect Completed All OK....Insp_Image count : " + nInspCount);
            cs.Stop();
            cs.Reset();

        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            m_TestRun = false;
        }
    }
}
