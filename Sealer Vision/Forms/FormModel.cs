using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;


namespace FAVIS
{
    public partial class FormModel : Form
    {

        private CINIFile m_INI = new CINIFile();
        public string m_strModelName;
        public string m_strModelCode;


        public FormModel()
        {
            InitializeComponent();

        }

        private void button_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormModel_Load(object sender, EventArgs e)
        {
            m_strModelName = "";
            m_strModelCode = "";

            ReadModelList();
        }

        private void Form_Init()
        {
            // Model ListView init
            listView_Model.View = View.Details;
            listView_Model.CheckBoxes = false;
            listView_Model.GridLines = true;
            listView_Model.Sorting = SortOrder.None;
            listView_Model.FullRowSelect = true;
            listView_Model.MultiSelect = false;
            listView_Model.HideSelection = false;

        }

        public void ReadModelList()
        {

            m_INI.set_INI_Path(PATH.CONFIG_PATH + "\\Model\\Model_List.ini");

            int nModel = 0;

            string strValue = m_INI.ReadValue("COMMON", "Total");

            if (strValue != "")
            {
                nModel = Convert.ToInt16(strValue);
            }

            for (int i = 0; i < nModel; i++)
            {
                m_strModelName = m_INI.ReadValue("MODEL" + i, "NAME");
                m_strModelCode = m_INI.ReadValue("MODEL" + i, "CODE");

                if (m_strModelName != "" && m_strModelCode != "")
                {
                    AddModel(m_strModelName, m_strModelCode);
                }
            }
        }

        private void button_Add_Click(object sender, EventArgs e)
        {
            //string[] value = { "Name 1", "Code 1" };

            //if (InputBox.GetInputTwoString("Add Model", "Add Model name and code", ref value) == DialogResult.OK)
            //{
            //    AddModel(value[0], value[1]);
            //}

            if (textBox_ModelName.Text == "" || textBox_ModelCode.Text == "")
            {
                MessageBox.Show("Invalid model name or code");
                return;
            }

            ListView.ListViewItemCollection listitemcoll = listView_Model.Items;

            // 모델 총 수량 넘었는지 확인
            if (listitemcoll.Count >= 100)
            {
                MessageBox.Show("Can not Add over 100 models.", "Important Notice", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                return;
            }

            bool bOverlap = false;

            // 동일한 코드의 모델 존재 여부 확인
            foreach (ListViewItem listitems in listitemcoll)
            {
                if (listitems.SubItems[2].Text == textBox_ModelCode.Text)
                {
                    bOverlap = true;
                }
            }

            if (bOverlap)
            {
                MessageBox.Show("Model Code is Already Used.", "Important Note", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else
            {
                m_strModelName = textBox_ModelName.Text;
                m_strModelCode = textBox_ModelCode.Text;

                AddModel(m_strModelName, m_strModelCode);

                textBox_ModelName.Text = "";
                textBox_ModelCode.Text = "";

                if (Directory.Exists(PATH.CONFIG_PATH + "\\MODEL") == false)
                {
                    Directory.CreateDirectory(PATH.CONFIG_PATH + "\\MODEL");
                }

                SaveModelList();

                Directory.CreateDirectory(PATH.CONFIG_PATH + "\\MODEL\\" + m_strModelCode);
            }

        }

        

        public void AddModel(string strName, string strCode)
        {
            int totalcount;
            string[] arrData = new string[3];
            ListViewItem itm;

            totalcount = listView_Model.Items.Count + 1;
           
            //add items to ListView
            arrData[0] = totalcount.ToString();             // index
            arrData[1] = strName;      // name
            arrData[2] = strCode;      // code
        
            itm = new ListViewItem(arrData);
            listView_Model.Items.Add(itm);
        }

        private void SaveModelList()
        {

            string pName;
            string pCode;
            int i = 0;

            m_INI.set_INI_Path(PATH.CONFIG_PATH + "\\Model\\Model_List.ini");

            

            ListView.ListViewItemCollection listitemcoll = listView_Model.Items;

            m_INI.WriteValue("COMMON", "Total", listitemcoll.Count.ToString());

            // 리스트에 존재하는 목록 업데이트
            foreach (ListViewItem listitems in listitemcoll)
            {
                i = i + 1;
                pName = listitems.SubItems[1].Text;
                pCode = listitems.SubItems[2].Text;
               
                m_INI.WriteValue("MODEL" + (i - 1), "NAME", pName);
                m_INI.WriteValue("MODEL" + (i - 1), "CODE", pCode);
            }

            // 리스트 이외의 목록 모두 지움
            for (int j = i; j < CONSTANT.MAX_MODEL; j++)
            {
                m_INI.DeleteSection("MODEL" + j);

                //m_INI.WriteValue("MODEL" + j, "NAME", "");
                //m_INI.WriteValue("MODEL" + j, "CODE", "");
            }

        }

        

        private void listView_Model_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listView_Model.Items)
            {
                if (item.Selected == true)
                {
                    item.BackColor = SystemColors.Highlight;
                }
                else
                {
                    item.BackColor = SystemColors.Window;
                }
            }
        }

        private void button_Load_Click(object sender, EventArgs e)
        {
            int selectedcount = 0;
            int selectedindex = -1;

            selectedcount = listView_Model.SelectedItems.Count;

            if (selectedcount > 0)
            {
                selectedindex = listView_Model.SelectedItems[0].Index;
                Program.MainForm.m_frmSetup.m_SelectedModelName = listView_Model.SelectedItems[0].SubItems[1].Text;
                Program.MainForm.m_frmSetup.m_SelectedModelCode = listView_Model.SelectedItems[0].SubItems[2].Text;

                this.Close();
            }
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            int selectedcount = 0;
            int selectedindex = -1;
            string selectedtext;
            string mStr_Path;

            selectedcount = listView_Model.SelectedItems.Count;

            if (selectedcount > 0)
            {
                DialogResult diaResult = MessageBox.Show("Delete Model ?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (diaResult == DialogResult.Yes)
                {

                    selectedtext = listView_Model.SelectedItems[0].SubItems[2].Text;
                    mStr_Path = PATH.CONFIG_PATH + "\\Model\\" + selectedtext;


                    // 현재 로딩된 모델인지 확인하여 현재 모델일 경우 그냥 빠지기
                    if (Program.MainForm.m_frmSetup.m_SelectedModelCode == selectedtext)
                    {
                        MessageBox.Show("This is current setup model. Can Not Delete This Model.", "Important Note", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                        return;
                    }

                    // 해당 모델 폴더 삭제
                    if(System.IO.Directory.Exists(mStr_Path))
                    {
                        CFileDirectory m_DirManage = new CFileDirectory();

                        if (m_DirManage.FolderDelete(mStr_Path) == false)
                        {
                            MessageBox.Show("Can Not Delete Folder.", "Fault", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                            return;
                        }
                    }

                    //모델 리스트 정리
                    selectedindex = listView_Model.SelectedItems[0].Index;

                    listView_Model.SelectedItems[0].Remove();

                    ListView.ListViewItemCollection listitemcoll = listView_Model.Items;

                    int i = 0;

                    foreach (ListViewItem listitems in listitemcoll)
                    {
                        i = i + 1;
                        listitems.SubItems[0].Text = i.ToString();
                    }

                    //정리된 모델리스트 기준으로 저장
                    SaveModelList();
                }

            }
        }

        private void button_PartList_Click(object sender, EventArgs e)
        {
            if (listView_Model.SelectedItems.Count <= 0)
            {
                MessageBox.Show("No selected model!");
                return;
            }


            FormPartList f = new FormPartList();

            f.m_strCarType = listView_Model.SelectedItems[0].SubItems[2].Text;

            f.ShowDialog();


        }
    }
}
