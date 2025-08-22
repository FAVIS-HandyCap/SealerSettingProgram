using System;
using System.Collections.Generic;
using System.ComponentModel;

using System.Windows.Forms;
using System.IO;

namespace FAVIS
{
    public partial class FormPartList : Form
    {
        public string m_strCarType = "";

        public FormPartList()
        {
            InitializeComponent();
        }

        private void FormPartList_Load(object sender, EventArgs e)
        {
            Display_PartList();
        }

        private void Display_PartList()
        {
            CINIFile CxIni = new CINIFile();

            string strPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_strCarType + "\\Part_List.ini";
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

            
            ListViewItem itm;

            for (int i = 0; i < nPart; i++)
            {
                string[] arrData = new string[4];

                //add items to ListView
                arrData[0] = (i+1).ToString();             // index

                szValue = CxIni.ReadValue("Part" + i, "Name");
                arrData[1] = szValue;     

                szValue = CxIni.ReadValue("Part" + i, "Code");
                arrData[2] = szValue;      

                szValue = CxIni.ReadValue("Part" + i, "ALWAYS");
                if (szValue.ToUpper() == "TRUE")
                {
                    arrData[3] = szValue;
                }

                // 리스트에 Add
                itm = new ListViewItem(arrData);

                listView_PartList.Items.Add(itm);
            }

        }


        private void AddPart(string strName, string strCode)
        {
            int totalcount;
            string[] arrData = new string[3];
            ListViewItem itm;

            totalcount = listView_PartList.Items.Count + 1;

            //add items to ListView
            arrData[0] = totalcount.ToString();             // index
            arrData[1] = strName;      // name
            arrData[2] = strCode;      // code

            itm = new ListViewItem(arrData);
            listView_PartList.Items.Add(itm);
        }

        private void button_Add_Part_Click(object sender, EventArgs e)
        {
            if (textBox_PartlName.Text == "" || textBox_ControlCode.Text == "")
            {
                MessageBox.Show("Empty name or code is not acceptable.", "Important Note", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                return;
            }

            ListView.ListViewItemCollection listitemcoll = listView_PartList.Items;
            bool bOverlap = false;

            foreach (ListViewItem listitems in listitemcoll)
            {
                if (listitems.SubItems[2].Text == textBox_PartlName.Text)
                {
                    bOverlap = true;
                }
            }

            //foreach (ListViewItem listitems in listitemcoll)
            //{
            //    //if (listitems.SubItems[3].Text == textBox_ControlCode.Text)
            //    {
            //        bOverlap = true;
            //    }
            //}

            if (bOverlap)
            {
                MessageBox.Show("Name or Code is Already Used.", "Important Notice", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                return;
            }


            AddPart(textBox_PartlName.Text, textBox_ControlCode.Text);

            SavePartList();

            Directory.CreateDirectory(PATH.CONFIG_PATH + "\\MODEL\\" + m_strCarType + "\\" + textBox_PartlName.Text);

            textBox_PartlName.Text = "";
            textBox_ControlCode.Text = "";
        }

        private void SavePartList()
        {

            string pName;
            string pCode;

            int i = 0;

            CINIFile CxIni = new CINIFile();

            string strPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_strCarType + "\\Part_List.ini";
            CxIni.set_INI_Path(strPath);



            ListView.ListViewItemCollection listitemcoll = listView_PartList.Items;

            CxIni.WriteValue("COMMON", "Total", listitemcoll.Count.ToString());

            // 리스트에 존재하는 목록 업데이트
            foreach (ListViewItem listitems in listitemcoll)
            {
                i = i + 1;
                pName = listitems.SubItems[1].Text;
                pCode = listitems.SubItems[2].Text;
      
                CxIni.WriteValue("Part" + (i - 1), "NAME", pName);
                CxIni.WriteValue("Part" + (i - 1), "CODE", pCode);

            }

            // 리스트 이외의 목록 모두 지움
            for (int j = i; j < CONSTANT.MAX_MODEL; j++)
            {
                CxIni.DeleteSection("Part" + j);

                //CxIni.WriteValue("Part" + j, "NAME", "");
                //CxIni.WriteValue("Part" + j, "CODE", "");
                //CxIni.WriteValue("Part" + j, "ALWAYS", "");
            }

        }

        private void button_Delete_Part_Click(object sender, EventArgs e)
        {
            int selectedcount = 0;
            int selectedindex = -1;
            string selectedtext;
            string mStr_Path;

            selectedcount = listView_PartList.SelectedItems.Count;

            if (selectedcount > 0)
            {
                DialogResult diaResult = MessageBox.Show("Delete Part ?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (diaResult == DialogResult.Yes)
                {

                    selectedtext = listView_PartList.SelectedItems[0].SubItems[1].Text;
                    mStr_Path = PATH.CONFIG_PATH + "\\Model\\" + m_strCarType + "\\" + selectedtext;


                    // 해당 모델 폴더 삭제
                    if (System.IO.Directory.Exists(mStr_Path))
                    {
                        CFileDirectory m_DirManage = new CFileDirectory();

                        if (m_DirManage.FolderDelete(mStr_Path) == false)
                        {
                            MessageBox.Show("Can Not Delete Folder.", "Fault", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                            return;
                        }
                    }

                    //모델 리스트 정리
                    selectedindex = listView_PartList.SelectedItems[0].Index;

                    listView_PartList.SelectedItems[0].Remove();

                    ListView.ListViewItemCollection listitemcoll = listView_PartList.Items;

                    int i = 0;

                    foreach (ListViewItem listitems in listitemcoll)
                    {
                        i = i + 1;
                        listitems.SubItems[0].Text = i.ToString();
                    }

                    //정리된 모델리스트 기준으로 저장
                    SavePartList();
                }

            }
        }

        private void MovePart(int index, ListViewItem originalItem)
        {
            // 제거
            listView_PartList.SelectedItems[0].Remove();

            // 추가
            listView_PartList.Items.Insert(index, originalItem);

            // 번호 재 기입
            ListView.ListViewItemCollection listitemcoll = listView_PartList.Items;
            int i = 0;
            foreach (ListViewItem listitems in listitemcoll)
            {
                i = i + 1;
                listitems.SubItems[0].Text = i.ToString();
            }

            originalItem.Selected = true;
            originalItem.Focused = true;

            listView_PartList.Focus();
        }

        private void button_GoUp_Click(object sender, EventArgs e)
        {
            if (listView_PartList.SelectedItems.Count > 0)
            {
                ListViewItem originalItem = (ListViewItem)listView_PartList.SelectedItems[0].Clone();
                int index = listView_PartList.SelectedItems[0].Index;

                if (index > 0)
                {
                    index--;
                    MovePart(index, originalItem);

                    SavePartList();

                }
            }
        }

        private void button_GoDown_Click(object sender, EventArgs e)
        {
            if (listView_PartList.SelectedItems.Count > 0)
            {
                ListViewItem originalItem = (ListViewItem)listView_PartList.SelectedItems[0].Clone();
                int index = listView_PartList.SelectedItems[0].Index;

                if (index < listView_PartList.Items.Count - 1)
                {
                    index++;
                    MovePart(index, originalItem);

                    SavePartList();

                }
            }
        }
    }
}
