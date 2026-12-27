using QuanLyTiemThuoc_MedCare.BLL;

namespace QuanLyTiemThuoc_MedCare.Forms;

public partial class FrmMain : Form
{
    public FrmMain()
    {
        InitializeComponent();
    }

    private void BtnThuoc_Click(object? sender, EventArgs e) => MoFormCon(new FrmThuoc());

    private void BtnLo_Click(object? sender, EventArgs e) => MoFormCon(new FrmLoThuoc());

    private void BtnBan_Click(object? sender, EventArgs e) => MoFormCon(new FrmBanThuoc());

    private void BtnThongKe_Click(object? sender, EventArgs e) => MoFormCon(new FrmThongKe());

    private void BtnDangXuat_Click(object? sender, EventArgs e)
    {
        AuthService.DangXuat();
        Close();
    }

    private void MoFormCon(Form frm)
    {
        foreach (Control ctrl in pnlContent.Controls)
        {
            ctrl.Dispose();
        }
        pnlContent.Controls.Clear();
        frm.TopLevel = false;
        frm.FormBorderStyle = FormBorderStyle.None;
        frm.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(frm);
        frm.Show();
    }

    private void FrmMain_Load(object? sender, EventArgs e)
    {
        // Hiển thị hoặc ẩn nút Thống kê dựa trên vai trò của người dùng hiện tại
        btnThongKe.Visible = AuthService.LaAdmin;

        try
        {
            var loService = new LoThuocService();
            var dsCanhBao = loService.LayDanhSachLoVaCanhBao(30, chiCanhBao: true);
            int hetHan = dsCanhBao.Count(x => x.SoNgayConLai <= 0);
            int canDate = dsCanhBao.Count(x => x.SoNgayConLai > 0);

            string tenNV = AuthService.NguoiDungHienTai?.HoTen ?? "Nhân viên";
            string vaiTro = AuthService.NguoiDungHienTai?.VaiTro ?? "Dược sĩ";
            lblStatus.Text = $"Nhân viên: {tenNV} ({vaiTro}) | Cảnh báo HSD: {hetHan} lô đã hết hạn (Đỏ), {canDate} lô cận date <= 30 ngày (Vàng).";
            MoFormCon(new FrmThuoc());
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Lỗi kết nối cơ sở dữ liệu!";
            MessageBox.Show($"Lỗi khởi động: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
