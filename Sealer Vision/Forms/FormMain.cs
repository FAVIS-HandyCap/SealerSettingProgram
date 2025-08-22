using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

using Cognex.VisionPro;
using Cognex.VisionPro.Display;
using Cognex.VisionPro3D;

using System.Threading;
using System.Runtime.InteropServices;
using Advantech;
using MVSol;

using Snap7;
using System.Diagnostics;
using Cognex.VisionPro.Implementation;

namespace FAVIS
{
    public partial class lblPosition_2 : Form
    {
        private const int SIDE_WIDTH = 5;

        enum LabelSideType
        {
            Center,
            RightSide,
            BottomSide,
            RightBottomSide
        }

        // 2023.10.11  long ========================================
        public DB_MS_sql_Client CmMsSql = new DB_MS_sql_Client();
        // 2023.10.11  long ========================================

        //2024.01.27  long ========================================
        public string[] m_ArrayModelCode = new string[CONSTANT.MAX_MODEL];
        public string m_strModelName;
        public string m_strModelCode;
        //2024.01.27  long ========================================

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool PrintWindow(IntPtr hwnd, IntPtr hDC, uint nFlags);


        public CogRecordDisplay[] cogDisplay_Array = new CogRecordDisplay[30];
        public Label[] label_CogDispNO_Arr = new Label[30];
        public Label[] label_InspectionName_Arr = new Label[30];

        public Cog3DDisplayV2WF[] cog3DDisplay_Array = new Cog3DDisplayV2WF[30];

        public CCamManager m_CamManager = new CCamManager();

        public FormSetup m_frmSetup = new FormSetup();
        private CLog m_Log = new CLog();

        // 2018.04.26 kgd add
        //===============================================================================
        public FormComm m_frmComm = new FormComm();

        private S7Client m_SiemensClient = new S7Client();
        private byte[] m_bySiemensReadBuffer = new byte[101]; //32 
        private byte[] m_bySiemensWriteBuffer = new byte[10];
        private byte[] m_bySiemensWriteBuffer_HeartBit = new byte[10];

        public bool m_bConnect_SiemensClient = false;

        //===============================================================================
        //Socket Connection
        public CAsyncSockServer m_AsyncSockServer;// = new cls_AsyncSockServer(7000);

        private Thread m_Thread_Exe;
        public bool m_bAuto; // private -> public // 2023.10.09  long ========================================


        public CModel[] m_Model = new CModel[CONSTANT.MAX_MODEL];

        private string m_strCarType;
        private string m_strBodyNumber;
        private string m_nSeqNumber;


        //private int m_nModelNumber;             // for robot
        private bool[] m_bEachResult = new bool[CONSTANT.MAX_INSPECT];

        private DateTime m_TransTime = new DateTime();
        private string m_strMachineName = "BHMC#5 PANORAMA VISION SYSTEM";
        private int m_nScreenLayout_W;
        private int m_nScreenLayout_H;

        public long m_nCountTotal;
        public long m_nCountOk;
        public long m_nCountNg;

        public long m_nCountTotal_Today;
        public long m_nCountOk_Today;
        public long m_nCountNg_Today;

        public bool AutoRunTest = false;

        public string m_strDrive;

        public Stopwatch m_Stopwatch =new Stopwatch();

        public Stopwatch m_StopwatchHeartbitTime = new Stopwatch();

        public bool TriggerCheck = false;

        public int m_nCurStep;
        public int[] m_nOverFlow = new int[CONSTANT.MAX_INSPECT];

        public int m_nNgCount;
        public int[] m_nNgTolerance = new int[CONSTANT.MAX_INSPECT];

        private Label[] m_LabelStep = new Label[CONSTANT.MAX_LableStep];

        //2024.01.26  long ========================================
        private Label[] m_Position = new Label[4];
        //2024.01.26  long ========================================

        private LabelSideType labelSideType;

        public Image_3D cur_image = new Image_3D();

        public CogImage16Range[] m_Image16Range = new CogImage16Range[CONSTANT.MAX_INSPECT];

        public int m_nModelNum = 0;

        //public Timeout

        // 20180501 action
        public int m_iStepAutoRun = 0;

        // action 20190521
        public bool m_bReLoadModel = false;

        public bool m_bPassSW = false;

        private string FinalLoadPath = "";

        private bool m_bImageViewCheck = false;
        public enum ENUM_STEP_AUTONUM
        {
            INIT = 0,
            IN_CHECK_OFF_ALL,
            IN_CHECK_ON_RESET,
            RESET_DATA,
            LOAD_MODEL,
            OUT_ON_ACK,
            IN_CHECK_OFF_RESET_ON_MOVE,
            RUN_IDS_RECORD,
            IN_CHECK_ON_START,
            GRAB_COMPLETE,
            RUN_INSPECTION,
            IN_CHECK_OFF_START,
            IN_CHECK_ON_STOP,
            OUT_ON_JUDGMENT,
            ERROR_PROCESSING,
        }


        //Live cam
        //uEye.Camera m_Camera;

        //uEye.Defines.DisplayRenderMode m_RenderMode;

        private CogImage16Grey m_CogImage = new CogImage16Grey();

        private const int RESULT_MAX = 15; //9
        public Point m_MouseStart;
        private Size m_LabelSize;
        private bool m_bEnableMove;


        public lblPosition_2()
        {
            InitializeComponent();

            m_LabelStep[0] = Label_Step_1;
            m_LabelStep[1] = Label_Step_2;
            m_LabelStep[2] = Label_Step_3;
            m_LabelStep[3] = Label_Step_4;
            m_LabelStep[4] = Label_Step_5;
            m_LabelStep[5] = Label_Step_6;
            m_LabelStep[6] = Label_Step_7;
            m_LabelStep[7] = Label_Step_8;
            m_LabelStep[8] = Label_Step_9;
            m_LabelStep[9] = Label_Step_10;
            m_LabelStep[10] = Label_Step_11;
            m_LabelStep[11] = Label_Step_12;
            m_LabelStep[12] = Label_Step_13;
            m_LabelStep[13] = Label_Step_14;
            m_LabelStep[14] = Label_Step_15;
            m_LabelStep[15] = Label_Step_16;
            //m_LabelStep[15] = Label_Step_16;
            //m_LabelStep[16] = Label_Step_17;
            //m_LabelStep[17] = Label_Step_18;

            //RecDisplayBox.SizeMode = PictureBoxSizeMode.CenterImage;

            //m_Camera = new uEye.Camera();

            //m_RenderMode = uEye.Defines.DisplayRenderMode.FitToWindow;

            //20221228 Kang Edit
            for (int i = 0; i < RESULT_MAX; i++)
            {
                m_LabelStep[i].DoubleClick += new EventHandler(Event_labelResult_DoubleClick);
                m_LabelStep[i].MouseDown += new MouseEventHandler(this.Event_labelResult_MouseDown);
                m_LabelStep[i].MouseMove += new MouseEventHandler(this.Event_labelResult_MouseMove);
                m_LabelStep[i].MouseEnter += new EventHandler(Event_labelResult_MouseEnter);
                m_LabelStep[i].MouseLeave += new EventHandler(Event_labelResult_MouseLeave);
                m_LabelStep[i].SizeChanged += Event_labelResult_SizeChanged;
            }

            //2024.01.26  long ========================================
            m_Position[0] = Position_1;
            m_Position[1] = Position_2;
            m_Position[2] = Position_3;
            m_Position[3] = Position_4;

            for (int i = 0; i < 4; i++)
            {
                m_Position[i].DoubleClick += new EventHandler(Event_Position_DoubleClick);
                m_Position[i].MouseDown += new MouseEventHandler(this.Event_labelResult_MouseDown);
                m_Position[i].MouseMove += new MouseEventHandler(this.Event_labelResult_MouseMove);
                m_Position[i].MouseEnter += new EventHandler(Event_labelResult_MouseEnter);
                m_Position[i].MouseLeave += new EventHandler(Event_labelResult_MouseLeave);
                m_Position[i].SizeChanged += Event_labelResult_SizeChanged;
            }
            //2024.01.26  long ========================================


            //m_frmComm.MdiParent = this;
        }

        private void Event_labelResult_SizeChanged(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            if (label == null) return;
            if (label.Width < 20) label.Width = 20;
            if (label.Height < 20) label.Height = 20;
        }

        private void Event_labelResult_MouseEnter(object sender, EventArgs e)
        {
            if (m_bEnableMove == false)
            {
                return;
            }
            Control control = sender as Control;
            if (control == null) return;
            control.Cursor = Cursors.SizeAll;
            Debug.WriteLine($"Mouse {((Label)sender).Text} Enter");
        }

        private void Event_labelResult_MouseLeave(object sender, EventArgs e)
        {
            if (m_bEnableMove == false)
            {
                return;
            }
            Control control = sender as Control;
            if (control == null) return;
            control.Cursor = Cursors.Default;
            Debug.WriteLine($"Mouse {((Label)sender).Text} Leave");
        }

        private void Event_labelResult_RightBottomSide_Enter(object sender, MouseEventArgs e)
        {
            Control control = sender as Control;
            if (control == null) return;
            control.Cursor = Cursors.SizeNWSE;
            labelSideType = LabelSideType.RightBottomSide;
        }

        private void Event_labelResult_RightSide_Enter(object sender, MouseEventArgs e)
        {
            Control control = sender as Control;
            if (control == null) return;
            control.Cursor = Cursors.SizeWE;
            labelSideType = LabelSideType.RightSide;
        }

        private void Event_labelResult_BottomSide_Enter(object sender, MouseEventArgs e)
        {
            Control control = sender as Control;
            if (control == null) return;
            control.Cursor = Cursors.SizeNS;
            labelSideType = LabelSideType.BottomSide;
        }

        private void Event_labelResult_Center_Enter(object sender, MouseEventArgs e)
        {
            Control control = sender as Control;
            if (control == null) return;
            control.Cursor = Cursors.SizeAll;
            labelSideType = LabelSideType.Center;
        }

        private void Event_labelResult_MouseMove(object sender, MouseEventArgs e)
        {
            if (m_bEnableMove == false)
            {
                return;
            }

            Label label = (Label)sender;
            if (label == null) return;

            if (e.Button == MouseButtons.None)
            {
                var width = label.Width;
                var height = label.Height;

                var right = width - SIDE_WIDTH;
                var bottom = height - SIDE_WIDTH;

                if (e.X > right && e.Y > bottom)
                {
                    Event_labelResult_RightBottomSide_Enter(sender, e);
                }
                else if (e.X > right)
                {
                    Event_labelResult_RightSide_Enter(sender, e);
                }
                else if (e.Y > bottom)
                {
                    Event_labelResult_BottomSide_Enter(sender, e);
                }
                else
                {
                    Event_labelResult_Center_Enter(sender, e);
                }
            }

            if (e.Button == MouseButtons.Left)
            {
                if (labelSideType == LabelSideType.Center)
                {
                    Point curLoc = label.Location;

                    curLoc.X += e.X - m_MouseStart.X;
                    curLoc.Y += e.Y - m_MouseStart.Y;

                    label.Location = curLoc;
                }
                else if (labelSideType == LabelSideType.RightSide)
                {
                    label.Width = m_LabelSize.Width + e.X - m_MouseStart.X;
                }
                else if (labelSideType == LabelSideType.BottomSide)
                {
                    label.Height = m_LabelSize.Height + e.Y - m_MouseStart.Y;
                }
                else if (labelSideType == LabelSideType.RightBottomSide)
                {
                    Size size = m_LabelSize;

                    size.Width += e.X - m_MouseStart.X;
                    size.Height += e.Y - m_MouseStart.Y;

                    label.Size = size;
                }


            }
        }

        private void Event_labelResult_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                m_MouseStart.X = e.X;
                m_MouseStart.Y = e.Y;
                m_LabelSize.Width = ((Control)sender).Width;
                m_LabelSize.Height = ((Control)sender).Height;
            }
        }

        private void Event_labelResult_DoubleClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to save?", "confirm", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            {
                if (m_nModelNum != 0)
                {
                    Load_LabelPosition(m_nModelNum.ToString());
                }

                return;
            }

            Label label = (Label)sender;

            int index = Convert.ToInt32(label.Name.Substring(11)) - 1;

            if (m_nModelNum.ToString() != null && m_nModelNum.ToString() != "" && m_nModelNum != 0)
            {
                Save_LabelPosition(m_nModelNum.ToString());
            }
            else
            {
                Save_LabelPosition(m_frmSetup.m_SelectedModelCode);
            }
        }


        //2024.01.26  long ========================================
        private void Event_Position_DoubleClick(object sender, EventArgs e)
        {
            // test
            //m_nModelNum = 1;

            if (MessageBox.Show("Do you want to save?", "confirm", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            {
                if (m_nModelNum != 0)
                {
                    Load_Position(m_nModelNum.ToString());
                }

                return;
            }

            Label label = (Label)sender;

            int index = Convert.ToInt32(label.Name.Substring(9)) - 1;

            if (m_nModelNum.ToString() != null && m_nModelNum.ToString() != "" && m_nModelNum != 0)
            {
                Save_Position(m_nModelNum.ToString());
            }
            else
            {
                Save_Position(m_frmSetup.m_SelectedModelCode);
            }
        }
        //2024.01.26  long ========================================



        private void Save_LabelPosition(string m_strCarType)
        {
            if (m_strCarType == null || m_strCarType == "")
            {
                MessageBox.Show("Can't Save : No Select Model!!");
                return;
            }

            if (System.IO.Directory.Exists(Application.StartupPath + "\\CONFIG\\Model\\" + m_strCarType) == false)
            {
                PrintLog("Unknown Model => " + m_strCarType);
            }
            else
            {
                string strPath = Application.StartupPath + "\\CONFIG\\Model\\" + m_strCarType + "\\LabelPosition.ini";

                CINIFile ini = new CINIFile();
                ini.set_INI_Path(strPath);
                for (int i = 0; i < RESULT_MAX; i++)
                {
                    ini.WriteValue("Label_" + i, "X", m_LabelStep[i].Location.X.ToString());
                    ini.WriteValue("Label_" + i, "Y", m_LabelStep[i].Location.Y.ToString());
                    ini.WriteValue("Label_" + i, "Width", m_LabelStep[i].Size.Width.ToString());
                    ini.WriteValue("Label_" + i, "Height", m_LabelStep[i].Size.Height.ToString());
                }




            }
        }



        //2024.01.26  long ========================================
        private void Save_Position(string m_strCarType)
        {
            if (m_strCarType == null || m_strCarType == "")
            {
                MessageBox.Show("Can't Save : No Select Model!!");
                return;
            }

            if (System.IO.Directory.Exists(Application.StartupPath + "\\CONFIG\\Model\\" + m_strCarType) == false)
            {
                PrintLog("Unknown Model => " + m_strCarType);
            }
            else
            {
                string strPath = Application.StartupPath + "\\CONFIG\\Model\\" + m_strCarType + "\\Position.ini";

                CINIFile ini = new CINIFile();
                ini.set_INI_Path(strPath);
                for (int i = 0; i < 4; i++)
                {
                    ini.WriteValue("Position_" + i, "X", m_Position[i].Location.X.ToString());
                    ini.WriteValue("Position_" + i, "Y", m_Position[i].Location.Y.ToString());
                    ini.WriteValue("Position_" + i, "Width", m_Position[i].Size.Width.ToString());
                    ini.WriteValue("Position_" + i, "Height", m_Position[i].Size.Height.ToString());
                }

            }
        }
        //2024.01.26  long ========================================



        private void FormMain_Load(object sender, EventArgs e)
        {

            PrintLog("Start Programm......");

            SplashThread Splash_Thread = new SplashThread();
            Splash_Thread.Open();

            ReadSystemInfo();
            LoadStatistic();
            //////LoadSequeceNumber();

            ArrangeScreen(m_nScreenLayout_W, m_nScreenLayout_H);

            this.Hide();

            Splash_Thread.UpdateProgressBar(20);

            for (int i = 0; i < CONSTANT.MAX_MODEL; i++)
            {
                Load_Model(i + 1);
            }

            Splash_Thread.SetStatus("Initialize Digital camera....");
            //카메라 초기화
            if (InitCameras() == false)
            {
                // "Can not Initialize camera!";
                FormAlarm f = new FormAlarm();
                f.labelConfirm.Text = "Can not Initialize camera!";
                f.ShowDialog(this);

                PrintLog("Can not Initialize camera!");
            }
            else
            {
                PrintLog("Success to Initialize camera!");
            }

            uEye.Defines.Status statusRet;
#if !OFFLINE
            //statusRet = InitLiveCamera(); 
#endif


            Splash_Thread.UpdateProgressBar(40);
            System.Threading.Thread.Sleep(500);



            Splash_Thread.SetStatus("Initialize Digital IO card....");

            // 2018.04.26 kgd modify
            // origin
            //==========================================================================
            // Init IO card
            //if (CAdvantech_DIO.Init() == false)
            //{

            //    FormAlarm f = new FormAlarm();
            //    f.labelConfirm.Text = "Can not Init Digital IO card...";
            //    f.ShowDialog(this);

            //    PrintLog("Can not Init Digital IO card...");
            //}
            //else
            //{
            //    PrintLog("Success to Init Digital IO card!");
            //}
            //==========================================================================

            //Splash_Thread.UpdateProgressBar(80);
            //System.Threading.Thread.Sleep(200);

            //Init IO card
            //20230102 Kang Edit 사용안함
            //if(!CMVSol_DIO.InitializeBoard())
            //{
            //    FormAlarm f = new FormAlarm();
            //    f.labelConfirm.Text = "Can not Init Digital IO card...";
            //    f.ShowDialog(this);

            //    PrintLog("Can not Init Digital IO card...");
            //}
            //else
            //{
            //    PrintLog("Success to Init Digital IO card!");
            //}
            //if (CAdvantech_DIO.Init() == false)
            //{

            //    FormAlarm f = new FormAlarm();
            //    f.labelConfirm.Text = "Can not Init Digital IO card...";
            //    f.ShowDialog(this);

            //    PrintLog("Can not Init Digital IO card...");
            //}
            //else
            //{
            //    PrintLog("Success to Init Digital IO card!");
            //}
            CmMsSql.MsSqlDbOpen();
            Splash_Thread.UpdateProgressBar(100);
            Splash_Thread.Close();
            Splash_Thread.Join();

            this.Show();
            this.Activate();

            // 프로그램 타이틀 & 버전 정보 표시
            this.Text = Application.ProductName + " " + labelVersion.Text;   // Application.ProductVersion;
            label_ApplicationTitle.Text = m_strMachineName;

            // 프로그램 전체 경로 표시
            toolStripStatusLabel_ExePath.Text = Application.ExecutablePath;

            // HDD 사용량 표시를 위한 도구
            toolStripProgressBar_Hdd.Style = ProgressBarStyle.Continuous;
            toolStripProgressBar_Hdd.Minimum = 0;
            toolStripProgressBar_Hdd.Maximum = 100;
            toolStripProgressBar_Hdd.Step = 1;
            toolStripProgressBar_Hdd.Value = 0;

            // 20180427 kgd add
            // Simens Comm Connect
            Connect_Siemens();

            CGlobal.m_stWriteData.bHeartbit = true;

            timer_Monitoring.Interval = 200;
            timer_Monitoring.Start();

            Timer_Heartbit.Interval = 1000;
            Timer_Heartbit.Start();

            //2024.01.27  long ========================================
            ReadModelListName(); // 나중에


            //CINIFile m_INI = new CINIFile();
            //string modelCode = cboModel.SelectedText;
            //m_strModelCode = m_INI.ReadValue("MODEL", "modelCode");
            for (int i = 0; i < 99; i++)
            {
                Program.MainForm.cboModel.Items.Add(i + 1);
            }
            cboModel.SelectedIndex = 0;
            int cboIndex = cboModel.SelectedIndex + 1;
            m_nModelNum = cboIndex;
            if (cboIndex >= 0)
            {
                Load_LabelPosition(m_nModelNum.ToString());
                Load_Position(m_nModelNum.ToString());
            }
            //2024.01.27  long ========================================

            // 2023.10.13  long ========================================
            // 지우는 프로그램 실행
            ProgramRun(Application.StartupPath, "Deleting History Folder");
            // 2023.10.13  long ========================================


            //////Timer_ReadComm.Interval = 30;
            //////Timer_ReadComm.Start();
            ///
        }

        //2024.01.27  long ========================================
        public void ReadModelListName()
        {
            CINIFile m_INI = new CINIFile();

            m_INI.set_INI_Path(PATH.CONFIG_PATH + "\\Model\\Model_List.ini");

            int nModel = 0;

            string strValue = m_INI.ReadValue("COMMON", "Total");

            if (strValue != "")
            {
                nModel = Convert.ToInt16(strValue);
            }

            for (int i = 0; i < nModel; i++)
            {
                m_strModelName = m_INI.ReadValue("MODEL" + i, "NAME");
                m_strModelCode = m_INI.ReadValue("MODEL" + i, "CODE");

                if (m_strModelName != "" && m_strModelCode != "")
                {
                    //Program.MainForm.cboModel.Items.Add(m_strModelName + " " + m_strModelCode); //일단주석 //2024.01.27  long ========================================
                }
                Program.MainForm.cboModel.Items.Add(m_strModelName + " " + m_strModelCode);
                Program.MainForm.m_ArrayModelCode[i] = m_strModelCode;

                comboBox_SelectModel.Items.Add(m_strModelCode);
            }

            comboBox_SelectModel.SelectedIndex = 0;
        }

        // 2023.10.13  long ========================================
        public void ProgramRun(string tmpPath, string sProgramName)
        {
            try
            {
                Process[] processList = Process.GetProcessesByName(sProgramName);

                if (processList.Length == 0)
                {
                    //string sDeleteProgram = Application.StartupPath + "\\" + sProgramName + ".exe";
                    string sDeleteProgram = tmpPath + "\\" + sProgramName + ".exe";

                    Process.Start(sDeleteProgram);
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.Print("[ERROR] " + ex.Message);
            }
        }



        private void button_Exit_Click(object sender, EventArgs e)
        {
            string message = "Do you want to exit this program?";
            string caption = "Question";

            // set messagebox type and return variable define
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result;

            // Displays the MessageBox.
            result = MessageBox.Show(message, caption, buttons);

            if (result == System.Windows.Forms.DialogResult.Yes)
            {
                timer_Monitoring.Stop();
                timer_Monitoring.Dispose();

                Timer_Heartbit.Stop();
                Timer_Heartbit.Dispose();

                timerDateTime.Enabled = false;
                timerDateTime.Dispose();

                //////Timer_ReadComm.Stop();
                //////Timer_ReadComm.Dispose();

                // Closes the application.
                this.Close();
                //this.Dispose();
                CGocator gocam = (CGocator)Program.MainForm.m_CamManager.Camera(0);
                if(gocam != null)
                    gocam.Disconnect(0);
                Application.Exit();
            }
        }

        //private uEye.Defines.Status InitLiveCamera()
        //{
        //    uEye.Defines.Status statusRet = uEye.Defines.Status.NO_SUCCESS;

        //    // 20180427 kgd modify
        //    // origin code
        //    // statusRet = m_Camera.Init(0, RecDisplayBox.Handle); 
        //    //statusRet = m_Camera.Init(1, RecDisplayBox.Handle); 

        //    if (statusRet != uEye.Defines.Status.SUCCESS)
        //    {
        //        MessageBox.Show("Initializing the camera failed");
        //        return statusRet;
        //    }

        //    statusRet = m_Camera.Memory.Allocate();
        //    if (statusRet != uEye.Defines.Status.SUCCESS)
        //    {
        //        MessageBox.Show("Allocating memory failed");
        //        return statusRet;
        //    }

        //    statusRet = m_Camera.Parameter.Load(Application.StartupPath + "\\CONFIG\\IDS_Camera_Param\\IDS_Live_Config.ini");

        //    // set event
        //    m_Camera.EventFrame += onFrameEvent;

        //    // KGD
        //    // 20170620 Add
        //    m_Camera.Acquisition.Stop();

        //    Int32[] memList;
        //    statusRet = m_Camera.Memory.GetList(out memList);
        //    if (statusRet != uEye.Defines.Status.Success)
        //    {
        //        MessageBox.Show("Get memory list failed: " + statusRet);
        //        Environment.Exit(-1);
        //    }

        //    statusRet = m_Camera.Memory.Free(memList);
        //    if (statusRet != uEye.Defines.Status.Success)
        //    {
        //        MessageBox.Show("Free memory list failed: " + statusRet);
        //        Environment.Exit(-1);
        //    }

        //    statusRet = m_Camera.Parameter.Load(Application.StartupPath + "\\CONFIG\\IDS_Camera_Param\\IDS_Live_Config.ini");
        //    if (statusRet != uEye.Defines.Status.Success)
        //    {
        //        MessageBox.Show("Loading parameter failed: " + statusRet);
        //    }

        //    statusRet = m_Camera.Memory.Allocate();
        //    if (statusRet != uEye.Defines.Status.SUCCESS)
        //    {
        //        MessageBox.Show("Allocate Memory failed");
        //        Environment.Exit(-1);
        //    }
        //    ////
        //    uEye.Types.SensorInfo sensorInfo;
        //    m_Camera.Information.GetSensorInfo(out sensorInfo);

        //    //RecDisplayBox.SizeMode = PictureBoxSizeMode.Normal;

        //    return statusRet;
        //}

        //private void onFrameEvent(object sender, EventArgs e)
        //{
        //    // convert sender object to our camera object
        //    uEye.Camera camera = sender as uEye.Camera;

        //    if (camera.IsOpened)
        //    {
        //        uEye.Defines.DisplayMode mode;
        //        camera.Display.Mode.Get(out mode);

        //        // only display in dib mode
        //        if (mode == uEye.Defines.DisplayMode.DiB)
        //        {
        //            Int32 s32MemID;
        //            camera.Memory.GetActive(out s32MemID);
        //            camera.Memory.Lock(s32MemID);

        //            //Bitmap bitmap;
        //            //m_Camera.Memory.ToBitmap(s32MemID, out bitmap);

        //            //if (bitmap != null && bitmap.PixelFormat != System.Drawing.Imaging.PixelFormat.Format8bppIndexed)
        //            //{
        //            //    Graphics graphics = Graphics.FromImage(bitmap);
        //            //    DoDrawing(ref graphics, s32MemID);

        //            //    graphics.Dispose();
        //            //    bitmap.Dispose();
        //            //}

        //            camera.Memory.Unlock(s32MemID);
        //            camera.Display.Render(s32MemID, m_RenderMode);
        //        }
        //    }
        //}

        private void ReadSystemInfo()
        {
            CINIFile CxIni = new CINIFile();

            CxIni.set_INI_Path(PATH.CONFIG_PATH + "\\System.ini");

            string strValue = CxIni.ReadValue("COMMON", "Name");

            if (strValue != "")
            {
                m_strMachineName = strValue;
            }

            strValue = CxIni.ReadValue("ScreenLayout", "Width");
            if (strValue != "")
            {
                m_nScreenLayout_W = Convert.ToInt16(strValue);
            }
            else
            {
                m_nScreenLayout_W = 4;
            }

            strValue = CxIni.ReadValue("ScreenLayout", "Height");
            if (strValue != "")
            {
                m_nScreenLayout_H = Convert.ToInt16(strValue);
            }
            else
            {
                m_nScreenLayout_H = 3;
            }

            strValue = CxIni.ReadValue("COMMON", "Drive");
            if (strValue != "")
            {
                m_strDrive = strValue;
            }
            else
            {
                m_strDrive = "D";
            }

            // 20180427 kgd add
            // ===========================================================================
            strValue = CxIni.ReadValue("SYSTEM", "READ_IP");
            if (strValue != "")
            {
                CGlobal.m_stOption.strRead_IP = strValue;
            }
            else
            {
                CGlobal.m_stOption.strRead_IP = "192.168.2.1";
            }

            strValue = CxIni.ReadValue("SYSTEM", "READ_PORT");
            if (strValue != "")
            {
                CGlobal.m_stOption.nRead_Port = Convert.ToInt16(strValue);
            }
            else
            {
                CGlobal.m_stOption.nRead_Port = 2000;
            }

            strValue = CxIni.ReadValue("SYSTEM", "READ_DBNUM");
            if (strValue != "")
            {
                CGlobal.m_stOption.nRead_DBNum = Convert.ToInt16(strValue);
            }
            else
            {
                CGlobal.m_stOption.nRead_DBNum = 101;
            }

            strValue = CxIni.ReadValue("SYSTEM", "WRITE_IP");
            if (strValue != "")
            {
                CGlobal.m_stOption.strWrite_IP = strValue;
            }
            else
            {
                CGlobal.m_stOption.strWrite_IP = "192.168.2.1";
            }

            strValue = CxIni.ReadValue("SYSTEM", "WRITE_PORT");
            if (strValue != "")
            {
                CGlobal.m_stOption.nWrite_Port = Convert.ToInt16(strValue);
            }
            else
            {
                CGlobal.m_stOption.nWrite_Port = 2001;
            }

            strValue = CxIni.ReadValue("SYSTEM", "WRITE_DBNUM");
            if (strValue != "")
            {
                CGlobal.m_stOption.nWrite_DBNum = Convert.ToInt16(strValue);
            }
            else
            {
                CGlobal.m_stOption.nWrite_DBNum = 100;
            }
            // ===========================================================================

            // 2023.10.13  long ========================================
            // MS SQL DEVICE_ID : SGP001(Front) SGP002(Rear) 구분 
            strValue = CxIni.ReadValue("SYSTEM", "Device_Id");
            if (strValue != "")
            {
                CGlobal.m_strDeviceId = strValue;
            }
            else
            {
                CGlobal.m_strDeviceId = "SGP002";
            }
            // 2023.10.13  long ========================================



        }

        public void ArrangeScreen(int ScreenLayout_W, int ScreenLayout_H)
        {
            int ln_ScreenWidth;
            int ln_ScreenHeight;

            ln_ScreenWidth = (this.panel_Display.Width / ScreenLayout_W);
            ln_ScreenHeight = (this.panel_Display.Height / ScreenLayout_H);

            for (int i = 0; i < (ScreenLayout_H); i++)
            {
                for (int j = 0; j < ScreenLayout_W; j++)
                {
                    /////////////CogDisplay 컨트롤 배열//////////////////////////////
                    this.cogDisplay_Array[(i * ScreenLayout_W) + j] = new Cognex.VisionPro.CogRecordDisplay(); //새로운 인스턴스를 생성한다
                    this.cog3DDisplay_Array[(i * ScreenLayout_W) + j] = new Cognex.VisionPro3D.Cog3DDisplayV2WF(); //새로운 인스턴스를 생성한다

                    // 이컨트롤을 폼에 추가한다
                    this.panel_Display.Controls.Add(this.cogDisplay_Array[(i * ScreenLayout_W) + j]);
                    this.panel_Display.Controls.Add(this.cog3DDisplay_Array[(i * ScreenLayout_W) + j]);


                    // 여기서 프로퍼티등의 필요에 따라서 설정합니다
                    this.cogDisplay_Array[(i * ScreenLayout_W) + j].Name = "cogDisplay_Array";
                    this.cogDisplay_Array[(i * ScreenLayout_W) + j].Width = ln_ScreenWidth - 1;
                    this.cogDisplay_Array[(i * ScreenLayout_W) + j].Height = ln_ScreenHeight - 16;
                    this.cogDisplay_Array[(i * ScreenLayout_W) + j].Top = i * ln_ScreenHeight;
                    this.cogDisplay_Array[(i * ScreenLayout_W) + j].Left = j * ln_ScreenWidth;
                    this.cogDisplay_Array[(i * ScreenLayout_W) + j].Visible = true;
                    this.cogDisplay_Array[(i * ScreenLayout_W) + j].VerticalScrollBar = false;
                    this.cogDisplay_Array[(i * ScreenLayout_W) + j].HorizontalScrollBar = false;
                    this.cogDisplay_Array[(i * ScreenLayout_W) + j].BackColor = Color.DimGray;
                    this.cogDisplay_Array[(i * ScreenLayout_W) + j].Tag = (i * ScreenLayout_W) + j;
                    this.cogDisplay_Array[(i * ScreenLayout_W) + j].AutoFit = true;
                    //this.cogDisplay_Array[(i * ScreenLayout_W) + j].DoubleClick += new System.EventHandler(this.cogDisplay_Main_Arr_DoubleClick); //big display


                    this.cog3DDisplay_Array[(i * ScreenLayout_W) + j].Name = "cogDisplay_Array";
                    this.cog3DDisplay_Array[(i * ScreenLayout_W) + j].Width = ln_ScreenWidth - 1;
                    this.cog3DDisplay_Array[(i * ScreenLayout_W) + j].Height = ln_ScreenHeight - 16;
                    this.cog3DDisplay_Array[(i * ScreenLayout_W) + j].Top = i * ln_ScreenHeight;
                    this.cog3DDisplay_Array[(i * ScreenLayout_W) + j].Left = j * ln_ScreenWidth;
                    this.cog3DDisplay_Array[(i * ScreenLayout_W) + j].Visible = true;
                    this.cog3DDisplay_Array[(i * ScreenLayout_W) + j].BackColor = Color.DimGray;
                    this.cog3DDisplay_Array[(i * ScreenLayout_W) + j].Tag = (i * ScreenLayout_W) + j;
                    this.cog3DDisplay_Array[(i * ScreenLayout_W) + j].FitView();
                    this.cog3DDisplay_Array[(i * ScreenLayout_W) + j].Visible = false;

                    //Label 초기화
                    this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j] = new Label();
                    this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j].Name = "lbl_CogDispNO_Arr";
                    this.panel_Display.Controls.Add(this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j]);
                    this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j].Text = String.Format("{0:##}", ((i * ScreenLayout_W) + j + 1));
                    this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j].BackColor = lbl_CogDispNO.BackColor;
                    this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j].Font = this.lbl_CogDispNO.Font;
                    this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j].Width = 21;
                    this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j].Height = 15;
                    this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j].Top = this.cogDisplay_Array[(i * ScreenLayout_W) + j].Top + this.cogDisplay_Array[i + j].Height;
                    this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j].Left = this.cogDisplay_Array[(i * ScreenLayout_W) + j].Left + 5;
                    this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j].Visible = true;
                    this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j].Tag = (i * ScreenLayout_W) + j;
                    this.label_CogDispNO_Arr[(i * ScreenLayout_W) + j].TextAlign = this.lbl_CogDispNO.TextAlign;

                    this.label_InspectionName_Arr[(i * ScreenLayout_W) + j] = new Label();
                    this.label_InspectionName_Arr[(i * ScreenLayout_W) + j].Name = "lbl_InspectionName_Arr";
                    this.panel_Display.Controls.Add(this.label_InspectionName_Arr[(i * ScreenLayout_W) + j]);
                    this.label_InspectionName_Arr[(i * ScreenLayout_W) + j].Text = "--";
                    this.label_InspectionName_Arr[(i * ScreenLayout_W) + j].BackColor = this.lbl_InspectionName.BackColor;
                    this.label_InspectionName_Arr[(i * ScreenLayout_W) + j].Font = this.lbl_InspectionName.Font;
                    this.label_InspectionName_Arr[(i * ScreenLayout_W) + j].Width = ln_ScreenWidth - 1;
                    this.label_InspectionName_Arr[(i * ScreenLayout_W) + j].Height = 15;
                    this.label_InspectionName_Arr[(i * ScreenLayout_W) + j].Top = this.cogDisplay_Array[(i * ScreenLayout_W) + j].Top + this.cogDisplay_Array[i + j].Height;
                    this.label_InspectionName_Arr[(i * ScreenLayout_W) + j].Left = this.cogDisplay_Array[(i * ScreenLayout_W) + j].Left;
                    this.label_InspectionName_Arr[(i * ScreenLayout_W) + j].Visible = true;
                    this.label_InspectionName_Arr[(i * ScreenLayout_W) + j].TextAlign = ContentAlignment.MiddleCenter;
                    this.label_InspectionName_Arr[(i * ScreenLayout_W) + j].Tag = (i * ScreenLayout_W) + j;
                }
            }

        }

        private bool InitCameras()
        {

            m_CamManager.Load_CameraList();

            if (m_CamManager.Open() == false)
            {
                return false;
            }


            return true;
        }


        // 하드 드라이브 사용량 체크
        private double GetStorageUsedSpace(string driveName)
        {
            double pTotalSpace;
            double pUsedSpace;
            double pUsedPercent;

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady && drive.Name == driveName)
                {
                    pUsedSpace = drive.TotalSize - drive.AvailableFreeSpace;
                    pTotalSpace = drive.TotalSize;
                    pUsedPercent = pUsedSpace / pTotalSpace * 100;

                    return pUsedPercent;
                }
            }
            return -1;
        }

        public void CapturePath(string strBodyNum, string strSeqNum, bool bJudge)
        {
            try
            {
                string lstr_Path;

                lstr_Path = Program.MainForm.m_strDrive + ":\\favis_CaptImage\\";
                DirectoryInfo di = new DirectoryInfo(lstr_Path);
                if (di.Exists == false)
                {
                    di.Create();
                }


                DateTime dateTimeNow = DateTime.Now;

                string lstr_Date = dateTimeNow.Year.ToString();
                lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Month);
                lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Day);

                string lstr_Time = dateTimeNow.Hour.ToString();
                lstr_Time += dateTimeNow.Minute.ToString();
                lstr_Time += dateTimeNow.Second.ToString();
                lstr_Time += "_" + dateTimeNow.Millisecond.ToString();

                lstr_Path = lstr_Path + lstr_Date + "\\";
                di = new DirectoryInfo(lstr_Path);
                if (di.Exists == false)
                {
                    di.Create();
                }

                if (bJudge == true)
                {
                    lstr_Path = lstr_Path + "OK" + "\\";
                }
                else
                {
                    lstr_Path = lstr_Path + "NG" + "\\";
                }


                di = new DirectoryInfo(lstr_Path);
                if (di.Exists == false)
                {
                    di.Create();
                }


                if (bJudge == true)
                {
                    lstr_Path = lstr_Path + strSeqNum + "_" + strBodyNum + "_" + "[" + lstr_Date + " " + lstr_Time + "]_OK" + ".jpg";
                }
                else
                {
                    lstr_Path = lstr_Path + strSeqNum + "_" + strBodyNum + "_" + "[" + lstr_Date + " " + lstr_Time + "]_NG" + ".jpg";
                }

                Program.MainForm.PrintLog("Path : " + lstr_Path);

                Program.MainForm.CaptureScreen(Program.MainForm.Size, lstr_Path);

            }
            catch (Exception ex)
            {
                Program.MainForm.PrintLog("CaptureScreen Error : " + ex.ToString());
            }
        }

        public void CaptureScreen(Size uFromSize, String uFileName)
        {
            try
            {
                //Bitmap bitmap = new Bitmap(uFromSize.Width, uFromSize.Height);
                //Graphics g = Graphics.FromImage(bitmap);
                //g.CopyFromScreen(new Point(this.Bounds.X, this.Bounds.Y), new Point(0, 0), uFromSize);
                //bitmap.Save(uFileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                # region Capture
                Graphics g = CreateGraphics();
                Bitmap bmp = new Bitmap(this.Size.Width, this.Size.Height, g);
                Graphics memoryGraphics = Graphics.FromImage(bmp);
                IntPtr dc = memoryGraphics.GetHdc();
                bool success = PrintWindow(this.Handle, dc, 0);
                if (success == true)
                {
                    memoryGraphics.ReleaseHdc(dc);
                    bmp.Save(uFileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                }
                else
                {
                    PrintLog("@@@ <~FrmMain_Capture>, PrintWindow fail");
                }
                #endregion


                //lo_Logger = new cls_Log();
                ////Log format(1:runtime log | 2:Data Log,<함수명>, 동작 Desc, tSB_AutoRun.Text = "Stop"(파라미터 및 데이터 값 나열)) 
                //lo_Logger.Log(1, "<FrmMain_Capture>, Capture Screen");

                //스크린 캡쳐 Example
                //Bitmap bitmap = new Bitmap(this.axBrowser.Width, this.axBrowser.Height);
                //Graphics g = Graphics.FromImage(bitmap);
                //g.CopyFromScreen(
                //PointToScreen(new Point(this.axBrowser.Location.X, this.axBrowser.Location.Y)), new Point(0, 0), this.axBrowser.Size);
                //String path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                //bitmap.Save(path + @"\photo\title.jpg");
            }
            catch (Exception ex)
            {
                PrintLog("@@@ <~FrmMain_Capture>, Try-Catch error! : " + ex.ToString());
            }
        }


        private void timer_Monitoring_Tick(object sender, EventArgs e)
        {

            // 드라이브 사용량 모니터링
            double pDiskUsedValue;

            pDiskUsedValue = GetStorageUsedSpace(m_strDrive + ":\\");

            if (pDiskUsedValue != -1)
            {
                if (pDiskUsedValue > 80)
                {
                    toolStripStatusLabel_Hdd.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    toolStripStatusLabel_Hdd.ForeColor = System.Drawing.Color.Black;
                }

                toolStripStatusLabel_Hdd.Text = "Drive Used [" + (int)pDiskUsedValue + "%]";
                toolStripProgressBar_Hdd.Value = (int)pDiskUsedValue;
            }

            // 현재 프로세스 메모리 사용량 모니터링 (기본 리턴값은 Byte)
            double pMemUsedValue;

            pMemUsedValue = (double)System.Diagnostics.Process.GetCurrentProcess().PrivateMemorySize64;

            if (pMemUsedValue > 0)
            {
                toolStripStatusLabel_Memory.Text = string.Format("{0:0.##}", (pMemUsedValue / 1024) / 1000) + "[MB]";
            }
            else
            {
                toolStripStatusLabel_Memory.Text = "0.0[MB]";
            }

            // 2023.10.06 long ========================================
            // I/O
            //if (Read_StartRobot() == true)
            //{
            //    labelInspectionTrigger.BackColor = Color.Red;
            //}
            //else
            //{
            //    labelInspectionTrigger.BackColor = Color.Gray;
            //}
            // 2023.10.06 long ========================================


            // 2023.10.06 long ========================================
            // tmp
            //if (Read_Stop() == true)
            //{
            //    labelComplete.BackColor = Color.Red;
            //}
            //else
            //{
            //    labelComplete.BackColor = Color.Gray;
            //}

            //labelTrigger.Text = "STEP : " + Read_StepNum().ToString();
            // 2023.10.06 long ========================================


        }

        private void timerDateTime_Tick(object sender, EventArgs e)
        {
            this.labelNow.Text = System.DateTime.Now.ToString();

            // Today count 초기화
            if (System.DateTime.Now.Hour == 6 && System.DateTime.Now.Minute == 30 && System.DateTime.Now.Second == 0)
            {
                //////m_nSeqNumber = 0;

                this.m_nCountTotal_Today = 0;
                this.m_nCountOk_Today = 0;
                this.m_nCountNg_Today = 0;

                UpdateStatistics();
                SaveStatistic();
            }

        }


        private void button_System_Click(object sender, EventArgs e)
        {
            // 폼 중복 실행 방지를 위해 열린 폼 이름으로 비교
            foreach (Form frm in Application.OpenForms)
            {
                if (frm.Name == "FormSystem")
                {
                    frm.Activate();
                    return;
                }
            }

            FormSystem frmSystem = new FormSystem();

            frmSystem.StartPosition = FormStartPosition.CenterScreen;
            frmSystem.Show();
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            m_bAuto = false;

            Thread.Sleep(200);

            if (m_frmSetup != null)
            {
                m_frmSetup.Close();
                m_frmSetup = null;
            }

            m_CamManager.Close();
            //m_Camera.Exit();

            //20230102 Kang Edit 사용 안함
            //CMVSol_DIO.CloseMVS();
            DisConnect_Siemens();
        }

        private void toolStripButton_Setup_Click(object sender, EventArgs e)
        {
            // action 20190521
            m_bReLoadModel = true;

            // 폼 중복 실행 방지를 위해 열린 폼 이름으로 비교
            foreach (Form frm in Application.OpenForms)
            {
                if (frm.Name == "FormSetup")
                {
                    frm.Activate();
                    frm.Show();
                    return;
                }
            }

            m_frmSetup.StartPosition = FormStartPosition.CenterScreen;

            m_frmSetup.Show();
        }

        private void toolStripButton_Auto_Click(object sender, EventArgs e)
        {
            if (m_bConnect_SiemensClient == false)
            {
                // Simens Comm Connect
                Connect_Siemens();
                PrintLog("Siemens Connection Error !!!");
                MessageBox.Show("Siemens Connection Error !!!");
                return;
            }


            // action 20190521
            if (m_bReLoadModel == true)
            {
                m_bReLoadModel = false;
                ReLoadModel();
            }

            Timer_Heartbit.Stop();
            //Timer_Heartbit.Dispose();

            toolStripButton_Auto.Enabled = false;
            toolStripButton_Setup.Enabled = true; //20190522 longbi ===================================
            toolStripButton_Comm.Enabled = false;
            button_Exit.Enabled = false;

            //m_bDisplay = true;

            m_bAuto = true;
            CGlobal.m_AutoRun = true; //2023.10.09  long ========================================

            Write_Init_All();

            m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.INIT;

            StartThread();

            PrintLog("Start Auto Run...");

            labelAutoStatus.Text = "Auto";
            labelAutoStatus.BackColor = Color.Lime;

            // action 20190521
            ////20180601 longbi =================
            //buttonStartLive_Click(this, null);
            //Thread.Sleep(1000);
            //buttonStopLive_Click(this, null);
            ////20180601 longbi =================

            //Timer_ReadComm.Interval = 10;
            //Timer_ReadComm.Start();
        }

        private void toolStripButton_Stop_Click(object sender, EventArgs e)
        {
            m_bAuto = false;
            CGlobal.m_AutoRun = false; // 2023.10.09  long ========================================

            toolStripButton_Auto.Enabled = true;
            toolStripButton_Setup.Enabled = true; //20190522 longbi ===================================
            toolStripButton_Comm.Enabled = true;
            button_Exit.Enabled = true;


            // vision auto
            //WriteCommDataAdd(3, 0);

            PrintLog("Stop Auto Run...");

            labelAutoStatus.Text = "Stop";
            labelAutoStatus.BackColor = Color.Red;

            labelResetAck.BackColor = Color.Gray;

            //buttonStopLive_Click(this, null);

            //CxSmartRay SmRay = (CxSmartRay)m_CamManager.Camera(0);
            //if (SmRay != null)
            //{
            //    SmRay.Stop();
            //}

            buttonStopRecord_Click(this, null);

            buttonStopLive_Click(this, null);

            CGlobal.m_stWriteData.bNG = true;

            CGlobal.m_stWriteData.bVisionReady = true;

            Timer_Heartbit.Enabled = true;

            // vision auto stop
            //WriteCommDataAdd(3, 0);
            //WriteCommData();

        }

        public void StartThread()
        {

            m_Thread_Exe = new Thread(new ThreadStart(Auto_Inspection));

            CheckForIllegalCrossThreadCalls = false;

            m_Thread_Exe.Start();

        }


        private void Init_All()
        {
            for (int i = 0; i < CONSTANT.MAX_INSPECT; i++)
            {
                m_bEachResult[i] = true;

                //cogDisplay_Array[i].Image = null;
            }

            Write_TotalResult(0);
            //Write_TotalResultNG(0);


        }

        //private void PrintLog(string strLog) //20220506 long ==================================
        public void PrintLog(string strLog)  //private void PrintLog(string strLog) //20220506 long ==================================
        {
            if (listLog.Items.Count > 500)
            {
                listLog.Items.Clear();
            }

            strLog = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + strLog;
            listLog.Items.Add(strLog);
            listLog.SelectedIndex = listLog.Items.Count - 1;

            m_Log.Write(strLog);

        }


        private bool Load_Model(int nIndex)
        {
            //if (m_Model != null)
            //{
            //    m_Model = null;
            //    GC.Collect();
            //}

            //string strModelCode = Read_Model().ToString();

            PrintLog("Model Code = " + (nIndex).ToString());

            try
            {
                // 새로운 모델 생성
                m_Model[nIndex - 1] = new CModel_Sealer((nIndex).ToString());

                m_Model[nIndex - 1].m_strName = GetModelName((nIndex).ToString());

                PrintLog("Model Name = " + m_Model[nIndex - 1].m_strName);


                if (m_Model[nIndex - 1].Load_Inspection() == false)
                {
                    return false;
                }

                PrintLog("Total Inspection = " + m_Model[nIndex - 1].Get_InspectionCount().ToString());

            }
            catch
            {
                return false;
            }

            return true;
        }

        private string GetModelName(string strCode)
        {
            string strModelName = null;
            string strModelCode = null;

            CINIFile INI = new CINIFile();

            INI.set_INI_Path(PATH.CONFIG_PATH + "\\Model\\Model_List.ini");

            int nModel = 0;

            string strValue = INI.ReadValue("COMMON", "Total");

            if (strValue != "")
            {
                nModel = Convert.ToInt16(strValue);
            }

            for (int i = 0; i < nModel; i++)
            {
                strModelName = INI.ReadValue("MODEL" + i, "NAME");
                strModelCode = INI.ReadValue("MODEL" + i, "CODE");

                if (strModelCode == strCode)
                {
                    return strModelName;
                }
            }

            return strModelName;
        }


        private void toolStripButton_Operation_Click(object sender, EventArgs e)
        {
            //m_bManual = true;
        }




        /// <summary>
        /// //////////////////////////////////////////////////////////////////////////////////////////////
        /// Digtal Input
        /// 
        public bool Read_StartRobot()
        {
            bool bRet = false;

            //if (CAdvantech_DIO.Read_Din(4, ref bRet) == false)
            //{
            //    return false;
            //}

            if (CMVSol_DIO.pci.MvsGetDIValueCh(0, 1) == true)
            {
                bRet = true;
            }

            return bRet;
        }

        //public bool Read_VisionCheckOn()
        //{
        //    bool bRet = false;

        //    if (CAdvantech_DIO.Read_Din(5, ref bRet) == false)
        //    {
        //        return false;
        //    }


        //    return bRet;
        //}

        public bool Read_Stop()
        {
            bool bRet = false;

            //if (CAdvantech_DIO.Read_Din(6, ref bRet) == false)
            //{
            //    return false;
            //}

            if (CMVSol_DIO.pci.MvsGetDIValueCh(0, 2) == true)
            {
                bRet = true;
            }

            return bRet;
        }

        public int Read_Model()
        {
            int nModel = 0;

            ReadCommData();
            nModel = CGlobal.m_stReadDataAdd.nModelNum;

            return nModel;
        }

        public int Read_StepNum()
        {
            bool[] bRet = new bool[4];
            int nStep = 0;

            for (int i = 0; i < 4; i++)
            {
                //if (CAdvantech_DIO.Read_Din(i + 7, ref bRet[i]) == false)
                //{
                //    return -1;
                //}

                if (CMVSol_DIO.pci.MvsGetDIValueCh(0, i + 3) == true)
                {
                    bRet[i] = true;
                }
                else
                {
                    bRet[i] = false;
                }

                if (bRet[i] == true)
                {
                    nStep += Convert.ToInt16(bRet[i]) * (int)Math.Pow(2, i);
                }
            }

            return nStep;
        }

        /// <summary>
        /// //////////////////////////////////////////////////////////////////////////////////////////////
        /// Digtal Output

        public void Write_VisionReady(int nValue)
        {
            if (CAdvantech_DIO.IsInit() == false)
            {
                return;
            }

            CAdvantech_DIO.Write_Dout(0, nValue);
        }

        public void Write_TotalResult(int nValue)
        {
            //if (CAdvantech_DIO.IsInit() == false)
            //{
            //    return;
            //}

            //CAdvantech_DIO.Write_Dout(1, nValue);

            WriteCommDataAdd(2, nValue);  // 2023.10.05 long ========================================
        }

        public void Write_FinishResult(int nValue)
        {
            WriteCommDataAdd(2, nValue);
        }




        public void SaveStatistic()
        {

            CINIFile IniFile = new CINIFile();

            string strPath = Application.StartupPath + "\\CONFIG\\Count.ini";
            IniFile.set_INI_Path(strPath);

            IniFile.WriteValue("Total", "Total", m_nCountTotal.ToString());
            IniFile.WriteValue("Total", "OK", m_nCountOk.ToString());
            IniFile.WriteValue("Total", "NG", m_nCountNg.ToString());

            IniFile.WriteValue("Today", "Total", m_nCountTotal_Today.ToString());
            IniFile.WriteValue("Today", "OK", m_nCountOk_Today.ToString());
            IniFile.WriteValue("Today", "NG", m_nCountNg_Today.ToString());
        }

        public void LoadStatistic()
        {

            CINIFile IniFile = new CINIFile();

            string strPath = Application.StartupPath + "\\CONFIG\\Count.ini";

            IniFile.set_INI_Path(strPath);

            string val;


            val = IniFile.ReadValue("Total", "Total");
            if (val != "")
            {
                m_nCountTotal = Convert.ToInt32(val);
            }
            else
            {
                m_nCountTotal = 0;
            }


            val = IniFile.ReadValue("Total", "OK");
            if (val != "")
            {
                m_nCountOk = Convert.ToInt32(val);
            }
            else
            {
                m_nCountOk = 0;
            }


            val = IniFile.ReadValue("Total", "NG");
            if (val != "")
            {
                m_nCountNg = Convert.ToInt32(val);
            }
            else
            {
                m_nCountNg = 0;
            }



            val = IniFile.ReadValue("Today", "Total");
            if (val != "")
            {
                m_nCountTotal_Today = Convert.ToInt32(val);
            }
            else
            {
                m_nCountTotal_Today = 0;
            }


            val = IniFile.ReadValue("Today", "OK");
            if (val != "")
            {
                m_nCountOk_Today = Convert.ToInt32(val);
            }
            else
            {
                m_nCountOk_Today = 0;
            }


            val = IniFile.ReadValue("Today", "NG");
            if (val != "")
            {
                m_nCountNg_Today = Convert.ToInt32(val);
            }
            else
            {
                m_nCountNg_Today = 0;
            }

            UpdateStatistics();
        }

        public void UpdateStatistics()
        {

            textCountTotal.Text = string.Format("{0:0,0}", m_nCountTotal);
            textCountOk.Text = string.Format("{0:0,0}", m_nCountOk);
            textCountNg.Text = string.Format("{0:0,0}", m_nCountNg);

            if (m_nCountTotal > 0)
            {
                textPercent.Text = string.Format("{0:0.00}", ((double)m_nCountOk / (double)m_nCountTotal) * 100);
            }
            else
            {
                textPercent.Text = "0.00";
            }

            textCountTotal_Today.Text = string.Format("{0:0,0}", m_nCountTotal_Today);
            textCountOk_Today.Text = string.Format("{0:0,0}", m_nCountOk_Today);
            textCountNg_Today.Text = string.Format("{0:0,0}", m_nCountNg_Today);

            if (m_nCountTotal_Today > 0)
            {
                textPercentToday.Text = string.Format("{0:0.00}", ((double)m_nCountOk_Today / (double)m_nCountTotal_Today) * 100);
            }
            else
            {
                textPercentToday.Text = "0.00";
            }

        }

        void Init_GUI()
        {
            listLog.Items.Clear();
            listLog.Items.Add("======================================================");

            labelCarType.Text = "--";
            labelBodyNum.Text = "--------";
            labelSeqNum.Text = "----";

            labelOK.Text = "--";
            labelOK.BackColor = Color.Gray;

            labelVisionResultOK.BackColor = Color.Gray;
            labelVisionResultNG.BackColor = Color.Gray;

            for (int i = 0; i < CONSTANT.MAX_INSPECT; i++)
            {
                m_bEachResult[i] = true;

                cogDisplay_Array[i].Visible = true;

                cogDisplay_Array[i].Image = null;
                cogDisplay_Array[i].StaticGraphics.Clear();

                label_InspectionName_Arr[i].BackColor = Color.RoyalBlue;
                label_InspectionName_Arr[i].Text = "--";


            }
            //2024.01.27  long ========================================
            for (int i = 0; i < CONSTANT.MAX_LableStep; i++)
            {
                m_LabelStep[i].BackColor = Color.White;
            }
            //2024.01.27  long ========================================

            Make_DateDirectory();
        }

        //////private void LoadSequeceNumber()
        //////{
        //////    CINIFile CxIni = new CINIFile();

        //////    string szValue;
        //////    string strPath = Application.StartupPath + "\\" + "Sequence.ini";

        //////    CxIni.set_INI_Path(strPath);
        //////    szValue = CxIni.ReadValue("COMMON", "Sequence");

        //////    if (szValue != "")
        //////    {
        //////        m_nSeqNumber = (Convert.ToInt32(szValue));
        //////    }
        //////    else
        //////    {
        //////        m_nSeqNumber = 0;
        //////    }
        //////}

        //////private void SaveSequeceNumber()
        //////{
        //////    CINIFile CxIni = new CINIFile();

        //////    string strPath = Application.StartupPath + "\\" + "Sequence.ini";

        //////    CxIni.set_INI_Path(strPath);
        //////    CxIni.WriteValue("COMMON", "Sequence", m_nSeqNumber.ToString());

        //////}

        public void Auto_Inspection()
        {
            bool bTotal = true;
            bool bTmpHeartBit = false;
            //int timeout;
            //bool bExit = false;

            int nStep = 1;
            int nModel = 0;
            m_StopwatchHeartbitTime.Start();
            // action 20181210
            int iHeartBitInterval = CONSTANT.INTERVAL_HEARTBIT;
            bool bHeartBitEnable = true;

            // vision auto
            WriteCommDataAdd(0, 1);

            m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.INIT;

            //20221225 Kang Edit
            CGocator gocam = (CGocator)Program.MainForm.m_CamManager.Camera(0);

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            while (m_bAuto == true)
            {
                Application.DoEvents();
                Thread.Sleep(1);

                // action 20181210
                // action HeartBit

                if(m_StopwatchHeartbitTime.ElapsedMilliseconds > CONSTANT.INTERVAL_HEARTBIT)
                {
                    Write_HeartBit();
                    m_StopwatchHeartbitTime.Reset();
                    m_StopwatchHeartbitTime.Start();
                }

                //if (bHeartBitEnable == true)
                //{
                //    if (iHeartBitInterval > 0)
                //    {
                //        iHeartBitInterval--;
                //    }
                //    else
                //    {
                //        iHeartBitInterval = CONSTANT.INTERVAL_HEARTBIT;
                //        bTmpHeartBit = Write_HeartBit();
                //    }
                //}

                if(AutoRunTest)
                {
                    AutoRunTest = false;

                    labelReset.BackColor = Color.LimeGreen;
                    //labelRobotMove.BackColor = Color.Gray;

                    //20180601 longbi =================
                    buttonStartLive_Click(this, null);
                    //20180601 longbi =================

                    PrintLog("  ");
                    PrintLog("=================================================");
                    PrintLog("Reset Vision......");

                    WriteCommDataAdd(0, 0);
                    m_nCurStep = 0;
                    nStep = 1;
                    bTotal = true;
                    PrintLog("RESET_DATA, Out(Init) Vision Result.");
                    
                    gocam.GetQueueClear();


                    m_nModelNum = 0;

                    nModel = CGlobal.m_stReadDataAdd.nModelNum; // Read_Model();
                                                                // 2023.10.04 long ========================================
                    nModel = Convert.ToInt32(comboBox_SelectModel.SelectedText);
                    //nModel = Read_Model(); 원본 주석 // 2023.10.04 long ========================================

                    //test

                    m_nModelNum = nModel;
                    // tmp
                    // nModel = 3;

                    Init_GUI();

                    if (nModel <= 0 || nModel > CONSTANT.MAX_MODEL)
                    {
                        PrintLog("Model = " + (nModel).ToString());
                        PrintLog("@@@ => Failed to Load model.....");

                        // error
                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.ERROR_PROCESSING;
                    }

                    // action 20190521
                    Load_Model(nModel);

                    Load_LabelPosition(nModel.ToString());

                    //2024.01.26  long ========================================
                    Load_Position(nModel.ToString());
                    //2024.01.26  long ========================================


                    //nModel = 2;
                    //Load_Model(2);

                    PrintLog("Loading model completed....!");

                    string strData = CGlobal.m_stReadDataAdd.strBodyNumber;
                    PrintLog(strData);

                    if (strData == null || strData == "" || strData.Length < 10)
                    {
                        m_strBodyNumber = DateTime.Now.ToString("yyyyMMddHHmmss");
                    }
                    else
                    {
                        m_strBodyNumber = strData;  //.Substring(4, 6);
                        if (m_strBodyNumber == "\0\0\0\0\0\0\0\0\0\0")
                        {
                            m_strBodyNumber = DateTime.Now.ToString("yyyyMMddHHmmss");
                        }
                    }

                    strData = CGlobal.m_stReadDataAdd.strSeqNumber;

                    if (strData == null || strData == "" || strData.Length < 4)
                    {
                        m_nSeqNumber = "0000";
                    }
                    else
                    {
                        m_nSeqNumber = strData;
                        if (m_nSeqNumber == "\0\0\0\0")
                        {
                            m_nSeqNumber = "0000";
                        }
                    }

                    // action ?
                    //20180531 model Number 33 일때 Error longbi ===============================
                    if (nModel >= 1)
                    {
                        labelCarType.Text = m_Model[nModel - 1].m_strName;
                        PrintLog("CarType = " + m_Model[nModel - 1].m_strCode + ", BodyNum = " + m_strBodyNumber + ", SeqNum = " + labelSeqNum.Text);

                    }

                    //20180531 model Number 33 일때 Error longbi ===============================

                    labelBodyNum.Text = m_strBodyNumber;
                    labelSeqNum.Text = m_nSeqNumber;

                    m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.IN_CHECK_ON_START;

                }


                switch (m_iStepAutoRun)
                {
                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.INIT:
                        labelRobotMove.BackColor = Color.Gray;
                        //labelPass.BackColor = Color.Gray;
                        PrintLog("INIT, IN(On) Check Reset");
                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.IN_CHECK_OFF_ALL;
                        break;
                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

                    case (int)ENUM_STEP_AUTONUM.IN_CHECK_OFF_ALL:
                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.IN_CHECK_ON_RESET;
                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.IN_CHECK_ON_RESET:

                        if (ReadCommData() == true)
                        {
                            //CGlobal.m_stReadDataAdd.nModelNum = 41; //test
                            if (CGlobal.m_stReadDataAdd.nReset == 1)
                            {
                                labelReset.BackColor = Color.LimeGreen;
                                //labelRobotMove.BackColor = Color.Gray;

                                //20180601 longbi =================
                                buttonStartLive_Click(this, null);
                                //20180601 longbi =================

                                PrintLog("  ");
                                PrintLog("=================================================");
                                PrintLog("Reset Vision......");

                                m_nModelNum = 0;

                                m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.RESET_DATA;
                            }
                        }
                        else
                        {
                            //error
                            m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.ERROR_PROCESSING;
                        }
                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.RESET_DATA:
                        WriteCommDataAdd(0, 0);
                        m_nCurStep = 0;
                        nStep = 1;

                        //gocam.GetQueueClear();
                        
                        bTotal = true;
                        PrintLog("RESET_DATA, Out(Init) Vision Result.");

                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.LOAD_MODEL;
                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.LOAD_MODEL:
                        // 2023.10.04 long ========================================
                        bool bCheck = true;

                        ReadCommData();
                        nModel = CGlobal.m_stReadDataAdd.nModelNum;
                        if (nModel < 10)
                        {
                            m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.LOAD_MODEL;
                            break;

                        }
 

                        //nModel = CGlobal.m_stReadDataAdd.nModelNum; // Read_Model();
                        // 2023.10.04 long ========================================

                        //nModel = Read_Model(); 원본 주석 // 2023.10.04 long ========================================

                        //test

                        m_nModelNum = nModel;
                        // tmp
                        // nModel = 3;

                        Init_GUI();

                        if (nModel <= 0 || nModel > CONSTANT.MAX_MODEL)
                        {
                            PrintLog("Model = " + (nModel).ToString());
                            PrintLog("@@@ => Failed to Load model.....");

                            // error
                            m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.ERROR_PROCESSING;
                        }

                        // action 20190521
                        Load_Model(nModel);

                        Load_LabelPosition(nModel.ToString());

                        //2024.01.26  long ========================================
                        Load_Position(nModel.ToString());
                        //2024.01.26  long ========================================


                        //nModel = 2;
                        //Load_Model(2);

                        PrintLog("Loading model completed....!");

                        string strData = CGlobal.m_stReadDataAdd.strBodyNumber;
                        PrintLog(strData);

                        if (strData == null || strData == "" || strData.Length < 10)
                        {
                            m_strBodyNumber = DateTime.Now.ToString("yyyyMMddHHmmss");
                        }
                        else
                        {
                            m_strBodyNumber = strData;  //.Substring(4, 6);
                            if (m_strBodyNumber == "\0\0\0\0\0\0\0\0\0\0")
                            {
                                m_strBodyNumber = DateTime.Now.ToString("yyyyMMddHHmmss");
                            }
                        }

                        strData = CGlobal.m_stReadDataAdd.strSeqNumber;

                        if (strData == null || strData == "" || strData.Length < 4)
                        {
                            m_nSeqNumber = "0000";
                        }
                        else
                        {
                            m_nSeqNumber = strData;
                            if (m_nSeqNumber == "\0\0\0\0")
                            {
                                m_nSeqNumber = "0000";
                            }
                        }

                        // action ?
                        //20180531 model Number 33 일때 Error longbi ===============================
                        if (nModel >= 1)
                        {
                            labelCarType.Text = m_Model[nModel - 1].m_strName;
                            PrintLog("CarType = " + m_Model[nModel - 1].m_strCode + ", BodyNum = " + m_strBodyNumber + ", SeqNum = " + labelSeqNum.Text);

                        }

                        //20180531 model Number 33 일때 Error longbi ===============================

                        labelBodyNum.Text = m_strBodyNumber;
                        labelSeqNum.Text = m_nSeqNumber;


                        //20221225 Kang Edit
                        //Program.MainForm.StartRecord(Program.MainForm.m_nSeqNumber + "_" + labelCarType.Text + "_" + Program.MainForm.m_strBodyNumber);

                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.OUT_ON_ACK;
                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.OUT_ON_ACK:
                        //WriteCommDataAdd(1, 1); 주석 // 2023.10.05 long ========================================
                        labelResetAck.BackColor = Color.LimeGreen;

                        PrintLog("OUT_ON, Reset ACK");

                        //Thread.Sleep(3000); 주석 // 2023.10.05 long ========================================

                        //WriteCommDataAdd(1, 0); 주석 // 2023.10.05 long ========================================
                        labelResetAck.BackColor = Color.Gray;
                        PrintLog("OUT_OFF, Reset ACK");


                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.IN_CHECK_OFF_RESET_ON_MOVE;

                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.IN_CHECK_OFF_RESET_ON_MOVE:
                        if (ReadCommData() == true)
                        {
                            if (CGlobal.m_stReadDataAdd.nReset == 1)
                            {
                                buttonStopLive_Click(this, null);

                                PrintLog("Check Reset On!!");

                                m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.IN_CHECK_ON_RESET;
                            }
                            else
                            {
                                if (CGlobal.m_stReadDataAdd.nReset == 0 && CGlobal.m_stReadDataAdd.nMove == 1)
                                {
                                    labelReset.BackColor = Color.Gray;
                                    labelRobotMove.BackColor = Color.LimeGreen;

                                    PrintLog("Move Robot......");

                                    m_TransTime = DateTime.Now;

                                    m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.RUN_IDS_RECORD;
                                }
                            }
                        }
                        else
                        {
                            //error
                            m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.ERROR_PROCESSING;
                        }
                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.RUN_IDS_RECORD:
                        PrintLog("RUN_IDS_RECORD, Start Record On....");
                        //buttonStartRecord_Click(this, null);

                        PrintLog("Wainting Vision Start(Trigger) On....");
                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.IN_CHECK_ON_START;
                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.IN_CHECK_ON_START:
                        //PKC
                        //if (Read_StartRobot() == true)
                        if (ReadCommData() == true)
                        {

                            if (CGlobal.m_stReadDataAdd.nReset == 1)
                            {
                                buttonStopRecord_Click(this, null);

                                buttonStopLive_Click(this, null);

                                PrintLog("Check Reset On!!");

                                m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.IN_CHECK_ON_RESET;
                            }
                            else
                            {
                                if (CGlobal.m_stReadDataAdd.nTrigger == 1)
                                {
                                    labelRobotMove.BackColor = Color.Gray;

                                    labelInspectionTrigger.BackColor = Color.LimeGreen;
                                    labelInspectionTrigger.Refresh();

                                    PrintLog("Vision Check On!!");

                                    //20221225 Kang Edit
                                    if (gocam.IsConnected() == false)
                                    {
                                        Program.MainForm.PrintLog("@@@ [Exit] Gocator is disconneted!!...");
                                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.ERROR_PROCESSING;
                                    }
                                    else
                                    {
                                        gocam.Flush();
                                        Program.MainForm.PrintLog("StartSensor befor = " + m_Stopwatch.Elapsed.ToString() + " : "+ m_Stopwatch.ElapsedMilliseconds.ToString());
                                        gocam.StartSensor();

                                        Program.MainForm.PrintLog("StartSensor after = " + m_Stopwatch.Elapsed.ToString() + " : " + m_Stopwatch.ElapsedMilliseconds.ToString());
                                        Program.MainForm.PrintLog("[PLC >> VISION] Start Signal");

                                        bHeartBitEnable = false;

                                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.GRAB_COMPLETE;
                                    }

                                }
                            }

                        }
                        else
                        {
                            //error
                            m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.ERROR_PROCESSING;
                        }
                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.GRAB_COMPLETE:

                        TimeSpan tt = DateTime.Now - m_TransTime;

                        if (tt.Seconds > 180)
                        {
                            PrintLog("timeover(120 seconds) => Stop recording....!");
                            // 동영상 녹화 중지!!
                            //buttonStopLive_Click(this, null);
                            buttonStopRecord_Click(this, null);
                        }

                        //20221225 Kang Edit
                        if (gocam.GetQueueCount() > 0)
                        {
                            PrintLog("Step" + nStep + " : Grab");
                            m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.RUN_INSPECTION;
                        }

                        //m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.RUN_INSPECTION;

                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.RUN_INSPECTION:



                        if (ReadCommData() == true)

                            if (nStep > CONSTANT.MAX_INSPECT)
                            {
                                PrintLog("==============================, STEP" + (nStep));
                                nStep = CONSTANT.MAX_INSPECT;
                            }

                        PrintLog("STEP" + (nStep));

                        m_nCurStep = nStep;

                        //20221225 Kang Edit
                        if (gocam.IsConnected() == false)
                        {
                            Program.MainForm.PrintLog("@@@ [Exit] Gocator is disconneted!!...");
                            m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.ERROR_PROCESSING;
                        }


                        ////2023.10.05 long ========================================
                        ////주석 
                        //int timeout = 400;  //촬영 시간   //200-> 300으로 변경// 2023.10.05 long ========================================

                        //while (timeout > 0)
                        //{
                        //    if (gocam.GetQueueCount() > 0)
                        //    {
                        //        break;
                        //    }

                        //    //System.Threading.Thread.Sleep(10); //주석 //2023.10.06 long ========================================

                        //    timeout--;
                        //}
                        ////2023.10.05 long ========================================



                        if (gocam.GetQueueCount() <= 0)
                        {
                            m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.GRAB_COMPLETE;

                            break;
                        }

                        cur_image = gocam.Acquire_3DImage();

                        if (cur_image == null)
                        {
                            m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.GRAB_COMPLETE;

                            break;
                        }



                        m_Image16Range[nStep - 1] = cur_image.RangeImage.Copy();

                        m_CogImage = cur_image.Heightmap;
                        //nModel = Read_Model();
                        // Run Inspection
                        CInspect_Sealer inspect = (CInspect_Sealer)m_Model[nModel - 1].Get_Inspection(nStep - 1);

                        inspect.m_Display = cogDisplay_Array[nStep - 1];

                        cogDisplay_Array[nStep - 1].Image = m_CogImage.CopyBase(CogImageCopyModeConstants.CopyPixels);

                        cogDisplay_Array[nStep - 1].StaticGraphics.Clear();

                        Cog3DRangeImageGraphic rImgG = new Cog3DRangeImageGraphic((CogImage16Range)m_Image16Range[nStep - 1]);

                        cog3DDisplay_Array[nStep - 1].Add(rImgG);
                        cog3DDisplay_Array[nStep - 1].FitView();

                        PrintLog("STEP" + (nStep) + " inspect.Run enter");

                        inspect.m_Display.DrawingEnabled = false;
                        bool bRet = inspect.Run(m_CogImage);
                        inspect.m_Display.DrawingEnabled = true;




                        PrintLog("STEP" + (nStep) + " inspect.Run exit");
                        PrintLog("STEP" + (nStep) + " SaveRawImage enter");
                        SaveRawImage(bRet, nStep, m_Image16Range[nStep - 1], m_CogImage);
                        PrintLog("STEP" + (nStep) + " SaveRawImage exit");

                        if (bRet == true)
                        {
                            if (inspect.m_bUse == false)
                            {
                                label_InspectionName_Arr[nStep - 1].BackColor = Color.Yellow;
                                label_InspectionName_Arr[nStep - 1].Text = "Step" + (nStep).ToString() + "_" + " Result = " + "Pass";
                                PrintLog("Step" + (nStep).ToString() + "_" + " Result = " + "Pass");
                                bRet = true;
                                m_LabelStep[m_nCurStep - 1].BackColor = Color.Yellow;
                            }
                            else
                            {
                                label_InspectionName_Arr[nStep - 1].BackColor = Color.Lime;
                                label_InspectionName_Arr[nStep - 1].Text = "Step" + (nStep).ToString() + "_" + " Result = " + "OK";
                                PrintLog("Step" + (nStep).ToString() + "_" + " Result = " + "Pass");

                                m_LabelStep[m_nCurStep - 1].BackColor = Color.Lime;
                            }


                        }
                        else
                        {
                            if (inspect.m_bUse == false)
                            {
                                label_InspectionName_Arr[nStep - 1].BackColor = Color.Yellow;
                                label_InspectionName_Arr[nStep - 1].Text = "Step" + (nStep).ToString() + "_" + " Result = " + "Pass";
                                PrintLog("Step" + (nStep).ToString() + "_" + " Result = " + "Pass");
                                bRet = true;
                                m_LabelStep[m_nCurStep - 1].BackColor = Color.Yellow;
                            }
                            else
                            {
                                label_InspectionName_Arr[nStep - 1].BackColor = Color.Red;
                                label_InspectionName_Arr[nStep - 1].Text = "Step" + (nStep).ToString() + "_" + " Result = " + "NG";
                                PrintLog("Step" + (nStep).ToString() + "_" + " Result = " + "NG");

                                m_LabelStep[m_nCurStep - 1].BackColor = Color.Red;
                            }
                        }

                        m_bEachResult[nStep - 1] = m_bEachResult[nStep - 1] & bRet;

                        bTotal = bTotal & m_bEachResult[m_nCurStep - 1];

                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.IN_CHECK_OFF_START;

                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.IN_CHECK_OFF_START:
                        //if (Read_StartRobot() == false)
                        if (ReadCommData() == true)
                        {

                            //if (CGlobal.m_stReadDataAdd.nTrigger == 0 && gocam.GetQueueCount() == 0)
                            if (CGlobal.m_stReadDataAdd.nTrigger == 0)
                            {
                                
                                labelInspectionTrigger.BackColor = Color.Gray;
                                //20221225 Kang Edit
                                //gocam.StopSensor();

                                Program.MainForm.PrintLog("[PLC >> VISION] Trigger off");

                                // 2023.10.05 long ========================================
                                // 주석
                                //if (gocam.GetQueueCount() > 0)
                                //{
                                //    m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.GRAB_COMPLETE;
                                //}
                                //else
                                //{
                                //    bHeartBitEnable = true;
                                //    m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.IN_CHECK_ON_STOP;
                                //}

                                bHeartBitEnable = true;
                                //20240201 Test
                                int timeout = 400;
                                while (timeout >= 0)
                                {
                                    if (gocam.GetQueueCount() > 0)
                                    {
                                        break;
                                    }

                                    System.Threading.Thread.Sleep(10);
                                    timeout--;
                                }


                                //20240201 Test
                                if (gocam.GetQueueCount() > 0)
                                {
                                    gocam.StopSensor();
                                    nStep++;
                                    m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.GRAB_COMPLETE;
                                }
                                else
                                {
                                    gocam.StopSensor();
                                    m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.IN_CHECK_ON_STOP;
                                }
                                //20240201 Test

                                //m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.IN_CHECK_ON_STOP;
                                // 2023.10.05 long ========================================

                            }
                            else
                            {
                                nStep++;

                                // action 20181210
                                bTmpHeartBit = Write_HeartBit();

                                m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.GRAB_COMPLETE;
                            }
                        }
                        else
                        {
                            //error
                            m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.ERROR_PROCESSING;
                        }
                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.IN_CHECK_ON_STOP:
                        // ?????????????????????????????
                        //////if (Read_Stop() == true)
                        //{
                        //20240201 Test
                        gocam.GetQueueClear();


                        PrintLog("IN_CHECK_ON_STOP, IN(ON) Stop.");

                        // 동영상 녹화 중지!!                            
                        buttonStopRecord_Click(this, null);

                        // OFF RESET ACK
                        //WriteCommDataAdd(1, 0); 주석 // 2023.10.05 long ========================================
                        labelResetAck.BackColor = Color.Gray;
                        PrintLog("OUT, Reset ACK");

                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.OUT_ON_JUDGMENT;
                        //}
                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.OUT_ON_JUDGMENT:
                        TimeSpan tact = DateTime.Now - m_TransTime;
                        toolStripStatusLabel_TaskTime.Text = "Tact time = " + tact.Seconds.ToString();


                        // 2023.10.11  long ========================================
                        CGlobal.strInspectionYearDateTime = DateTime.Now.ToString("yyyyMMddHHmmss");


                        m_nCountTotal++;
                        m_nCountTotal_Today++;

                        if (bTotal == true)
                        {
                            CGlobal.m_strTotalOkNg = "P";  // 2023.10.11  long ========================================
                            CGlobal.m_DeviceOkNg = "P";    // 2023.10.11  long ========================================


                            Write_TotalResult(1);

                            labelVisionResultOK.BackColor = Color.LimeGreen;
                            labelVisionResultNG.BackColor = Color.Gray;

                            labelOK.Text = "OK";
                            labelOK.BackColor = Color.Lime;

                            PrintLog("Total Result : OK");

                            m_nCountOk++;
                            m_nCountOk_Today++;
                        }
                        else
                        {
                            CGlobal.m_strTotalOkNg = "F";  // 2023.10.11  long ========================================
                            CGlobal.m_DeviceOkNg = "F";    // 2023.10.11  long ========================================


                            if (m_bPassSW == true || CGlobal.m_stReadDataAdd.nPass == 1)
                            {
                                Write_TotalResult(1);
                                labelOK.Text = "PASS";
                                labelOK.BackColor = Color.Yellow;

                                PrintLog("Total Result : PASS");

                                m_nCountNg++;
                                m_nCountNg_Today++;

                                labelPass.BackColor = Color.Red;
                            }
                            else
                            {
                                if (Program.MainForm.chk_Pass.Checked == true)
                                {
                                    Write_TotalResult(1);
                                }
                                else
                                {
                                    Write_TotalResult(2);
                                }


                                labelVisionResultOK.BackColor = Color.Gray;
                                labelVisionResultNG.BackColor = Color.Red;

                                labelOK.Text = "NG";
                                labelOK.BackColor = Color.Red;

                                PrintLog("Total Result : NG");

                                m_nCountNg++;
                                m_nCountNg_Today++;

                                labelPass.BackColor = Color.Gray;
                            }

                        }

                        // 2023.10.05 long ========================================
                        Thread.Sleep(1500);
                        Write_TotalResult(0); // 신호 끊어준다
                        // 2023.10.05 long ========================================

                        //Statistics
                        UpdateStatistics();
                        SaveStatistic();

                        //스크린 캡춰
                        //m_Model[nModel - 1].CaptureScreen(labelBodyNum.Text, labelSeqNum.Text, bTotal);
                        //m_Model[nModel - 1].CaptureScreen(m_strBodyNumber, m_nSeqNumber, bTotal);

                        Thread.Sleep(500);
                        CapturePath(m_strBodyNumber, m_nSeqNumber, bTotal);

                        // action
                        buttonStopLive_Click(this, null);


                        CmMsSql.DB_Insert(); // 2023.10.11  long ========================================



                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.INIT;
                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case (int)ENUM_STEP_AUTONUM.ERROR_PROCESSING:
                        PrintLog("ERROR_PROCESSING, Error!!!!");

                        toolStripButton_Stop_Click(this, null);
                        break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    default:
                        PrintLog("Error, default");
                        m_iStepAutoRun = (int)ENUM_STEP_AUTONUM.ERROR_PROCESSING;
                        break;

                }



            }

        }

        private void buttonResetToday_Click(object sender, EventArgs e)
        {
            m_nCountTotal_Today = 0;
            m_nCountOk_Today = 0;
            m_nCountNg_Today = 0;

            UpdateStatistics();
            SaveStatistic();
        }

        private void buttonResetTotal_Click(object sender, EventArgs e)
        {
            m_nCountTotal_Today = 0;
            m_nCountOk_Today = 0;
            m_nCountNg_Today = 0;

            m_nCountTotal = 0;
            m_nCountOk = 0;
            m_nCountNg = 0;


            UpdateStatistics();
            SaveStatistic();
        }

        //public void StartRecord(string strFilename)
        //{
        //    if (m_Camera == null)
        //    {
        //        return;
        //    }

        //    string lstr_Path;

        //    lstr_Path = "D:\\favi_Avi\\";
        //    DirectoryInfo di = new DirectoryInfo(lstr_Path);
        //    if (di.Exists == false)
        //    {
        //        di.Create();
        //    }

        //    DateTime dateTimeNow = DateTime.Now;

        //    string lstr_Date = String.Format("{0:0000}", dateTimeNow.Year);
        //    lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Month);
        //    lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Day);

        //    string lstr_Time = String.Format("{0:00}", dateTimeNow.Hour);
        //    lstr_Time += String.Format("{0:00}", dateTimeNow.Minute);
        //    lstr_Time += String.Format("{0:00}", dateTimeNow.Second);

        //    lstr_Path = lstr_Path + lstr_Date + "\\";
        //    di = new DirectoryInfo(lstr_Path);
        //    if (di.Exists == false)
        //    {
        //        di.Create();
        //    }

        //    string fileName = lstr_Path + strFilename + "_" + lstr_Time + ".avi";

        //    uEye.Defines.Status statusRet = uEye.Defines.Status.Success;

        //    statusRet = m_Camera.Video.Start(fileName);
        //}

        private void buttonStartLive_Click(object sender, EventArgs e)
        {
            //uEye.Defines.Status statusRet;
            //// start capture
            //statusRet = m_Camera.Acquisition.Capture();
            //if (statusRet != uEye.Defines.Status.SUCCESS)
            //{
            //    //MessageBox.Show("Starting live video failed");
            //    PrintLog("@@@ Starting live video failed");
            //}
            //else
            //{
            //    // everything is ok
            //    //m_IsLive = true;

            //}

            //uEye.Defines.DisplayMode displayMode;

            //m_Camera.Display.Mode.Get(out displayMode);
        }

        private void buttonStopLive_Click(object sender, EventArgs e)
        {
            //uEye.Defines.Status statusRet;

            //statusRet = m_Camera.Acquisition.Stop();
        }

        //private void buttonStartRecord_Click(object sender, EventArgs e)
        //{

        //    string lstr_Path;

        //    lstr_Path = Program.MainForm.m_strDrive + ":\\favis_Avi\\";
        //    DirectoryInfo di = new DirectoryInfo(lstr_Path);
        //    if (di.Exists == false)
        //    {
        //        di.Create();
        //    }

        //    DateTime dateTimeNow = DateTime.Now;    //Global_Variables.mo_VisionSetting.m_StartTime; 

        //    string lstr_Date = String.Format("{0:0000}", dateTimeNow.Year);
        //    lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Month);
        //    lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Day);

        //    string lstr_Time = String.Format("{0:00}", dateTimeNow.Hour);
        //    lstr_Time += String.Format("{0:00}", dateTimeNow.Minute);
        //    lstr_Time += String.Format("{0:00}", dateTimeNow.Second);
        //    //lstr_Time += "_" + dateTimeNow.Millisecond.ToString();

        //    lstr_Path = lstr_Path + lstr_Date + "\\";
        //    di = new DirectoryInfo(lstr_Path);
        //    if (di.Exists == false)
        //    {
        //        di.Create();
        //    }


        //    string fileName = lstr_Path + "_" + m_nSeqNumber.ToString() + "_" +  labelCarType.Text + "_" + m_strBodyNumber + ".avi";

        //    uEye.Defines.Status statusRet = uEye.Defines.Status.Success;

        //    statusRet = m_Camera.Video.Start(fileName);
        //}

        private void buttonStopRecord_Click(object sender, EventArgs e)
        {
            //uEye.Defines.Status statusRet = uEye.Defines.Status.Success;

            //statusRet = m_Camera.Video.Stop();
        }

        public void Make_DateDirectory()
        {
            string lstr_Path;

            lstr_Path = Program.MainForm.m_strDrive + ":\\favis_RawImage\\";
            DirectoryInfo di = new DirectoryInfo(lstr_Path);
            if (di.Exists == false)
            {
                di.Create();
            }

            DateTime dateTimeNow = m_TransTime;    //Global_Variables.mo_VisionSetting.m_StartTime; 

            string lstr_Date = String.Format("{0:0000}", dateTimeNow.Year);
            lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Month);
            lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Day);

            lstr_Path = lstr_Path + lstr_Date + "\\";
            di = new DirectoryInfo(lstr_Path);
            if (di.Exists == false)
            {
                di.Create();
            }
        }

        public void SaveRawImage(bool bResult, int nStep, ICogImage cog3DImage, ICogImage cogImage)
        {
            string lstr_Path;
            int tmpindex1 = 0;
            int tmpindex2 = 0;

            lstr_Path = Program.MainForm.m_strDrive + ":\\favis_RawImage\\";
            DirectoryInfo di = new DirectoryInfo(lstr_Path);
            if (di.Exists == false)
            {
                di.Create();
            }

            DateTime dateTimeNow = m_TransTime;    //Global_Variables.mo_VisionSetting.m_StartTime; 

            string lstr_Date = String.Format("{0:0000}", dateTimeNow.Year);
            lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Month);
            lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Day);

            lstr_Path = lstr_Path + lstr_Date + "\\";
            di = new DirectoryInfo(lstr_Path);
            if (di.Exists == false)
            {
                di.Create();
            }

            if (bResult == true)
            {
                lstr_Path = lstr_Path + "OK" + "\\" + labelCarType.Text + "\\";
            }
            else
            {
                lstr_Path = lstr_Path + "NG" + "\\" + labelCarType.Text + "\\";
            }

            di = new DirectoryInfo(lstr_Path);
            if (di.Exists == false)
            {
                di.Create();
            }


            // 2023.10.08  long ========================================

            //m_nSeqNumber = CGlobal.m_stReadDataAdd.strSeqNumber;
            //m_strBodyNumber = CGlobal.m_stReadDataAdd.strBodyNumber;

            //// 2023.10.09  long ========================================
            //tmpindex1 = m_nSeqNumber.IndexOf("\0");
            //if (tmpindex1 == 0) // 찾으면
            //{
            //    m_nSeqNumber = "0000";
            //}
            //if (tmpindex1 == 1) // 찾으면
            //{
            //    m_nSeqNumber = "0000";
            //}
            //if (tmpindex1 > 0) // 찾으면
            //{
            //    m_nSeqNumber = m_nSeqNumber.Substring(0, tmpindex1 - 1);
            //}
            //// 2023.10.09  long ========================================


            //// 2023.10.09  long ========================================
            //tmpindex2 = m_strBodyNumber.IndexOf("\0"); //이게 안된네
            //if (tmpindex1 == 0) // 찾으면
            //{
            //    m_strBodyNumber = DateTime.Now.ToString("yyyy-MM-dd-HHmmss");
            //}
            //if (tmpindex1 == 1) // 찾으면
            //{
            //    m_strBodyNumber = DateTime.Now.ToString("yyyy-MM-dd-HHmmss");
            //}
            //if (tmpindex1 > 0) // 찾으면
            //{
            //    m_strBodyNumber = m_strBodyNumber.Substring(0, tmpindex1 - 1);
            //}
            //// 2023.10.09  long ========================================



            //if (m_nSeqNumber == "\0\0\0\0" || m_nSeqNumber == "    " ||  m_nSeqNumber == null)
            //{
            //    m_nSeqNumber = "0000";
            //}
            //if (m_strBodyNumber == "" || m_strBodyNumber == null)
            //{
            //    m_strBodyNumber = DateTime.Now.ToString("yyyyMMddHHmmss");
            //}

            // 2023.10.09  long ========================================
            //"D:\\favis_RawImage\\2023-10-09\\OK\\SP2c\\\0\0\0\0_SP2c_TTTTTTTTTT\\" 
            //TJW119059\0  9자리 바디넘버 
            // 시퀀스 "\0\0\0\0"  (없을때 공백일대 =="\0\0\0\0" )

            //"D:\\favis_RawImage\\2023-10-09\\OK\\SP2c\\1863_SP2c_TJW119059\0\\"
            // TJW119059\0\ (바디넘버가 \0\ 일때 처리)
            // 2023.10.09  long ========================================
            //lstr_Path = lstr_Path + m_nSeqNumber + "_" + labelCarType.Text + "_" + m_strBodyNumber + "\\";   여기서 Error

            lstr_Path = lstr_Path + m_nSeqNumber + "_" + labelCarType.Text + "_" + m_strBodyNumber + "\\";

            di = new DirectoryInfo(lstr_Path);

            if (di.Exists == false)
            {
                di.Create();
            }

            CImageFile f = new CImageFile();

            if (cog3DImage.ToString() == "Cognex.VisionPro.CogImage16Range")
            {
                ICogRecord recordDefects = new CogRecord("Image",
                                          typeof(CogImage16Range),
                                          CogRecordUsageConstants.Input,
                                          false,
                                          cog3DImage,
                                          "Image");

                //cogRecordDisplay1.Record = recordDefects;
                cog3DImage = (ICogImage)recordDefects.Content;


            }

            string strPath = "";

            if (bResult == true)
            {
                if (cog3DImage.ToString() == "Cognex.VisionPro.CogImage16Range")
                {
                    strPath = lstr_Path + "Step" + nStep + "_" + "_OK.cdb";
                }

            }
            else
            {
                if (cog3DImage.ToString() == "Cognex.VisionPro.CogImage16Range")
                {
                    strPath = lstr_Path + "Step" + nStep + "_" + "_NG.cdb";
                }

            }

            f.Save_ImageFile(strPath, cog3DImage);

            if (bResult == true)
            {
                strPath = lstr_Path + "Step" + nStep + "_" + "_OK.png";
            }
            else
            {
                strPath = lstr_Path + "Step" + nStep + "_" + "_NG.png";
            }

            f.Save_ImageFile(strPath, cogImage);
        }

        private void toolStripButton_Comm_Click(object sender, EventArgs e)
        {
            // 폼 중복 실행 방지를 위해 열린 폼 이름으로 비교
            //foreach (Form frm in Application.OpenForms)
            //{
            //    if (frm.Name == "FormSetup")
            //    {
            //        frm.Activate();
            //        frm.Show();
            //        return;
            //    }
            //}

            if (m_bAuto == false)
            {
                m_frmComm = new FormComm();

                m_frmComm.StartPosition = FormStartPosition.CenterScreen;

                m_frmComm.Show();
            }
            else
            {
                PrintLog("Warning, Auto Start!!!!");
            }
        }

        // 20180427 kgd add
        #region Simens Comm

        public bool Connect_Siemens()
        {
            bool bResult = true;

            try
            {
                // 20180427 kgd modify

                // origin code
                string strIP_Read = CGlobal.m_stOption.strRead_IP;
                int nPort_Read = CGlobal.m_stOption.nRead_Port;

                string strIP_Write = CGlobal.m_stOption.strWrite_IP;
                int nPort_Write = CGlobal.m_stOption.nWrite_Port;

                int nResult;
                //string strMsg = "";
                string strSiemensMsg = "";

                nResult = m_SiemensClient.ConnectTo(strIP_Read, 0, 2);

                strSiemensMsg = GetSiemensMessage(nResult);

                if (nResult != 0 || strSiemensMsg != "OK")
                {
                    bResult = false;
                    m_bConnect_SiemensClient = false;
                    PrintLog("Siemens Connection Error !!!");
                }
                else
                {
                    m_bConnect_SiemensClient = true;
                    PrintLog("Success to Connection Siemens!");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                bResult = false;
                m_bConnect_SiemensClient = false;
            }

            return bResult;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 29
         *
         *	@func			DisConnect_Socket() 
         *	@para		    없음
         *	@return		    bool        : 처리 결과
         *	@description    Socket 연결 해제
        */
        public bool DisConnect_Siemens()
        {
            bool bResult = true;

            try
            {
                m_SiemensClient.Disconnect();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                bResult = false;
            }

            return bResult;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 29
         *
         *	@func			Timer_SocketConnectCheck_Tick() 
         *	@para		    ...
         *	@return		    없음
         *	@description    Timer에서 Socket 연결이 끊긴 경우 해제해서 재연결 시도
        */
        private void Timer_SocketConnectCheck_Tick(object sender, EventArgs e)
        {
            if (m_bConnect_SiemensClient == false)
            {
                DisConnect_Siemens();

                Thread.Sleep(50);

                Connect_Siemens();
            }
            else
            {
            }

        }

        /**
         *	@author			김장호
         * 	@date			2014. 12. 18
         *
         *	@func			DecToBin() 
         *	@para		    strData     : Dec Data
         *	@return			string      : Bin Data
         *	@description	Dec => Bin 값으로 변환
         *	                (예. "77" ==> "01001101")
        */
        public string DecToBin(string strData)
        {
            string strResult = "";

            int k = 0;
            string strTemp = "";
            string strTempBit = "";
            int nNum = 0;
            strData = strData.Trim();

            try
            {
                nNum = Convert.ToInt32(strData);

                for (k = 0; k < 8; k++)
                {


                    // 2023.10.04 long ========================================
                    CGlobal.nReadBit[k] = "0";
                    // 2023.10.04 long ========================================

                }

                for (k = 0; k < 8; k++)
                {
                    if (((nNum >> k) & 0x01) == 1)
                    {
                        strTemp += "1";
                        strTempBit = "1"; // 2023.10.04 long ========================================
                    }
                    else
                    {
                        strTemp += "0";
                        strTempBit = "0"; // 2023.10.04 long ========================================
                    }




                    // 2023.10.04 long ========================================
                    CGlobal.nReadBit[k] = strTempBit;
                    // 2023.10.04 long ========================================

                }

                strResult = strTemp;



            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.Print(ex.Message);
                return "";
            }

            return strResult;
        }

        /**
         *	@author			김장호
         * 	@date			2014. 12. 18
         *
         *	@func			HexToDec() 
         *	@para		    strData     : Hex Data
         *	@return			string      : Dec Data
         *	@description	Hex => Dec 값으로 변환
        */
        public string HexToDec(string strData)
        {
            string strResult = "";

            try
            {
                int nNum = 0;
                int[] nHexValue = new int[2];
                int nLength = strData.Length;

                if (nLength != 2)
                    return "";

                if (('0' <= strData[0]) && (strData[0] <= '9'))
                {
                    nHexValue[0] = strData[0] - '0';
                }
                else if (('A' <= strData[0]) && (strData[0] <= 'Z'))
                {
                    nHexValue[0] = strData[0] - 'A' + 10;
                }
                else if (('a' <= strData[0]) && (strData[0] <= 'z'))
                {
                    nHexValue[0] = strData[0] - 'a' + 10;
                }
                else
                {
                    nHexValue[0] = 0;
                    strResult += " ";
                }

                if (('0' <= strData[1]) && (strData[1] <= '9'))
                {
                    nHexValue[1] = strData[1] - '0';
                }
                else if (('A' <= strData[1]) && (strData[1] <= 'F'))
                {
                    nHexValue[1] = strData[1] - 'A' + 10;
                }
                else if (('a' <= strData[1]) && (strData[1] <= 'f'))
                {
                    nHexValue[1] = strData[1] - 'a' + 10;
                }
                else
                {
                    nHexValue[1] = 0;
                    strResult += " ";
                }

                nNum = (int)(nNum + nHexValue[0] * Math.Pow(16, 1));
                nNum = (int)(nNum + nHexValue[1] * Math.Pow(16, 0));

                strResult = nNum.ToString();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.Print(ex.Message);
                return "";
            }

            return strResult;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 29
         *
         *	@func			WriteCommData() 
         *	@para		    없음
         *	@return		    bool        : 처리 결과
         *	@description    Write Socket으로 PLC에 데이타 전송
        */
        //public bool WriteCommData()
        //{
        //    if (m_bConnect_SiemensClient == false)
        //    {
        //        return false;
        //    }

        //    bool bResult = true;

        //    try
        //    {
        //        int nResult;
        //        int nSize = 6;
        //        string strData = "";
        //        string strMsg = "";
        //        string strSiemensMsg = "";


        //        // 2017.06.13
        //        // KGD Modify
        //        // 기존은 12번 Buffer에 OK, NG 둘다 썼지만, 현재 11,12번 버퍼에 OK,NG 순차적으로 쓴다.
        //        // Vision Result OK
        //        if (CGlobal.m_stWriteData.bOK == true)
        //        {
        //            m_bySiemensWriteBuffer[0] = Convert.ToByte(HexToDec("01"));
        //            //LblWrite_OK.BackColor = Color.Green;
        //            //LblWrite_NG.BackColor = Color.Gray;

        //            strData += "1,";
        //        }
        //        else if (CGlobal.m_stWriteData.bNG == true)
        //        {
        //            m_bySiemensWriteBuffer[0] = Convert.ToByte(HexToDec("02"));
        //            //LblWrite_OK.BackColor = Color.Gray;
        //            //LblWrite_NG.BackColor = Color.Green;

        //            strData += "1,";
        //        }
        //        else if (CGlobal.m_stWriteData.bOK == false && CGlobal.m_stWriteData.bNG == false)
        //        {
        //            m_bySiemensWriteBuffer[0] = Convert.ToByte(HexToDec("00"));
        //            //LblWrite_OK.BackColor = Color.Gray;
        //            //LblWrite_NG.BackColor = Color.Gray;

        //            strData += "0,";
        //        }

        //        if (CGlobal.m_stWriteData.bVisionReady == true)
        //        {
        //            m_bySiemensWriteBuffer[1] = Convert.ToByte(HexToDec("01"));
        //            //LblWrite_OK.BackColor = Color.Green;
        //            //LblWrite_NG.BackColor = Color.Gray;

        //            strData += "1,";
        //        }
        //        else
        //        {
        //            m_bySiemensWriteBuffer[1] = Convert.ToByte(HexToDec("00"));
        //            //LblWrite_OK.BackColor = Color.Gray;
        //            //LblWrite_NG.BackColor = Color.Green;

        //            strData += "0,";
        //        }

        //        nResult = m_SiemensClient.DBWrite(CGlobal.m_stOption.nWrite_DBNum, 0, nSize, m_bySiemensWriteBuffer);

        //        strSiemensMsg = GetSiemensMessage(nResult);

        //        if (nResult != 0 || strSiemensMsg != "OK")
        //        {
        //            bResult = false;
        //            m_bConnect_SiemensClient = false;

        //            PrintLog("Simens Write Error!!!");                    
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine(ex.Message);
        //        bResult = false;

        //        PrintLog("Simens Write Error!!!");                
        //    }

        //    return bResult;
        //}



        //////////////
        public bool WriteCommDataAdd(int nStartA  ,int nTmpVal)
        {
            if (m_bConnect_SiemensClient == false)
            {
                return false;
            }

            bool bResult = true;

            try
            {
                int nResult;
                int nSize = 1;
                //string strData = "";
                //string strMsg = "";
                string strSiemensMsg = "";

                if (nTmpVal == 1)
                {
                    m_bySiemensWriteBuffer[0] = Convert.ToByte(HexToDec("01"));
                }
                else if (nTmpVal == 2)
                {
                    m_bySiemensWriteBuffer[0] = Convert.ToByte(HexToDec("02"));
                }
                else if (nTmpVal == 3)
                {
                    m_bySiemensWriteBuffer[0] = Convert.ToByte(HexToDec("03"));
                }
                else
                {
                    m_bySiemensWriteBuffer[0] = Convert.ToByte(HexToDec("00"));
                }

                nResult = m_SiemensClient.DBWrite(CGlobal.m_stOption.nWrite_DBNum, nStartA, nSize, m_bySiemensWriteBuffer);

                strSiemensMsg = GetSiemensMessage(nResult);

                if (nResult != 0 || strSiemensMsg != "OK")
                {
                    bResult = false;
                    m_bConnect_SiemensClient = false;

                    PrintLog("Simens Write Error!!!");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                bResult = false;

                PrintLog("Simens Write Error!!!");
            }

            return bResult;
        }


        /**
         *	@author			김장호
         * 	@date			2015. 04. 29
         *
         *	@func			ReadCommData() 
         *	@para		    없음
         *	@return		    bool        : 처리 결과
         *	@description    Read Socket으로 PLC에 데이타 전송
         *	                Read Address의 값들을 읽어오기 위해 전송
         *	                전송 후 PLC로 부터 데이타 수신됨.
        */
        public bool ReadCommData()
        {
            Thread.Sleep(1);
            if (m_bConnect_SiemensClient == false)
            {
                return false;
            }

            bool bResult = true;

            try
            {
                int nResult;
                int nSize = 98; //31 // 2023.10.04 long ========================================
                string strData = "";
                string strSectionData = "";
                string strModelData = "";
                string strSequenceData = "";
                string strBodyNumberData = "";

                string strSiemensMsg = "";


                // 2023.10.06 long ========================================
                char[] tmpSeqChar = new char[4];
                string[] tmpSeqString = new string[4];
                char[] tmpBodyNumChar = new char[10];
                string[] tmpBodyNumString = new string[10];
                int i = 0;
                // 2023.10.06 long ========================================



                nResult = m_SiemensClient.DBRead(CGlobal.m_stOption.nRead_DBNum, 0, nSize, m_bySiemensReadBuffer);

                strSiemensMsg = GetSiemensMessage(nResult);

                if (nResult != 0 || strSiemensMsg != "OK")
                {
                    bResult = false;
                    m_bConnect_SiemensClient = false;

                    PrintLog("Simens Read Error!!!");
                }
                else
                {
                    m_bConnect_SiemensClient = true;
                    strData = new string(Encoding.Default.GetChars(m_bySiemensReadBuffer), 0, nSize);
                    string strtemp = "";


                    // 2023.10.04 long ========================================
                    strData = Convert.ToString(m_bySiemensReadBuffer[2]);
                    strSectionData = Convert.ToString(m_bySiemensReadBuffer[10]); // 구간신호
                    strModelData = Convert.ToString(m_bySiemensReadBuffer[31]); // Model 1자리 30번지 Word 단위라서 31번지에 써짐


                    // 2023.10.06 long ========================================
                    // Sequence Number 4자리
                    for (i = 0; i < 4; i++)
                    {
                        tmpSeqChar[i] = (char)m_bySiemensReadBuffer[40 + i];
                        tmpSeqString[i] = Convert.ToString(tmpSeqChar[i]);
                        strSequenceData = strSequenceData + tmpSeqString[i];
                    }
                    // 2023.10.06 long ========================================

                    // 2023.10.0 long ========================================
                    // Body Number 10자리
                    for (i = 0; i < 10; i++)
                    {
                        tmpBodyNumChar[i] = (char)m_bySiemensReadBuffer[44 + i];
                        tmpBodyNumString[i] = Convert.ToString(tmpBodyNumChar[i]);
                        strBodyNumberData = strBodyNumberData + tmpBodyNumString[i];
                    }


                    CGlobal.m_stReadDataAdd.nNumOfSection = Convert.ToInt16(strSectionData);
                    CGlobal.m_stReadDataAdd.nModelNum = Convert.ToInt16(strModelData);
                    CGlobal.m_stReadDataAdd.strSeqNumber = strSequenceData;
                    CGlobal.m_stReadDataAdd.strBodyNumber = strBodyNumberData;
                    // 2023.10.04 long ========================================


                    // 2023.10.04 long ========================================
                    //AnalysisReceiveDataAdd(strData, ref strtemp);

                    DecToBin(strData);

                    ByteTobitAnalysisReceiveDataAdd();

                    if(CGlobal.m_stReadDataAdd.nTrigger ==1 && TriggerCheck == false)
                    {
                        TriggerCheck = true;
                        m_Stopwatch.Reset();
                        m_Stopwatch.Start();
                    }
                    else
                    {
                        TriggerCheck = false;
                    }
                    // 2023.10.04 long ========================================

                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                bResult = false;

                PrintLog("Simens Read Error!!!");
            }

            return bResult;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 29
         *
         *	@func			AnalysisReceiveData() 
         *	@para		    strData     : 수신된 데이타
         *	@return		    없음
         *	@description    PLC로 부터 수신된 데이타 분석
        */
        //public void AnalysisReceiveData(string strData)
        //{
        //    try
        //    {
        //        string strTemp = "";
        //        string strBin = "";
        //        char[] cTemp;
        //        int nTemp = 0;
        //        string strReadData = "";
        //        int i = 0;
        //        int nStartReadIndex = 0;

        //        // Reset 신호
        //        strTemp = strData.Substring(nStartReadIndex, 1);
        //        cTemp = strTemp.ToCharArray();
        //        nTemp = (int)cTemp[0];
        //        strTemp = nTemp.ToString();

        //        if (strTemp == "1")
        //            CGlobal.m_stReadData.bReset = true;
        //        else
        //            CGlobal.m_stReadData.bReset = false;

        //        // Robot Start 신호
        //        strTemp = strData.Substring(nStartReadIndex + 1, 1);
        //        cTemp = strTemp.ToCharArray();
        //        nTemp = (int)cTemp[0];
        //        strTemp = nTemp.ToString();

        //        if (strTemp == "1")
        //            CGlobal.m_stReadData.bRobotStart = true;
        //        else
        //            CGlobal.m_stReadData.bRobotStart = false;

        //        // Start 신호
        //        strTemp = strData.Substring(nStartReadIndex + 2, 1);
        //        cTemp = strTemp.ToCharArray();
        //        nTemp = (int)cTemp[0];
        //        strTemp = nTemp.ToString();

        //        if (strTemp == "1")
        //            CGlobal.m_stReadData.bStart = true;
        //        else
        //            CGlobal.m_stReadData.bStart = false;

        //        // Stop 신호
        //        strTemp = strData.Substring(nStartReadIndex + 3, 1);
        //        cTemp = strTemp.ToCharArray();
        //        nTemp = (int)cTemp[0];
        //        strTemp = nTemp.ToString();

        //        if (strTemp == "1")
        //            CGlobal.m_stReadData.bStop = true;
        //        else
        //            CGlobal.m_stReadData.bStop = false;

        //        // Point
        //        strTemp = strData.Substring(nStartReadIndex + 4, 1);
        //        cTemp = strTemp.ToCharArray();
        //        nTemp = (int)cTemp[0];
        //        strTemp = nTemp.ToString();

        //        strBin = DecToBin(strTemp);

        //        CGlobal.m_stReadData.nPoint = Convert.ToInt32(strTemp);

        //        if (strBin != "" && strBin != " ")
        //        {
        //            if (strBin.Substring(0, 1) == "1")
        //                CGlobal.m_stReadData.bPoint1 = true;
        //            else
        //                CGlobal.m_stReadData.bPoint1 = false;

        //            if (strBin.Substring(1, 1) == "1")
        //                CGlobal.m_stReadData.bPoint2 = true;
        //            else
        //                CGlobal.m_stReadData.bPoint2 = false;

        //            if (strBin.Substring(2, 1) == "1")
        //                CGlobal.m_stReadData.bPoint4 = true;
        //            else
        //                CGlobal.m_stReadData.bPoint4 = false;

        //            if (strBin.Substring(3, 1) == "1")
        //                CGlobal.m_stReadData.bPoint8 = true;
        //            else
        //                CGlobal.m_stReadData.bPoint8 = false;
        //        }

        //        strTemp = strData.Substring(nStartReadIndex + 30, 1);
        //        cTemp = strTemp.ToCharArray();
        //        nTemp = (int)cTemp[0];

        //        CGlobal.m_stReadData.nModelNum = nTemp;

        //        strTemp = strData.Substring(nStartReadIndex + 32, 4);
        //        strTemp = strTemp.Replace("\0", "");
        //        CGlobal.m_stReadData.strSeqNumber = strTemp;

        //        strTemp = strData.Substring(nStartReadIndex + 36, 10);
        //        strTemp = strTemp.Replace("\0", "");
        //        CGlobal.m_stReadData.strBodyNumber = strTemp;


        //        for (i = nStartReadIndex; i < nStartReadIndex + 60; i++)
        //        {
        //            strTemp = strData.Substring(i, 1);
        //            cTemp = strTemp.ToCharArray();
        //            nTemp = (int)cTemp[0];
        //            strTemp = nTemp.ToString();

        //            strReadData = strReadData + strTemp + ",";
        //        }             
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine(ex.Message);
        //        PrintLog("AnalysisReceiveData ERROR");                
        //    }
        //}

        //

        public void AnalysisReceiveDataAdd(string strData, ref string strtemp)
        {
            try
            {
                string strTemp = "";
                //string strBin = "";
                char[] cTemp;
                int nTemp = 0;
                //string strReadData = "";
                //int i = 0;
                int nStartReadIndex = 1;

                // Model
                strTemp = strData.Substring(nStartReadIndex + 29, 1);
                cTemp = strTemp.ToCharArray();
                nTemp = (int)cTemp[0];
                CGlobal.m_stReadDataAdd.nModelNum = nTemp;

                // Seq Num
                strTemp = strData.Substring(nStartReadIndex + 39, 4);
                strTemp = strTemp.Replace("\0", "");
                CGlobal.m_stReadDataAdd.strSeqNumber = strTemp;

                // Body Num
                strTemp = strData.Substring(nStartReadIndex + 43, 10);
                strTemp = strTemp.Replace("\0", "");
                CGlobal.m_stReadDataAdd.strBodyNumber = strTemp;

                //strtemp = CGlobal.m_stReadDataAdd.nMove.ToString();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                PrintLog("AnalysisReceiveData ERROR");
            }
        }
        //


        public void ByteTobitAnalysisReceiveDataAdd()
        {
            try
            {
                string strTemp = "";
                //string strBin = "";
                char[] cTemp;
                int nTemp = 0;
                //string strReadData = "";
                //int i = 0;
                int nStartReadIndex = 1;

                CGlobal.m_stReadDataAdd.nReset = 0;
                CGlobal.m_stReadDataAdd.nMove = 0;
                CGlobal.m_stReadDataAdd.nTrigger = 0;
                CGlobal.m_stReadDataAdd.nComplete = 0;

                CGlobal.m_stReadDataAdd.nReset = Convert.ToInt16(CGlobal.nReadBit[0]);
                CGlobal.m_stReadDataAdd.nTrigger = Convert.ToInt16(CGlobal.nReadBit[1]);
                CGlobal.m_stReadDataAdd.nComplete = Convert.ToInt16(CGlobal.nReadBit[3]);
                CGlobal.m_stReadDataAdd.nMove = Convert.ToInt16(CGlobal.nReadBit[7]);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                PrintLog("AnalysisReceiveData ERROR");
            }
        }
        //



        private string GetSiemensMessage(int Result)
        {
            string strMsg = "";

            try
            {
                strMsg = m_SiemensClient.ErrorText(Result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return strMsg;
        }

        #endregion

        private void Timer_Heartbit_Tick(object sender, EventArgs e)
        {
            
            Write_HeartBit();
        }

        public bool WriteCommData_HeartBit()
        {
            if (m_bConnect_SiemensClient == false)
            {
                return false;
            }

            bool bResult = true;

            try
            {
                int nResult;
                int nSize = 1;

                //string strData = "";
                //string strMsg = "";
                string strSiemensMsg = "";

                // Ready Signal
                if (CGlobal.m_stWriteData.bHeartbit == true)
                {
                    m_bySiemensWriteBuffer_HeartBit[0] = Convert.ToByte(HexToDec("01"));
                    //LblWrite_VisionReady.BackColor = Color.Green;
                    //strData += "1,";
                    labelHeartBit.BackColor = Color.GreenYellow;
                }
                else
                {
                    m_bySiemensWriteBuffer_HeartBit[0] = Convert.ToByte(HexToDec("00"));
                    //LblWrite_VisionReady.BackColor = Color.Gray;
                    //strData += "0,";
                    labelHeartBit.BackColor = Color.Gray;
                }

                nResult = m_SiemensClient.DBWrite(CGlobal.m_stOption.nWrite_DBNum, 0, nSize, m_bySiemensWriteBuffer_HeartBit); //Origin Start 2

                strSiemensMsg = GetSiemensMessage(nResult);

                if (nResult != 0 || strSiemensMsg != "OK")
                {
                    bResult = false;
                    m_bConnect_SiemensClient = false;

                    PrintLog("Siemens Write Error !!!");
                }

                //PrintLog(strData);
                //ShowSocketData(ENUM_SOCKET_TYPE.SOCKET_WRITE, strData);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                bResult = false;

                PrintLog("Siemens Write Error !!!");
                //SetLogMessage(ENUM_MSG_TYPE.MSG_ALARM, "[WriteCommData ERROR] " + ex.Message);
            }

            return bResult;
        }

        // 20180501_action
        public void Write_Init_All()
        {
            int nTmpVal = 0;

            // action ?
            //WriteCommDataAdd(0, nTmpVal);
            //WriteCommDataAdd(1, nTmpVal);
            //WriteCommDataAdd(3, nTmpVal);

            labelReset.BackColor = Color.Gray;
            labelResetAck.BackColor = Color.Gray;
            labelRobotMove.BackColor = Color.Gray;
            labelInspectionTrigger.BackColor = Color.Gray;
            labelComplete.BackColor = Color.Gray;
            labelVisionResultOK.BackColor = Color.Gray;
            labelVisionResultNG.BackColor = Color.Gray;
        }


        public bool Write_HeartBit()
        {
            bool bTmpVal = false;

            if (m_bConnect_SiemensClient == true)
            {
                if (CGlobal.m_stWriteData.bHeartbit == true)
                {
                    CGlobal.m_stWriteData.bHeartbit = false;
                    WriteCommData_HeartBit();
                }
                else
                {
                    CGlobal.m_stWriteData.bHeartbit = true;
                    WriteCommData_HeartBit();
                }
            }

            return bTmpVal;
        }

        private void toolStripButton_Log_Click(object sender, EventArgs e)
        {

        }

        public bool ReLoadModel()
        {
            bool bTmpVal = true;
            int i = 0;

            // action 20190521
            for (i = 0; i < CONSTANT.MAX_MODEL; i++)
            {
                if (m_Model[i] != null)
                {
                    m_Model[i] = null;
                }
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();

            for (i = 0; i < CONSTANT.MAX_MODEL; i++)
            {
                Load_Model(i + 1);
            }

            return bTmpVal;
        }

        private void labelPass_Click(object sender, EventArgs e)
        {
            if (m_bPassSW == false)
            {
                m_bPassSW = true;
                labelPass.BackColor = Color.Green;
                //CGlobal.m_stReadDataAdd.nPass = 1;
            }
            else
            {
                m_bPassSW = false;
                labelPass.BackColor = Color.Gray;
                //CGlobal.m_stReadDataAdd.nPass = 0;
            }
        }



        private void btn_MainMasterImageLoad_Click(object sender, EventArgs e)
        {
            if (lb_SelectModelCode.Text == "--" && lb_SelectModelName.Text == "--")
            {
                return;
            }
            Load_Model(Convert.ToInt32(lb_SelectModelCode.Text));
            var displayCount = m_nScreenLayout_W * m_nScreenLayout_H;
            for (int i =0; i < displayCount; i++)
            {
                cogDisplay_Array[i].Image = null;
                cogDisplay_Array[i].StaticGraphics.Clear();
                cogDisplay_Array[i].InteractiveGraphics.Clear();
            }
            for (int i = 0; i < m_Model[Convert.ToInt32(lb_SelectModelCode.Text) - 1].Get_InspectionCount(); i++)
            {
                CInspect_Sealer inspect = (CInspect_Sealer)m_Model[Convert.ToInt32(lb_SelectModelCode.Text) - 1].Get_Inspection(i);

                cogDisplay_Array[i].Image = inspect.Load_MasterImage();
                cogDisplay_Array[i].Image = inspect.Load_MasterImage();
            }
        }

        private void btn_MainMasterImageSave_Click(object sender, EventArgs e)
        {
            if (lb_SelectModelCode.Text == "--" && lb_SelectModelName.Text == "--")
            {
                return;
            }
            Load_Model(Convert.ToInt32(lb_SelectModelCode.Text));
            for (int i = 0; i < m_Model[Convert.ToInt32(lb_SelectModelCode.Text) - 1].Get_InspectionCount(); i++)
            {

                CInspect_Sealer inspect = (CInspect_Sealer)m_Model[Convert.ToInt32(lb_SelectModelCode.Text) - 1].Get_Inspection(i);
                if (cogDisplay_Array[i].Image != null)
                {
                    inspect.Save_MasterImage(cogDisplay_Array[i].Image);
                }

            }
        }

        private void btn_MainImageLoad_Click(object sender, EventArgs e)
        {
            try
            {
                if (lb_SelectModelCode.Text == "--" && lb_SelectModelName.Text == "--")
                {
                    return;
                }

                int fileCount;
                FolderBrowserDialog dlg = new FolderBrowserDialog();
                CImageFile ImageFile = new CImageFile();

                //dlg.Filter = "bmp Files(*.bmp) | *.bmp | cdb Files(*.cdb) | *.cdb";
                if (FinalLoadPath != "")
                {
                    dlg.SelectedPath = FinalLoadPath;
                }
                else
                {
                    dlg.SelectedPath = @"D:\favis_RawImage\";
                }

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    fileCount = Directory.GetFiles(dlg.SelectedPath, "*", SearchOption.AllDirectories).Length;

                    FinalLoadPath = dlg.SelectedPath;
                    for (int i = 0; i < fileCount; i++)
                    {
                        if (dlg.SelectedPath.Contains("OK"))
                        {
                            cogDisplay_Array[i].Image = ImageFile.Load_ImageFile(dlg.SelectedPath + "\\Step" + (i + 1) + "__OK.png");
                        }
                        else
                        {
                            cogDisplay_Array[i].Image = ImageFile.Load_ImageFile(dlg.SelectedPath + "\\Step" + (i + 1) + "__NG.png");
                        }


                        cogDisplay_Array[i].StaticGraphics.Clear();
                        cogDisplay_Array[i].InteractiveGraphics.Clear();

                        cogDisplay_Array[i].AutoFit = true;
                    }
                }
            }
            catch
            {

            }


        }

        private void btn_MainManual_Run_Click(object sender, EventArgs e)
        {

            if (lb_SelectModelCode.Text == "--" && lb_SelectModelName.Text == "--")
            {
                return;
            }
            Load_Model(Convert.ToInt32(lb_SelectModelCode.Text));
            for (int i = 0; i < 16; i++)
            {
                if (cogDisplay_Array[i].Image != null)
                {
                    CInspect_Sealer inspect = (CInspect_Sealer)m_Model[Convert.ToInt32(lb_SelectModelCode.Text) - 1].Get_Inspection(i);
                    inspect.m_Display = cogDisplay_Array[i];

                    //cogDisplay_Array[i].Image = m_CogImage.CopyBase(CogImageCopyModeConstants.CopyPixels);

                    //cogDisplay_Array[i].StaticGraphics.Clear();
                    inspect.m_Display.StaticGraphics.Clear();
                    inspect.m_Display.DrawingEnabled = false;
                    bool bRet = inspect.Run(cogDisplay_Array[i].Image);
                    inspect.m_Display.DrawingEnabled = true;

                    if (bRet)
                    {
                        m_LabelStep[i].BackColor = Color.GreenYellow;
                    }
                    else
                    {
                        m_LabelStep[i].BackColor = Color.Red;
                    }
                }
                else
                {
                    m_LabelStep[i].BackColor = Color.Red;
                }

            }
            Program.MainForm.CaptureScreen(Program.MainForm.Size, "D:\\Test.jpg");


        }

        private void toolStrip3_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void checkBox_EnableMove_Click(object sender, EventArgs e)
        {

            if (checkBox_EnableMove.Checked == true)
            {
                m_bEnableMove = true;
                cboModel.Enabled = true;//2024.01.27  long ========================================
            }
            else
            {
                m_bEnableMove = false;
                cboModel.Enabled = false;//2024.01.27  long ========================================
            }
        }


        //public void CaptureScreen(Size uFromSize, String uFileName)
        //{

        //}

        //20221228 Kang Edit
        public void Load_LabelPosition(string strModel)
        {
            if (System.IO.Directory.Exists(Application.StartupPath + "\\CONFIG\\Model\\" + strModel) == false)
            {
                PrintLog("Unknown Model => " + strModel);
            }
            else
            {
                string strPath = Application.StartupPath + "\\CONFIG\\Model\\" + strModel + "\\LabelPosition.ini";

                CINIFile ini = new CINIFile();
                ini.set_INI_Path(strPath);

                for (int i = 0; i < RESULT_MAX; i++) //Max Step까지
                {
                    Point pos = new Point(m_LabelStep[i].Location.X, m_LabelStep[i].Location.Y);
                    Size size = m_LabelStep[i].Size;

                    string strValue = ini.ReadValue("Label_" + i, "X");
                    if (strValue != "")
                    {
                        pos.X = Convert.ToInt16(strValue);
                    }

                    strValue = ini.ReadValue("Label_" + i, "Y");
                    if (strValue != "")
                    {
                        pos.Y = Convert.ToInt16(strValue);
                    }

                    strValue = ini.ReadValue("Label_" + i, "Width");
                    if (strValue != "")
                    {
                        size.Width = Convert.ToInt16(strValue);
                    }

                    strValue = ini.ReadValue("Label_" + i, "Height");
                    if (strValue != "")
                    {
                        size.Height = Convert.ToInt16(strValue);
                    }

                    m_LabelStep[i].Location = pos;
                    m_LabelStep[i].Size = size;
                    m_LabelStep[i].Refresh();
                }

            }
        }



        //2024.01.26  long ========================================
        public void Load_Position(string strModel)
        {
            if (System.IO.Directory.Exists(Application.StartupPath + "\\CONFIG\\Model\\" + strModel) == false)
            {
                PrintLog("Unknown Model => " + strModel);
            }
            else
            {
                string strPath = Application.StartupPath + "\\CONFIG\\Model\\" + strModel + "\\Position.ini";

                CINIFile ini = new CINIFile();
                ini.set_INI_Path(strPath);

                for (int i = 0; i < 4; i++)
                {
                    Point pos = new Point(m_Position[i].Location.X, m_Position[i].Location.Y);
                    Size size = m_Position[i].Size;

                    string strValue = ini.ReadValue("Position_" + i, "X");
                    if (strValue != "")
                    {
                        pos.X = Convert.ToInt16(strValue);
                    }

                    strValue = ini.ReadValue("Position_" + i, "Y");
                    if (strValue != "")
                    {
                        pos.Y = Convert.ToInt16(strValue);
                    }

                    strValue = ini.ReadValue("Position_" + i, "Width");
                    if (strValue != "")
                    {
                        size.Width = Convert.ToInt16(strValue);
                    }

                    strValue = ini.ReadValue("Position_" + i, "Height");
                    if (strValue != "")
                    {
                        size.Height = Convert.ToInt16(strValue);
                    }

                    m_Position[i].Location = pos;
                    m_Position[i].Size = size;
                    m_Position[i].Refresh();
                }

            }
        }
        //2024.01.26  long ========================================






        private void button1_Click(object sender, EventArgs e)
        {
            AutoRunTest = true;
            //CmMsSql.MsSqlDbOpen();
        }

        private void labelVersion_DoubleClick(object sender, EventArgs e)
        {
            if (chk_Pass.Visible == false)
            {
                chk_Pass.Visible = true;
            }
            else if (chk_Pass.Visible == true && chk_Pass.Checked == false)
            {
                chk_Pass.Visible = false;
            }
        }

        private void labelVisionResultOK_MouseUp(object sender, MouseEventArgs e)
        {
            //WriteCommDataAdd(8, 1);
        }

        private void labelVisionResultOK_Click(object sender, EventArgs e)
        {

        }

        private void labelVisionResultNG_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //test
            int i = 0;
            // 2023.10.06 long ========================================
            char[] tmpChar = new char[4];
            string[] tmpString = new string[4];

            string strSequenceData = "";
            // 2023.10.06 long ========================================

            strSequenceData = "";

            m_bySiemensReadBuffer[40] = 65;
            m_bySiemensReadBuffer[41] = 66;
            m_bySiemensReadBuffer[42] = 67;
            m_bySiemensReadBuffer[43] = 68;

            for (i = 0; i < 4; i++)
            {
                tmpChar[i] = (char)m_bySiemensReadBuffer[40 + i];
                tmpString[i] = Convert.ToString(tmpChar[i]);
                strSequenceData = strSequenceData + tmpString[i];
            }
            label13.Text = strSequenceData;

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            CmMsSql.DB_Insert();
        }

        //2024.01.27  long ========================================
        private void cboModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            int cboIndex = cboModel.SelectedIndex + 1;
            m_nModelNum = cboIndex;
            if (cboIndex >= 0)
            {
                Load_LabelPosition(m_nModelNum.ToString());
                Load_Position(m_nModelNum.ToString());
            }
        }

        private void button_ImageView_Click(object sender, EventArgs e)
        {
            if (m_bImageViewCheck)
            {
                m_bImageViewCheck = false;
                button_ImageView.Text = "3D View";
                for (int i = 0; i < m_nScreenLayout_H; i++)
                {
                    for (int j = 0; j < m_nScreenLayout_W; j++)
                    {
                        this.cog3DDisplay_Array[(i * m_nScreenLayout_W) + j].Visible = false;
                        this.cogDisplay_Array[(i * m_nScreenLayout_W) + j].Visible = true;
                    }
                }

            }
            else
            {
                m_bImageViewCheck = true;
                button_ImageView.Text = "2D View";
                for (int i = 0; i < m_nScreenLayout_H; i++)
                {
                    for (int j = 0; j < m_nScreenLayout_W; j++)
                    {
                        this.cog3DDisplay_Array[(i * m_nScreenLayout_W) + j].Visible = true;
                        this.cogDisplay_Array[(i * m_nScreenLayout_W) + j].Visible = false;



                    }
                }
            }
            // Write_TotalResult(0);
            //rite_TotalResult(2);
        }
    }
}
