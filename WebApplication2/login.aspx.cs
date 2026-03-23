using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {

        }

        protected void btnlogin_Click(object sender, EventArgs e)
        {
            if (txtusername.Text == "admin" &&
                txtpassword.Text == "admin")
            {
                Response.Redirect("dashboard.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid User";
                lblMessage.ForeColor = Color.Red;
            }
        }
    }
    }