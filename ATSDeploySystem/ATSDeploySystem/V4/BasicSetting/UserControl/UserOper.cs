using AntdUI;
using Dapper;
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
    public partial class UserOper : UserControl
    {
        private long _no;
        public UserOper(long NO = 0)
        {
            InitializeComponent();
            _no = NO;
        }

        private void UserOper_Load(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                if (_no > 0)
                {
                    var userInfo = connection.Query<userpermission>("select * from userpermission where NO=@NO", new { NO = _no }).FirstOrDefault();
                    input_Id.Text = userInfo.ID;
                    input_name.Text = userInfo.Name;
                    input_pw.Text=userInfo.PassWd;
                    select_permission.Text = userInfo.Permission;
                }
            
            }
        }

        private void button_cancel_Click(object sender, EventArgs e)
        {
            this.FindPARENT().Close();
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                if (input_Id.Text.IsEmpty())
                {
                    AntdUI.Message.error(this.ParentForm, "工號不能為空！", Font);
                    return;
                }
                if (input_name.Text.IsEmpty())
                {
                    AntdUI.Message.error(this.ParentForm, "姓名不能為空！", Font);
                    return;
                }
                if (input_pw.Text.IsEmpty())
                {
                    AntdUI.Message.error(this.ParentForm, "密碼不能為空！", Font);
                    return;
                }
                if (select_permission.Text.IsEmpty())
                {
                    AntdUI.Message.error(this.ParentForm, "角色不能為空！", Font);
                    return;
                }
                userpermission user = new userpermission();
                user.ID = input_Id.Text.Trim();
                user.Name = input_name.Text.Trim();
                user.PassWd = input_pw.Text.Trim();
                user.Permission = select_permission.Text;
                user.IsSync = false;
                user.OutCompany = Program.CompanyCode;
                if (_no == 0)
                {
                    user.NO = SnowflakeIDcreator.nextId();
                    connection.Execute("insert into userpermission(NO,ID,Name,PassWd,Permission,IsSync,OutCompany) value(@NO,@ID,@Name,@PassWd,@Permission,@IsSync,@OutCompany)", user);

                }
                else
                {
                    user.NO = _no;
                    connection.Execute("update userpermission set ID=@ID,Name=@Name,PassWd=@PassWd,Permission=@Permission where NO=@NO", user);
                }
                AntdUI.Message.success(this.ParentForm, "保存成功！", Font);
                this.FindPARENT().Close();
            }
        }
    }


}
