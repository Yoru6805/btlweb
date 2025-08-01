using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace BookStore
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] != null)
            {
                // Nếu user đã đăng nhập thì chuyển sang Trang chủ
                Response.Redirect("TrangChu.aspx");
            }
        }

        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (Application["dstk"] == null)
            {
                errUsername.Text = "Chưa có tài khoản nào!";
                return;
            }

            List<taikhoan> ds = (List<taikhoan>)Application["dstk"];

            string ten = txtUsername.Value.Trim();
            string matkhau = txtPassword.Value.Trim();

            // Reset lỗi
            errUsername.Text = errPassword.Text = "";

            if (string.IsNullOrEmpty(ten))
            {
                errUsername.Text = "Tên đăng nhập không được để trống!";
            }

            if (string.IsNullOrEmpty(matkhau))
            {
                errPassword.Text = "Mật khẩu không được để trống!";
            }

            if (!string.IsNullOrEmpty(ten) && !string.IsNullOrEmpty(matkhau))
            {
                bool tonTai = ds.Any(tk => tk.Tendangnhap == ten && tk.Matkhau == matkhau);
                if (tonTai)
                {
                    // ✅ Chỉ khi đăng nhập đúng mới lưu Session["user"]
                    Session["user"] = ten;
                    Response.Redirect("TrangChu.aspx");
                }
                else
                {
                    errPassword.Text = "Tên đăng nhập hoặc mật khẩu không đúng!";
                }
            }
        }
    }
}
