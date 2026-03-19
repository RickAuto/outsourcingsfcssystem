using AntdUI;
using Dapper;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATSDeploySystem
{
    public partial class PnOper : UserControl
    {
        bool isEdit = false;
        public PnOper(dynamic model = null)
        {
            InitializeComponent();

            if (model != null)
            {
                input_pn.Text = model.PN;
                select_IsAutoUpload.SelectedValue = model.IsAutoUpload == 1 ? "Y" : "N";
                select_IsPo.SelectedValue = model.IsPo == 1 ? "Y" : "N";
                select_IsWg.SelectedValue = model.IsWg == 1 ? "Y" : "N";
                select_PackingType.SelectedValue = model.PackingType;
                input_pn.Enabled = false;
                isEdit = true;
            }
        }

        private void PnOper_Load(object sender, EventArgs e)
        {
            if (!isEdit)
            {
                select_IsAutoUpload.SelectedIndex = 1;
                select_IsPo.SelectedIndex = 1;
                select_IsWg.SelectedIndex = 1;
                select_PackingType.SelectedIndex = 0;
            }
        }

        private void button_cancel_Click(object sender, EventArgs e)
        {
            this.FindPARENT().Close();
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            otherscompany_pn pnInfo = new otherscompany_pn();
            pnInfo.PN = input_pn.Text.Trim();
            pnInfo.IsAutoUpload = select_IsAutoUpload.Text == "Y";
            pnInfo.IsPo = select_IsPo.Text == "Y";
            pnInfo.IsWg = select_IsWg.Text == "Y";
            pnInfo.PackingType = select_PackingType.Text;

            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                if (isEdit)
                {
                    connection.Execute("update otherscompany_pn set IsAutoUpload=@IsAutoUpload,IsPo=@IsPo,IsWg=@IsWg,PackingType=@PackingType where PN=@PN", pnInfo);
                    AntdUI.Message.success(this.ParentForm, "保存成功！！！", Font);
                }
                else
                {
                    var model = connection.QueryFirstOrDefault<otherscompany_pn>("select * from otherscompany_pn where pn=@PN", pnInfo);
                    if (model != null)
                    {
                        AntdUI.Message.error(this.ParentForm, "該料號已經存在，請忽重複填寫！！！", Font);
                        return;
                    }
                    connection.Execute("insert into otherscompany_pn(PN,IsAutoUpload,IsPo,IsWg,PackingType)value(@PN,@IsAutoUpload,@IsPo,@IsWg,@PackingType)", pnInfo);
                    AntdUI.Message.success(this.ParentForm, "保存成功！！！", Font);
                }
                this.FindPARENT().Close();
            }
        }
    }
}
