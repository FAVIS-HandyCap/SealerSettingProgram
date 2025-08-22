using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

using Cognex.VisionPro;
using System.IO;

namespace FAVIS
{
    public class CInspect_CPM : CInspect
    {
        public string m_strPartName;            // 파트 이름

        public CInspect_CPM()
        {
            m_bUse = true;
        }


        public CInspect_CPM(string strName)
        {
            m_bUse = true;

            m_strInspect = strName;
        }

        public override void Load_Tool()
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



        public override void LoadParam()
        {
            // 베이스 클래스 먼저 실행
            base.LoadParam();

            // 필요한 부분 추가 로딩
            //string szResult = m_IniFile.ReadValue("CAM_OFFSET", "X");
            //if (szResult != "")
            //{
            //    m_fCamShift_X = Convert.ToDouble(szResult);
            //}

            //szResult = m_IniFile.ReadValue("CAM_OFFSET", "Y");
            //if (szResult != "")
            //{
            //    m_fCamShift_Y = Convert.ToDouble(szResult);
            //}
     
        }

        public override void SaveParam()   // 폴더 생성 경로때문에 override 해야함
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

            lstr_tempPath = lstr_tempPath + "\\" + m_strPartName;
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

      

    }
}
