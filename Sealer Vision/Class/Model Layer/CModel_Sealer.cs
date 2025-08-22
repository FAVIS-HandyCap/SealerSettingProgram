using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using Cognex.VisionPro;
using Cognex.VisionPro.Display;
using System.Windows.Forms;
using System.IO;

namespace FAVIS
{
    class CModel_Sealer : CModel
    {
        public CModel_Sealer()
        {
            
        }

        public CModel_Sealer(string szModel)
        {
            m_strCode = szModel;

            m_strConfigPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_strCode;
        }


        public override bool Load_Inspection()
        {
            if (m_strConfigPath == null || m_strConfigPath == "")
            {
                return false;
            }

            m_InspectionList.Clear();

            CInspect New_Inspect;
            CINIFile CxIni = new CINIFile();

            //string strPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_strCode + "\\Inspect_List.ini";
            string strPath = m_strConfigPath + "\\Inspect_List.ini";

            if (System.IO.File.Exists(strPath) == false)
            {
                return false;
            }

            string szValue;
            int nInspect;

            m_CxIni.set_INI_Path(strPath);
            szValue = m_CxIni.ReadValue("COMMON", "Total");


            
        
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

                New_Inspect = new CInspect_Sealer(szValue);

                /////////////////////////////////////////////////////////////////////////////////////////////////////

                New_Inspect.SetConfigPath(m_strConfigPath + "\\" + szValue);

                New_Inspect.SetParentModel(m_strCode);
                New_Inspect.LoadParam();
                New_Inspect.Load_Tool();

                szValue = CxIni.ReadValue("Inspect" + i, "Code");
                New_Inspect.SetCode(szValue);

                // 리스트에 Add
                m_InspectionList.Add(New_Inspect);
            }

            return true;
        }



        public override void Add_Inspection(string strInspect, string strCode)
        {
            int id = m_InspectionList.Count;

            CInspect New_Inspect = null;

            New_Inspect = new CInspect_Sealer(strInspect);
            New_Inspect.SetParentModel(m_strCode);
            New_Inspect.SetCode(strCode);
            New_Inspect.LoadParam();

            // 리스트에 Add
            m_InspectionList.Add(New_Inspect);

            string strPath = m_strConfigPath + "\\Inspect_List.ini";

            m_CxIni.set_INI_Path(strPath);

            m_CxIni.WriteValue("COMMON", "Total", m_InspectionList.Count.ToString());

            IEnumerator ieum = m_InspectionList.GetEnumerator();

            for (int i = 0; i < m_InspectionList.Count; i++)
            {
                ieum.MoveNext();
                CInspect obj = (CInspect)ieum.Current;

                m_CxIni.WriteValue("Inspect" + i, "Name", obj.GetName());
                m_CxIni.WriteValue("Inspect" + i, "Code", obj.GetCode());
            }

            // 새 폴더 만들기
            string lstr_tempPath = m_strConfigPath + "\\" + strInspect;
            DirectoryInfo di = new DirectoryInfo(lstr_tempPath);
            if (di.Exists == false)
            {
                di.Create();
            }
        }


        /// //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // 새로운 Run 정의(override아님) : 특정 inspect 만 Run 시키기 위해서..
        // 스마트레이 영상(Cogimage16grey) 영상도 파라미터로 넘김
        public bool Run(int nStep, ICogImage image, CogDisplay display )  
        {

#if false
            IEnumerator new_ieum = m_InspectionList.GetEnumerator();

            for (int k = 0; k < m_InspectionList.Count; k++)
            {
                new_ieum.MoveNext();

                if (k == nStep)
                {
                    CInspect_Sealer obj = (CInspect_Sealer)new_ieum.Current;

                    obj.Run(image);
                }
            }
#else
            CInspect_Sealer obj = (CInspect_Sealer)this.Get_Inspection(nStep);

            obj.m_Display = display;

            obj.Run(image);

#endif 
            return true;
        }

                
    }
}
