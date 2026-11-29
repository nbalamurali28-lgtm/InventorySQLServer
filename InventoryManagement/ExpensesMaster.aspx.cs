using InventoryManagement.IL;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagement
{
    public partial class ExpensesMaster : System.Web.UI.Page
    {
        readonly ClsExpensesMaster objExpensesMaster = new ClsExpensesMaster();
        DataTable dtExpensesMaster = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    InitializeNewExpense();
                    BindGridView();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

   
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateExpenseInput(out string validationMessage))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "alert('" + validationMessage.Replace("'", "\\'") + "');", true);
                    return;
                }

                objExpensesMaster.expense_id = lblExpenseIdValue.Text.Trim();
                objExpensesMaster.expense_code = txtExpenseCode.Text.Trim();
                objExpensesMaster.expense_name = txtExpenseName.Text.Trim();
                objExpensesMaster.is_active = Convert.ToInt32(ddlStatus.SelectedValue);
                objExpensesMaster.created_by = Session["UserID"] != null ? Session["UserID"].ToString() : null;
                objExpensesMaster.created_date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                HFieldTransactionType.Value = "Save";
                int rowsAffected = objExpensesMaster.CreateExpenses(objExpensesMaster);
                ShowResult(rowsAffected);

                if (rowsAffected > 0)
                {
                    ViewState["dtExpensesMaster"] = null;
                    ClearControls();
                    BindGridView();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "alert('Save error: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        private bool ValidateExpenseInput(out string validationMessage)
        {
            validationMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(txtExpenseCode.Text))
            {
                validationMessage = "Expense Code is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtExpenseName.Text))
            {
                validationMessage = "Expense Name is required.";
                return false;
            }

            return true;
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["dtExpensesMaster"] = null;
                Response.Redirect("~/ExpensesMaster.aspx");
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void grdExpenseMaster_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdExpenseMaster.EditIndex = e.NewEditIndex;
            BindGridView();
        }

        protected void grdExpenseMaster_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = grdExpenseMaster.Rows[e.RowIndex];
            objExpensesMaster.expense_id = grdExpenseMaster.DataKeys[e.RowIndex].Value.ToString();
            objExpensesMaster.expense_code = ((TextBox)row.FindControl("grdTxtexpense_code")).Text;
            objExpensesMaster.expense_name = ((TextBox)row.FindControl("grdTxtexpense_name")).Text;
            objExpensesMaster.is_active = Convert.ToInt32(((DropDownList)row.FindControl("grdDdlStatus")).SelectedValue);
            objExpensesMaster.modified_by = Session["UserID"] != null ? Session["UserID"].ToString() : null;
            objExpensesMaster.modified_date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            HFieldTransactionType.Value = "Update";
            ShowResult(objExpensesMaster.UpdateExpense(objExpensesMaster));
                    
            grdExpenseMaster.EditIndex = -1;
            ViewState["dtExpensesMaster"] = null;
            BindGridView();
        }

        protected void grdExpenseMaster_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            grdExpenseMaster.EditIndex = -1;
            BindGridView();
        }

        protected void grdExpenseMaster_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string expenseId = grdExpenseMaster.DataKeys[e.RowIndex].Value.ToString();
            objExpensesMaster.expense_id = expenseId;

            HFieldTransactionType.Value = "Delete";
            ShowResult(objExpensesMaster.DeleteExpense(objExpensesMaster));

            ViewState["dtExpensesMaster"] = null;
            BindGridView();
        }

        protected void grdExpenseMaster_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                foreach (Control control in e.Row.Cells[e.Row.Cells.Count - 1].Controls)
                {
                    if (control is LinkButton && ((LinkButton)control).CommandName == "Delete")
                    {
                        ((LinkButton)control).OnClientClick = "return confirm('Are you sure you want to delete this record?');";
                    }
                }
            }

            if (e.Row.RowType == DataControlRowType.DataRow && grdExpenseMaster.EditIndex == e.Row.RowIndex)
            {
                DropDownList ddlStatus = (DropDownList)e.Row.FindControl("grdDdlStatus");

                if (ddlStatus != null)
                {
                    ddlStatus.SelectedValue = IsActive(DataBinder.Eval(e.Row.DataItem, "is_active")) ? "1" : "0";
                }
            }
        }

        protected string GetStatusText(object value)
        {
            return IsActive(value) ? "Active" : "Inactive";
        }

        private bool IsActive(object value)
        {
            return value != null && value != DBNull.Value && Convert.ToBoolean(value);
        }

        private void BindGridView()
        {
            if (ViewState["dtExpensesMaster"] == null)
            {
                dtExpensesMaster = objExpensesMaster.GetExpensesMaster();
                ViewState["dtExpensesMaster"] = dtExpensesMaster;
            }
            else
            {
                dtExpensesMaster = (DataTable)ViewState["dtExpensesMaster"];
            }

            if (dtExpensesMaster != null && dtExpensesMaster.Rows.Count > 0)
            {
                grdExpenseMaster.DataSource = dtExpensesMaster;
                ViewState["dtExpensesMaster"] = dtExpensesMaster;
            }
            else
            {
                grdExpenseMaster.DataSource = null;
                ViewState["dtExpensesMaster"] = null;
            }

            grdExpenseMaster.DataBind();
        }

        protected void grdExpenseMaster_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdExpenseMaster.PageIndex = e.NewPageIndex;
            BindGridView();
        }

        private void InitializeNewExpense()
        {
            lblExpenseIdValue.Text = objExpensesMaster.GetNextExpenseId();
        }

        private void ClearControls()
        {
            InitializeNewExpense();
            txtExpenseCode.Text = string.Empty;
            txtExpenseName.Text = string.Empty;
            ddlStatus.ClearSelection();
            var selectedItem = ddlStatus.Items.FindByValue("1");
            if (selectedItem != null)
            {
                selectedItem.Selected = true;
            }
        }

        public void ShowResult(int rowsAffected)
        {
            if (rowsAffected > 0)
            {
                if (HFieldTransactionType.Value == "Save")
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "alert('Saved successfully.');", true);
                else if (HFieldTransactionType.Value == "Update")
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "alert('Modified successfully.');", true);
                else if (HFieldTransactionType.Value == "Delete")
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "alert('Deleted successfully.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "alert('Transaction failed.');", true);
            }

            HFieldTransactionType.Value = string.Empty;
        }
    }
}
