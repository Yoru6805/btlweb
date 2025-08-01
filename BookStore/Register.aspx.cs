using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Text.RegularExpressions;

namespace BookStore
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Không cần gì ở đây
        }

        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            // Bảo đảm danh sách tài khoản luôn có
            if (Application["dstk"] == null)
            {
                Application["dstk"] = new List<taikhoan>();
            }
            List<taikhoan> ds = (List<taikhoan>)Application["dstk"];

            // Lấy dữ liệu từ form
            string username = txtUsername.Value.Trim();
            string password = txtPassword.Value.Trim();
            string hoten = txtHoTen.Value.Trim();
            string sdt = txtSDT.Value.Trim();
            string email = txtEmail.Value.Trim();
            string diachi = txtDiaChi.Value.Trim();
            DateTime ngaysinh;

            // Reset lỗi
            errUsername.Text = errPassword.Text = errHoTen.Text = errSDT.Text = errEmail.Text = errDiaChi.Text = errNgaySinh.Text = "";

            bool coLoi = false;

            // Tên đăng nhập
            if (string.IsNullOrEmpty(username))
            {
                errUsername.Text = "Tên đăng nhập không được để trống!";
                coLoi = true;
            }
            else if (ds.Exists(TK => TK.Tendangnhap == username))
            {
                errUsername.Text = "Tên đăng nhập đã tồn tại!";
                coLoi = true;
            }

            // Mật khẩu
            if (string.IsNullOrEmpty(password))
            {
                errPassword.Text = "Mật khẩu không được để trống!";
                coLoi = true;
            }
            else if (password.Length < 6)
            {
                errPassword.Text = "Mật khẩu phải có ít nhất 6 ký tự!";
                coLoi = true;
            }

            // Họ tên
            if (string.IsNullOrEmpty(hoten))
            {
                errHoTen.Text = "Họ tên không được để trống!";
                coLoi = true;
            }
            else if (!Regex.IsMatch(hoten, @"^[a-zA-ZÀ-ỹ\s]+$"))
            {
                errHoTen.Text = "Họ tên chỉ được chứa chữ cái!";
                coLoi = true;
            }

            // Số điện thoại
            if (string.IsNullOrEmpty(sdt))
            {
                errSDT.Text = "Số điện thoại không được để trống!";
                coLoi = true;
            }
            else if (!Regex.IsMatch(sdt, @"^0\d{9}$"))
            {
                errSDT.Text = "Số điện thoại phải có 10 số và bắt đầu bằng 0!";
                coLoi = true;
            }

            // Email
            if (string.IsNullOrEmpty(email))
            {
                errEmail.Text = "Email không được để trống!";
                coLoi = true;
            }
            else if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errEmail.Text = "Email không đúng định dạng!";
                coLoi = true;
            }

            // Địa chỉ
            if (string.IsNullOrEmpty(diachi))
            {
                errDiaChi.Text = "Địa chỉ không được để trống!";
                coLoi = true;
            }

            // Ngày sinh
            if (!DateTime.TryParse(txtNgaySinh.Value, out ngaysinh))
            {
                errNgaySinh.Text = "Ngày sinh không hợp lệ!";
                coLoi = true;
            }
            else if (ngaysinh >= DateTime.Today)
            {
                errNgaySinh.Text = "Ngày sinh phải nhỏ hơn ngày hôm nay!";
                coLoi = true;
            }

            // Nếu có lỗi thì dừng lại
            if (coLoi) return;

            // Tạo tài khoản mới
            taikhoan tk = new taikhoan()
            {
                Tendangnhap = username,
                Matkhau = password,
                Hoten = hoten,
                Sdt = sdt,
                Email = email,
                Ngaysinh = ngaysinh,
                Diachi = diachi
            };

            ds.Add(tk);
            Application["dstk"] = ds;

            // Thông báo và chuyển hướng
            if (ScriptManager.GetCurrent(this.Page) != null && ScriptManager.GetCurrent(this.Page).IsInAsyncPostBack)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "redirect",
                    "alert('Đăng ký thành công! Vui lòng đăng nhập.'); window.location='Login.aspx';", true);
            }
            else
            {
                Response.Redirect("Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }
    }
}
