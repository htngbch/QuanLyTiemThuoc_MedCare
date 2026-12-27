using QuanLyTiemThuoc_MedCare.BLL;
using QuanLyTiemThuoc_MedCare.Forms;

namespace QuanLyTiemThuoc_MedCare;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        while (true)
        {
            using var login = new FrmLogin();
            if (login.ShowDialog() != DialogResult.OK)
                break;

            using var main = new FrmMain();
            Application.Run(main);

            // Nếu người dùng vẫn còn phiên (bấm X đóng FrmMain chứ không bấm Đăng xuất) thì thoát hẳn app
            if (AuthService.NguoiDungHienTai != null)
                break;
        }
    }
}
