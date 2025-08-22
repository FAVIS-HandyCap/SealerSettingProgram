using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows.Forms;
using System.Collections;

namespace FAVIS
{
    public class CModel_HoleDistance : CModel
    {

        public CModel_HoleDistance()
        {

        }

        public CModel_HoleDistance(string szModel)
        {
            m_strName = szModel;
        }


        public override bool Load_Inspection()
        {

            if (m_strConfigPath == null || m_strConfigPath == "")
            {
                return false;
            }

            m_InspectionList.Clear();

            CInspect New_Inspect;

            //string strPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_strCode + "\\Inspect_List.ini";
            string strPath = m_strConfigPath + "\\Inspect_List.ini";


            if (System.IO.File.Exists(strPath) == false)
            {
                return false;
            }


            CINIFile CxIni = new CINIFile();

            
            string szValue;
            int nInspect;

            CxIni.set_INI_Path(strPath);
            szValue = CxIni.ReadValue("COMMON", "Total");

            if (szValue != "")
            {
                nInspect = (Convert.ToInt32(szValue));
            }
            else
            {
                nInspect = 0;
            }

            for (int i = 0; i < nInspect; i++)
            {
                szValue = CxIni.ReadValue("Inspect" + i, "Name");
                if (szValue == "")
                {
                    szValue = "Inspect" + i.ToString();
                }

                /////////////////////////////////////////////////////////////////////////////////////////////////////
                // Inspection 지정
                if (i < 2)
                {
                    New_Inspect = new CInspect(szValue);
                }
                else
                {
                    New_Inspect = new CInspect_HoleDistance(szValue);
                }
                /////////////////////////////////////////////////////////////////////////////////////////////////////

                New_Inspect.SetParentModel(m_strName);
                New_Inspect.LoadParam();
                New_Inspect.Load_Tool();

                szValue = CxIni.ReadValue("Inspect" + i, "Code");
                New_Inspect.SetCode(szValue);

                // 리스트에 Add
                m_InspectionList.Add(New_Inspect);
            }

            return true;
        }

        public override bool Run()
        {
            bool bTotal = true;
            bool bRet = true;

            CInspect_HoleDistance inspect_holeDistance = null;
            CPatternTool tool_LH = null;
            CPatternTool tool_RH = null; 

            IEnumerator new_ieum = m_InspectionList.GetEnumerator();

            for (int k = 0; k < m_InspectionList.Count; k++)
            {
                new_ieum.MoveNext();

                CInspect obj = (CInspect)new_ieum.Current;

                if (k == 0)         // LH hole pattern
                {
                    bRet = obj.Run();

                    if (bRet == false)
                    {
                        continue;
                    }

                    tool_LH = (CPatternTool)obj.Get_Tool(0);
                }
                else if(k == 1)     // RH hole pattern
                {
                    bRet = obj.Run();

                    if (bRet == false)
                    {
                        continue;
                    }

                    tool_RH = (CPatternTool)obj.Get_Tool(0);
                }
                else if (k == 2)    // 거리 계산
                {
                    if (tool_LH == null || tool_RH == null)
                    {
                        continue;
                    }

                    inspect_holeDistance = (CInspect_HoleDistance)obj;

                    inspect_holeDistance.m_HoleResult_LH.X = (float)tool_LH.m_ResultPos.TranslationX;
                    inspect_holeDistance.m_HoleResult_LH.Y = (float)tool_LH.m_ResultPos.TranslationY;

                    inspect_holeDistance.m_HoleResult_RH.X = (float)tool_RH.m_ResultPos.TranslationX;
                    inspect_holeDistance.m_HoleResult_RH.Y = (float)tool_RH.m_ResultPos.TranslationY;

                    inspect_holeDistance.Run();
                }

                bTotal = bTotal & bRet;

            }

            return bTotal;
        }
    }
}
