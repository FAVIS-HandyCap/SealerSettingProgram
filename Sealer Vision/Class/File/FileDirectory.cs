using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace FAVIS
{
    class CFileDirectory
    {

        public bool FolderDelete(string pStr_FolderPath)
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(pStr_FolderPath);
                System.IO.FileInfo[] files = dir.GetFiles("*.*", SearchOption.AllDirectories);

                foreach (System.IO.FileInfo file in files)
                    file.Attributes = FileAttributes.Normal;

                Directory.Delete(pStr_FolderPath, true);

                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
