using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookStore
{
    public partial class KhuyenMai : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var dt = new DataTable();
                dt.Columns.Add("TenSach");
                dt.Columns.Add("TacGia");
                dt.Columns.Add("GiaGoc", typeof(decimal));
                dt.Columns.Add("GiaKhuyenMai", typeof(decimal));
                dt.Columns.Add("TiLeGiam", typeof(double));

                dt.Rows.Add("Tôi thấy hoa vàng trên cỏ xanh", "Nguyễn Nhật Ánh", 70000, 49000, 0.3);
                dt.Rows.Add("Đắc nhân tâm", "Dale Carnegie", 95000, 57000, 0.4);
                dt.Rows.Add("Nhà giả kim", "Paulo Coelho", 85000, 51000, 0.4);

                rptKhuyenMai.DataSource = dt;
                rptKhuyenMai.DataBind();
            }
        }
    }
}