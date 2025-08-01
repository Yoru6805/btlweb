using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookStore
{
    public partial class DatHang : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["GioHang"] != null)
                {
                    List<CartItem> gioHang = (List<CartItem>)Session["GioHang"];

                    rptCartItems.DataSource = gioHang;
                    rptCartItems.DataBind();

                    decimal tongTien = gioHang.Sum(x => x.ThanhTien);
                    lblTongTien.Text = tongTien.ToString("N0") + " ₫";
                }
                else
                {
                    lblTongTien.Text = "Không có sản phẩm trong giỏ hàng.";
                }
            }
        }
        
        protected void btnThanhToan_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text;
            string diaChi = txtDiaChi.Text;
            string sdt = txtSDT.Text;
            string tinhThanhPho = ddlTinhThanhPho.SelectedValue;
            string xaPhuong = ddlXaPhuong.SelectedValue;
            string ghiChu = txtGhiChu.Text;
            bool giaoHangDiaChiKhac = chkGiaoHangDiaChiKhac.Checked;

            Session["OrderDetails"] = $"{hoTen},{diaChi},{sdt},{tinhThanhPho},{xaPhuong},{ghiChu},{giaoHangDiaChiKhac}";

            Response.Redirect("XacNhanDatHang.aspx");
        }
        protected void ddlTinhThanhPho_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlXaPhuong.Items.Clear();

            if (ddlTinhThanhPho.SelectedValue == "Hà Nội")
            {
                ddlXaPhuong.Items.Add(new ListItem("Ba Đình", "Ba Đình"));
                ddlXaPhuong.Items.Add(new ListItem("Cầu Giấy", "Cầu Giấy"));
                ddlXaPhuong.Items.Add(new ListItem("Đống Đa", "Đống Đa"));
            }
            else if (ddlTinhThanhPho.SelectedValue == "TP.HCM")
            {
                ddlXaPhuong.Items.Add(new ListItem("Quận 1", "Quận 1"));
                ddlXaPhuong.Items.Add(new ListItem("Quận 3", "Quận 3"));
                ddlXaPhuong.Items.Add(new ListItem("Thủ Đức", "Thủ Đức"));
            }

            if (ddlXaPhuong.Items.Count == 0)
            {
                ddlXaPhuong.Items.Add(new ListItem("Chọn Xã/Phường", ""));
            }
        }


    }
}