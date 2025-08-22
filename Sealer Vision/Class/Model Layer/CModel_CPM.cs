using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows.Forms;
using System.Collections;
using System.IO;

namespace FAVIS
{
    public class CPart
    {
        public string m_strPartName;
        public string m_strControlCode;

        public CPart()
        {

        }

        public CPart(string szPart)
        {
            m_strPartName = szPart;
        }

        public void SetName(string strName)
        {
            m_strPartName = strName;
        }

        public void SetCode(string strCode)
        {
            m_strControlCode = strCode;
        }
    }

    public class CModel_CPM : CModel
    {

        public List<CPart> m_PartList = new List<CPart>();


        public CModel_CPM()
        {

        }

        public CModel_CPM(string szModel)
        {
            m_strName = szModel;
        }

        public void Load_PartList()
        {
            CPart New_Part = null;
            CINIFile CxIni = new CINIFile();

            string strPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_strName + "\\Part_List.ini";
            string szValue;
            int nPart;

            CxIni.set_INI_Path(strPath);
            szValue = CxIni.ReadValue("COMMON", "Total");

            if (szValue != "")
            {
                nPart = (Convert.ToInt32(szValue));
            }
            else
            {
                nPart = 0;
            }

            for (int i = 0; i < nPart; i++)
            {
                szValue = CxIni.ReadValue("Part" + i, "Name");
                if (szValue == "")
                {
                    szValue = "Part" + i.ToString();
                }

                New_Part = new CPart(szValue);


                szValue = CxIni.ReadValue("Part" + i, "Code");
                New_Part.SetCode(szValue);

                // 리스트에 Add
                m_PartList.Add(New_Part);
            }
        }

        public int GetPartCount()
        {
            return m_PartList.Count();
        }

        public string Get_PartName(int index)
        {
            if (m_PartList.Count < index)
            {
                return null;
            }

            IEnumerator ieum = m_PartList.GetEnumerator();

            for (int i = 0; i < m_PartList.Count; i++)
            {
                ieum.MoveNext();

                CPart obj = (CPart)ieum.Current;

                if (i == index)
                {
                    return obj.m_strPartName;
                }
            }

            return null;
        }

        public string Get_ControlCode(int index)
        {
            if (m_PartList.Count < index)
            {
                return null;
            }

            IEnumerator ieum = m_PartList.GetEnumerator();

            for (int i = 0; i < m_PartList.Count; i++)
            {
                ieum.MoveNext();

                CPart obj = (CPart)ieum.Current;

                if (i == index)
                {
                    return obj.m_strControlCode;
                }
            }

            return null;
        }

        // 해당모델의 해당 파트에 대한 Inspection 로드
        public void Load_Inspection(string PartName, string ALC_code)
        {
            CInspect_CPM New_Inspect;

            New_Inspect = new CInspect_CPM(ALC_code);
            New_Inspect.SetParentModel(m_strName);

            // 파트네임 정보
            //New_Inspect.SetConfigPath(Application.StartupPath + "\\CONFIG\\MODEL\\" + m_strName + "\\" + PartName + "\\" + szValue);
            New_Inspect.SetConfigPath(m_strConfigPath + "\\" + ALC_code);
            New_Inspect.m_strPartName = PartName;

            New_Inspect.LoadParam();
            New_Inspect.Load_Tool();
            New_Inspect.SetCode(ALC_code);

            // 리스트에 Add
            m_InspectionList.Add(New_Inspect);

        }

        public new void Add_Inspection(string strInspect, string strCode)
        {
            int id = m_InspectionList.Count;

            CInspect New_Inspect = null;

            New_Inspect = new CInspect(strInspect);
            New_Inspect.SetParentModel(m_strName);

            New_Inspect.SetConfigPath(m_strConfigPath + "\\" + strCode);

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




    }

}
