using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace FAVIS
{
    public class CLog
    {
        public void Display_Log(ListBox listbox1, string pstr_LogString)
        {
            //string lstr_tempLoggingTime = DateTime.Now.ToString("yyyy-mm-dd hh:mm:ss");
            string lstr_tempLoggingTime = string.Format("{0:0#}:{1:0#}:{2:0#}", DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);

            string lstr_tempCombined = string.Format("[{0}] {1}", lstr_tempLoggingTime, pstr_LogString);

            listbox1.Items.Add(lstr_tempCombined);
            listbox1.SelectedIndex = listbox1.Items.Count - 1;
            
        }

        public void Write(string pstr_LogString, int pn_LogType = 1)
        {
            string lstr_tempLoggingTime = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss");
            
            string lstr_LogDirPath = "D:\\" + "favis_log";
            string lstr_LogDateDirPath = lstr_LogDirPath + "\\" + DateTime.Today.ToString("yyyy-MM-dd");

            string lstr_RuntimeLogFilePath = lstr_LogDateDirPath + "\\Runtime_Log" + DateTime.Today.ToString("yyyy-MM-dd") + ".log";
            string lstr_DataLogFilePath = lstr_LogDateDirPath + "\\Data_Log" + DateTime.Today.ToString("yyyy-MM-dd") + ".csv";
            string lstr_DB_Error_LogFilePath = lstr_LogDateDirPath + "\\DB_Error_Log" + DateTime.Today.ToString("yyyy-MM-dd") + ".csv";
            
            string temp;
            
            try
            {
                DirectoryInfo di = new DirectoryInfo(lstr_LogDirPath);
                if (di.Exists != true) Directory.CreateDirectory(lstr_LogDirPath);

                di = new DirectoryInfo(lstr_LogDateDirPath);
                if (di.Exists != true) Directory.CreateDirectory(lstr_LogDateDirPath);

                //di = new DirectoryInfo(lstr_RuntimeLogFilePath);
                //if (di.Exists != true) Directory.CreateDirectory(lstr_RuntimeLogFilePath);

                //di = new DirectoryInfo(lstr_DataLogFilePath);
                //if (di.Exists != true) Directory.CreateDirectory(lstr_DataLogFilePath);


                string lstr_FilePath_AsLogtype = "";

                if (pn_LogType == 1)
                    lstr_FilePath_AsLogtype = lstr_RuntimeLogFilePath;
                else if (pn_LogType == 2)
                    lstr_FilePath_AsLogtype = lstr_DataLogFilePath;
                else
                    lstr_FilePath_AsLogtype = lstr_RuntimeLogFilePath;

                FileInfo lo_FileInfo = new FileInfo(lstr_FilePath_AsLogtype);

                FileStream fs = new FileStream(lstr_FilePath_AsLogtype, FileMode.Append, FileAccess.Write, FileShare.Write);
                
                if (lo_FileInfo.Exists != true)
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        temp = string.Format("[{0}] , {1}", lstr_tempLoggingTime, pstr_LogString);
                        sw.WriteLine(temp);
                        sw.Flush();
                        sw.Close();
                    }
                }
                else
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        temp = string.Format("[{0}] , {1}", lstr_tempLoggingTime, pstr_LogString);
                        sw.WriteLine(temp);
                        sw.Flush();
                        sw.Close();

                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }

        }

        public void Log(int pn_LogType, string sModel, int nID, string pstr_LogString)
        {
            string lstr_tempLoggingTime = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss");

            string lstr_LogDirPath = "D:";
            DirectoryInfo di = new DirectoryInfo(lstr_LogDirPath);
            if (di.Exists != true) Directory.CreateDirectory(lstr_LogDirPath);

            string lstr_LogDateDirPath = lstr_LogDirPath + "\\" + DateTime.Today.ToString("yyyy-MM-dd");
            di = new DirectoryInfo(lstr_LogDateDirPath);
            if (di.Exists != true) Directory.CreateDirectory(lstr_LogDateDirPath);

            lstr_LogDateDirPath = lstr_LogDirPath + "\\" + DateTime.Today.ToString("yyyy-MM-dd") + "\\" + sModel;
            di = new DirectoryInfo(lstr_LogDateDirPath);
            if (di.Exists != true) Directory.CreateDirectory(lstr_LogDateDirPath);


            string lstr_RuntimeLogFilePath = lstr_LogDateDirPath + "\\Runtime_Log" + DateTime.Today.ToString("yyyy-MM-dd") + ".log";
            string lstr_DataLogFilePath = lstr_LogDateDirPath + "\\Data_Log" + DateTime.Today.ToString("yyyy-MM-dd") + "_" + nID.ToString()  +".csv";

            string lstr_DataLogFilePath_WB = lstr_LogDateDirPath + "\\WeightBlack_Log" + DateTime.Today.ToString("yyyy-MM-dd") + "_" + nID.ToString() + ".csv";
            string lstr_DataLogFilePath_WG = lstr_LogDateDirPath + "\\WeightGray_Log" + DateTime.Today.ToString("yyyy-MM-dd") + "_" + nID.ToString() + ".csv";


            string temp;

            try
            {
                

                

                //di = new DirectoryInfo(lstr_RuntimeLogFilePath);
                //if (di.Exists != true) Directory.CreateDirectory(lstr_RuntimeLogFilePath);

                //di = new DirectoryInfo(lstr_DataLogFilePath);
                //if (di.Exists != true) Directory.CreateDirectory(lstr_DataLogFilePath);


                string lstr_FilePath_AsLogtype = "";

                if (pn_LogType == 1)
                    lstr_FilePath_AsLogtype = lstr_RuntimeLogFilePath;
                else if (pn_LogType == 2)
                    lstr_FilePath_AsLogtype = lstr_DataLogFilePath;
                else if (pn_LogType == 3)
                    lstr_FilePath_AsLogtype = lstr_DataLogFilePath_WB;  //weight log
                else if (pn_LogType == 4)
                    lstr_FilePath_AsLogtype = lstr_DataLogFilePath_WG;  //weight log
                else
                    lstr_FilePath_AsLogtype = lstr_RuntimeLogFilePath;

                FileInfo lo_FileInfo = new FileInfo(lstr_FilePath_AsLogtype);

                FileStream fs = new FileStream(lstr_FilePath_AsLogtype, FileMode.Append, FileAccess.Write, FileShare.Write);

                if (lo_FileInfo.Exists != true)
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        temp = string.Format("[{0}] , {1}", lstr_tempLoggingTime, pstr_LogString);
                        sw.WriteLine(temp);
                        sw.Flush();
                        sw.Close();
                    }
                }
                else
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        temp = string.Format("[{0}] , {1}", lstr_tempLoggingTime, pstr_LogString);
                        sw.WriteLine(temp);
                        sw.Flush();
                        sw.Close();

                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }

        }

    }
}
