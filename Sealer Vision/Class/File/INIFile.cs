using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Runtime.InteropServices;

namespace FAVIS
{
    public class CINIFile
    {
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(String section, String key, String val, String filePath);
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(String section, String key, String def, StringBuilder retVal, int size, String filePath);

        private String mstr_INIPath;


        public void set_INI_Path(String INIPath)
        {
            mstr_INIPath = INIPath;
        }


        public bool IsExist()
        {
            return File.Exists(mstr_INIPath);
        }

        //"G:\\FA Prj\\중국 염성 DYK#31 의장\\06 soc\\02 Sealer(GoCator)\\20240121-2112 widthMinMaxNgCountlong\\KCN#31 Front Sealer\\Sealer Vision\\bin\\x64\\Debug\\CONFIG\\MODEL\\41\\Step2\\s1\\ToolParam.ini"
        public bool WriteValue(string strSection, string strKey, string strValue)   //, string lstr_INIPath)
        {
            WritePrivateProfileString(strSection, strKey, strValue, mstr_INIPath);
            return true;
        }

        //G:\\FA Prj\\중국 염성 DYK#31 의장\\06 soc\\02 Sealer(GoCator)\\20240121-2112 width long\\KCN#31 Front Sealer\\Sealer Vision\\bin\\x64\\Debug\\CONFIG\\MODEL\\41\\Step1\\s1\\ToolParam.ini"
        public string ReadValue(string strSection, string Key)  //, string lstr_INIPath)
        {
            StringBuilder strValue = new StringBuilder(255);
            int i = GetPrivateProfileString(strSection, Key, "", strValue, 255, mstr_INIPath);
            return strValue.ToString();
        }

        public void DeleteSection(string strSection) //,string lstr_INIPath)
        {
            WritePrivateProfileString(strSection, null, null, mstr_INIPath);
        }

    }
}
