using System;
using System.Web;
using System.Web.UI;
using System.Data.SqlClient;
using System.Configuration;

public partial class admin_login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
    }

    string s = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

    protected void btn_login_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            using (SqlConnection con = new SqlConnection(s))
            {
                SqlCommand cmd;

                // ✅ Decide based on radio button selection
                if (rblRole.SelectedValue == "Admin")
                {
                    cmd = new SqlCommand("spAdminlogin", con);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@admin_email", txt_email.Text);
                    cmd.Parameters.AddWithValue("@password", txt_pass.Text);
                }
                else // Student/User
                {
                    cmd = new SqlCommand("spUserslogin", con);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@user_email", txt_email.Text);
                    cmd.Parameters.AddWithValue("@password", txt_pass.Text);
                }

                try
                {
                    con.Open();
                    int value = (int)cmd.ExecuteScalar();

                    if (value == 1)
                    {
                        // ✅ Remember Me logic
                        if (chk_remember.Checked)
                        {
                            HttpCookie user = new HttpCookie(rblRole.SelectedValue == "Admin" ? "admin_cookies" : "user_cookies");

                            if (rblRole.SelectedValue == "Admin")
                                user["adminemail"] = txt_email.Text;
                            else
                                user["Useremail"] = txt_email.Text;

                            user.Expires = DateTime.Now.AddYears(3);
                            Response.Cookies.Add(user);
                        }
                        else
                        {
                            if (rblRole.SelectedValue == "Admin")
                                Session["adminemail"] = txt_email.Text;
                            else
                                Session["Useremail"] = txt_email.Text;
                        }

                        // ✅ Redirect
                        if (rblRole.SelectedValue == "Admin")
                            Response.Redirect("~/Admin/Index.aspx");
                        else
                            Response.Redirect("~/User/Index.aspx");
                    }
                    else
                    {
                        pnl_warning.Visible = true;
                        lbl_warning.Text = "Invalid email or password!";
                    }
                }
                catch (Exception ex)
                {
                    pnl_warning.Visible = true;
                    lbl_warning.Text = "Something went wrong! Contact developer<br/>" + ex.Message;
                }
            }
        }
        else
        {
            pnl_warning.Visible = true;
            lbl_warning.Text = "Please fill all the requirements";
        }
    }
}
