using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Drawing;


using Cognex.VisionPro;
using Cognex.VisionPro.Display;
using System.Collections;
using Advantech;
using Cognex.VisionPro.Implementation;
using uEye;

namespace FAVIS
{
    
    public class CInspect
    {
        protected string m_strParentModel;
        public string m_strCode;                     // 자신의 Code
        public string m_strInspect;                  // 이름

        public string m_strConfigPath;                // 설정 로드&저장 경로

        public CAM_PARAM m_CamParam = new CAM_PARAM();

        public bool          m_bUse;             // 현재 모듈을 사용할지 말지


        public ArrayList m_ToolList = new ArrayList();  // Tool 리스트

        public Form m_SetupForm = null; // 만약 설정을 할 Form이 필요하면 여기에 연결

        public CogDisplay m_Display = null; // 영상/그래픽을 표시할 디스플레이

        protected CINIFile m_IniFile = new CINIFile();

        public string m_strSaveFileName;

        public ICogImage m_GrabedImage = null;

        public string m_strPartName; 

        public CInspect()
        {
            m_bUse = true;
        }

        public CInspect(string strName)
        {
            m_bUse = true;

            m_strInspect = strName;
        }



        public virtual void Load_Tool()
        {
            CTool New_Tool;
            CINIFile CxIni = new CINIFile();

            string strPath = m_strConfigPath + "\\" + "Tool_List.ini";

            string szValue, szName, szType;
            int nTool;

            CxIni.set_INI_Path(strPath);
            szValue = CxIni.ReadValue("COMMON", "Total");

            if (szValue != "")
            {
                nTool = (Convert.ToInt32(szValue));
            }
            else
            {
                nTool = 0;
            }

            for (int i = 0; i < nTool; i++)
            {
                szName = CxIni.ReadValue("Tool" + i, "Name");
                szType = CxIni.ReadValue("Tool" + i, "Type");

                if (szName != "")
                {
                    if (szType == TOOL_TYPE.Name[TOOL_TYPE.PATTERN])
                    {
                        New_Tool = new CPatternTool(szName);
                    }
                    else if (szType == TOOL_TYPE.Name[TOOL_TYPE.BLOB])
                    {
                        New_Tool = new CBlobTool(szName);
                    }
                    else if (szType == TOOL_TYPE.Name[TOOL_TYPE.ID])
                    {
                        New_Tool = new CIDTool(szName);
                    }
                    else if (szType == TOOL_TYPE.Name[TOOL_TYPE.CROSSSECTION])
                    {
                        New_Tool = new CCrossSectionTool(szName);
                    }
                    else if (szType == TOOL_TYPE.Name[TOOL_TYPE.COLOR_CONVERT])
                    {
                        New_Tool = new CColorConvertTool(szName);
                    }
                    else if (szType == TOOL_TYPE.Name[TOOL_TYPE.COLOR_HISTOGRAM])
                    {
                        New_Tool = new CColorHistogramTool(szName);
                    }
                    else if (szType == TOOL_TYPE.Name[TOOL_TYPE.SMRAY_HEIGHT])
                    {
                        New_Tool = new CSmRay_HeightTool(szName);
                    }
                    else if (szType == TOOL_TYPE.Name[TOOL_TYPE.SMRAY_HEIGHT2]) //20220506 long ==================================
                    {
                        New_Tool = new CSmRay_HeightTool2(szName);
                    }
                    else
                    {
                        //New_Tool = new CTool();
                        return;
                    }

                    New_Tool.SetParentModel(m_strParentModel);
                    New_Tool.SetParentInspect(m_strInspect);

                    // override해서 재정의한 부분
                    New_Tool.SetConfigPath(m_strConfigPath + "\\" + szName);

                    New_Tool.LoadParam();  // (Tool_List.ini) 

                    // 종류가 패턴툴이면 트레인을 한다..
                    CImageFile ImageFile = new CImageFile();

                    if (New_Tool.GetToolType() == TOOL_TYPE.PATTERN)
                    {
                        for (int k = 0; k < CONSTANT.SUB_PATTERN; k++)
                        {

                            string strTrainPath = New_Tool.m_strConfigPath + "\\Train_" + k + ".bmp";

                            if (File.Exists(strTrainPath) == true)
                            {
                                CPatternTool tool = (CPatternTool)New_Tool;
                                tool.Train_Pattern(k, true, (CogImage8Grey)ImageFile.Load_ImageFile(strTrainPath));
                            }
                        }
                    }

                    AddTool(New_Tool);
                }
            }
        }

        

        public void SetParentModel(string strModel)
        {
            m_strParentModel = strModel;

            m_strConfigPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_strParentModel + "\\" + m_strInspect;
        }

        public void SetConfigPath(string strPath)
        {
            m_strConfigPath = strPath;
        }

        public void SetName(string strName)
        {
            m_strInspect = strName;

        }
        public void SetCode(string strCode)
        {
            m_strCode = strCode;
        }

        public string GetCode()
        {
            return m_strCode;
        }

   

        public string GetName()
        {
            return m_strInspect;
        }


        public virtual void Init()
        {
            

        }

        public void SetUse(bool bUse)
        {
            m_bUse = bUse;
        }

        public bool IsUsed()
        {
            return m_bUse;
        }


        #region <Tool List 관리>
        /// /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /// <param name="nID"></param>
 
        protected void AddTool(CTool tool)
        {
            if (tool == null)
            {
                return;
            }

            m_ToolList.Add(tool);
        }

        public bool AddTool(int nType, string strToolName)
        {
            CTool new_tool = null;

            int id = m_ToolList.Count;

            if (nType == TOOL_TYPE.PATTERN)
            {
                new_tool = new CPatternTool(strToolName);
            }
            else if (nType == TOOL_TYPE.BLOB)
            {
                new_tool = new CBlobTool(strToolName);
            }
            else if (nType == TOOL_TYPE.ID)
            {
                new_tool = new CIDTool(strToolName);
            }
            else if (nType == TOOL_TYPE.CROSSSECTION)
            {
                new_tool = new CCrossSectionTool(strToolName);
            }
            else if (nType == TOOL_TYPE.COLOR_CONVERT)
            {
                new_tool = new CColorConvertTool(strToolName);
            }
            else if (nType == TOOL_TYPE.COLOR_HISTOGRAM)
            {
                new_tool = new CColorHistogramTool(strToolName);
            }
            else if (nType == TOOL_TYPE.SMRAY_HEIGHT)
            {
                new_tool = new CSmRay_HeightTool(strToolName);
            }
            else if (nType == TOOL_TYPE.SMRAY_HEIGHT2) //AddTool//20220506 long ==================================
            {
                new_tool = new CSmRay_HeightTool2(strToolName);
            }
            else
            {
                return false;
            }

            new_tool.SetName(strToolName);
            new_tool.SetConfigPath(m_strConfigPath + "\\" + strToolName);

            AddTool(new_tool);



            // 파일에 저장
            CINIFile CxIni = new CINIFile();

            string strPath = m_strConfigPath + "\\" + "Tool_List.ini";

            CxIni.set_INI_Path(strPath);

            CxIni.WriteValue("COMMON", "Total", m_ToolList.Count.ToString());

            IEnumerator ieum = m_ToolList.GetEnumerator();

            for (int i = 0; i < m_ToolList.Count; i++)
            {
                ieum.MoveNext();
                CTool obj = (CTool)ieum.Current;

                CxIni.WriteValue("Tool" + i, "Name", obj.GetName());
                CxIni.WriteValue("Tool" + i, "Type", TOOL_TYPE.Name[ obj.GetToolType() ]);
            }



            // 새 폴더 만들기
            string lstr_tempPath = m_strConfigPath + "\\" + strToolName;
            DirectoryInfo di = new DirectoryInfo(lstr_tempPath);
            if (di.Exists == false)
            {
                di.Create();
            }

            return true;
        }

        // ToolList의 Index를 이용해서 Tool 얻기
        public CTool Get_Tool(int index)
        {
            IEnumerator ieum = m_ToolList.GetEnumerator();

            for (int i = 0; i < m_ToolList.Count; i++)
            {
                ieum.MoveNext();

                if (i == index)
                {
                    CTool obj = (CTool)ieum.Current;
                    return obj;
                }
            }

            return null;
        }

        // Tool ID를 이용해서 Tool 얻기
        public CTool Get_Tool_ByID(int id)
        {
            IEnumerator ieum = m_ToolList.GetEnumerator();

            for (int i = 0; i < m_ToolList.Count; i++)
            {
                ieum.MoveNext();

                CTool obj = (CTool)ieum.Current;

                if (obj.GetID() == id)
                {
                    return obj;
                }
            }

            return null;
        }

        // Tool Name를 이용해서 Tool 얻기
        public CTool Get_Tool_ByName(string strName)
        {
            IEnumerator ieum = m_ToolList.GetEnumerator();

            for (int i = 0; i < m_ToolList.Count; i++)
            {
                ieum.MoveNext();

                CTool obj = (CTool)ieum.Current;

                if (obj.GetName() == strName)
                {
                    return obj;
                }
            }

            return null;
        }

        public int Get_ToolCount()
        {
            return m_ToolList.Count;
        }

        public void Remove_Tool(string strTool)
        {
            IEnumerator ieum = m_ToolList.GetEnumerator();

            for (int i = 0; i < m_ToolList.Count; i++)
            {
                ieum.MoveNext();

                CTool obj = (CTool)ieum.Current;

                if (obj.GetName() == strTool)
                {
                    m_ToolList.RemoveAt(i);

           

                    //해당 폴더지우고 파일(Tool_List.ini) 내용 정리하고..
                    DelFoler_And_UpdateFile(strTool);

                    return;
                }
            }
        }

        private void DelFoler_And_UpdateFile(string strTool)
        {
            string lstr_tempPath = m_strConfigPath + "\\" + strTool;
            try
            {
                Directory.Delete(lstr_tempPath, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            // Tool List 파일(Tool_List.ini) 갱신
            Write_Tool_List();

        }

        public void Write_Tool_List()
        {
            string lstr_tempPath = m_strConfigPath + "\\Tool_List.ini";

            File.Delete(lstr_tempPath);

            CINIFile CxIni = new CINIFile();

            CxIni.set_INI_Path(lstr_tempPath);
            CxIni.WriteValue("COMMON", "Total", m_ToolList.Count.ToString());

            IEnumerator new_ieum = m_ToolList.GetEnumerator();

            for (int k = 0; k < m_ToolList.Count; k++)
            {
                new_ieum.MoveNext();

                CTool obj = (CTool)new_ieum.Current;

                CxIni.WriteValue("Tool" + k, "Name", obj.GetName());
                CxIni.WriteValue("Tool" + k, "Type", TOOL_TYPE.Name[obj.GetToolType()]);
            }
        }

        #endregion ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


   
        public virtual void LoadParam()
        {
            string strPath = m_strConfigPath + "\\InspectParam.ini";

            m_IniFile.set_INI_Path(strPath);

            string szSection, szKey;
            string szResult;

            szSection = "COMMON";
            szKey = "bUse";

            szResult = m_IniFile.ReadValue(szSection, szKey);
            if (szResult != "")
            {
                m_bUse = Convert.ToBoolean(m_IniFile.ReadValue(szSection, szKey));
            }
            else
            {
                m_bUse = true;
            }

     
            // 카메라,조명 파라미터 로드
            Load_CameraParam();


        }

        public void Load_CameraParam()
        {
            CINIFile CxIni = new CINIFile();

            string strPath = m_strConfigPath + "\\InspectParam.ini";
            
            string strValue;

            CxIni.set_INI_Path(strPath);

            // CAMERA
            strValue = CxIni.ReadValue("CAMERA", "Number");
            if (strValue != "")
            {
                m_CamParam.CamID = Convert.ToInt16(strValue);
            }

            strValue = CxIni.ReadValue("CAMERA", "bColor");
            if (strValue != "")
            {
                m_CamParam.bColor = Convert.ToBoolean(strValue);
            }

            strValue = CxIni.ReadValue("CAMERA", "Exposure");
            if (strValue != "")
            {
                m_CamParam.Exposure = Convert.ToDouble(strValue);
            }

            strValue = CxIni.ReadValue("CAMERA", "Brightness");
            if (strValue != "")
            {
                m_CamParam.Brightness = Convert.ToDouble(strValue);
            }


            strValue = CxIni.ReadValue("CAMERA", "Contrast");
            if (strValue != "")
            {
                m_CamParam.Contrast = Convert.ToDouble(strValue);
            }

            strValue = CxIni.ReadValue("CAMERA", "Gain");
            if (strValue != "")
            {
                m_CamParam.Gain = Convert.ToDouble(strValue);
            }

            strValue = CxIni.ReadValue("CAMERA", "Gamma");
            if (strValue != "")
            {
                m_CamParam.Gamma = Convert.ToDouble(strValue);
            }


            // LIGHT
            for (int i = 0; i < CONSTANT.MAX_LIGHT; i++)
            {
                strValue = CxIni.ReadValue("LIGHT" + i.ToString(), "bUse");
                if (strValue != "")
                {
                    m_CamParam.Light_Use[i] = Convert.ToBoolean(strValue);
                }

                strValue = CxIni.ReadValue("LIGHT" + i.ToString(), "Value");
                if (strValue != "")
                {
                    m_CamParam.Light_Value[i] = Convert.ToInt16(strValue);
                }
            }

            //Calibraion
            strValue = CxIni.ReadValue("CALIBRATION", "Value");
            if (strValue != "")
            {
                m_CamParam.CalibraionValue = Convert.ToDouble(strValue);
            }

        }

        public void Save_MasterImage(ICogImage image)
        {
            CImageFile f = new CImageFile();
            ICogImage tmp_Image = null;

            string strPath = null;

            if (image.ToString() == "Cognex.VisionPro.CogImage16Range")
            {
                ICogRecord recordDefects = new CogRecord("Image",
                                              typeof(CogImage16Range),
                                              CogRecordUsageConstants.Input,
                                              false,
                                              image,
                                              "Image");

                //cogRecordDisplay1.Record = recordDefects;
                tmp_Image = (ICogImage)recordDefects.Content;


                strPath = m_strConfigPath + "\\MasterImage.cdb";

                f.Save_ImageFile(strPath, tmp_Image);
            }
            else
            {
                strPath = m_strConfigPath + "\\MasterImage.png";

                f.Save_ImageFile(strPath, image);
            }
        }

        public ICogImage Load_MasterImage()
        {
            CImageFile f = new CImageFile();

            string strPath = m_strConfigPath + "\\MasterImage" + ".cdb";

            if (File.Exists(strPath) == true)
            {
                return f.Load_ImageFile(strPath);
            }

            strPath = m_strConfigPath + "\\MasterImage" + ".png";

            if (File.Exists(strPath) == true)
            {
                return f.Load_ImageFile(strPath);
            }

            return null;
        } 


        public void Save_Camera_Param()
        {
            //string lstr_tempPath;

            // Create directory
            //lstr_tempPath = Application.StartupPath + "\\CONFIG";
            //DirectoryInfo di = new DirectoryInfo(lstr_tempPath);
            //if (di.Exists == false)
            //{
            //    di.Create();
            //}

            //lstr_tempPath = Application.StartupPath + "\\CONFIG\\MODEL";
            //di = new DirectoryInfo(lstr_tempPath);
            //if (di.Exists == false)
            //{
            //    di.Create();
            //}

            //lstr_tempPath = lstr_tempPath + "\\" + m_strParentModel;
            //di = new DirectoryInfo(lstr_tempPath);
            //if (di.Exists == false)
            //{
            //    di.Create();
            //}

            //lstr_tempPath = lstr_tempPath + "\\" + m_strInspect;
            //di = new DirectoryInfo(lstr_tempPath);
            //if (di.Exists == false)
            //{
            //    di.Create();
            //}

            CINIFile CxIni = new CINIFile();
            
            string strPath = m_strConfigPath + "\\InspectParam.ini";

            CxIni.set_INI_Path(strPath);

            string szSection;


            szSection = "CAMERA";

            CxIni.WriteValue(szSection, "Number", Convert.ToString(m_CamParam.CamID));
            CxIni.WriteValue(szSection, "Exposure", Convert.ToString(m_CamParam.Exposure));
            CxIni.WriteValue(szSection, "Contrast", Convert.ToString(m_CamParam.Contrast));
            CxIni.WriteValue(szSection, "Brightness", Convert.ToString(m_CamParam.Brightness));
            CxIni.WriteValue(szSection, "Gain", Convert.ToString(m_CamParam.Gain));
            CxIni.WriteValue(szSection, "Gamma", Convert.ToString(m_CamParam.Gamma));

            for (int i = 0; i < CONSTANT.MAX_LIGHT; i++)
            {
                szSection = "LIGHT" + i.ToString();

                CxIni.WriteValue(szSection, "bUse", Convert.ToString(m_CamParam.Light_Use[i]));
                CxIni.WriteValue(szSection, "Value", Convert.ToString(m_CamParam.Light_Value[i]));
            }

            CxIni.WriteValue("CALIBRATION", "Value", Convert.ToString(m_CamParam.CalibraionValue));
        }


        /// <summary>
        /// ////////////////////////////////////////////////////////////////////////////
        /// </summary>
        public virtual void SaveParam()
        {
            string strPath = m_strConfigPath + "\\InspectParam.ini";

            m_IniFile.set_INI_Path(strPath);

            string lstr_tempPath;

            // Create directory
            lstr_tempPath = Application.StartupPath + "\\CONFIG";
            DirectoryInfo di = new DirectoryInfo(lstr_tempPath);
            if (di.Exists == false)
            {
                di.Create();
            }

            lstr_tempPath = Application.StartupPath + "\\CONFIG\\MODEL";
            di = new DirectoryInfo(lstr_tempPath);
            if (di.Exists == false)
            {
                di.Create();
            }

            lstr_tempPath = lstr_tempPath + "\\" + m_strParentModel;
            di = new DirectoryInfo(lstr_tempPath);
            if (di.Exists == false)   
            {
                di.Create();
            }

            lstr_tempPath = lstr_tempPath + "\\" + m_strInspect;
            di = new DirectoryInfo(lstr_tempPath);
            if (di.Exists == false)
            {
                di.Create();
            }

            string szSection, szKey;

            szSection = "COMMON";

            szKey = "bUse";
            m_IniFile.WriteValue(szSection, szKey, Convert.ToString(m_bUse));



            Save_Camera_Param();
 

        }


        public void SaveRawImage(bool bDecision, ICogImage lo_tempImage)
        {
            string lstr_Path;

            lstr_Path = Program.MainForm.m_strDrive + ":\\favis_RawImage\\";
            DirectoryInfo di = new DirectoryInfo(lstr_Path);
            if (di.Exists == false)
            {
                di.Create();
            }

            DateTime dateTimeNow = DateTime.Now;    //Global_Variables.mo_VisionSetting.m_StartTime; 

            string lstr_Date = String.Format("{0:0000}", dateTimeNow.Year);
            lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Month);
            lstr_Date += "-" + String.Format("{0:00}", dateTimeNow.Day);

            string lstr_Time = String.Format("{0:00}", dateTimeNow.Hour);
            lstr_Time += String.Format("{0:00}", dateTimeNow.Minute);
            lstr_Time += String.Format("{0:00}", dateTimeNow.Second);
            //lstr_Time += "_" + dateTimeNow.Millisecond.ToString();

            lstr_Path = lstr_Path + lstr_Date + "\\";
            di = new DirectoryInfo(lstr_Path);
            if (di.Exists == false)
            {
                di.Create();
            }

            CImageFile mif = new CImageFile();
            ICogImage save_Image = null;

            if (lo_tempImage.ToString() == "Cognex.VisionPro.CogImage16Range")
            {
                ICogRecord recordDefects = new CogRecord("Image",
                                          typeof(CogImage16Range),
                                          CogRecordUsageConstants.Input,
                                          false,
                                          lo_tempImage,
                                          "Image");

                //cogRecordDisplay1.Record = recordDefects;
                save_Image = (ICogImage)recordDefects.Content;

               
            }
            else
            {
                save_Image = lo_tempImage;
            }



            if (bDecision == true)
            {
                if (lo_tempImage.ToString() == "Cognex.VisionPro.CogImage16Range")
                {
                    lstr_Path = lstr_Path + m_strSaveFileName + "_[" + lstr_Time + "]_OK" + ".cdb";
                }
                else
                {
                    lstr_Path = lstr_Path + m_strSaveFileName + "_[" + lstr_Time + "]_OK" + ".png";
                }


                //if (Global_Variables.mo_VisionSetting.mn_OKImageSave == 1)
                {
                    mif.Save_ImageFile(lstr_Path, save_Image);
                }
            }
            else
            {
                if (lo_tempImage.ToString() == "Cognex.VisionPro.CogImage16Range")
                {
                    lstr_Path = lstr_Path + m_strSaveFileName + "_[" + lstr_Time + "]_NG" + ".cdb";
                }
                else
                {
                    lstr_Path = lstr_Path + m_strSaveFileName + "_[" + lstr_Time + "]_NG" + ".png";
                }

                //if (Global_Variables.mo_VisionSetting.mn_NGImageSave == 1)
                {
                    mif.Save_ImageFile(lstr_Path, lo_tempImage);
                }
            }
        }

        public ICogImage AcquireImage()
        {
            ICogImage image = null;

            int camid = m_CamParam.CamID;

            // 선택된 조명 ON
            //for (int i = 0; i < CONSTANT.MAX_LIGHT; i++)
            for (int i = 0; i < 2; i++)
            {
                if (m_CamParam.Light_Use[i] == true)
                {
                    CAdvantech_DIO.Write_Dout(i+14, 1);
                }
            }

            System.Threading.Thread.Sleep(100);

            // Exposure 설정
            Program.MainForm.m_CamManager.Set_Exposure(camid, m_CamParam.Exposure);
            
            // 영상 촬영
            image = Program.MainForm.m_CamManager.Acquire(camid);

            // 모든 조명 OFF
            //for (int i = 0; i < CONSTANT.MAX_LIGHT; i++)
            for (int i = 0; i < CONSTANT.MAX_LIGHT; i++)
            {
                CAdvantech_DIO.Write_Dout(i+14, 0);
            }

            return image;
        }

           
        public virtual bool Run(ICogImage input_image = null)
        {
            if (m_bUse == false) return true;

            ICogImage image = null;
            

            bool bResult = true;

            m_GrabedImage = null;

            if (input_image == null)
            {
                Load_CameraParam();

                image = AcquireImage(); // 카메라 이미지

                

                if (image == null)
                {
                    return false;
                }

                m_GrabedImage = image.CopyBase(CogImageCopyModeConstants.CopyPixels);
                m_Display.Image = image.CopyBase(CogImageCopyModeConstants.CopyPixels);
                
            }
            else
            {
                image = input_image;    // 파일입력 또는 Cogdisplay 이미지
            }

            IEnumerator new_ieum = m_ToolList.GetEnumerator();

            // Fixture 값 초기화
            for (int k = 0; k < m_ToolList.Count; k++)
            {
                new_ieum.MoveNext();

                CTool tool = (CTool)Get_Tool(k);

                tool.m_fDistFromOriginX = 0;
                tool.m_fDistFromOriginY = 0;
                tool.m_fFixtDistX = 0;
                tool.m_fFixtDistY = 0;
            }


            // 검사(ToolList)
            new_ieum = m_ToolList.GetEnumerator();

            for (int k = 0; k < m_ToolList.Count; k++)
            {
                new_ieum.MoveNext();

                CTool tool = (CTool)new_ieum.Current;

                // X Fixture
                if (tool.m_strFixture_X != "" && tool.m_strFixture_X != "Not Use")
                {
                    CTool fixture_obj = (CTool)Get_Tool_ByName(tool.m_strFixture_X);
                    tool.m_fFixtDistX = fixture_obj.m_fDistFromOriginX;     // 픽스쳐로 사용하기로 지정된 Tool의 m_fDistFromOriginX 를 픽스쳐값으로 사용하기 위해 가져옴
                }

                // Y Fixture
                if (tool.m_strFixture_Y != "" && tool.m_strFixture_Y != "Not Use")
                {
                    CTool fixture_obj = (CTool)Get_Tool_ByName(tool.m_strFixture_Y);
                    tool.m_fFixtDistY = fixture_obj.m_fDistFromOriginY;     // 픽스쳐로 사용하기로 지정된 Tool의 m_fDistFromOriginY 를 픽스쳐값으로 사용하기 위해 가져옴
                }

                // Color Convert(Blob input image)
                //if (tool.GetToolType() == TOOL_TYPE.BLOB)
                //{
                //    if (tool.m_strColorConvertTool != "" && tool.m_strColorConvertTool != "Original" && tool.m_strColorConvertTool != "Not Use")
                //    {
                //        CTool color_convert = Get_Tool_ByName(tool.m_strColorConvertTool);
                //        image = ((CColorConvertTool)color_convert).OutputImage;
                //    }
                //}
                m_Display.DrawingEnabled = false;
                bResult = tool.Run(image, m_Display) & bResult;
                m_Display.DrawingEnabled = true;
            }

            if (input_image == null) // only camera image
            {
                if (m_GrabedImage != null)
                {
                    SaveRawImage(bResult, m_GrabedImage);
                }
            }

            return bResult;
        }

    } // end of class(CInspect)

    
}
