using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using Cognex.VisionPro;
using Cognex.VisionPro.ImageFile;

namespace FAVIS
{
    public class CImageFile
    {
        public CogImageFileTool mo_cogImgFileTool;

        public CImageFile()
        {
            mo_cogImgFileTool = new CogImageFileTool();
        }

        public ICogImage Load_ImageFile(string pstr_Path)
        {
            try
            {
                mo_cogImgFileTool.Operator.Open(@pstr_Path, CogImageFileModeConstants.Read);
                mo_cogImgFileTool.Run();

                ICogImage lo_Image8bit = mo_cogImgFileTool.OutputImage;

                mo_cogImgFileTool.Operator.Close();

                return lo_Image8bit;
            }
            catch
            {
                return null;
            }

        }

        public ICogImage Load_FastCogImage(string  path)
        {
            if (path == "") return null;
            byte[] imageDate = File.ReadAllBytes(path);
            using(var ms = new MemoryStream(imageDate))
            using (var bmp = new Bitmap(ms))
            {
                //ICogImage lo_Image8bit = 
                return new CogImage16Grey(bmp);
            }

        }



        public bool Save_ImageFile(string pstr_path, ICogImage po_CogMonoImg)
        {
            mo_cogImgFileTool = new CogImageFileTool();
            try
            {
                mo_cogImgFileTool.InputImage = po_CogMonoImg;
                mo_cogImgFileTool.Operator.Open(pstr_path, CogImageFileModeConstants.Write);

                mo_cogImgFileTool.Run();

                mo_cogImgFileTool.Operator.Close();
                return true;
            }
            catch
            {
                return false;
            }

        }
    }
}
