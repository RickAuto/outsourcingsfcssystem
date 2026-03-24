using AntdUI;
using Dapper;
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

namespace ATSDeploySystem.V4.SFCS
{
    public partial class frmPacking : WncForm
    {
        private List<pnroutingdetails> listPnRouting = null;
        private otherscompany_pn pnInfo = null;
        public List<string> dataSource = new List<string>();
        private string Mo = string.Empty;
        private string carton = string.Empty;
        private string box = string.Empty;
        public frmPacking(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void select_model_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            if (select_model.Text.IsEmpty())
            {
                select_pn.Text = input_stationNo.Text = input_stationNo.Text = "";
                select_pn.Items.Clear();
            }
            else
            {
                select_pn.Items.AddRange(listPnRouting.Where(x => x.Model == select_model.Text).Select(p => p.PN).Distinct().ToArray());
            }
        }

        private void frmPacking_Load(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                listPnRouting = connection.Query<pnroutingdetails>("select A.* from pnroutingdetails A,otherscompany_pn B where A.PN=B.PN and A.TerminalStatus='Approved' and B.PackingType='Default' and StationName='Packing'").ToList();
                select_model.Items.Clear();
                select_model.Items.AddRange(listPnRouting.Select(p => p.Model).Distinct().ToArray());
            }
        }

        private void button_sure_Click(object sender, EventArgs e)
        {
            button_sure.Enabled = false;
            if (select_model.Text.IsEmpty())
            {
                AntdUI.Message.error(this, "機種必須選擇！", Font);
                return;
            }
            if (select_model.Text!= select_model.SelectedValue.ToString())
            {
                AntdUI.Message.error(this, "機種必須選擇,不能手動輸入！", Font);
                return;
            }
            if (select_pn.Text != select_pn.SelectedValue.ToString())
            {
                AntdUI.Message.error(this, "料號必須選擇,不能手動輸入！", Font);
                return;
            }
            input_carton.Text = "";
            input_carton.Enabled = true;
            input_carton.Focus();
            button_change.Text = "設定";
            input_fullqty.Text = "";
            input_length.Text = "";
            input_length1.Text = "";
            input_length2.Text = "";
            input_length1.Enabled = input_firstword1.Enabled = input_sn1.Enabled = false;
            input_length2.Enabled = input_firstword2.Enabled = input_sn2.Enabled = false;
        }

        private void button_change_Click(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                string Model = select_model.Text.Trim();
                string PN = select_pn.Text.Trim();
                string StationID = input_stationNo.Text.Trim();
                string StationName = input_stationName.Text.Trim();
                string CartonID = input_carton.Text.ToUpper().Trim();
                string ReadCartonIDModel = "";
                string ReadCartonIDPN = "";
                int ReadCartonIDFullQty = 0;
                int ReadCartonIDInBoxQty = 0;
                int ReadCartonIDSN1Check = 0;
                int ReadCartonIDSN2Check = 0;
                if (button_change.Text == "設定")
                {
                    string _sPSNLength = input_length.Text.Trim().ToUpper();
                    string _sPSNFirstWord = input_firstword.Text.Trim().ToUpper();
                    string _sPSNLength1 = input_length1.Text.Trim().ToUpper();
                    string _sPSNFirstWord1 = input_firstword1.Text.Trim().ToUpper();
                    string _sPSNLength2 = input_length2.Text.Trim().ToUpper();
                    string _sPSNFirstWord2 = input_firstword2.Text.Trim().ToUpper();

                    long groupId = SnowFlakeId.Instance().Next();
                    int CartionIDQty = input_fullqty.Value.ToInt();
                    if (CartonID == "")
                    {
                        alert1.Text = "请输入箱号！！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        input_carton.Focus();
                        return;
                    }
                    else if (input_fullqty.Text.Trim() == "")
                    {
                        alert1.Text = "请输入当前箱号满箱数量！！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        input_fullqty.Focus();
                        return;
                    }
                    else if (_sPSNLength == "")
                    {
                        alert1.Text = "PSN長度需要設定！！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        input_length.Focus();
                        return;
                    }
                    else if (_sPSNFirstWord == "")
                    {
                        alert1.Text = "FirstWord需要設定！！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        input_firstword.Focus();
                        return;
                    }
                    else if (checkbox_sn1.Checked && (_sPSNLength1 == "" || _sPSNFirstWord1 == ""))
                    {
                        alert1.Text = "SN1長度和FirstWord1需要設定！！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        input_length1.Focus();
                        return;
                    }
                    else if (checkbox_sn2.Checked && (_sPSNLength2 == "" || _sPSNFirstWord2 == ""))
                    {
                        alert1.Text = "SN2長度和FirstWord2需要設定！！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        input_length2.Focus();
                        return;
                    }
                    else
                    {

                        #region #. 获取卡通箱号信息，没有写入
                        string ReadSqlString = "select * from otherscompanycartonidtracking where CartonID=@CartonID";
                        var ReadData = connection.QueryFirstOrDefault<otherscompanycartonidtracking>(ReadSqlString,new { CartonID = CartonID });
                        if (ReadData != null)
                        {
                            if (ReadData.InQty == 0)
                            {
                                ReadSqlString = "delete from otherscompanycartonidtracking where No=@No";
                                connection.Execute(ReadSqlString, new { No = ReadData.No });

                                ReadSqlString = "update otherscompany_carton_setting set IsActive=0 where CartonId=@CartonId and IsActive=1";
                                connection.Execute(ReadSqlString, new { CartonID = CartonID });
                            }
                            else
                            {
                                ReadCartonIDModel = ReadData.Model;
                                ReadCartonIDPN = ReadData.PN;
                                ReadCartonIDFullQty = ReadData.FullQty.Value;
                                ReadCartonIDInBoxQty = ReadData.InQty.Value;
                                ReadCartonIDSN1Check = ReadData.SN1Checked.Value;
                                ReadCartonIDSN2Check = ReadData.SN2Checked.Value;
                            }
                        }

                        ReadSqlString = "select * from otherscompany_carton_setting where CartonId=@CartonId and IsActive=1";
                        otherscompany_carton_setting cartonSetting = connection.QueryFirstOrDefault<otherscompany_carton_setting>(ReadSqlString, new { CartonID = CartonID });
                        if (cartonSetting == null)
                        {
                            ReadSqlString = "insert into otherscompany_carton_setting(Id,CartonId,Length,FirstWord,Length1,FirstWord1,Length2,FirstWord2,CreateBy,CreateDate) VALUES(@Id,@CartonId,@Length,@FirstWord,@Length1,@FirstWord1,@Length2,@FirstWord2,@CreateBy,@CreateDate)";
                            cartonSetting = new otherscompany_carton_setting();
                            cartonSetting.Id = SnowflakeIDcreator.nextId();
                            cartonSetting.CartonId = CartonID;
                            cartonSetting.Length = _sPSNLength.ToInt();
                            cartonSetting.FirstWord = _sPSNFirstWord;
                            if (checkbox_sn1.Checked)
                            {
                                cartonSetting.Length1 = _sPSNLength1.ToInt();
                                cartonSetting.FirstWord1 = _sPSNFirstWord1;
                            }
                            if (checkbox_sn2.Checked)
                            {
                                cartonSetting.Length2 = _sPSNLength2.ToInt();
                                cartonSetting.FirstWord2 = _sPSNFirstWord2;
                            }
                            cartonSetting.CreateBy = Program.LoginUser;
                            cartonSetting.CreateDate = System.DateTime.Now;
                            connection.Execute(ReadSqlString, cartonSetting);
                        }
                        else
                        {
                            input_length.Text = cartonSetting.Length.ToString();
                            input_length1.Text = cartonSetting.Length1.ToString();
                            input_length2.Text = cartonSetting.Length2.ToString();
                            input_firstword.Text = cartonSetting.FirstWord;
                            input_firstword1.Text = cartonSetting.FirstWord1;
                            input_firstword2.Text = cartonSetting.FirstWord2;
                        }
                        #endregion

                        #region #. 自检CartonID信息 
                        //检查CartonID是否存在？若存在自动带出入箱数量  
                        //比对满箱数量，机种料号是否匹配，不匹配则重新输入
                        if (ReadCartonIDModel == "")//没有当前箱号信息，写入服务器
                        {
                            if (DialogResult.Yes == MessageBox.Show("请确认当前作业信息是否正确\n机种:" + Model + "\n料号:" + PN + "\n箱号:" + CartonID + "\n满箱数量:" + CartionIDQty + "\n串号SN1是否串号:" + (checkbox_sn1.Checked ? "是" : "否") + "\n串号SN2是否串号:" + (checkbox_sn2.Checked ? "是" : "否"), "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.Information))
                            {
                                string InsertString = "insert into otherscompanycartonidtracking (No,CartonID,Model,PN,FullQty,InQty,SN1Checked,SN2Checked,OutCompany,CreateDate) value (@No,@CartonID,@Model,@PN,@FullQty,@InQty,@SN1Checked,@SN2Checked,@OutCompany,@CreateDate)";
                                connection.Execute(InsertString, new { No = SnowFlakeId.Instance().Next(), CartonID = CartonID, Model = Model, PN = PN, FullQty = CartionIDQty, InQty = 0, SN1Checked = (checkbox_sn1.Checked ? 1 : 0), SN2Checked = (checkbox_sn2.Checked ? 1 : 0), OutCompany = Program.CompanyCode, CreateDate = DateTime.Now });
                                ReadCartonIDFullQty = CartionIDQty;
                            }
                            else
                            {
                                return;
                            }
                        }
                        else//检查料号信息、满箱数量、是否溢出
                        {
                            if (ReadCartonIDPN != PN)
                            {
                                alert1.Text = "当前作业箱号的机种料号与之前箱号设定不匹配，请确认！！！";
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                                Reset();
                                return;
                            }
                            else if (ReadCartonIDFullQty != CartionIDQty)
                            {
                                alert1.Text = "当前设定的满箱数量与之前设定不匹配，请确认！！！";
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                                Reset();
                                return;
                            }
                            else if (ReadCartonIDInBoxQty >= CartionIDQty)
                            {
                                alert1.Text = "当前箱号已满箱，无法再执行包装动作，请确认！！！";
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                                Reset();
                                return;
                            }
                            else if ((checkbox_sn1.Checked ? 1 : 0) != ReadCartonIDSN1Check)
                            {
                                alert1.Text = "当前设定的串号规格与之前设定不匹配，请确认！！！";
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                                Reset();
                                return;
                            }
                            else if ((checkbox_sn2.Checked ? 1 : 0) != ReadCartonIDSN2Check)
                            {
                                alert1.Text = "当前设定的串号规格与之前设定不匹配，请确认！！！";
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                                Reset();
                                return;
                            }
                        }
                        #endregion

                        #region #.信息检查OK，设置界面
                        button_change.Text = "重新设定";
                        input_carton.Enabled = false;
                        input_fullqty.Enabled = false;
                        input_sn.Clear();
                        if (checkbox_sn1.Checked)
                        {
                            input_sn1.Clear();
                            input_sn1.Enabled = true;
                        }
                        else
                        {
                            input_sn1.Clear();
                            input_sn1.Enabled = false;
                        }

                        if (checkbox_sn2.Checked)
                        {
                            input_sn2.Clear();
                            input_sn2.Enabled = true;
                        }
                        else
                        {
                            input_sn2.Clear();
                            input_sn2.Enabled = false;
                        }
                        shield1.Text = ReadCartonIDInBoxQty.ToString();
                        shield2.Text = (ReadCartonIDFullQty - ReadCartonIDInBoxQty).ToString();
                        input_length.Enabled = false;
                        input_firstword.Enabled = false;
                        input_length1.Enabled = false;
                        input_length2.Enabled = false;
                        input_firstword1.Enabled = false;
                        input_firstword2.Enabled = false;
                        input_sn.Focus();
                        #endregion

                    }
                }
                else
                {
                    #region #.信息检查OK，设置界面
                    button_carton.Text = "设定";
                    input_carton.Enabled = true;
                    input_carton.Clear();
                    input_fullqty.Enabled = true;
                    input_fullqty.Clear();
                    input_sn.Clear();

                    checkbox_sn1.CheckState = CheckState.Unchecked;
                    input_sn1.Clear();
                    input_sn1.Enabled = true;
                    input_length1.Clear();
                    input_firstword1.Clear();
                    input_firstword1.Enabled = true;
                    input_length1.Enabled = true;

                    checkbox_sn2.CheckState = CheckState.Unchecked;
                    input_sn2.Clear();
                    input_sn2.Enabled = true;
                    input_firstword2.Clear();
                    input_length2.Clear();
                    input_firstword2.Enabled = true;
                    input_length2.Enabled = true;

                    input_length.Enabled = true;
                    input_firstword.Enabled = true;

                    alert1.Text = "";
                    alert1.Icon = AntdUI.TType.None;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    ReadCartonIDModel = "";
                    ReadCartonIDPN = "";
                    ReadCartonIDFullQty = 0;
                    ReadCartonIDInBoxQty = 0;
                    ReadCartonIDSN1Check = 0;
                    ReadCartonIDSN2Check = 0;
                    #endregion
                }
            }
        }

        private void Reset()
        {
            dataSource.Add(alert1.Text);
        }

        private void input_carton_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                string CartonID = input_carton.Text.ToUpper().Trim();
                if (CartonID != "")
                {
                    using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                    {
                        string ReadSqlString = "select * from otherscompanycartonidtracking where CartonID=@CartonID";
                        var ReadData = connection.QueryFirstOrDefault<otherscompanycartonidtracking>(ReadSqlString,new { CartonID= CartonID });
                        if (ReadData != null)
                        {
                            input_fullqty.Text = ReadData.FullQty.ToString();
                            checkbox_sn1.Checked = ReadData.SN1Checked == 1;
                            checkbox_sn2.Checked = ReadData.SN2Checked == 1;
                            shield1.Text = ReadData.InQty.ToString();
                            shield2.Text = (ReadData.FullQty - ReadData.InQty).ToString();

                            ReadSqlString = "select * from otherscompany_carton_setting where CartonId=@CartonId and IsActive=1";
                            otherscompany_carton_setting cartonSetting = connection.QueryFirstOrDefault<otherscompany_carton_setting>(ReadSqlString, new { CartonID = CartonID });
                            if (cartonSetting != null)
                            {
                                input_length.Text = cartonSetting.Length.ToString();
                                input_firstword.Text = cartonSetting.FirstWord.ToString();
                                if (checkbox_sn1.Checked)
                                {
                                    input_length1.Text = cartonSetting.Length1.ToString();
                                    input_firstword1.Text = cartonSetting.FirstWord1.ToString();
                                }
                                if (checkbox_sn2.Checked)
                                {
                                    input_length2.Text = cartonSetting.Length2.ToString();
                                    input_firstword2.Text = cartonSetting.FirstWord2.ToString();
                                }
                            }
                            button_change_Click(null, null);
                        }
                        else
                        {
                            input_fullqty.Focus();
                        }
                    }
                }
            }
        }

        private void checkbox_sn1_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            if (checkbox_sn1.Checked)
            {
                input_firstword1.Enabled = true;
                input_length1.Enabled = true;
                input_sn1.Enabled = true;
            }
            else
            {
                input_firstword1.Enabled = false;
                input_length1.Enabled = false;
                input_sn1.Enabled = false;
                input_firstword1.Clear();
                input_length1.Clear();
                input_sn1.Clear();
            }
        }

        private void checkbox_sn2_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            if (checkbox_sn2.Checked)
            {
                input_firstword2.Enabled = true;
                input_length2.Enabled = true;
                input_sn2.Enabled = true;
            }
            else
            {
                input_firstword2.Enabled = false;
                input_length2.Enabled = false;
                input_sn2.Enabled = false;
                input_firstword2.Clear();
                input_length2.Clear();
                input_sn2.Clear();
            }
        }

        private void input_sn_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                input_sn.Text = input_sn.Text.Trim().ToUpper();
                string _sImputMAC = input_sn.Text;
                int len = input_length.Value.ToInt();
                string firstWord = input_firstword.Text;
                if (_sImputMAC.Length != len)
                {
                    alert1.Text = $"輸入的PSN長度與設定的長度不一致，{_sImputMAC.Length}/{len}";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset();
                    input_sn.Focus();
                    return;
                }

                if (!_sImputMAC.StartsWith(firstWord))
                {
                    alert1.Text = "輸入的PSN開始碼與設定的開始碼不一致！！！";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset();
                    input_sn.Focus();
                    return;
                }

                if (checkbox_sn1.Checked)
                {
                    input_sn1.Focus();
                }
                else
                {
                    MainFunction();
                }
            }
        }


        private void MainFunction()
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                long groupId = SnowFlakeId.Instance().Next();

                string CartonID = input_carton.Text.Trim();
                string _sInputMAC = input_sn.Text.Trim().ToUpper();
                string _sInputSN1 = input_sn1.Text.Trim().ToUpper();
                string _sInputSN2 = input_sn2.Text.Trim().ToUpper();

                string ReadATSDeployModel = select_model.Text.Trim().ToUpper();
                string ReadATSDeployPN = select_pn.Text.Trim().ToUpper();
                string ReadATSDeployStationNo = input_stationNo.Text.Trim().ToUpper();
                string ReadATSDeployStationName = input_stationName.Text.Trim().ToUpper();


                string CheckSFCSTestMoNumber = "";
                string CheckSFCSTestModel = "";
                string CheckSFCSTestPN = "";
                string CheckSFCSTestStationNo = "";
                string CheckSFCSOutCompanyCode = "";//抛SFCS十五行資料標注


                #region #. 自检输入栏位
                if (string.IsNullOrEmpty(CartonID))
                {
                    alert1.Text = "箱號不能為空！！！";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset();
                    input_carton.Focus();
                    return;
                }
                if (_sInputMAC == "")
                {
                    alert1.Text = "请输入PSN！！！";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset();
                    input_sn.Focus();
                    return;
                }
                else if (checkbox_sn1.Checked)
                {
                    if (_sInputSN1 == "")
                    {
                        alert1.Text = "请输入SN1！！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        Reset();
                        input_sn1.Focus();
                        return;
                    }
                }
                else if (checkbox_sn2.Checked)
                {
                    if (_sInputSN2 == "")
                    {
                        alert1.Text = "请输入SN2！！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        Reset();
                        input_sn2.Focus();
                        return;
                    }
                }
                else
                {
                }
                #endregion

                #region#. Check SFCS            
                //if (Func.ReadINI("setting", "TestOption", "CheckSFCS", "1") == "1")
                //{
                #region #. 获取最後一次測試PASS的站別序號信息

                string ReadSqlString = string.Format("select OutCompanyCode,MO, Model,PN,StationID,StationName from {0} where SN='{1}' and TestResult='PASS' order by TestTime desc", SQLTableList.TableOthersCompanyATSTestResults, _sInputMAC);
                var ReadData = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(ReadSqlString);


                if (ReadData != null)
                {
                    CheckSFCSOutCompanyCode = ReadData.OutCompanyCode;
                    CheckSFCSTestMoNumber = ReadData.Mo;
                    CheckSFCSTestPN = ReadData.PN;
                    CheckSFCSTestModel = ReadData.Model;
                    CheckSFCSTestStationNo = ReadData.StationID;
                }
                #endregion

                #region #. 检查流程信息
                if (CheckSFCSTestMoNumber == "")//不存在测试数据
                {
                    if (ReadATSDeployStationNo == "1")//第一站，只檢查PPID是否存在，不檢查上一站測試結果
                    {
                        #region #. 获取工单料号信息
                        ReadSqlString = "select OutCompanyCode,MO, Model,PN from otherscompanysfcssorting where PPID=@PPID";
                        var sfcssorting = connection.QueryFirstOrDefault<otherscompanysfcssorting>(ReadSqlString,new { PPID= _sInputMAC });
                        if (sfcssorting != null)
                        {
                            CheckSFCSOutCompanyCode = sfcssorting.OutCompanyCode;
                            CheckSFCSTestMoNumber = sfcssorting.MO;
                            CheckSFCSTestPN = sfcssorting.PN;
                            CheckSFCSTestModel = sfcssorting.Model;
                        }
                        #endregion

                        #region #. 自检PPID信息
                        if (CheckSFCSTestMoNumber == "")//工单不存在
                        {
                            alert1.Text = "序号不存在:当前测试序号SFCS系统中不存在，请确认！！！";
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            Reset();
                            return;
                        }
                        else if (CheckSFCSTestPN != ReadATSDeployPN)//用错程序，料号与PPID对应的料号不匹配
                        {
                            alert1.Text = "料号不匹配:当前测试料号与SFCS系统中料号不匹配，请确认！！！";
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            Reset();
                            return;
                        }
                        #endregion
                    }
                    else
                    {
                        alert1.Text = "流程错误:测试流程错误，请确认！！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        Reset();
                        return;
                    }
                }
                else//存在测试PASS的数据，检擦当前站别是否最后一次PASS的下一站
                {
                    #region #. 自检PPID信息
                    if (CheckSFCSTestPN != ReadATSDeployPN)//用错程序，料号与PPID对应的料号不匹配
                    {
                        alert1.Text = "料号不匹配:当前测试料号与SFCS系统中料号不匹配，请确认！！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        Reset();
                        return;
                    }
                    else if (Int32.Parse(ReadATSDeployStationNo) != Int32.Parse(CheckSFCSTestStationNo) + 1)
                    {
                        alert1.Text = "流程错误:测试流程错误，请确认！！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        Reset();
                        return;
                    }
                    else
                    {
                    }
                    #endregion
                }
                #endregion
                //}
                #endregion

                #region Check Hold
                string sql = "select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
                if (connection.ExecuteScalar<int>(sql, new { Sn = input_sn.Text.Trim() }) > 0)
                {
                    alert1.Text = "當前前SN已被HOLD,請確認！！！";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset();
                    return;
                }


                #endregion


                #region#. 更新箱号数据，检查是否满箱，若满箱报错
                if (shield2.Text=="0")
                {
                    alert1.Text = "当前箱号已满箱，无法再执行包装动作，请更换箱号作业！！！";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset();
                    return;
                }
                else
                {
                }
                #endregion

                #region #. 写入箱号串接信息、SFCS Bakk 上传文件

                string DateTimeNow = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                ReadSqlString = "insert into otherscompanyatstestdetails (No,OutCompanyCode,Mo,Model,PN,SN,SN1,SN2,CartonID,StationID,StationName,TestTime,TestResult,CreateBy,CreateTime,Stage,Line) value (@No,@OutCompanyCode,@Mo,@Model,@PN,@SN,@SN1,@SN2,@CartonID,@StationID,@StationName,@TestTime,@TestResult,@CreateBy,@CreateTime,@Stage,@Line)";
                connection.Execute(ReadSqlString, new { No = SnowflakeIDcreator.nextId(), OutCompanyCode = CheckSFCSOutCompanyCode, Mo = CheckSFCSTestMoNumber, Model = ReadATSDeployModel, PN = ReadATSDeployPN, SN = _sInputMAC, SN1 = _sInputSN1, SN2 = _sInputSN2, CartonID = CartonID, StationID = ReadATSDeployStationNo, StationName = ReadATSDeployStationName, TestTime = System.DateTime.Now, TestResult = "PASS", CreateBy = Program.LoginUser, CreateTime = DateTime.Now, Stage = "NPACK", Line = CheckSFCSOutCompanyCode + "Line" });
                Program.InsertTaskTodo(ReadSqlString, new { CartonID = CartonID }, "update", groupId);

                #region#. 更新箱号数据，检查是否满箱，若满箱报错
                ReadSqlString = "update otherscompanycartonidtracking set InQty=InQty+1 where CartonID=@CartonID and  InQty<FullQty";
                int CheckResult = connection.Execute(ReadSqlString,new { CartonID= CartonID });

                #endregion
                alert1.Text = _sInputMAC + "包装成功";
                alert1.Icon = AntdUI.TType.Error;
                alert1.TextAlign = ContentAlignment.MiddleCenter;
                Reset();

                shield1.Text = (shield1.Text.ToInt() + 1).ToString();
                shield2.Text = (shield2.Text.ToInt() - 1).ToString();
                input_sn.Clear();
                input_sn1.Clear();
                input_sn2.Clear();
                input_sn.Focus();
                if (shield2.Text == "0")
                {
                    ReadSqlString = "update otherscompanycartonidtracking set IsClosed=1 where CartonID=@CartonID";
                    connection.Execute(ReadSqlString, new { CartonID = CartonID });
                    AntdUI.Message.success(this, "当前箱号已满箱，请更换箱号！", Font);
                }
                #endregion
            }

        }

        private void input_sn1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                input_sn1.Text = input_sn1.Text.Trim().ToUpper();

                int len = input_length1.Value.ToInt();
                string firstWord = input_firstword1.Text;
                if (input_sn1.Text.Length != len)
                {
                    alert1.Text = $"輸入的SN1長度與設定的長度不一致，{input_sn1.Text.Length}/{len}";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset();
                    input_sn1.Focus();
                    return;
                }

                if (!input_sn1.Text.StartsWith(firstWord))
                {
                    alert1.Text = "輸入的SN1開始碼與設定的開始碼不一致！！！";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset();
                    input_sn1.Focus();
                    return;
                }

                if (checkbox_sn2.Checked)
                {
                    input_sn2.Focus();
                }
                else
                {
                    MainFunction();
                }
            }
        }

        private void input_sn2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                input_sn2.Text = input_sn2.Text.Trim().ToUpper();
                int len = input_length2.Value.ToInt();
                string firstWord = input_firstword2.Text;
                if (input_sn2.Text.Length != len)
                {
                    alert1.Text = $"輸入的SN2長度與設定的長度不一致，{input_sn2.Text.Length}/{len}";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset();
                    input_sn2.Focus();
                    return;
                }

                if (!input_sn2.Text.StartsWith(firstWord))
                {
                    alert1.Text = "輸入的SN2開始碼與設定的開始碼不一致！！！";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset();
                    input_sn2.Focus();
                    return;
                }
                MainFunction();
            }
        }

        private void button_carton_Click(object sender, EventArgs e)
        {
            string strCarton = input_carton.Text;
            if(strCarton.Length == 0)
            {
                AntdUI.Message.error(this, "箱號不能為空！", Font);
                return;
            }
            AntdUI.Drawer.open(this, new PackingQuery(1, strCarton, new List<string>())
            {
                Size = new Size(300, 300)
            }, AntdUI.TAlignMini.Right);
        }

        private void button_query_Click(object sender, EventArgs e)
        {
            string strCarton = input_carton.Text;
            AntdUI.Drawer.open(this, new PackingQuery(2, strCarton, dataSource)
            {
                Size = new Size(300, 300)
            }, AntdUI.TAlignMini.Right);
        }

        private void select_pn_SelectedIndexChanged(object sender, IntEventArgs e)
        {
            input_stationNo.Text = listPnRouting.FirstOrDefault(x => x.Model == select_model.Text).StationNo.ToString();
            input_stationName.Text = listPnRouting.FirstOrDefault(x => x.Model == select_model.Text).StationName;
            button_sure.Enabled = true;
        }
    }
}
