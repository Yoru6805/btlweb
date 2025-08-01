using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace YourProject
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
            }
        }

        private void LoadCategories()
        {
            var categories = BookStore.BookData.GetBooks()
                .Select(b => b.Category)
                .Distinct()
                .OrderBy(c => c)
                .Select(c => new { Category = c })
                .ToList();

            rptCategories.DataSource = categories;
            rptCategories.DataBind();
        }
    }
}