using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;

namespace BookStore
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
            Application["dstk"] = new List<taikhoan>();
            taikhoan tk = new taikhoan();
            tk.Tendangnhap = "admin";
            tk.Matkhau = "admin";
            List<taikhoan> ds = (List<taikhoan>)Application["dstk"];
            ds.Add(tk);
            Application["dstk"] = ds;
        }

    }
}