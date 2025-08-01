using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookStore
{
    public partial class OrderSummary : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<Order> danhSach = Session["DanhSachDonHang"] as List<Order>;
                if (danhSach != null)
                {
                    gvOrderSummary.DataSource = danhSach;
                    gvOrderSummary.DataBind();

                    // Tính tổng giá trị tất cả đơn
                    decimal tong = danhSach.Sum(o => o.GiaTri);
                    lblTongTien.Text = tong.ToString("N0");
                }
            }
        }

        // ✅ Hàm tạo badge trạng thái (nên đặt trong cùng class)
        public string GetStatusLabel(string trangThai)
        {
            string css = "status-label ";
            switch (trangThai)
            {
                case "Hoàn thành": css += "status-done"; break;
                case "Đang giao": css += "status-shipping"; break;
                case "Đang xác nhận": css += "status-confirmed"; break;
                default: css += "status-error"; break;
            }
            return $"<span class='{css}'>{trangThai}</span>";
        }

        
    }
}