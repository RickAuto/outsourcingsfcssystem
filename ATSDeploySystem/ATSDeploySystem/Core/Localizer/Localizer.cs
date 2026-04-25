
public class Localizer : AntdUI.ILocalization
{
    public string GetLocalizedString(string key)
    {
        switch (key)
        {
            case "Other":
                return "khác";
            case "RecordQuery":
                return "Ghi lại truy vấn";
            case "BaseData":
                return "Dữ liệu cơ bản";
            case "SfcsAdd":
                return "SFCS Công việc bổ sung";
            case "SfcsPre":
                return "SFCS Công việc trước";
            case "SfcsMain":
                return "SFCS Quy trình chính";
            case "SFCS":
                return "Hệ thống kiểm soát sản xuất";
            case "AtsTest":
                return "ATS kiểm tra";
            case "DataReport":
                return "Truy vấn dữ liệu";
            case "PrinterReport":
                return "Truy vấn in";
            case "RepairReport":
                return "Yêu cầu sửa chữa";
            case "SfcsMo":
                return "Vào trạm đi.";
            case "Packing":
                return "bao bì";
            case "PackingPrinter":
                return "Đóng gói In ấn";
            case "AtsDownLoad":
                return "ATS tải xuống";
            case "Routing":
                return "Routing bảo trì";
            case "MoUpload":
                return "Mo tải lên";
            case "AtsUpload":
                return "ATS tải lên";
            case "Repair":
                return "Quy trình sửa chữa";
            case "Hold":
                return "HOLD quy trình";
            case "User":
                return "Quản lý người dùng";
            case "DictData":
                return "Bảo trì dữ liệu chính";
            case "Setting":
                return "Thiết lập dữ liệu";
            case "Update":
                return "Cập nhật chương trình";
            case "PnSetting":
                return "Số lượng thiết lập bảo trì";
            case "PrinterSetting":
                return "Thiết lập máy in";
            case "PN":
                return "mã số vật liệu";
			case "login":
				return "Đăng nhập";
			case "close":
				return "Tắt";
			case "account":
				return "Tài khoản";
			case "password":
				return "Mật mã";
			default:
                return null;
        }
    }
}
