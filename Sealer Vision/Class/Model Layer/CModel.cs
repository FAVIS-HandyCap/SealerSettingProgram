using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Windows.Forms;
using System.IO;

using Cognex.VisionPro.Display;
using System.Drawing;

namespace FAVIS
{

    public class CModel
    {
        public string m_strCode;       // 자신의 ID (code)
        public string m_strName;       // 모델 명칭

        public string m_strConfigPath;

        public ArrayList m_InspectionList = new ArrayList();  // Inspection 리스트

        protected CINIFile m_CxIni = new CINIFile();

        #region <Tool List 관리>
        /// /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /// <param name="nID"></param>
        /// 

        public CModel()
        {

        }

        public CModel(string szModel)
        {
            m_strCode = szModel;

            m_strConfigPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_strCode;
        }

        public void SetConfigPath(string strPath)
        {
            m_strConfigPath = strPath;
        }

        public void SetDisplay(int inspection_index, CogDisplay display)
        {
            if (inspection_index > Get_InspectionCount())
            {
                return;
            }

            Get_Inspection(inspection_index).m_Display = display;
        }
        
        public virtual bool Load_Inspection()
        {
            if (m_strConfigPath == null || m_strConfigPath == "")
            {
                return false;
            }

            m_InspectionList.Clear();

            CInspect New_Inspect;

            string strPath = m_strConfigPath + "\\Inspect_List.ini";


            if (File.Exists(strPath) == false)
            {
                return false;
            }

            string szValue;
            int nInspect;

            m_CxIni.set_INI_Path(strPath);
            szValue = m_CxIni.ReadValue("COMMON", "Total");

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
                szValue = m_CxIni.ReadValue("Inspect" + i, "Name");
                if (szValue == "")
                {
                    szValue = "Inspect" + i.ToString();
                }


                New_Inspect = new CInspect(szValue);
                New_Inspect.SetParentModel(m_strName);

                New_Inspect.SetConfigPath(m_strConfigPath + "\\" + szValue); 

                New_Inspect.LoadParam();
                New_Inspect.Load_Tool();

                szValue = m_CxIni.ReadValue("Inspect" + i, "Code");
                New_Inspect.SetCode(szValue);

                // 리스트에 Add
                m_InspectionList.Add(New_Inspect);

                
            }


            return true;
        }

        public virtual void Add_Inspection(string strInspect, string strCode)
        {
            int id = m_InspectionList.Count;

            CInspect New_Inspect = null;

            New_Inspect = new CInspect(strInspect);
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

   
        // ToolList의 Index를 이용해서 Inspection 얻기
        public CInspect Get_Inspection(int index)
        {
            IEnumerator ieum = m_InspectionList.GetEnumerator();

            for (int i = 0; i < m_InspectionList.Count; i++)
            {
                ieum.MoveNext();

                if (i == index)
                {
                    CInspect obj = (CInspect)ieum.Current;
                    return obj;
                }
            }

            return null;
        }

        // ID를 이용해서 Inspection 얻기
        public CInspect Get_Inspection_ByCode(string code)
        {
            IEnumerator ieum = m_InspectionList.GetEnumerator();

            for (int i = 0; i < m_InspectionList.Count; i++)
            {
                ieum.MoveNext();

                CInspect obj = (CInspect)ieum.Current;

                if (obj.GetCode() == code)
                {
                    return obj;
                }
            }

            return null;
        }

        // Name를 이용해서 Inspection 얻기
        public CInspect Get_Inspection_ByName(string strName)
        {
            IEnumerator ieum = m_InspectionList.GetEnumerator();

            for (int i = 0; i < m_InspectionList.Count; i++)
            {
                ieum.MoveNext();

                CInspect obj = (CInspect)ieum.Current;

                if (obj.GetName() == strName)
                {
                    return obj;
                }
            }

            return null;
        }

        public int Get_InspectionCount()
        {
            return m_InspectionList.Count;
        }



        public void Remove_Inspection(string strInspect, string strPath = null)
        {
            IEnumerator ieum = m_InspectionList.GetEnumerator();

            for (int i = 0; i < m_InspectionList.Count; i++)
            {
                ieum.MoveNext();

                CInspect obj = (CInspect)ieum.Current;

                if (obj.GetName() == strInspect)
                {
                    m_InspectionList.RemoveAt(i);

                    //해당 폴더지우고 파일(Inspect_List.ini) 내용 정리하고..
                    DelFoler_And_UpdateFile(strInspect);
                    

                    return;
                }
            }
        }

        private void DelFoler_And_UpdateFile(string strInspect)
        {

            string lstr_tempPath = m_strConfigPath + "\\" + strInspect; ;
     
            // 해당 폴더 지우기
            try
            {
                Directory.Delete(lstr_tempPath, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            // Insepction List 파일(Inspect_List.ini) 갱신
            Write_Inspection_List();

        }

        public void Write_Inspection_List()
        {
            string lstr_tempPath = m_strConfigPath + "\\Inspect_List.ini"; 

            File.Delete(lstr_tempPath);


            m_CxIni.set_INI_Path(lstr_tempPath);
            m_CxIni.WriteValue("COMMON", "Total", m_InspectionList.Count.ToString());

            IEnumerator new_ieum = m_InspectionList.GetEnumerator();

            for (int k = 0; k < m_InspectionList.Count; k++)
            {
                new_ieum.MoveNext();

                CInspect obj = (CInspect)new_ieum.Current;

                m_CxIni.WriteValue("Inspect" + k, "Name", obj.GetName());
                m_CxIni.WriteValue("Inspect" + k, "Code", obj.GetCode());
            }
        }

        public void CaptureScreen(string strBodyNum , string strSeqNum, bool bJudge)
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

                //Program.MainForm.CaptureScreen(Program.MainForm.Size, lstr_Path);

                Program.MainForm.PrintLog("Path : " + lstr_Path);

                PictureBox PictureScreen;
                PictureScreen = new PictureBox();
                Size size = new Size(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);
                Bitmap bmp = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);
                Graphics g = Graphics.FromImage(bmp);
                g.CopyFromScreen(0, 0, 0, 0, size);
                PictureScreen.Image = bmp as Image;
                PictureScreen.Image.Save(lstr_Path);

                //0625 KDH
                PictureScreen.Dispose();
                bmp.Dispose();
                g.Dispose();

                //Program.MainForm.CaptureScreen(Program.MainForm.Size, lstr_Path);

            }
            catch (Exception ex)
            {
                Program.MainForm.PrintLog("CaptureScreen Error : " + ex.ToString());
            }
        }

        

        public virtual bool Run()
        {
            bool bRet = true;

            IEnumerator new_ieum = m_InspectionList.GetEnumerator();

            for (int k = 0; k < m_InspectionList.Count; k++)
            {
                new_ieum.MoveNext();

                CInspect obj = (CInspect)new_ieum.Current;

                bRet = obj.Run() & bRet;

            }

            return bRet;
        }

        #endregion ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    }
}
