using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using InventoryManagement.IL;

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

                if (!IsPostBack && Convert.ToBoolean(Session["TaskReminderPending"] ?? false))
                {
                    string roleId = Convert.ToString(Session["UserRoleId"]);
                    if (roleId == "ROLE_ADMIN" || roleId == "ROLE_OFFICE")
                    {
                        DataTable tasks = new ClsToDoTask().GetOverdueAndUpcomingTasks();
                        Session["TaskReminderPending"] = false;

                        if (tasks.Rows.Count > 0)
                        {
                            gvTaskReminders.DataSource = tasks;
                            gvTaskReminders.DataBind();
                            Page.ClientScript.RegisterStartupScript(
                                GetType(),
                                "showTaskReminderModal",
                                "bootstrap.Modal.getOrCreateInstance(document.getElementById('taskReminderModal')).show();",
                                true);
                        }
                    }
                    else
                    {
                        Session["TaskReminderPending"] = false;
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