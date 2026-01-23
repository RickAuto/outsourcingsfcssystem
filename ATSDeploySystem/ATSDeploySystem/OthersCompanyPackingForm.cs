using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using MySql.Data.MySqlClient;
using WNC.API;
using System.Threading;
using Dapper;
using slnWncReq.Models.DB;
using Sunny.UI;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using WNC.Equipment;
using ATSDeploySystem.SFCSService;
using static WNC.Equipment.DielectricAnalyer7430;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;


namespace ATSDeploySystem
{
    public partial class OthersCompanyPackingForm : UIForm
    {

        string SettingFileLocation = "D:\\SFCSSortingSystemIni\\Setting.ini";

        string FtpServer = "";

		public OthersCompanyPackingForm()
        {
            InitializeComponent();
		}

        private void OthersCompanyPackingForm_Load(object sender, EventArgs e)
        {
			btn_SearchRouting.Enabled = true;
            InitialModelItems();

            #region #. 上传本地log文档至SFTP
            //System.Windows.Forms.Timer getValueTimer = null;
            //getValueTimer = new System.Windows.Forms.Timer();
            //getValueTimer.Interval = 1000;
            //getValueTimer.Tick += new EventHandler(getValueTimer1_Tick);
            //getValueTimer.Enabled = true;

            //UpdateLocalFileToSFTP();  // 包裝不上傳了，直接取資料庫
            #endregion
        }
        private void InitialModelItems()
        {
            cmb_SearchModel.Items.Clear();
            cmb_SerachPN.Items.Clear();
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                string searchstring = string.Format("select  DISTINCT  Model,PN from {0}", SQLTableList.TablePNRoutingDetails);
                var DRTemp = connection.Query<pnroutingdetails>(searchstring).ToList();
                foreach (var dr in DRTemp)
                {
                    if (!cmb_SearchModel.Items.Contains(dr.Model))
                    {
                        cmb_SearchModel.Items.Add(dr.Model);
                    }
                    if (!cmb_SerachPN.Items.Contains(dr.PN))
                    {
                        cmb_SerachPN.Items.Add(dr.PN);
                    }
                }
            }
        }


        private delegate void setRichBox(RichTextBox rtb, string TextInfo, bool CheckWarning);
        private void ReadRichBox(RichTextBox rtb, string TextInfo, bool CheckWarning)
        {
            TextInfo = DateTime.Now.ToString("yyyyMMdd-HH:mm:ss   :") + TextInfo;
            rtb.AppendText(TextInfo + "\r\n");

            if (CheckWarning)
            {
                rth_LogShow.BackColor = Color.Red;
            }
            else
            {
                rth_LogShow.BackColor = SystemColors.Window;
            }
            
        }


        private void btn_SearchRouting_Click(object sender, EventArgs e)
        {
            if (btn_SearchRouting.Text == "重新设定")
            {
                cmb_SearchModel.Text = "";
                cmb_SerachPN.Text = "";
                cmb_SearchModel.Enabled = true;
                cmb_SerachPN.Enabled = true;
                cmb_SerchStationNo.Enabled = true;
                cmb_SerchStationNo.Items.Clear();
                cmb_SearchStationName.Items.Clear();
                panel1.Visible = false;
                btn_SearchRouting.Text = "查询制程";
            }
            else
            {

            }
            cmb_SerchStationNo.Items.Clear();
            cmb_SearchStationName.Items.Clear();

            string SearchModel = cmb_SearchModel.Text.Trim();
            string SearchPN = cmb_SerachPN.Text.Trim();
            if (SearchModel == "" || SearchPN == "")
            {
                ReadRichBox(rth_LogShow, "请输入机种料号", true);
                return;
            }
            else
            {
                MySqlConnection TempConn = SQLCommunicationFunction.BuildQueryConnection();
                string SerchString = string.Format("select StationNo,StationStyle,StationName from {0} where model='{1}' and PN='{2}' and TerminalStatus='{3}'", SQLTableList.TablePNRoutingDetails, SearchModel, SearchPN, "Approved");
                SQLCommunicationFunction.OpenSqlConn(TempConn);
                DataTable Searchtable = SQLCommunicationFunction.GetTables(TempConn, SerchString);
                SQLCommunicationFunction.CloseSqlConn(TempConn);
                for (int i = 0; i < Searchtable.Rows.Count; i++)
                {
                    cmb_SerchStationNo.Items.Add(Searchtable.Rows[i][0].ToString());
                    cmb_SearchStationName.Items.Add(Searchtable.Rows[i][2].ToString());
                }
                if (cmb_SerchStationNo.Items.Count < 1)
                {
                    ReadRichBox(rth_LogShow, "查询无此料号信息，请联系NYC IE确认Routing是否建立", true);
                    return;
                }
                else
                {
                    ReadRichBox(rth_LogShow, "料号信息确认OK，请输入站别序号下载ATS", false);
                    btn_Download.Enabled = true;
                    return;
                }
            }
        }

        private void btn_Download_Click(object sender, EventArgs e)
        {
            string SearchModel = cmb_SearchModel.Text.Trim();
            string SearchPN = cmb_SerachPN.Text.Trim();
            string SearchStationNo = cmb_SerchStationNo.Text.Trim();
            string SearchStationName = cmb_SearchStationName.Text.Trim();
            if (SearchModel == "" || SearchPN == "")
            {
                ReadRichBox(rth_LogShow, "请输入机种料号", true);
                panel1.Visible = false;
                return;
            }
            else if (SearchStationNo == "" || SearchStationName == "")
            {
                ReadRichBox(rth_LogShow, "请选择ATS测试站别", true);
                panel1.Visible = false;
                return;
            }
            else if (SearchStationName.ToUpper() != "PACKING")
            {
                ReadRichBox(rth_LogShow, "当前选择的料号站别为非PACKING站别，请确认", true);
                panel1.Visible = false;
                return;
            }
            else
            {
                ReadRichBox(rth_LogShow, "机种料号设定成功开始包装", false);
                cmb_SearchModel.Enabled = false;
                cmb_SerachPN.Enabled = false;
                cmb_SerchStationNo.Enabled = false;
                panel1.Visible = true;
                btn_SearchRouting.Text = "重新设定";
            }
        }

        private void cmb_SerchStationNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string SearchStationNo = cmb_SerchStationNo.Text.Trim();
            int ItemNo = cmb_SerchStationNo.SelectedIndex;
            cmb_SearchStationName.SelectedIndex = ItemNo;
        }

        string ReadCartonIDModel = "";
        string ReadCartonIDPN = "";
        int ReadCartonIDFullQty = 0;
        int ReadCartonIDInBoxQty = 0;
        int ReadCartonIDSN1Check = 0;
        int ReadCartonIDSN2Check = 0;

        private void btn_SetCartonID_Click(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                if (btn_SetCartonID.Text == "设定")
                {
                    string Model = cmb_SearchModel.Text.Trim();
                    string PN = cmb_SerachPN.Text.Trim();
                    string StationID = cmb_SerchStationNo.Text.Trim();
                    string StationName = cmb_SearchStationName.Text.Trim();
                    string CartonID = txt_CartonID.Text.ToUpper().Trim();

                    string _sPSNLength = txtPSNLength.Text.Trim().ToUpper();
                    string _sPSNFirstWord = txtPSNFirstWord.Text.Trim().ToUpper();
                    string _sPSNLength1 = txtPSNLength1.Text.Trim().ToUpper();
                    string _sPSNFirstWord1 = txtPSNFirstWord1.Text.Trim().ToUpper();
                    string _sPSNLength2 = txtPSNLength2.Text.Trim().ToUpper();
                    string _sPSNFirstWord2 = txtPSNFirstWord2.Text.Trim().ToUpper();

                    long groupId = SnowFlakeId.Instance().Next();
                    int CartionIDQty = 0;
                    if (CartonID == "")
                    {
                        ReadRichBox(rth_LogShow, "请输入箱号", true);
                        txt_CartonID.Focus();
                        return;
                    }
                    else if (txt_CartonIDQty.Text.Trim() == "")
                    {
                        ReadRichBox(rth_LogShow, "请输入当前箱号满箱数量", true);
                        txt_CartonIDQty.Focus();
                        return;
                    }
                    else if (_sPSNLength=="")
                    {
                        ReadRichBox(rth_LogShow, "PSN長度需要設定", true);
                        txt_CartonIDQty.Focus();
                        return;
                    }
                    else if (_sPSNFirstWord == "")
                    {
                        ReadRichBox(rth_LogShow, "FirstWord需要設定", true);
                        txt_CartonIDQty.Focus();
                        return;
                    }
                    else if (ch_SN1.Checked&&( _sPSNLength1 == ""|| _sPSNFirstWord1 == ""))
                    {
                        ReadRichBox(rth_LogShow, "SN1長度和FirstWord1需要設定", true);
                        txtPSNLength1.Focus();
                        return;
                    }
                    else if (ch_SN2.Checked && (_sPSNLength2 == "" || _sPSNFirstWord2 == ""))
                    {
                        ReadRichBox(rth_LogShow, "SN2長度和FirstWord2需要設定", true);
                        txtPSNLength2.Focus();
                        return;
                    }
                    else
                    {
                        try
                        {
                            CartionIDQty = int.Parse(txt_CartonIDQty.Text.Trim());
                        }
                        catch
                        {
                            ReadRichBox(rth_LogShow, "当前数量格式输入错误，请确认！！！", true);
                            txt_CartonIDQty.Focus();
                            return;
                        }

                        #region #. 获取卡通箱号信息，没有写入

                        string ReadSqlString = string.Format("select * from {0} where CartonID='{1}'", SQLTableList.TableOthersCompanyCartonIDTracking, CartonID);
                        var ReadData = connection.QueryFirstOrDefault<otherscompanycartonidtracking>(ReadSqlString);
                        if (ReadData!=null)
                        {
                            ReadCartonIDModel = ReadData.Model;
                            ReadCartonIDPN = ReadData.PN;
                            ReadCartonIDFullQty = ReadData.FullQty.Value;
                            ReadCartonIDInBoxQty = ReadData.InQty.Value;
                            ReadCartonIDSN1Check = ReadData.SN1Checked.Value;
                            ReadCartonIDSN2Check = ReadData.SN2Checked.Value;
                        }

                        ReadSqlString = "select * from otherscompany_carton_setting where CartonId=@CartonId and IsActive=1";
                        otherscompany_carton_setting cartonSetting = connection.QueryFirstOrDefault<otherscompany_carton_setting>(ReadSqlString, new { CartonID = CartonID });
                        if (cartonSetting == null)
                        {
                            ReadSqlString = "insert into otherscompany_carton_setting(Id,CartonId,Length,FirstWord,Length1,FirstWord1,Length2,FirstWord2,CreateBy,CreateDate) VALUES(@Id,@CartonId,@Length,@FirstWord,@Length1,@FirstWord1,@Length2,@FirstWord2,@CreateBy,@CreateDate)";
                            cartonSetting = new otherscompany_carton_setting();
                            cartonSetting.Id = SnowFlakeId.Instance().Next();
                            cartonSetting.CartonId = CartonID;
                            cartonSetting.Length = _sPSNLength.ToInt();
                            cartonSetting.FirstWord = _sPSNFirstWord;
                            if (ch_SN1.Checked)
                            {
                                cartonSetting.Length1 = _sPSNLength1.ToInt();
                                cartonSetting.FirstWord1 = _sPSNFirstWord1;
                            }
                            if (ch_SN2.Checked)
                            {
                                cartonSetting.Length2 = _sPSNLength2.ToInt();
                                cartonSetting.FirstWord2 = _sPSNFirstWord2;
                            }
                            cartonSetting.CreateBy = Program.LoginUser;
                            cartonSetting.CreateDate = DateTime.Now;
                            connection.Execute(ReadSqlString, cartonSetting);
                            Program.InsertTaskTodo(ReadSqlString, cartonSetting, "insert", groupId);
                        }
                        else
                        {
                            txtPSNLength.Text = cartonSetting.Length.ToString();
                            txtPSNLength1.Text = cartonSetting.Length1.ToString();
                            txtPSNLength2.Text = cartonSetting.Length2.ToString();
                            txtPSNFirstWord.Text = cartonSetting.FirstWord;
                            txtPSNFirstWord1.Text = cartonSetting.FirstWord1;
                            txtPSNFirstWord2.Text = cartonSetting.FirstWord2;
                        }
                        #endregion

                        #region #. 自检CartonID信息 
                        //检查CartonID是否存在？若存在自动带出入箱数量  
                        //比对满箱数量，机种料号是否匹配，不匹配则重新输入
                        if (ReadCartonIDModel == "")//没有当前箱号信息，写入服务器
                        {
                            if (DialogResult.Yes == MessageBox.Show("请确认当前作业信息是否正确\n机种:" + Model + "\n料号:" + PN + "\n箱号:" + CartonID + "\n满箱数量:" + CartionIDQty + "\n串号SN1是否串号:" + (ch_SN1.Checked ? "是" : "否") + "\n串号SN2是否串号:" + (ch_SN2.Checked ? "是" : "否"), "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.Information))
                            {
                                string InsertString = "insert into otherscompanycartonidtracking (No,CartonID,Model,PN,FullQty,InQty,SN1Checked,SN2Checked,OutCompany) value (@No,@CartonID,@Model,@PN,@FullQty,@InQty,@SN1Checked,@SN2Checked,@OutCompany)";
                                connection.Execute(InsertString, new { No = SnowFlakeId.Instance().Next(), CartonID = CartonID, Model = Model, PN = PN, FullQty = CartionIDQty, InQty = 0, SN1Checked = (ch_SN1.Checked ? 1 : 0), SN2Checked = (ch_SN2.Checked ? 1 : 0), OutCompany = Program.CompanyCode });

								sys_task_todo todo = new sys_task_todo();
								todo.Id = SnowFlakeId.Instance().Next();
								todo.SqlText = InsertString;
								todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(new { No = SnowFlakeId.Instance().Next(), CartonID = CartonID, Model = Model, PN = PN, FullQty = CartionIDQty, InBoxQty = 0, SN1Checked = (ch_SN1.Checked ? 1 : 0), SN2Checked = (ch_SN1.Checked ? 1 : 0), OutCompany = Program.CompanyCode });
								todo.Type = "insert";
								todo.OutCompany = Program.CompanyCode;
								todo.CreateBy = Program.LoginUser;
								todo.CreateTime = DateTime.Now;
                                todo.GroupId = groupId;

                                string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime,GroupId) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime,@GroupId)";
								connection.Execute(todoSql, todo);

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
                                ReadRichBox(rth_LogShow, "当前作业箱号的机种料号与之前箱号设定不匹配，请确认！！！", true);
                                return;
                            }
                            else if (ReadCartonIDFullQty != CartionIDQty)
                            {
                                ReadRichBox(rth_LogShow, "当前设定的满箱数量与之前设定不匹配，请确认！！！", true);
                                return;
                            }
                            else if (ReadCartonIDInBoxQty >= CartionIDQty)
                            {
                                ReadRichBox(rth_LogShow, "当前箱号已满箱，无法再执行包装动作，请确认！！！", true);
                                return;
                            }
                            else if ((ch_SN1.Checked ? 1 : 0) != ReadCartonIDSN1Check)
                            {
                                ReadRichBox(rth_LogShow, "当前设定的串号规格与之前设定不匹配，请确认！！！", true);
                                return;
                            }
                            else if ((ch_SN2.Checked ? 1 : 0) != ReadCartonIDSN2Check)
                            {
                                ReadRichBox(rth_LogShow, "当前设定的串号规格与之前设定不匹配，请确认！！！", true);
                                return;
                            }
                            else
                            {

                            }
                        }
                        #endregion

                        #region #.信息检查OK，设置界面
                        btn_SetCartonID.Text = "重新/r/n设定";
                        txt_CartonID.Enabled = false;
                        txt_CartonIDQty.Enabled = false;
                        txt_PSN.Clear();
                        if (ch_SN1.Checked)
                        {
                            txt_SN1.Clear();
                            txt_SN1.Enabled = true;
                        }
                        else
                        {
                            txt_SN1.Clear();
                            txt_SN1.Enabled = false;
                        }

                        if (ch_SN2.Checked)
                        {
                            txt_SN2.Clear();
                            txt_SN2.Enabled = true;
                        }
                        else
                        {
                            txt_SN2.Clear();
                            txt_SN2.Enabled = false;
                        }
                        label10.Text = ReadCartonIDInBoxQty.ToString();
                        label11.Text = (ReadCartonIDFullQty - ReadCartonIDInBoxQty).ToString();
                        txtPSNLength.Enabled = false;
                        txtPSNFirstWord.Enabled = false;
                        txtPSNLength1.Enabled = false;
                        txtPSNLength2.Enabled = false;
                        txtPSNFirstWord1.Enabled = false;
                        txtPSNFirstWord2.Enabled = false;
                        #endregion

                    }
                }
                else
                {
                    #region #.信息检查OK，设置界面
                    btn_SetCartonID.Text = "设定";
                    txt_CartonID.Enabled = true;
                    txt_CartonID.Clear();
                    txt_CartonIDQty.Enabled = true;
                    txt_CartonIDQty.Clear();
                    txt_PSN.Clear();

                    ch_SN1.CheckState = CheckState.Unchecked;
                    txt_SN1.Clear();
                    txt_SN1.Enabled = true;
                    txtPSNFirstWord1.Clear();
                    txtPSNLength1.Clear();
                    txtPSNFirstWord1.Enabled = true;
                    txtPSNLength1.Enabled = true;

                    ch_SN2.CheckState = CheckState.Unchecked;
                    txt_SN2.Clear();
                    txt_SN2.Enabled = true;
                    txtPSNFirstWord2.Clear();
                    txtPSNLength2.Clear();
                    txtPSNFirstWord2.Enabled = true;
                    txtPSNLength2.Enabled = true;

                    txtPSNLength.Enabled = true;
                    txtPSNFirstWord.Enabled = true;

                    rth_LogShow.Clear();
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
        private void txt_PSN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                txt_PSN.Text = txt_PSN.Text.Trim().ToUpper();
                string _sImputMAC = txt_PSN.Text;
                int len = txtPSNLength.Text.ToInt();
                string firstWord = txtPSNFirstWord.Text;
                if (_sImputMAC.Length!= len)
                {
                    ReadRichBox(rth_LogShow, "輸入的PSN長度與設定的長度不一致！！！", true);
                    txt_PSN.Focus();
                    return;
                }

                if (!_sImputMAC.StartsWith(firstWord))
                {
                    ReadRichBox(rth_LogShow, "輸入的PSN開始碼與設定的開始碼不一致！！！", true);
                    txt_PSN.Focus();
                    return;
                }

                if (ch_SN1.Checked)
                {
                    txt_SN1.Focus();
                }
                else
                {
                    MainFunction();
                }
            }

        }

        private void txt_SN1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                txt_SN1.Text = txt_SN1.Text.Trim().ToUpper();

                int len = txtPSNLength1.Text.ToInt();
                string firstWord = txtPSNFirstWord1.Text;
                if (txt_SN1.Text.Length != len)
                {
                    ReadRichBox(rth_LogShow, "輸入的SN1長度與設定的長度不一致！！！", true);
                    txt_SN1.Focus();
                    return;
                }

                if (!txt_SN1.Text.StartsWith(firstWord))
                {
                    ReadRichBox(rth_LogShow, "輸入的SN1開始碼與設定的開始碼不一致！！！", true);
                    txt_SN1.Focus();
                    return;
                }

                if (ch_SN2.Checked)
                {
                    txt_SN2.Focus();
                }
                else
                {
                    MainFunction();
                }
            }

        }

        private void txt_SN2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                txt_SN2.Text = txt_SN2.Text.Trim().ToUpper();
                int len = txtPSNLength2.Text.ToInt();
                string firstWord = txtPSNFirstWord2.Text;
                if (txt_SN2.Text.Length != len)
                {
                    ReadRichBox(rth_LogShow, "輸入的SN2長度與設定的長度不一致！！！", true);
                    txt_SN2.Focus();
                    return;
                }

                if (!txt_SN2.Text.StartsWith(firstWord))
                {
                    ReadRichBox(rth_LogShow, "輸入的SN2開始碼與設定的開始碼不一致！！！", true);
                    txt_SN2.Focus();
                    return;
                }
                MainFunction();
            }
        }

        private void MainFunction()
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                long groupId = SnowFlakeId.Instance().Next();

                string CartonID = txt_CartonID.Text.Trim();
                string _sInputMAC = txt_PSN.Text.Trim().ToUpper();
                string _sInputSN1 = txt_SN1.Text.Trim().ToUpper();
                string _sInputSN2 = txt_SN2.Text.Trim().ToUpper();

                string ReadATSDeployModel = cmb_SearchModel.Text.Trim().ToUpper();
                string ReadATSDeployPN = cmb_SerachPN.Text.Trim().ToUpper();
                string ReadATSDeployStationNo = cmb_SerchStationNo.Text.Trim().ToUpper();
                string ReadATSDeployStationName = cmb_SearchStationName.Text.Trim().ToUpper();


                string CheckSFCSTestMoNumber = "";
                string CheckSFCSTestModel = "";
                string CheckSFCSTestPN = "";
                string CheckSFCSTestStationNo = "";
                string CheckSFCSOutCompanyCode = "";//抛SFCS十五行資料標注


                #region #. 自检输入栏位
                if (string.IsNullOrEmpty(CartonID))
                {
					ReadRichBox(rth_LogShow, "箱號不能為空！！！", true);
					txt_CartonID.Focus();
					return;
				}
                if (_sInputMAC == "")
                {
                    ReadRichBox(rth_LogShow, "请输入PSN！！！", true);
                    txt_PSN.Focus();
                    return;
                }
                else if (ch_SN1.Checked)
                {
                    if (_sInputSN1 == "")
                    {
                        ReadRichBox(rth_LogShow, "请输入SN1！！！", true);
                        ch_SN1.Focus();
                        return;
                    }
                }
                else if (ch_SN2.Checked)
                {
                    if (_sInputSN2 == "")
                    {
                        ReadRichBox(rth_LogShow, "请输入SN2！！！", true);
                        ch_SN2.Focus();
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
                        ReadSqlString = string.Format("select OutCompanyCode,MO, Model,PN from {0} where PPID='{1}'", SQLTableList.TableOthersCompanySFCSSorting, _sInputMAC);
                        var sfcssorting = connection.QueryFirstOrDefault<otherscompanysfcssorting>(ReadSqlString);
                        if (sfcssorting!=null)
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
                            ReadRichBox(rth_LogShow, "序号不存在:当前测试序号SFCS系统中不存在，请确认！！！", true);
                            return;
                        }
                        else if (CheckSFCSTestPN != ReadATSDeployPN)//用错程序，料号与PPID对应的料号不匹配
                        {
                            ReadRichBox(rth_LogShow, "料号不匹配:当前测试料号与SFCS系统中料号不匹配，请确认！！！", true);
                            return;
                        }
                        else
                        {
                        }
                        #endregion
                    }
                    else
                    {
                        ReadRichBox(rth_LogShow, "流程错误:测试流程错误，请确认！！！", true);
                        return;
                    }
                }
                else//存在测试PASS的数据，检擦当前站别是否最后一次PASS的下一站
                {
                    #region #. 自检PPID信息
                    if (CheckSFCSTestPN != ReadATSDeployPN)//用错程序，料号与PPID对应的料号不匹配
                    {
                        ReadRichBox(rth_LogShow, "料号不匹配:当前测试料号与SFCS系统中料号不匹配，请确认！！！", true);
                        return;
                    }
                    else if (Int32.Parse(ReadATSDeployStationNo) != Int32.Parse(CheckSFCSTestStationNo) + 1)
                    {
                        ReadRichBox(rth_LogShow, "流程错误:测试流程错误，请确认！！！", true);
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
                if (connection.ExecuteScalar<int>(sql, new { Sn = txt_PSN.Text.Trim() }) > 0)
                {
                    ReadRichBox(rth_LogShow, "當前前SN已被HOLD,請確認！！！", true);
                    return;
                }

                
                #endregion


                #region#. 更新箱号数据，检查是否满箱，若满箱报错
                if (ReadCartonIDInBoxQty + 1 > ReadCartonIDFullQty)
                {
                    ReadRichBox(rth_LogShow, "当前箱号已满箱，无法再执行包装动作，请更换箱号作业！！！", true);
                    return;
                }
                else
                {
                }
                #endregion

                #region #. 写入箱号串接信息、SFCS Bakk 上传文件

                string DateTimeNow = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                ReadSqlString = "insert into otherscompanyatstestdetails (No,OutCompanyCode,Mo,Model,PN,SN,SN1,SN2,CartonID,StationID,StationName,TestTime,TestResult,CreateBy,CreateTime,Stage,Line) value (@No,@OutCompanyCode,@Mo,@Model,@PN,@SN,@SN1,@SN2,@CartonID,@StationID,@StationName,@TestTime,@TestResult,@CreateBy,@CreateTime,@Stage,@Line)";
                connection.Execute(ReadSqlString, new { No = SnowFlakeId.Instance().Next(), OutCompanyCode = CheckSFCSOutCompanyCode, Mo = CheckSFCSTestMoNumber, Model = ReadATSDeployModel, PN = ReadATSDeployPN, SN = _sInputMAC, SN1 = _sInputSN1, SN2 = _sInputSN2, CartonID = CartonID, StationID = ReadATSDeployStationNo, StationName = ReadATSDeployStationName, TestTime = System.DateTime.Now, TestResult = "PASS", CreateBy = Program.LoginUser, CreateTime = DateTime.Now, Stage = "NPACK", Line = CheckSFCSOutCompanyCode + "Line" });
                Program.InsertTaskTodo(ReadSqlString, new { CartonID = CartonID }, "update", groupId);
                
                #region#. 更新箱号数据，检查是否满箱，若满箱报错
                ReadSqlString = string.Format("update {0} set InQty=InQty+1 where CartonID='{1}' and  InQty<FullQty", SQLTableList.TableOthersCompanyCartonIDTracking, CartonID);
                int CheckResult = connection.Execute(ReadSqlString);

                sys_task_todo todo = new sys_task_todo();
				todo.Id = SnowFlakeId.Instance().Next();
				todo.SqlText = ReadSqlString;
                todo.SqlParm = "";
				todo.Type = "update";
				todo.OutCompany = Program.CompanyCode;
				todo.CreateBy = Program.LoginUser;
				todo.CreateTime = DateTime.Now;
                todo.GroupId = groupId;
                string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime,GroupId) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime,@GroupId)";
				connection.Execute(todoSql, todo);

                #endregion

                ReadRichBox(rth_LogShow, _sInputMAC + "包装成功", false);
                ReadCartonIDInBoxQty = ReadCartonIDInBoxQty + 1;
                label10.Text = ReadCartonIDInBoxQty.ToString();
                label11.Text = (ReadCartonIDFullQty - ReadCartonIDInBoxQty).ToString();
                txt_PSN.Clear();
                txt_SN2.Clear();
                txt_SN1.Clear();
                txt_PSN.Focus();
                if (ReadCartonIDFullQty == ReadCartonIDInBoxQty)
                {
                    ReadSqlString = "update otherscompanycartonidtracking set IsClosed=1 where CartonID=@CartonID";
                    connection.Execute(ReadSqlString, new { CartonID = CartonID });
                    Program.InsertTaskTodo(ReadSqlString, new { CartonID = CartonID }, "update", groupId);
					MessageBox.Show("当前箱号已满箱，请更换箱号", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                #endregion
            }

        }


        #region #. SFCS Communtication Function
        private string AddTestItem(string Total, string TestTeimString)
        {
            if (Total == "")
            {
                Total = TestTeimString;
            }
            else
            {
                Total = Total + "\r\n" + TestTeimString;
            }
            return Total;
        }
        private void WriteIntoSFCS(string InputMAC, string FirstLine, string TestItemFrom, string CheckSFCSOutCompanyCode, string CARTONID)
        {
            try
            {
                string TestResult = "";
                string TestItem = "";
                TestResult = "OK";
                TestItem = TestItemFrom;
                sfcs_con Temp = new sfcs_con();
                Temp.sSN = FirstLine;
                Temp.sResult = TestResult;
                Temp.sFixNum = "";
                Temp.sTestSoftware = "V1.0.0";
                Temp.sTestItemsMark = "";
                Temp.sTestItemsRaw = "OUTSOURCE:" + CheckSFCSOutCompanyCode + ";CARTONID:" + CARTONID;
                Temp.sErrItems = TestItem;
                string FileName = "SFCS_MAC_" + InputMAC;
                write2sfcs(Temp, FileName, CheckSFCSOutCompanyCode);
            }
            catch (Exception e)
            {
                ReadRichBox(rth_LogShow, "Create SFCS Bak file Error: " + e.Message, true);
            }
        }

        bool UpdateFileIsbusy = false;
        private void UpdateLocalFileToSFTP()
        {
            Thread _thUpdateSFCSFile = new Thread(UpdateSFTPFile);
            _thUpdateSFCSFile.IsBackground = true;
            _thUpdateSFCSFile.Start();
        }





        private void UpdateSFTPFile()
        {
            string DirectionShow = @"C:\SFCS_Back";
            if (!Directory.Exists(DirectionShow))
            {
                Directory.CreateDirectory(DirectionShow);
            }
            string[] AllFileLocationSaveArray = Directory.GetFiles(@DirectionShow);
            string[] AllFileNameSaveArray = new string[AllFileLocationSaveArray.Length];
            for (int i = 0; i < AllFileLocationSaveArray.Length; i++)
            {
                AllFileNameSaveArray[i] = AllFileLocationSaveArray[i].Split(new string[] { "\\" }, StringSplitOptions.None)[AllFileLocationSaveArray[i].Split(new string[] { "\\" }, StringSplitOptions.None).Length - 1];
            }

			var ftpClient = new FtpClient(Program.SFTPAddress, Program.FTPLoginUser, Program.FTPLoginPasswd);
			try
            {
                for (int item = 0; item < AllFileLocationSaveArray.Length; item++)
                {
					string SourceFile = AllFileLocationSaveArray[item];
					string FileName = AllFileNameSaveArray[item];
					ftpClient.MakeDir("Packing");
					ftpClient.Upload(SourceFile, "Packing");

					if (File.Exists(SourceFile))
                    {
                        if (!Directory.Exists(@"C:\SFCS_Back\bak"))
                        { Directory.CreateDirectory(@"C:\SFCS_Back\bak"); }
                        File.Move(SourceFile, @"C:\SFCS_Back\bak\" + FileName.Split('.')[0] + "_" + DateTime.Now.ToString("yyyyMMddHHmssffff") + ".txt");
                        File.Delete(SourceFile);
                    }
                    this.Invoke(new EventHandler(delegate { ReadRichBox(rth_LogShow, "数据上传成功", false); }));
                }
            }
            catch (Exception ex)
            {
                this.Invoke(new EventHandler(delegate { ReadRichBox(rth_LogShow, "数据上传失败，请确认网络连接是否异常。\n异常报错信息:" + ex.ToString(), true); }));
            }

        }

        private struct sfcs_con
        {
            public string sSN;
            public string sResult;
            public string sFixNum;
            public string sTestSoftware;
            public string sTestItemsMark;
            public string sTestItemsRaw;
            public string sErrItems;
        }
        private void write2sfcs(sfcs_con msfcs, string sFileName, string CheckSFCSOutCompanyCode)
        {
            string sfcs_log_dir = "";
            sfcs_log_dir = @"C:\SFCS_Back";
            if (!Directory.Exists(sfcs_log_dir))
                Directory.CreateDirectory(sfcs_log_dir);
            FileStream fs = null;
            StreamWriter sw = null;
            string _gettime = "";
            string fp = sfcs_log_dir + "\\" + sFileName + ".txt";
            try
            {
                fs = new FileStream(fp, FileMode.Create);
                sw = new StreamWriter(fs);
                sw.WriteLine(msfcs.sSN);
                sw.WriteLine(msfcs.sResult);
                sw.WriteLine(msfcs.sFixNum);
                sw.WriteLine(msfcs.sTestSoftware);
                sw.WriteLine("NPACK," + CheckSFCSOutCompanyCode + "Line");
                sw.WriteLine("");
                sw.WriteLine("");
                sw.WriteLine("");
                sw.WriteLine("");
                sw.WriteLine("");
                sw.WriteLine("");
                sw.WriteLine("");
                sw.WriteLine(msfcs.sTestItemsMark);
                sw.WriteLine("");
                sw.WriteLine(msfcs.sTestItemsRaw);
                sw.WriteLine("##");
                sw.Write(msfcs.sErrItems + "\r\n");
                sw.WriteLine("##");
                _gettime = "TimeStamp=" + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
                sw.WriteLine(_gettime);
                sw.WriteLine(CheckSum(msfcs, _gettime));
                sw.Close();
                fs.Close();
            }
            catch (IOException e)
            {
                MessageBox.Show(e.ToString());
            }
            finally
            {

            }
        }
        private string CheckSum(sfcs_con msfcs, string stime)
        {
            string str;
            string checksum = msfcs.sSN + msfcs.sResult + msfcs.sFixNum + msfcs.sTestSoftware + "##" + msfcs.sErrItems.Replace("\r", "").Replace("\n", "").Replace("\r\n", "") + "##" + stime;
            checksum = checksum.Replace("\r", "").Replace("\n", "");
            string CheckSum = new WNC.API.Crc32().GetCRC32(checksum, out str);
            return "CHECKSUM=" + CheckSum + "," + cmb_SerachPN.Text.Trim().ToUpper();
        }



        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            UpdateLocalFileToSFTP();
        }

        private object getValueTimer1_Lock = new object();
        private int getValueTimer1_CountTime_Sorting = 0;
        private int getValueTimer1_SetCountTime_Sorting = 60 * 60;//一个小时统计一次
        private void getValueTimer1_Tick(object sender, EventArgs e)
        {
            lock (getValueTimer1_Lock)
            {
                try
                {
                    getValueTimer1_CountTime_Sorting++;
                    if (getValueTimer1_CountTime_Sorting == getValueTimer1_SetCountTime_Sorting)
                    {
                        UpdateLocalFileToSFTP();
                    }
                }
                catch (Exception Ex)
                {
                    string SendDebugMessage = "服務器更新報表數據異常,異常信息:" + Ex.ToString();
                    FunctionPublicUse.WriteDailyLog("ServerWarninng", SendDebugMessage);
                    return;
                }
            }
        }

        private void ch_SN1_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_SN1.Checked)
            {
                txtPSNFirstWord1.Enabled = true;
                txtPSNLength1.Enabled = true;
            }
            else
            {
                txtPSNFirstWord1.Enabled = false;
                txtPSNLength1.Enabled = false;
                txtPSNFirstWord1.Clear();
                txtPSNLength1.Clear();
            }
        }

        private void ch_SN2_CheckedChanged(object sender, EventArgs e)
        {
            if (ch_SN2.Checked)
            {
                txtPSNFirstWord2.Enabled = true;
                txtPSNLength2.Enabled = true;
            }
            else
            {
                txtPSNFirstWord2.Enabled = false;
                txtPSNLength2.Enabled = false;
                txtPSNFirstWord2.Clear();
                txtPSNLength2.Clear();
            }
        }

        private void txt_CartonID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                string CartonID = txt_CartonID.Text.ToUpper().Trim();
                if (CartonID != "")
                {
                    using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                    {
                        string ReadSqlString = string.Format("select * from {0} where CartonID='{1}'", SQLTableList.TableOthersCompanyCartonIDTracking, CartonID);
                        var ReadData = connection.QueryFirstOrDefault<otherscompanycartonidtracking>(ReadSqlString);
                        if (ReadData != null)
                        {
                            txt_CartonIDQty.Text = ReadData.FullQty.ToString();
                            ch_SN1.Checked = ReadData.SN1Checked == 1;
                            ch_SN2.Checked = ReadData.SN2Checked == 1;

                            ReadSqlString = "select * from otherscompany_carton_setting where CartonId=@CartonId and IsActive=1";
                            otherscompany_carton_setting cartonSetting = connection.QueryFirstOrDefault<otherscompany_carton_setting>(ReadSqlString, new { CartonID = CartonID });
                            if (cartonSetting != null)
                            {
                                txtPSNLength.Text = cartonSetting.Length.ToString();
                                txtPSNFirstWord.Text = cartonSetting.FirstWord.ToString();
                                if (ch_SN1.Checked)
                                {
                                    txtPSNLength1.Text = cartonSetting.Length1.ToString();
                                    txtPSNFirstWord1.Text = cartonSetting.FirstWord1.ToString();
                                }
                                if (ch_SN2.Checked)
                                {
                                    txtPSNLength2.Text = cartonSetting.Length2.ToString();
                                    txtPSNFirstWord2.Text = cartonSetting.FirstWord2.ToString();
                                }
                            }
                        }
                    }
                    btn_SetCartonID_Click(null, null);
                }
            }
        }
    }
}
