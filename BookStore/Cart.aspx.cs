using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookStore
{
    public partial class Cart : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] == null)
            {
                // Nếu chưa đăng nhập, giữ giỏ hàng trống
                Session["cart"] = new List<CartItem>();
                LoadCart();
                return;
            }

            // Nếu có tham số từ ChiTietSanPham chuyển sang
            string img = Request.QueryString["img"];
            string qtyStr = Request.QueryString["qty"];

            if (!string.IsNullOrEmpty(img) && !string.IsNullOrEmpty(qtyStr))
            {
                int qty = int.TryParse(qtyStr, out int q) ? q : 1;
                var book = BookData.GetBooks().FirstOrDefault(b => b.ImageUrl == img);
                if (book != null)
                {
                    AddToCart(book, qty);
                }
            }

            if (!IsPostBack)
            {
                LoadCart();
            }
        }

        private void AddToCart(Book book, int qty)
        {
            if (Session["user"] == null) return;

            var cart = Session["cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
            }

            var existingItem = cart.FirstOrDefault(i => i.ImageUrl == book.ImageUrl);
            if (existingItem != null)
            {
                existingItem.SoLuong += qty;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ImageUrl = book.ImageUrl,
                    TenSach = book.Title,
                    SoLuong = qty,
                    DonGia = book.NewPrice
                    // ❌ Không cần gán ThanhTien
                });
            }

            Session["cart"] = cart;
        }

        protected void LoadCart()
        {
            List<CartItem> cart = Session["cart"] as List<CartItem>;
            if (cart == null) cart = new List<CartItem>();
            gvCart.DataSource = cart;
            gvCart.DataBind();
            TinhTong(cart);
        }

        protected void gvCart_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            List<CartItem> cart = Session["cart"] as List<CartItem>;
            int index = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Tang")
            {
                cart[index].SoLuong++;
            }
            else if (e.CommandName == "Giam")
            {
                if (cart[index].SoLuong > 1)
                    cart[index].SoLuong--;
            }
            else if (e.CommandName == "Xoa")
            {
                cart.RemoveAt(index);
            }

            // ❌ Không cần cập nhật ThanhTien vì property đã tự tính
            Session["cart"] = cart;
            LoadCart();
        }

        protected void chkChon_CheckedChanged(object sender, EventArgs e)
        {
            List<CartItem> cart = Session["cart"] as List<CartItem>;
            TinhTong(cart);
        }

        protected void TinhTong(List<CartItem> cart)
        {
            decimal tong = 0;
            for (int i = 0; i < gvCart.Rows.Count; i++)
            {
                CheckBox chk = (CheckBox)gvCart.Rows[i].FindControl("chkChon");
                if (chk != null && chk.Checked)
                {
                    tong += cart[i].ThanhTien;
                }
            }
            lblTongTien.Text = tong.ToString("N0");
        }

        protected void btnThanhToan_Click(object sender, EventArgs e)
        {
            List<CartItem> cart = Session["cart"] as List<CartItem>;
            List<CartItem> gioHang = new List<CartItem>();

            for (int i = 0; i < gvCart.Rows.Count; i++)
            {
                CheckBox chkChon = (CheckBox)gvCart.Rows[i].FindControl("chkChon");
                if (chkChon != null && chkChon.Checked)
                {
                    CartItem item = cart[i]; // lấy item đúng theo index
                    gioHang.Add(item);
                }
            }

            if (gioHang.Count > 0)
            {
                Session["GioHang"] = gioHang; // ✅ Đảm bảo dùng session này để truyền sang trang khác
                Response.Redirect("DatHang.aspx");
            }
        }
        private List<CartItem> LayGioHang()
        {
            if (Session["GioHang"] == null)
            {
                Session["GioHang"] = new List<CartItem>();
            }
            return (List<CartItem>)Session["GioHang"];
        }

    }

    
}
