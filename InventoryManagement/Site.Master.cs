using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagement
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    userNameDropdown.InnerText = Convert.ToString(Session["UserName"]);
                    LblUserRoleName.InnerText = "User Role: " + Convert.ToString(Session["UserRoleName"]);

                    switch (Convert.ToString(Session["UserRoleId"]))
                    {
                        case "ROLE_ADMIN":
                            menuMasters.Visible = true;
                            menuTransactions.Visible = true;
                            menuDeliveryInfoAdmin.Visible = true;
                            menuDeliveryInfoUser.Visible = false;
                            menuExpenseTransactions.Visible = true;
                            menuCreditSettlements.Visible = true;
                            menuReports.Visible = true;
                            menuToDoTasks.Visible = true;
                            break;
                        case "ROLE_DELIVER":
                            menuTransactions.Visible = true;
                            menuDeliveryInfoUser.Visible = true;
                            break;
                        case "ROLE_MANAGER":
                            menuTransactions.Visible = true;
                            menuDeliveryInfoUser.Visible = true;
                            break;
                        case "ROLE_OFFICE":
                            menuTransactions.Visible = true;
                            menuDeliveryInfoAdmin.Visible = true;
                            menuDeliveryInfoUser.Visible = false;
                            menuReports.Visible = true;
                            break;
                        case "ROLE_SALES":
                            menuTransactions.Visible = true;
                            menuDeliveryInfoUser.Visible = true;
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void BtnLogout_ServerClick(object sender, EventArgs e)
        {
            try
            {
                Session.Abandon();
                Session.Clear();
                FormsAuthentication.SignOut();
                Response.Redirect("Login.aspx");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}