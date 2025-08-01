using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace BookStore
{
    public partial class Account : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["user"] != null)
                {
                    // Nếu đã đăng nhập
                    btnCapNhat.Visible = true;
                    btnDangXuat.Visible = true;

                    string username = Session["user"].ToString();
                    List<taikhoan> ds = (List<taikhoan>)Application["dstk"];

                    taikhoan tk = ds.FirstOrDefault(x => x.Tendangnhap == username);
                    if (tk != null)
                    {
                        txtHoTen.Value = tk.Hoten;
                        txtSDT.Value = tk.Sdt;
                        txtEmail.Value = tk.Email;
                        txtNgaySinh.Value = tk.Ngaysinh.ToString("yyyy-MM-dd");
                        txtDiaChi.Value = tk.Diachi;
                    }
                }
                else
                {
                    // Chưa đăng nhập
                    btnCapNhat.Visible = false;
                    btnDangXuat.Visible = false;

                    lblMessage.Text = "Bạn chưa đăng nhập.";
                }
            }
        }

        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (Session["user"] == null)
            {
                lblMessage.Text = "Bạn chưa đăng nhập.";
                return;
            }

            // Reset lỗi
            errHoTen.Text = errSDT.Text = errEmail.Text = errNgaySinh.Text = errDiaChi.Text = "";
            bool coLoi = false;

            string hoten = txtHoTen.Value.Trim();
            string sdt = txtSDT.Value.Trim();
            string email = txtEmail.Value.Trim();
            string diachi = txtDiaChi.Value.Trim();
            DateTime ngaysinh;

            // Kiểm tra Họ tên: không trống, chỉ chữ cái + khoảng trắng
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

            // Kiểm tra SĐT: 10 số, bắt đầu từ 0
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

            // Kiểm tra Email: regex chuẩn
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

            // Kiểm tra Địa chỉ: không trống
            if (string.IsNullOrEmpty(diachi))
            {
                errDiaChi.Text = "Địa chỉ không được để trống!";
                coLoi = true;
            }

            // Kiểm tra Ngày sinh
            if (!DateTime.TryParse(txtNgaySinh.Value, out ngaysinh))
            {
                errNgaySinh.Text = "Ngày sinh không hợp lệ!";
                coLoi = true;
            }

            if (coLoi) return;

            // Cập nhật
            string username = Session["user"].ToString();
            List<taikhoan> ds = (List<taikhoan>)Application["dstk"];
            taikhoan tk = ds.FirstOrDefault(x => x.Tendangnhap == username);

            if (tk != null)
            {
                tk.Hoten = hoten;
                tk.Sdt = sdt;
                tk.Email = email;
                tk.Ngaysinh = ngaysinh;
                tk.Diachi = diachi;

                Application["dstk"] = ds;
                lblMessage.Text = "Cập nhật thông tin thành công!";
            }
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session["user"] = null;
            Response.Redirect("Login.aspx");
        }
    }
}
