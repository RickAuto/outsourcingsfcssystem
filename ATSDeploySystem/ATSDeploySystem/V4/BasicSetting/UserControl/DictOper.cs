using AntdUI;
using Dapper;
using MySql.Data.MySqlClient;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ICSharpCode.SharpZipLib.Zip.ZipEntryFactory;

namespace ATSDeploySystem
{
    public partial class DictOper : UserControl
    {
        private string _dictType;
        private long _id=0;
        public DictOper(string dictType, long Id)
        {
            InitializeComponent();
            _dictType = dictType;
            _id = Id;
            input_dictType.Text = _dictType;

            if (Id > 0)
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    string sql = "select * from sys_dictionaryinfo where Id=@Id";
                    var model = connection.QueryFirstOrDefault<sys_dictionaryinfo>(sql,new {Id= Id });
                    input_dictLabel.Text = model.DictLabel;
                    input_dictValue.Text = model.DictValue;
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
                var tran = connection.BeginTransaction();
                try
                {
                    sys_dictionaryinfo dictInfo = new sys_dictionaryinfo();
                    dictInfo.DictType = _dictType;
                    dictInfo.DictValue = input_dictValue.Text;
                    dictInfo.DictLabel = input_dictLabel.Text;
                    if (_id == 0)
                    {
                        dictInfo.Id = SnowflakeIDcreator.nextId();
                        string sqlSelect = "select * from sys_dictionaryinfo where DictType=@DictType and DictValue=@DictValue";
                        var entity = connection.QueryFirstOrDefault<sys_dictionaryinfo>(sqlSelect, dictInfo, tran);
                        if (entity != null)
                        {
                            AntdUI.Message.error(this.ParentForm, "不能重複添加，請檢查！！！", Font);
                            return;
                        }

                        var sql = $"insert into sys_dictionaryinfo(Id,DictType,DictLabel,DictValue) values(@Id,@DictType,@DictLabel,@DictValue)";
                        connection.Execute(sql, dictInfo, tran);
                        AntdUI.Message.success(this.ParentForm, "保存成功！", Font);
                    }
                    else
                    {
                        dictInfo.Id = _id;
                        var sql = $"update sys_dictionaryinfo set DictLabel=@DictType,DictValue=@DictValue where Id=@Id";
                        connection.Execute(sql, dictInfo, tran);

                        sql = $"update sys_dictionary set IsSync=0 where DictType=@DictType";
                        connection.Execute(sql, new { DictType = _dictType }, tran);
                        AntdUI.Message.success(this.ParentForm, "修改成功！", Font);
                    }
                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    AntdUI.Message.error(this.ParentForm, "修改失敗，原因：" + ex.Message, Font);
                    return;
                }
                this.FindPARENT().Close();
            }
        }
    }
}
