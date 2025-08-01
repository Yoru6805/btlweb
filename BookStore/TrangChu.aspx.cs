using System;
using System.Linq;

namespace BookStore
{
    public partial class TrangChu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["img"]))
            {
                string imgUrl = Request.QueryString["img"];
                var selectedBook = BookData.GetBooks()
                    .FirstOrDefault(b => b.ImageUrl == imgUrl);

                if (selectedBook != null)
                {
                    Session["SelectedBook"] = selectedBook;
                }
            }
        }
    }
}
