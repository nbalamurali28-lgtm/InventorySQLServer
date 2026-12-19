using InventoryManagement.IL;
using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace InventoryManagement
{
    public partial class DeliveryInformationAdmin : System.Web.UI.Page
    {
        public ClsDeliveryInformation objDeliveryInformation = new ClsDeliveryInformation();
        int footerTotalQuantity = 0;
        decimal footerTotalAmount = 0.00M;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    TxtDeliveryDate.Text = DateTime.Now.Date.ToString("yyyy-MM-dd");
                    TxtDeliveryDate.Attributes["max"] = DateTime.Now.ToString("yyyy-MM-dd");

                    // Load product details for product dropdown in gridview
                    DataSet ds = objDeliveryInformation.GetMasters();
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        ViewState["dtProducts"] = ds.Tables[0];
                        ViewState["dtPaymentMode"] = ds.Tables[1];

                        DdlEmployeeId.DataSource = ds.Tables[2];
                        DdlEmployeeId.DataTextField = "emp_name";
                        DdlEmployeeId.DataValueField = "emp_code";
                        DdlEmployeeId.DataBind();
                        DdlEmployeeId.Items.Insert(0, new ListItem("-- Select --", "0"));
                        ViewState["dtEmployees"] = ds.Tables[2];

                        ViewState["dtPriceMaster"] = ds.Tables[3];
                        ViewState["dtExpenseMaster"] = ds.Tables[4];
                    }

                    BindDeliveryGridView();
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
                // Check if Delivery Date and Employee ID have values
                if (string.IsNullOrWhiteSpace(TxtDeliveryDate.Text))
                {
                    // Show error message for Delivery Date
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select a Delivery Date.');", true);
                    return;
                }

                if (DdlEmployeeId.SelectedValue == "0" || string.IsNullOrWhiteSpace(DdlEmployeeId.SelectedValue))
                {
                    // Show error message for Employee ID
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select an Employee ID.');", true);
                    return;
                }

                if (checkIfDeliveryRecordExists())
                {
                    string empId = HttpUtility.JavaScriptStringEncode(DdlEmployeeId.SelectedItem.Text);
                    string delDate = HttpUtility.JavaScriptStringEncode(TxtDeliveryDate.Text);
                    string script = $"showErrorMessage('Delivery entries already exist for the selected employee \"{empId}\"as on \"{delDate}\".\\nPlease click on the View button to modify the records.');";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", script, true);
                    return;
                }

                ArrayList arrListDeliveryMaster = new ArrayList();
                ArrayList arrListDeliveryDetail = new ArrayList();
                ArrayList arrListPaymentDetail = new ArrayList();
                ArrayList arrListExpenseDetail = new ArrayList();
                StringBuilder sqlQueryBuilder = new StringBuilder();
                string CreatedBy = Convert.ToString(Session["UserId"]);
                string CreatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                footerTotalQuantity = 0;
                footerTotalAmount = 0.00M;

                // Delivery Details - Iterate through each row of the gridview and capture the values
                foreach (GridViewRow row in GrdDeliveryInfo.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        DeliveryDetails objDeliveryDetails = new DeliveryDetails();

                        // Access data from each row
                        //string customerId = row.Cells[0].Text; // For BoundFields
                        DropDownList GrdDdlProduct = (DropDownList)row.FindControl("GrdDdlProduct"); // For TemplateFields
                        TextBox GrdTxtQuantity = (TextBox)row.FindControl("GrdTxtQuantity");
                        TextBox GrdTxtOnlineQty = (TextBox)row.FindControl("GrdTxtOnlineQty");
                        TextBox GrdTxtPrice = (TextBox)row.FindControl("GrdTxtPrice");
                        TextBox GrdTxtTotalAmount = (TextBox)row.FindControl("GrdTxtTotalAmount");
                        TextBox GrdTxtRemarks = (TextBox)row.FindControl("GrdTxtRemarks");

                        // Process each row (e.g., add to a list or update database)

                        if (GrdDdlProduct.SelectedValue != "" && GrdTxtQuantity.Text != "" && GrdTxtPrice.Text != "")
                        {
                            GrdTxtOnlineQty.Text = (GrdTxtOnlineQty.Text == "") ? "0" : GrdTxtOnlineQty.Text;

                            footerTotalQuantity += Convert.ToInt32(GrdTxtQuantity.Text);

                            int quantity = 0;
                            decimal price, totalAmount = 0.00M;

                            quantity = Convert.ToInt32(GrdTxtQuantity.Text);
                            price = Convert.ToDecimal(GrdTxtPrice.Text);
                            totalAmount = Math.Round((quantity * price), 2);
                            GrdTxtTotalAmount.Text = Convert.ToString(totalAmount);
                            footerTotalAmount += totalAmount;

                            objDeliveryDetails.DeliveryDate = TxtDeliveryDate.Text.Trim();
                            objDeliveryDetails.EmployeeID = DdlEmployeeId.SelectedValue.Trim();
                            objDeliveryDetails.ProductId = GrdDdlProduct.SelectedValue.Trim();
                            objDeliveryDetails.Quantity = GrdTxtQuantity.Text.Trim();
                            objDeliveryDetails.OnlineQuantity = GrdTxtOnlineQty.Text.Trim();
                            objDeliveryDetails.Price = GrdTxtPrice.Text.Trim();
                            objDeliveryDetails.TotalAmount = GrdTxtTotalAmount.Text.Trim();
                            objDeliveryDetails.Remarks = GrdTxtRemarks.Text.Trim();
                            objDeliveryDetails.CreatedBy = CreatedBy;
                            objDeliveryDetails.created_at = CreatedOn;
                            arrListDeliveryDetail.Add(objDeliveryDetails);
                        }
                    }
                }

                // Delivery Master - Capture the values from the form fields (outside the gridview)
                if (TxtDeliveryDate.Text.Trim() != "" && DdlEmployeeId.SelectedValue.Trim() != "")
                {
                    DeliveryMaster objDeliveryMaster = new DeliveryMaster();

                    objDeliveryMaster.DeliveryDate = TxtDeliveryDate.Text.Trim();
                    objDeliveryMaster.EmployeeID = DdlEmployeeId.SelectedValue.Trim();
                    objDeliveryMaster.TotalQuantity = Convert.ToString(footerTotalQuantity);
                    objDeliveryMaster.TotalAmount = Convert.ToString(footerTotalAmount);
                    objDeliveryMaster.Remarks = TxtRemarks.Text.Trim();
                    objDeliveryMaster.CreatedBy = CreatedBy;
                    objDeliveryMaster.created_at = CreatedOn;
                    arrListDeliveryMaster.Add((DeliveryMaster)objDeliveryMaster);
                }

                // Payment Details - Iterate through each row of the gridview and capture the values
                foreach (GridViewRow row in GrdPaymentMode.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        PaymentDetails objPaymentDetails = new PaymentDetails();
                        DropDownList GrdDdlPaymentMode = (DropDownList)row.FindControl("GrdDdlPaymentMode"); // For TemplateFields
                        TextBox GrdTxtAmount = (TextBox)row.FindControl("GrdTxtAmount");
                        GrdTxtAmount.Text = (GrdTxtAmount.Text == "") ? "0" : GrdTxtAmount.Text;

                        if (GrdDdlPaymentMode.SelectedValue == "CREDIT" && TxtRemarks.Text.Trim() == "")
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please enter the Remarks.');", true);
                            return;
                        }

                        if (GrdDdlPaymentMode.SelectedValue != "" && GrdTxtAmount.Text != "")
                        {
                            objPaymentDetails.DeliveryDate = TxtDeliveryDate.Text.Trim();
                            objPaymentDetails.EmployeeID = DdlEmployeeId.SelectedValue.Trim();
                            objPaymentDetails.PaymentMode = GrdDdlPaymentMode.SelectedValue.Trim();
                            objPaymentDetails.Amount = GrdTxtAmount.Text.Trim();
                            objPaymentDetails.CreatedBy = CreatedBy;
                            objPaymentDetails.created_at = CreatedOn;
                            arrListPaymentDetail.Add(objPaymentDetails);
                        }
                    }
                }

                // Expense Details - Iterate through each row of the gridview and capture the values
                foreach (GridViewRow row in GrdExpenses.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        ExpenseDetails objExpenseDetails = new ExpenseDetails();
                        DropDownList GrdDdlExpenseCategory = (DropDownList)row.FindControl("GrdDdlExpenseCategory"); // For TemplateFields
                        DropDownList GrdDdlExpensePaymentMode = (DropDownList)row.FindControl("GrdDdlExpensePaymentMode"); // For TemplateFields
                        TextBox GrdTxtExpenseDescription = (TextBox)row.FindControl("GrdTxtExpenseDescription");
                        TextBox GrdTxtExpenseAmount = (TextBox)row.FindControl("GrdTxtExpenseAmount");
                        GrdTxtExpenseAmount.Text = (GrdTxtExpenseAmount.Text == "") ? "0" : GrdTxtExpenseAmount.Text;
                        TextBox GrdTxtExpenseComments = (TextBox)row.FindControl("GrdTxtExpenseComments");

                        if (GrdDdlExpenseCategory.SelectedValue != "" && GrdDdlExpensePaymentMode.SelectedValue != "" && GrdTxtExpenseAmount.Text != "")
                        {
                            objExpenseDetails.expense_master_id = GrdDdlExpenseCategory.SelectedValue.Trim();
                            objExpenseDetails.expense_date = TxtDeliveryDate.Text.Trim();
                            objExpenseDetails.amount = GrdTxtExpenseAmount.Text.Trim();
                            objExpenseDetails.description = GrdTxtExpenseDescription.Text.Trim();
                            objExpenseDetails.payment_method = GrdDdlExpensePaymentMode.SelectedValue;
                            objExpenseDetails.created_by = CreatedBy;
                            objExpenseDetails.created_dt = CreatedOn;
                            objExpenseDetails.Comments = GrdTxtExpenseComments.Text.Trim();
                            arrListExpenseDetail.Add(objExpenseDetails);
                        }
                    }
                }

                if (arrListDeliveryDetail.Count > 0)
                {
                    HFieldTransactionType.Value = "Save";
                    ShowResult(objDeliveryInformation.InsertTransaction(arrListDeliveryMaster, arrListDeliveryDetail, arrListPaymentDetail, arrListExpenseDetail));
                }
                else
                {
                    HFieldTransactionType.Value = "";
                    string script = $"showErrorMessage('Please enter the delivery details.');";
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
                // Check if Delivery Date and Employee ID have values
                if (string.IsNullOrWhiteSpace(TxtDeliveryDate.Text))
                {
                    // Show error message for Delivery Date
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select a Delivery Date.');", true);
                    return;
                }

                if (DdlEmployeeId.SelectedValue == "0" || string.IsNullOrWhiteSpace(DdlEmployeeId.SelectedValue))
                {
                    // Show error message for Employee ID
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select an Employee ID.');", true);
                    return;
                }

                ArrayList arrListDeliveryMaster = new ArrayList();
                ArrayList arrListDeliveryDetail = new ArrayList();
                ArrayList arrListPaymentDetail = new ArrayList();
                ArrayList arrListExpenseDetail = new ArrayList();
                StringBuilder sqlQueryBuilder = new StringBuilder();
                string CreatedBy = Convert.ToString(Session["UserId"]);
                string CreatedOn = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                footerTotalQuantity = 0;
                footerTotalAmount = 0.00M;

                // Delivery Details - Iterate through each row of the gridview and capture the values
                foreach (GridViewRow row in GrdDeliveryInfo.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        DeliveryDetails objDeliveryDetails = new DeliveryDetails();

                        // Access data from each row
                        //string customerId = row.Cells[0].Text; // For BoundFields
                        DropDownList GrdDdlProduct = (DropDownList)row.FindControl("GrdDdlProduct"); // For TemplateFields
                        TextBox GrdTxtQuantity = (TextBox)row.FindControl("GrdTxtQuantity");
                        TextBox GrdTxtOnlineQty = (TextBox)row.FindControl("GrdTxtOnlineQty");
                        TextBox GrdTxtPrice = (TextBox)row.FindControl("GrdTxtPrice");
                        TextBox GrdTxtTotalAmount = (TextBox)row.FindControl("GrdTxtTotalAmount");
                        TextBox GrdTxtRemarks = (TextBox)row.FindControl("GrdTxtRemarks");

                        // Process each row (e.g., add to a list or update database)

                        if (GrdDdlProduct.SelectedValue != "" && GrdTxtQuantity.Text != "" && GrdTxtPrice.Text != "")
                        {
                            GrdTxtOnlineQty.Text = (GrdTxtOnlineQty.Text == "") ? "0" : GrdTxtOnlineQty.Text;

                            footerTotalQuantity += Convert.ToInt32(GrdTxtQuantity.Text);

                            int quantity = 0;
                            decimal price, totalAmount = 0.00M;

                            quantity = Convert.ToInt32(GrdTxtQuantity.Text);
                            price = Convert.ToDecimal(GrdTxtPrice.Text);
                            totalAmount = Math.Round((quantity * price), 2);
                            GrdTxtTotalAmount.Text = Convert.ToString(totalAmount);
                            footerTotalAmount += totalAmount;

                            objDeliveryDetails.DeliveryId = LblDeliveryId.Text.Trim();
                            objDeliveryDetails.DeliveryDate = TxtDeliveryDate.Text.Trim();
                            objDeliveryDetails.EmployeeID = DdlEmployeeId.SelectedValue.Trim();
                            objDeliveryDetails.ProductId = GrdDdlProduct.SelectedValue.Trim();
                            objDeliveryDetails.Quantity = GrdTxtQuantity.Text.Trim();
                            objDeliveryDetails.OnlineQuantity = GrdTxtOnlineQty.Text.Trim();
                            objDeliveryDetails.Price = GrdTxtPrice.Text.Trim();
                            objDeliveryDetails.TotalAmount = GrdTxtTotalAmount.Text.Trim();
                            objDeliveryDetails.Remarks = GrdTxtRemarks.Text.Trim();
                            objDeliveryDetails.CreatedBy = CreatedBy;
                            objDeliveryDetails.created_at = CreatedOn;
                            arrListDeliveryDetail.Add(objDeliveryDetails);
                        }
                    }
                }

                // Delivery Master - Capture the values from the form fields (outside the gridview)
                if (TxtDeliveryDate.Text.Trim() != "" && DdlEmployeeId.SelectedValue.Trim() != "")
                {
                    DeliveryMaster objDeliveryMaster = new DeliveryMaster();

                    objDeliveryMaster.DeliveryId = LblDeliveryId.Text.Trim(); ;
                    objDeliveryMaster.DeliveryDate = TxtDeliveryDate.Text.Trim();
                    objDeliveryMaster.EmployeeID = DdlEmployeeId.SelectedValue.Trim();
                    objDeliveryMaster.TotalQuantity = Convert.ToString(footerTotalQuantity);
                    objDeliveryMaster.TotalAmount = Convert.ToString(footerTotalAmount);
                    objDeliveryMaster.Remarks = TxtRemarks.Text.Trim();
                    objDeliveryMaster.CreatedBy = CreatedBy;
                    objDeliveryMaster.created_at = CreatedOn;
                    arrListDeliveryMaster.Add((DeliveryMaster)objDeliveryMaster);
                }

                // Payment Details - Iterate through each row of the gridview and capture the values
                foreach (GridViewRow row in GrdPaymentMode.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        PaymentDetails objPaymentDetails = new PaymentDetails();
                        DropDownList GrdDdlPaymentMode = (DropDownList)row.FindControl("GrdDdlPaymentMode"); // For TemplateFields
                        TextBox GrdTxtAmount = (TextBox)row.FindControl("GrdTxtAmount");
                        GrdTxtAmount.Text = (GrdTxtAmount.Text == "") ? "0" : GrdTxtAmount.Text;

                        if (GrdDdlPaymentMode.SelectedValue == "CREDIT" && TxtRemarks.Text.Trim() == "")
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please enter the Remarks.');", true);
                            return;
                        }

                        if (GrdDdlPaymentMode.SelectedValue != "" && GrdTxtAmount.Text != "")
                        {
                            objPaymentDetails.DeliveryId = LblDeliveryId.Text.Trim();
                            objPaymentDetails.DeliveryDate = TxtDeliveryDate.Text.Trim();
                            objPaymentDetails.EmployeeID = DdlEmployeeId.SelectedValue.Trim();
                            objPaymentDetails.PaymentMode = GrdDdlPaymentMode.SelectedValue.Trim();
                            objPaymentDetails.Amount = GrdTxtAmount.Text.Trim();
                            objPaymentDetails.CreatedBy = CreatedBy;
                            objPaymentDetails.created_at = CreatedOn;
                            arrListPaymentDetail.Add(objPaymentDetails);
                        }
                    }
                }

                // Expense Details - Iterate through each row of the gridview and capture the values
                foreach (GridViewRow row in GrdExpenses.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        ExpenseDetails objExpenseDetails = new ExpenseDetails();
                        DropDownList GrdDdlExpenseCategory = (DropDownList)row.FindControl("GrdDdlExpenseCategory"); // For TemplateFields
                        DropDownList GrdDdlExpensePaymentMode = (DropDownList)row.FindControl("GrdDdlExpensePaymentMode"); // For TemplateFields
                        TextBox GrdTxtExpenseDescription = (TextBox)row.FindControl("GrdTxtExpenseDescription");
                        TextBox GrdTxtExpenseAmount = (TextBox)row.FindControl("GrdTxtExpenseAmount");
                        GrdTxtExpenseAmount.Text = (GrdTxtExpenseAmount.Text == "") ? "0" : GrdTxtExpenseAmount.Text;
                        TextBox GrdTxtExpenseComments = (TextBox)row.FindControl("GrdTxtExpenseComments");

                        if (GrdDdlExpenseCategory.SelectedValue != "" && GrdDdlExpensePaymentMode.SelectedValue != "" && GrdTxtExpenseAmount.Text != "")
                        {
                            objExpenseDetails.Delivery_ID = LblDeliveryId.Text.Trim();
                            objExpenseDetails.expense_master_id = GrdDdlExpenseCategory.SelectedValue.Trim();
                            objExpenseDetails.expense_date = TxtDeliveryDate.Text.Trim();
                            objExpenseDetails.amount = GrdTxtExpenseAmount.Text.Trim();
                            objExpenseDetails.description = GrdTxtExpenseDescription.Text.Trim();
                            objExpenseDetails.payment_method = GrdDdlExpensePaymentMode.SelectedValue;
                            objExpenseDetails.created_by = CreatedBy;
                            objExpenseDetails.created_dt = CreatedOn;
                            objExpenseDetails.Comments = GrdTxtExpenseComments.Text.Trim();
                            arrListExpenseDetail.Add(objExpenseDetails);
                        }
                    }
                }

                if (arrListDeliveryDetail.Count > 0)
                {
                    HFieldTransactionType.Value = "Update";
                    ShowResult(objDeliveryInformation.UpdateTransaction(arrListDeliveryMaster, arrListDeliveryDetail, arrListPaymentDetail, arrListExpenseDetail));
                }
                else
                {
                    HFieldTransactionType.Value = "";
                    string script = $"showErrorMessage('Please enter the delivery details.');";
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
                // Check if Delivery Date and Employee ID have values
                if (string.IsNullOrWhiteSpace(TxtDeliveryDate.Text))
                {
                    // Show error message for Delivery Date
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select a Delivery Date.');", true);
                    return;
                }

                if (DdlEmployeeId.SelectedValue == "0" || string.IsNullOrWhiteSpace(DdlEmployeeId.SelectedValue))
                {
                    // Show error message for Employee ID
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select an Employee ID.');", true);
                    return;
                }

                HFieldTransactionType.Value = "Delete";
                ShowResult(objDeliveryInformation.DeleteTransaction(LblDeliveryId.Text.Trim()));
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
                ViewState["dtDeliveryInfo"] = null;
                ViewState["dtPaymentInfo"] = null;
                ViewState["dtExpenseInfo"] = null;
                ViewState["dtProducts"] = null;
                ViewState["dtPriceMaster"] = null;
                ViewState["dtExpenseMaster"] = null;
                HFieldTransactionType.Value = "";
                Response.Redirect("~/DeliveryInformationAdmin.aspx", true);
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void btnAddRow_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();

                if (ViewState["dtDeliveryInfo"] != null) // Retrieve the existing DataTable from ViewState
                {
                    // Capturing values before adding a new row
                    dt = (DataTable)ViewState["dtDeliveryInfo"];
                    dt = Rebind_GridDeliveryInformation(dt);

                    // Now add the new blank row to dt and rebind
                    dt = AddNewRow(dt);
                    ViewState["dtDeliveryInfo"] = dt;
                }

                GrdDeliveryInfo.DataSource = (DataTable)ViewState["dtDeliveryInfo"];
                GrdDeliveryInfo.DataBind();
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void btnDeleteRow_Click(object sender, EventArgs e)
        {
            try
            {
                // Capturing values before deleting an existing row
                DataTable dt = Rebind_GridDeliveryInformation((DataTable)ViewState["dtDeliveryInfo"]);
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

                    ViewState["dtDeliveryInfo"] = dt;
                    GrdDeliveryInfo.DataSource = dt;
                    GrdDeliveryInfo.DataBind();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void GrdDeliveryInfo_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                // Check if the current row is a data row (not header/footer)
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    // Find the DropDownList using its ID
                    DropDownList GrdDdlProduct = (DropDownList)e.Row.FindControl("GrdDdlProduct");

                    if (HdnFieldRoleId.Value == "")
                    {
                        GrdDdlProduct.DataSource = null;
                    }
                    else if (HdnFieldRoleId.Value != "ROLE_DELIVER")
                    {
                        GrdDdlProduct.DataSource = (DataTable)ViewState["dtProducts"];
                    }
                    else if (HdnFieldRoleId.Value == "ROLE_DELIVER")
                    {
                        DataView dvProducts = new DataView((DataTable)ViewState["dtProducts"]);
                        dvProducts.RowFilter = "available_out_delivery = 'YES'";
                        dvProducts.Sort = "ProductName ASC";

                        if (dvProducts.Count > 0)
                        {
                            DataTable dtProd = dvProducts.ToTable();
                            GrdDdlProduct.DataSource = dtProd;
                        }
                    }

                    GrdDdlProduct.DataTextField = "ProductName";
                    GrdDdlProduct.DataValueField = "ProductID";
                    GrdDdlProduct.DataBind();
                    GrdDdlProduct.Items.Insert(0, new ListItem("-- Select --", ""));

                    HiddenField GrdHdnFieldFlexiPrice = (HiddenField)e.Row.FindControl("GrdHdnFieldFlexiPrice");
                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "ProductID")))
                    {
                        // Set the selected value based on the current row data
                        GrdDdlProduct.SelectedValue = DataBinder.Eval(e.Row.DataItem, "ProductID").ToString();

                        DataTable dtProducts = (DataTable)ViewState["dtProducts"];
                        DataRow[] foundRows = dtProducts.Select($"ProductId = '{GrdDdlProduct.SelectedValue}'");
                        if (foundRows.Length > 0)
                        {
                            GrdHdnFieldFlexiPrice.Value = foundRows[0]["FlexiPrice"].ToString().ToLower();
                        }
                    }

                    TextBox GrdTxtQuantity = (TextBox)e.Row.FindControl("GrdTxtQuantity");
                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "Quantity")))
                    {
                        GrdTxtQuantity.Text = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Quantity")).ToString();
                    }

                    TextBox GrdTxtOnlineQty = (TextBox)e.Row.FindControl("GrdTxtOnlineQty");
                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "OnlineQuantity")))
                    {
                        GrdTxtOnlineQty.Text = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "OnlineQuantity")).ToString();
                    }

                    TextBox GrdTxtPrice = (TextBox)e.Row.FindControl("GrdTxtPrice");
                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "Price")))
                        GrdTxtPrice.Text = DataBinder.Eval(e.Row.DataItem, "Price").ToString();

                    if (Convert.ToString(GrdHdnFieldFlexiPrice.Value).ToLower() == "yes")
                    {
                        GrdTxtPrice.ReadOnly = false;
                        GrdTxtPrice.BackColor = Color.MistyRose;
                    }
                    else if (Convert.ToString(GrdHdnFieldFlexiPrice.Value).ToLower() == "no")
                    {
                        GrdTxtPrice.ReadOnly = true;
                        GrdTxtPrice.BackColor = Color.White;
                    }

                    TextBox GrdTxtTotalAmount = (TextBox)e.Row.FindControl("GrdTxtTotalAmount");
                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "TotalAmount")))
                    {
                        GrdTxtTotalAmount.Text = DataBinder.Eval(e.Row.DataItem, "TotalAmount").ToString();
                    }

                    TextBox GrdTxtRemarks = (TextBox)e.Row.FindControl("GrdTxtRemarks");
                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "Remarks")))
                        GrdTxtRemarks.Text = DataBinder.Eval(e.Row.DataItem, "Remarks").ToString();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private DataTable AddNewRow(DataTable dtNewRow)
        {
            // 1. Retrieve the existing DataTable from ViewState
            DataTable dt = dtNewRow; // (DataTable)ViewState["dtDeliveryInfo"];
            DataRow dr;

            try
            {
                // 2. Add a new row
                dr = dt.NewRow();
                dt.Rows.Add(dr);

                // 3. Save back to ViewState and rebind
                //ViewState["dtDeliveryInfo"] = dt;
            }
            catch (Exception)
            {
                throw;
            }

            return dt;
        }

        private void BindDeliveryGridView()
        {
            try
            {
                DataSet ds = new DataSet();
                DataTable dtDeliveryInfo = new DataTable();
                DataTable dtPaymentInfo = new DataTable();
                DataTable dtExpenseInfo = new DataTable();

                if (ViewState["dtDeliveryInfo"] == null)
                {
                    ds = objDeliveryInformation.GetDeliveryDetails(TxtDeliveryDate.Text, DdlEmployeeId.SelectedValue.Trim());
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            LblDeliveryId.Text = ds.Tables[0].Rows[0]["Delivery_ID"].ToString();
                            TxtRemarks.Text = ds.Tables[0].Rows[0]["Remarks"].ToString();
                            ViewState["FreezeRecord"] = ds.Tables[0].Rows[0]["FreezeRecord"];
                        }
                        else
                        {
                            LblDeliveryId.Text = "";
                            TxtRemarks.Text = "";
                            ViewState["FreezeRecord"] = false;
                        }

                        dtDeliveryInfo = ds.Tables[1];
                        dtPaymentInfo = ds.Tables[2];
                        dtExpenseInfo = ds.Tables[3];
                    }

                    ViewState["dtDeliveryInfo"] = dtDeliveryInfo;
                    ViewState["dtPaymentInfo"] = dtPaymentInfo;
                    ViewState["dtExpenseInfo"] = dtExpenseInfo;
                }

                // Set initial row structure for gridview if no records found for the selected date
                if (dtDeliveryInfo == null || dtDeliveryInfo.Rows.Count == 0)
                {
                    dtDeliveryInfo = AddNewRow(dtDeliveryInfo);
                }

                if (dtPaymentInfo == null || dtPaymentInfo.Rows.Count == 0)
                {
                    dtPaymentInfo = AddNewRow(dtPaymentInfo);
                }

                if (dtExpenseInfo == null || dtExpenseInfo.Rows.Count == 0)
                {
                    dtExpenseInfo = AddNewRow(dtExpenseInfo);
                }

                GrdDeliveryInfo.DataSource = dtDeliveryInfo;
                GrdDeliveryInfo.DataBind();

                GrdPaymentMode.DataSource = dtPaymentInfo;
                GrdPaymentMode.DataBind();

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
                    else if (HFieldTransactionType.Value == "Freeze")
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showSuccessMessage('Record has been freezed successfully.','Success');", true);
                    //ClientScript.RegisterStartupScript(this.GetType(), "Popup", "$('#successMessageModal').modal('show');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showSuccessMessage('Transaction failed.','Error');", true);
                }
                HFieldTransactionType.Value = "";
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void GrdPaymentMode_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                // Check if the current row is a data row (not header/footer)
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    // Find the DropDownList using its ID
                    DropDownList GrdDdlPaymentMode = (DropDownList)e.Row.FindControl("GrdDdlPaymentMode");
                    GrdDdlPaymentMode.DataSource = (DataTable)ViewState["dtPaymentMode"];
                    GrdDdlPaymentMode.DataTextField = "PayModeName";
                    GrdDdlPaymentMode.DataValueField = "PayModeId";
                    GrdDdlPaymentMode.DataBind();
                    GrdDdlPaymentMode.Items.Insert(0, new ListItem("-- Select --", ""));

                    if (e.Row.RowIndex == 0)
                    {
                        e.Row.CssClass = "disabled-look";

                        HtmlInputCheckBox GrdCheckBoxSelect = (HtmlInputCheckBox)e.Row.FindControl("GrdCheckBoxSelect");
                        GrdCheckBoxSelect.Disabled = true;

                        GrdDdlPaymentMode.SelectedValue = "BANK_TRANSFER";
                        GrdDdlPaymentMode.CssClass = "form-select form-select-sm disabled-look pay-mode";
                        //GrdDdlPaymentMode.Enabled = false;
                        //e.Row.Enabled = false;

                        TextBox GrdTxtAmount_ = (TextBox)e.Row.FindControl("GrdTxtAmount");
                        GrdTxtAmount_.Text = (GrdTxtAmount_.Text == "") ? "0.00" : GrdTxtAmount_.Text;
                        //GrdTxtAmount_.Enabled = true;
                        //GrdTxtAmount_.ReadOnly = true;
                        GrdTxtAmount_.CssClass = "form-control form-control-sm alignRight disabled-look pay-amt";
                    }
                    else
                    {
                        ListItem itemToRemove = GrdDdlPaymentMode.Items.FindByValue("BANK_TRANSFER");
                        GrdDdlPaymentMode.Items.Remove(itemToRemove);
                    }

                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "PaymentMode")))
                    {
                        // Set the selected value based on the current row data
                        GrdDdlPaymentMode.SelectedValue = DataBinder.Eval(e.Row.DataItem, "PaymentMode").ToString();
                    }

                    TextBox GrdTxtAmount = (TextBox)e.Row.FindControl("GrdTxtAmount");

                    if (e.Row.RowIndex == 0 && GrdDdlPaymentMode.SelectedValue == "BANK_TRANSFER")
                    {
                        if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "Amount")))
                        {
                            GrdTxtAmount.Text = DataBinder.Eval(e.Row.DataItem, "Amount").ToString();
                        }
                        else
                        {
                            GrdTxtAmount.Text = "0.00";
                        }
                    }
                    else
                    {
                        if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "Amount")))
                        {
                            GrdTxtAmount.Text = DataBinder.Eval(e.Row.DataItem, "Amount").ToString();
                        }
                        else
                        {
                            GrdTxtAmount.Text = "0.00";
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void btnPaymentAddRow_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();

                if (ViewState["dtPaymentInfo"] != null) // Retrieve the existing DataTable from ViewState
                {
                    // Capturing values before adding a new row
                    dt = (DataTable)ViewState["dtPaymentInfo"];
                    dt = Rebind_GridPaymentMode(dt);

                    // Now add the new blank row to dt and rebind
                    dt = AddNewRow(dt);
                    ViewState["dtPaymentInfo"] = dt;
                }

                GrdPaymentMode.DataSource = (DataTable)ViewState["dtPaymentInfo"];
                GrdPaymentMode.DataBind();
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void btnPaymentDeleteRow_Click(object sender, EventArgs e)
        {
            try
            {
                // Capturing values before deleting an existing row
                DataTable dt = Rebind_GridPaymentMode((DataTable)ViewState["dtPaymentInfo"]);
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

                    ViewState["dtPaymentInfo"] = dt;
                    GrdPaymentMode.DataSource = dt;
                    GrdPaymentMode.DataBind();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private DataTable Rebind_GridDeliveryInformation(DataTable currentDt)
        {
            DataTable dt = currentDt; // (DataTable)ViewState["dtDeliveryInfo"];

            try
            {
                if (dt != null && dt.Columns.Contains("CheckBox") == false)
                {
                    dt.Columns.Add("CheckBox");
                    dt.AcceptChanges();
                }

                for (int i = 0; i < GrdDeliveryInfo.Rows.Count; i++)
                {
                    HtmlInputCheckBox GrdCheckBoxSelect = (HtmlInputCheckBox)GrdDeliveryInfo.Rows[i].FindControl("GrdCheckBoxSelect");
                    if (GrdCheckBoxSelect.Checked == true)
                        dt.Rows[i]["CheckBox"] = true;

                    DropDownList GrdDdlProduct = (DropDownList)GrdDeliveryInfo.Rows[i].FindControl("GrdDdlProduct");
                    if (GrdDdlProduct.SelectedValue != "")
                        dt.Rows[i]["ProductID"] = GrdDdlProduct.SelectedValue;

                    TextBox GrdTxtQuantity = (TextBox)GrdDeliveryInfo.Rows[i].FindControl("GrdTxtQuantity");
                    if (GrdTxtQuantity.Text != "")
                        dt.Rows[i]["Quantity"] = GrdTxtQuantity.Text;

                    TextBox GrdTxtOnlineQty = (TextBox)GrdDeliveryInfo.Rows[i].FindControl("GrdTxtOnlineQty");
                    if (GrdTxtOnlineQty.Text != "")
                        dt.Rows[i]["OnlineQuantity"] = GrdTxtOnlineQty.Text;

                    TextBox GrdTxtPrice = (TextBox)GrdDeliveryInfo.Rows[i].FindControl("GrdTxtPrice");
                    if (GrdTxtPrice.Text != "")
                        dt.Rows[i]["Price"] = GrdTxtPrice.Text;

                    TextBox GrdTxtTotalAmount = (TextBox)GrdDeliveryInfo.Rows[i].FindControl("GrdTxtTotalAmount");
                    if (GrdTxtQuantity.Text != "" && GrdTxtPrice.Text != "")
                    {
                        int quantity = Convert.ToInt32(GrdTxtQuantity.Text);
                        decimal price = Math.Round(Convert.ToDecimal(GrdTxtPrice.Text), 2);
                        decimal totalAmount = Math.Round((quantity * price), 2);
                        dt.Rows[i]["TotalAmount"] = totalAmount;
                    }
                    else
                    {
                        dt.Rows[i]["TotalAmount"] = 0.00;
                    }

                    TextBox GrdTxtRemarks = (TextBox)GrdDeliveryInfo.Rows[i].FindControl("GrdTxtRemarks");
                    dt.Rows[i]["Remarks"] = GrdTxtRemarks.Text;
                }
            }
            catch (Exception)
            {
                throw;
            }

            ViewState["dtDeliveryInfo"] = dt;
            return dt;
        }

        private void ShowOrHideButtons()
        {
            if (LblDeliveryId.Text.Trim() == "")
            {
                BtnSave.Visible = true;
                BtnModify.Visible = false;
                BtnDelete.Visible = false;
                BtnFreeze.Visible = false;
            }
            else if (LblDeliveryId.Text.Trim() != "")
            {
                BtnSave.Visible = false;
                BtnModify.Visible = true;
                BtnDelete.Visible = true;

                if (Convert.ToString(Session["UserRoleId"]) == "ROLE_ADMIN")
                {
                    BtnFreeze.Visible = true;
                }
                else
                {
                    BtnFreeze.Visible = false;
                }
            }

            if (Convert.ToString(Session["UserRoleId"]) == "ROLE_OFFICE")
            {
                if (TxtDeliveryDate.Text != DateTime.Now.Date.ToString("yyyy-MM-dd"))
                {
                    BtnSave.Visible = false;
                    BtnModify.Visible = false;
                    BtnDelete.Visible = false;
                    BtnFreeze.Visible = false;
                }
                else if (TxtDeliveryDate.Text == DateTime.Now.Date.ToString("yyyy-MM-dd") && Convert.ToBoolean(ViewState["FreezeRecord"]) == true)
                {
                    BtnModify.Visible = false;
                    BtnDelete.Visible = false;
                    BtnFreeze.Visible = false;
                }
            }
        }

        private DataTable Rebind_GridPaymentMode(DataTable currentDt)
        {
            DataTable dt = currentDt; // (DataTable)ViewState["dtPaymentInfo"];

            try
            {
                if (dt != null && dt.Columns.Contains("CheckBox") == false)
                {
                    dt.Columns.Add("CheckBox");
                    dt.AcceptChanges();
                }

                for (int i = 0; i < GrdPaymentMode.Rows.Count; i++)
                {
                    HtmlInputCheckBox GrdCheckBoxSelect = (HtmlInputCheckBox)GrdPaymentMode.Rows[i].FindControl("GrdCheckBoxSelect");
                    if (GrdCheckBoxSelect.Checked == true)
                        dt.Rows[i]["CheckBox"] = true;

                    DropDownList GrdDdlPaymentMode = (DropDownList)GrdPaymentMode.Rows[i].FindControl("GrdDdlPaymentMode");
                    if (GrdDdlPaymentMode.SelectedValue != "")
                        dt.Rows[i]["PaymentMode"] = GrdDdlPaymentMode.SelectedValue;

                    TextBox GrdTxtAmount = (TextBox)GrdPaymentMode.Rows[i].FindControl("GrdTxtAmount");
                    if (GrdTxtAmount.Text != "")
                    {
                        dt.Rows[i]["Amount"] = GrdTxtAmount.Text;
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

            ViewState["dtPaymentInfo"] = dt;
            return dt;
        }

        protected void GrdDdlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // 1. Reference the DropDownList that raised the event
                DropDownList ddl = (DropDownList)sender;

                // 2. Reference the GridViewRow containing this DropDownList
                GridViewRow row = (GridViewRow)ddl.NamingContainer;
                TextBox GrdTxtPrice = (TextBox)row.FindControl("GrdTxtPrice");
                TextBox GrdTxtQuantity = (TextBox)row.FindControl("GrdTxtQuantity");
                TextBox GrdTxtOnlineQty = (TextBox)row.FindControl("GrdTxtOnlineQty");
                TextBox GrdTxtTotalAmount = (TextBox)row.FindControl("GrdTxtTotalAmount");

                // 3. Extract the new selected value
                if (!String.IsNullOrEmpty(ddl.SelectedValue.Trim()))
                {
                    int selectedProductId = Convert.ToInt32(ddl.SelectedValue);

                    // Find a single row matching a specific ID condition
                    DataTable dtPriceMaster = (DataTable)ViewState["dtPriceMaster"];
                    DataRow specificRow = null;
                    if (dtPriceMaster != null)
                    {
                        specificRow = dtPriceMaster.AsEnumerable().FirstOrDefault(dtRow => dtRow.Field<int>("productid") == selectedProductId);
                    }

                    // 4. Access other data from the same row (e.g., cell text or other controls)
                    if (specificRow != null)
                    {
                        GrdTxtPrice.Text = specificRow[1].ToString();

                        if (Convert.ToString(specificRow[2]).ToLower() == "yes")
                        {
                            GrdTxtPrice.ReadOnly = false;
                            GrdTxtPrice.BackColor = Color.MistyRose;
                        }
                        else if (Convert.ToString(specificRow[2]).ToLower() == "no")
                        {
                            GrdTxtPrice.ReadOnly = true;
                            GrdTxtPrice.BackColor = Color.White;
                        }

                        if (String.IsNullOrEmpty(GrdTxtQuantity.Text))
                        {
                            GrdTxtQuantity.Text = "1";
                        }

                        if (String.IsNullOrEmpty(GrdTxtOnlineQty.Text))
                        {
                            GrdTxtOnlineQty.Text = "0";
                        }
                    }
                }
                else
                {
                    GrdTxtQuantity.Text = "";
                    GrdTxtOnlineQty.Text = "";
                    GrdTxtPrice.Text = "";
                    GrdTxtPrice.ReadOnly = true;
                    GrdTxtPrice.BackColor = Color.White;
                    GrdTxtTotalAmount.Text = "";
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
                    DropDownList GrdDdlExpenseCategory = (DropDownList)e.Row.FindControl("GrdDdlExpenseCategory");
                    GrdDdlExpenseCategory.DataSource = (DataTable)ViewState["dtExpenseMaster"];
                    GrdDdlExpenseCategory.DataTextField = "expense_name";
                    GrdDdlExpenseCategory.DataValueField = "expense_id";
                    GrdDdlExpenseCategory.DataBind();
                    GrdDdlExpenseCategory.Items.Insert(0, new ListItem("-- Select --", ""));

                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "expense_master_id")))
                    {
                        // Set the selected value based on the current row data
                        GrdDdlExpenseCategory.SelectedValue = DataBinder.Eval(e.Row.DataItem, "expense_master_id").ToString();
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
                    }

                    TextBox GrdTxtExpenseComments = (TextBox)e.Row.FindControl("GrdTxtExpenseComments");
                    if (!Convert.IsDBNull(DataBinder.Eval(e.Row.DataItem, "Comments")))
                    {
                        GrdTxtExpenseComments.Text = DataBinder.Eval(e.Row.DataItem, "Comments").ToString();
                    }
                }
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

                    DropDownList GrdDdlExpenseCategory = (DropDownList)GrdExpenses.Rows[i].FindControl("GrdDdlExpenseCategory");
                    if (GrdDdlExpenseCategory.SelectedValue != "")
                        dt.Rows[i]["expense_master_id"] = GrdDdlExpenseCategory.SelectedValue;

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

                    TextBox GrdTxtExpenseComments = (TextBox)GrdExpenses.Rows[i].FindControl("GrdTxtExpenseComments");
                    if (GrdTxtExpenseComments.Text != "")
                    {
                        dt.Rows[i]["Comments"] = GrdTxtExpenseComments.Text;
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

        private bool checkIfDeliveryRecordExists()
        {
            try
            {
                DataSet ds = new DataSet();
                ds = objDeliveryInformation.GetDeliveryDetails(TxtDeliveryDate.Text, DdlEmployeeId.SelectedValue.Trim());
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void DdlEmployeeId_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Check if Delivery Date and Employee ID have values
                if (string.IsNullOrWhiteSpace(TxtDeliveryDate.Text))
                {
                    // Show error message for Delivery Date
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select a Delivery Date.');", true);
                    return;
                }

                if (DdlEmployeeId.SelectedValue == "0" || string.IsNullOrWhiteSpace(DdlEmployeeId.SelectedValue))
                {
                    HdnFieldRoleId.Value = "";
                }
                else
                {
                    DataTable dtEmployee = (DataTable)ViewState["dtEmployees"];
                    if (dtEmployee != null)
                    {
                        DataView dvEmployees = dtEmployee.DefaultView;
                        dvEmployees.RowFilter = "emp_code = '" + DdlEmployeeId.SelectedValue.Trim() + "'";
                        if (dvEmployees.Count > 0)
                        {
                            HdnFieldRoleId.Value = dvEmployees[0]["role_id"].ToString();
                        }
                        else
                        {
                            HdnFieldRoleId.Value = "";
                        }
                    }
                    else
                    {
                        HdnFieldRoleId.Value = "";
                    }
                }

                ViewState["dtDeliveryInfo"] = null;
                ViewState["dtPaymentInfo"] = null;
                BindDeliveryGridView();
                ShowOrHideButtons();
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void TxtDeliveryDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // Check if Delivery Date and Employee ID have values
                if (string.IsNullOrWhiteSpace(TxtDeliveryDate.Text))
                {
                    // Show error message for Delivery Date
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select a Delivery Date.');", true);
                    return;
                }

                /*if (DdlEmployeeId.SelectedValue == "0" || string.IsNullOrWhiteSpace(DdlEmployeeId.SelectedValue))
                {
                    // Show error message for Employee ID
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select an Employee ID.');", true);
                    return;
                }*/

                ViewState["dtDeliveryInfo"] = null;
                ViewState["dtPaymentInfo"] = null;
                BindDeliveryGridView();
                ShowOrHideButtons();
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void BtnFreeze_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if Delivery Date and Employee ID have values
                if (string.IsNullOrWhiteSpace(TxtDeliveryDate.Text))
                {
                    // Show error message for Delivery Date
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select a Delivery Date.');", true);
                    return;
                }

                if (DdlEmployeeId.SelectedValue == "0" || string.IsNullOrWhiteSpace(DdlEmployeeId.SelectedValue))
                {
                    // Show error message for Employee ID
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Popup", "showMandatoryMessage('Please select an Employee ID.');", true);
                    return;
                }

                HFieldTransactionType.Value = "Freeze";
                ShowResult(objDeliveryInformation.FreezeTransaction(LblDeliveryId.Text.Trim()));
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}