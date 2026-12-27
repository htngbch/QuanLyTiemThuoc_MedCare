using QuanLyTiemThuoc_MedCare.BLL;

namespace QuanLyTiemThuoc_MedCare.Forms;

public partial class FrmLogin : Form
{
    private readonly AuthService _authService = new();

    public FrmLogin()
    {
        InitializeComponent();
    }

    private void BtnDangNhap_Click(object? sender, EventArgs e)
    {
        var res = _authService.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
        if (!res.ThanhCong)
        {
            MessageBox.Show(res.ThongBao, "Đăng nhập thất bại",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMatKhau.SelectAll();
            txtMatKhau.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnThoat_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
