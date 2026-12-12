using InventoryManagement.IL;
using System;
using System.Collections;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace InventoryManagement
{
    public partial class ExpenseTransactions : System.Web.UI.Page
    {
        public ClsExpenseTransactions objExpenseTransactions = new ClsExpenseTransactions();
        decimal footerExpenseTotal = 0.00M;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    TxtExpenseDate.Text = DateTime.Now.Date.ToString("yyyy-MM-dd");
                    TxtExpenseDate.Attributes["max"] = DateTime.Now.ToString("yyyy-MM-dd");

                    // Load product details for product dropdown in gridview
                    DataSet ds = objExpenseTransactions.GetMasters();
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        ViewState["dtExpenseMaster"] = ds.Tables[0];
                        ViewState["dtPaymentMode"] = ds.Tables[1];
                    }

                    BindExpenseGridView();
                    ShowOrHideButtons();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if Expense Date has a value
                if (string.IsNullOrWhiteSpace(TxtExpenseDate.Text))
                {
                    // Show error message for Expense Date
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select an Expense Date.');", true);
                    return;
                }

                ArrayList arrListExpenseDetail = new ArrayList();
                StringBuilder sqlQueryBuilder = new StringBuilder();
                string CreatedBy = Convert.ToString(Session["UserId"]);
                string CreatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Expense Details - Iterate through each row of the gridview and capture the values
                foreach (GridViewRow row in GrdExpenses.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        ExpensesInfo objExpenseInfo = new ExpensesInfo();
                        DropDownList GrdDdlExpenseName = (DropDownList)row.FindControl("GrdDdlExpenseName"); // For TemplateFields
                        DropDownList GrdDdlExpensePaymentMode = (DropDownList)row.FindControl("GrdDdlExpensePaymentMode"); // For TemplateFields
                        TextBox GrdTxtExpenseDescription = (TextBox)row.FindControl("GrdTxtExpenseDescription");
                        TextBox GrdTxtExpenseAmount = (TextBox)row.FindControl("GrdTxtExpenseAmount");
                        GrdTxtExpenseAmount.Text = (GrdTxtExpenseAmount.Text == "") ? "0" : GrdTxtExpenseAmount.Text;
                        TextBox GrdTxtExpenseComments = (TextBox)row.FindControl("GrdTxtExpenseComments");

                        if (GrdDdlExpenseName.SelectedValue != "" && GrdDdlExpensePaymentMode.SelectedValue != "" && GrdTxtExpenseAmount.Text != "")
                        {
                            objExpenseInfo.expense_master_id = GrdDdlExpenseName.SelectedValue.Trim();
                            objExpenseInfo.expense_date = TxtExpenseDate.Text.Trim();
                            objExpenseInfo.amount = GrdTxtExpenseAmount.Text.Trim();
                            objExpenseInfo.description = GrdTxtExpenseDescription.Text.Trim();
                            objExpenseInfo.payment_method = GrdDdlExpensePaymentMode.SelectedValue;
                            objExpenseInfo.created_by = CreatedBy;
                            objExpenseInfo.created_dt = CreatedOn;
                            objExpenseInfo.Comments = GrdTxtExpenseComments.Text.Trim();
                            arrListExpenseDetail.Add(objExpenseInfo);
                        }
                    }
                }

                if (arrListExpenseDetail.Count > 0)
                {
                    HFieldTransactionType.Value = "Save";
                    ShowResult(objExpenseTransactions.InsertTransaction(arrListExpenseDetail));
                }
                else
                {
                    HFieldTransactionType.Value = "";
                    string script = $"showErrorMessage('Please enter the expense details.');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", script, true);
                    return;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void BtnModify_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if Expense Date has a value
                if (string.IsNullOrWhiteSpace(TxtExpenseDate.Text))
                {
                    // Show error message for Expense Date
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select an Expense Date.');", true);
                    return;
                }

                ArrayList arrListExpenseDetail = new ArrayList();
                StringBuilder sqlQueryBuilder = new StringBuilder();
                string CreatedBy = Convert.ToString(Session["UserId"]);
                string CreatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Expense Details - Iterate through each row of the gridview and capture the values
                foreach (GridViewRow row in GrdExpenses.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        ExpensesInfo objExpenseInfo = new ExpensesInfo();
                        DropDownList GrdDdlExpenseName = (DropDownList)row.FindControl("GrdDdlExpenseName"); // For TemplateFields
                        DropDownList GrdDdlExpensePaymentMode = (DropDownList)row.FindControl("GrdDdlExpensePaymentMode"); // For TemplateFields
                        TextBox GrdTxtExpenseDescription = (TextBox)row.FindControl("GrdTxtExpenseDescription");
                        TextBox GrdTxtExpenseAmount = (TextBox)row.FindControl("GrdTxtExpenseAmount");
                        GrdTxtExpenseAmount.Text = (GrdTxtExpenseAmount.Text == "") ? "0" : GrdTxtExpenseAmount.Text;
                        TextBox GrdTxtExpenseComments = (TextBox)row.FindControl("GrdTxtExpenseComments");

                        if (GrdDdlExpenseName.SelectedValue != "" && GrdDdlExpensePaymentMode.SelectedValue != "" && GrdTxtExpenseAmount.Text != "")
                        {
                            //objExpenseInfo.expense_id = LblExpenseId.Text.Trim();
                            objExpenseInfo.expense_master_id = GrdDdlExpenseName.SelectedValue.Trim();
                            objExpenseInfo.expense_date = TxtExpenseDate.Text.Trim();
                            objExpenseInfo.amount = GrdTxtExpenseAmount.Text.Trim();
                            objExpenseInfo.description = GrdTxtExpenseDescription.Text.Trim();
                            objExpenseInfo.payment_method = GrdDdlExpensePaymentMode.SelectedValue;
                            objExpenseInfo.created_by = CreatedBy;
                            objExpenseInfo.created_dt = CreatedOn;
                            objExpenseInfo.Comments = GrdTxtExpenseComments.Text.Trim();
                            arrListExpenseDetail.Add(objExpenseInfo);
                        }
                    }
                }

                if (arrListExpenseDetail.Count > 0)
                {
                    HFieldTransactionType.Value = "Update";
                    ShowResult(objExpenseTransactions.UpdateTransaction(arrListExpenseDetail));
                }
                else
                {
                    HFieldTransactionType.Value = "";
                    string script = $"showErrorMessage('Please enter the expense details.');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", script, true);
                    return;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if Expense Date has a value
                if (string.IsNullOrWhiteSpace(TxtExpenseDate.Text))
                {
                    // Show error message for Expense Date
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select a Expense Date.');", true);
                    return;
                }

                HFieldTransactionType.Value = "Delete";
                ShowResult(objExpenseTransactions.DeleteTransaction(TxtExpenseDate.Text.Trim()));
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void BtnReset_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["dtPaymentMode"] = null;
                ViewState["dtExpenseMaster"] = null;
                ViewState["dtExpenseInfo"] = null;
                HFieldTransactionType.Value = "";
                Response.Redirect("~/ExpenseTransactions.aspx", true);
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void btnExpenseAddRow_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();

                if (ViewState["dtExpenseInfo"] != null) // Retrieve the existing DataTable from ViewState
                {
                    // Capturing values before adding a new row
                    dt = (DataTable)ViewState["dtExpenseInfo"];
                    dt = Rebind_GridExpenses(dt);

                    // Now add the new blank row to dt and rebind
                    dt = AddNewRow(dt);
                    ViewState["dtExpenseInfo"] = dt;
                }

                GrdExpenses.DataSource = (DataTable)ViewState["dtExpenseInfo"];
                GrdExpenses.DataBind();
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void btnExpenseDeleteRow_Click(object sender, EventArgs e)
        {
            try
            {
                // Capturing values before deleting an existing row
                DataTable dt = Rebind_GridExpenses((DataTable)ViewState["dtExpenseInfo"]);
                bool isRowSelected = false;

                if (dt != null) // Retrieve the existing DataTable from ViewState
                {
                reIterate:
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (dt.Rows[i]["CheckBox"].ToString() == "True")
                        {
                            isRowSelected = true;
                            dt.Rows[i].Delete();
                            dt.AcceptChanges();
                            goto reIterate;
                        }
                    }
                }

                if (isRowSelected == true)
                {
                    if (dt != null && dt.Rows.Count == 0)
                        dt = AddNewRow(dt);

                    ViewState["dtExpenseInfo"] = dt;
                    GrdExpenses.DataSource = dt;
                    GrdExpenses.DataBind();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void GrdExpenses_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                // Check if the current row is a data row (not header/footer)
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    // Find the DropDownList using its ID
                    DropDownList GrdDdlExpenseName = (DropDownList)e.Row.FindControl("GrdDdlExpenseName");
                    GrdDdlExpenseName.DataSource = (DataTable)ViewState["dtExpenseMaster"];
                    GrdDdlExpenseName.DataTextField = "expense_name";
                    GrdDdlExpenseName.DataValueField = "expense_id";
                    GrdDdlExpenseName.DataBind();
                    GrdDdlExpenseName.Items.Insert(0, new ListItem("-- Select --", ""));

                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "expense_master_id")))
                    {
                        // Set the selected value based on the current row data
                        GrdDdlExpenseName.SelectedValue = DataBinder.Eval(e.Row.DataItem, "expense_master_id").ToString();
                    }

                    DropDownList GrdDdlExpensePaymentMode = (DropDownList)e.Row.FindControl("GrdDdlExpensePaymentMode");
                    GrdDdlExpensePaymentMode.DataSource = (DataTable)ViewState["dtPaymentMode"];
                    GrdDdlExpensePaymentMode.DataTextField = "PayModeName";
                    GrdDdlExpensePaymentMode.DataValueField = "PayModeId";
                    GrdDdlExpensePaymentMode.DataBind();
                    GrdDdlExpensePaymentMode.Items.Insert(0, new ListItem("-- Select --", ""));

                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "payment_method")))
                    {
                        // Set the selected value based on the current row data
                        GrdDdlExpensePaymentMode.SelectedValue = DataBinder.Eval(e.Row.DataItem, "payment_method").ToString();
                    }

                    TextBox GrdTxtExpenseDescription = (TextBox)e.Row.FindControl("GrdTxtExpenseDescription");

                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "description")))
                    {
                        GrdTxtExpenseDescription.Text = DataBinder.Eval(e.Row.DataItem, "description").ToString();
                    }

                    TextBox GrdTxtExpenseAmount = (TextBox)e.Row.FindControl("GrdTxtExpenseAmount");

                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "amount")))
                    {
                        GrdTxtExpenseAmount.Text = DataBinder.Eval(e.Row.DataItem, "amount").ToString();
                        decimal Amount = 0.00M;
                        Amount = Math.Round(Convert.ToDecimal(GrdTxtExpenseAmount.Text), 2);
                        footerExpenseTotal += Amount;
                    }

                    TextBox GrdTxtExpenseComments = (TextBox)e.Row.FindControl("GrdTxtExpenseComments");
                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "Comments")))
                    {
                        GrdTxtExpenseComments.Text = DataBinder.Eval(e.Row.DataItem, "Comments").ToString();
                    }
                }

                // Check if the current row being bound is the footer
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    // Access cells by index and set text
                    // You can use a calculated variable here
                    if (footerExpenseTotal >= 0)
                    {
                        Label LblFooterExpenseTotal = (Label)e.Row.Cells[2].FindControl("LblFooterExpenseTotal");
                        LblFooterExpenseTotal.Text = "Total: " + Convert.ToString(footerExpenseTotal);
                        //e.Row.Cells[2].Text = Convert.ToString(footerTotalQuantity);
                        e.Row.Cells[2].CssClass = "alignFooterTextRight";
                    }
                    else
                    {

                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void BindExpenseGridView()
        {
            try
            {
                DataSet ds = new DataSet();
                DataTable dtExpenseInfo = new DataTable();

                if (ViewState["dtExpenseInfo"] == null)
                {
                    ds = objExpenseTransactions.GetExpenseTransactions(TxtExpenseDate.Text);
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            LblExpenseId.Text = ds.Tables[0].Rows[0]["expense_id"].ToString();
                        }
                        else
                        {
                            LblExpenseId.Text = "";
                        }

                        dtExpenseInfo = ds.Tables[0];
                    }

                    ViewState["dtExpenseInfo"] = dtExpenseInfo;
                }

                // Set initial row structure for gridview if no records found for the selected date
                if (dtExpenseInfo == null || dtExpenseInfo.Rows.Count == 0)
                {
                    dtExpenseInfo = AddNewRow(dtExpenseInfo);
                }

                GrdExpenses.DataSource = dtExpenseInfo;
                GrdExpenses.DataBind();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void ShowResult(int rowsAffected)
        {
            try
            {
                if (rowsAffected > 0)
                {
                    // Execute server logic here, then show the popup
                    if (HFieldTransactionType.Value == "Save")
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showSuccessMessage('Saved successfully.','Success');", true);
                    else if (HFieldTransactionType.Value == "Update")
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showSuccessMessage('Modified successfully.','Success');", true);
                    else if (HFieldTransactionType.Value == "Delete")
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showSuccessMessage('Deleted successfully.','Success');", true);

                    //ClientScript.RegisterStartupScript(this.GetType(), "Popup", "$('#successMessageModal').modal('show');", true);
                }
                else
                {
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showSuccessMessage('Transaction failed.','Error');", true);
                }
                HFieldTransactionType.Value = "";
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void ShowOrHideButtons()
        {
            if (LblExpenseId.Text.Trim() == "")
            {
                BtnSave.Visible = true;
                BtnModify.Visible = false;
                BtnDelete.Visible = false;
            }
            else if (LblExpenseId.Text.Trim() != "")
            {
                BtnSave.Visible = false;
                BtnModify.Visible = true;
                BtnDelete.Visible = true;
            }
        }

        private DataTable AddNewRow(DataTable dtNewRow)
        {
            // 1. Retrieve the existing DataTable from ViewState
            DataTable dt = dtNewRow;
            DataRow dr;

            try
            {
                dr = dt.NewRow();
                dt.Rows.Add(dr);
            }
            catch (Exception)
            {
                throw;
            }

            return dt;
        }

        private DataTable Rebind_GridExpenses(DataTable currentDt)
        {
            DataTable dt = currentDt; // (DataTable)ViewState["dtPaymentInfo"];

            try
            {
                if (dt != null && dt.Columns.Contains("CheckBox") == false)
                {
                    dt.Columns.Add("CheckBox");
                    dt.AcceptChanges();
                }

                for (int i = 0; i < GrdExpenses.Rows.Count; i++)
                {
                    HtmlInputCheckBox GrdCheckBoxSelect = (HtmlInputCheckBox)GrdExpenses.Rows[i].FindControl("GrdCheckBoxSelect");
                    if (GrdCheckBoxSelect.Checked == true)
                        dt.Rows[i]["CheckBox"] = true;

                    DropDownList GrdDdlExpenseName = (DropDownList)GrdExpenses.Rows[i].FindControl("GrdDdlExpenseName");
                    if (GrdDdlExpenseName.SelectedValue != "")
                        dt.Rows[i]["expense_master_id"] = GrdDdlExpenseName.SelectedValue;

                    DropDownList GrdDdlExpensePaymentMode = (DropDownList)GrdExpenses.Rows[i].FindControl("GrdDdlExpensePaymentMode");
                    if (GrdDdlExpensePaymentMode.SelectedValue != "")
                        dt.Rows[i]["payment_method"] = GrdDdlExpensePaymentMode.SelectedValue;

                    TextBox GrdTxtExpenseDescription = (TextBox)GrdExpenses.Rows[i].FindControl("GrdTxtExpenseDescription");
                    if (GrdTxtExpenseDescription.Text != "")
                    {
                        dt.Rows[i]["description"] = GrdTxtExpenseDescription.Text;
                    }

                    TextBox GrdTxtExpenseAmount = (TextBox)GrdExpenses.Rows[i].FindControl("GrdTxtExpenseAmount");
                    if (GrdTxtExpenseAmount.Text != "")
                    {
                        dt.Rows[i]["amount"] = GrdTxtExpenseAmount.Text;
                    }
                    else
                    {
                        //dt.Rows[i]["Amount"] = Amount;
                    }
                }
                dt.AcceptChanges();
            }
            catch (Exception)
            {
                throw;
            }

            ViewState["dtExpenseInfo"] = dt;
            return dt;
        }

        protected void TxtExpenseDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // Check if Expense Date has a value
                if (string.IsNullOrWhiteSpace(TxtExpenseDate.Text))
                {
                    // Show error message for Expense Date
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select an Expense Date.');", true);
                    return;
                }

                ViewState["dtExpenseInfo"] = null;
                BindExpenseGridView();
                ShowOrHideButtons();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}