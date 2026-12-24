using InventoryManagement.IL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace InventoryManagement
{
    public partial class CreditSettlements : System.Web.UI.Page
    {
        public ClsDeliveryInformation objDeliveryInformation = new ClsDeliveryInformation();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TxtSettlementDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                TxtSettlementDate.Attributes["max"] = DateTime.Today.ToString("yyyy-MM-dd");
                BindEmployees();
                BindSettlementGrid(CreateSettlementRows("0"));
            }
        }

        private string GetDeliveryRemarks(DataRow payment)
        {
            return payment["Remarks"] == DBNull.Value ? string.Empty : Convert.ToString(payment["Remarks"]);
        }

        private DataTable CreateSettlementRows(string employeeId)
        {
            DataTable rows = new DataTable();
            rows.Columns.Add("CreditPaymentId", typeof(int));
            rows.Columns.Add("DeliveryId");
            rows.Columns.Add("DeliveryDate", typeof(DateTime));
            rows.Columns.Add("Remarks");
            rows.Columns.Add("PaymentId", typeof(int));
            rows.Columns.Add("CreditPaymentDate", typeof(DateTime));
            rows.Columns.Add("CreditAmount");
            rows.Columns.Add("AmountDue");
            rows.Columns.Add("AmountPaid");
            rows.Columns.Add("AmountPaidBaseline", typeof(decimal));
            rows.Columns.Add("SettlementDate");
            rows.Columns.Add("PaymentMode");
            rows.Columns.Add("Selected", typeof(bool));

            ViewState["HasOutstandingCreditPayments"] = false;
            ViewState["OutstandingCreditPayments"] = null;
            if (employeeId == "0")
            {
                return rows;
            }

            DataTable outstandingPayments = new ClsDeliveryInformation().GetOutstandingCreditPayments(employeeId);
            ViewState["OutstandingCreditPayments"] = outstandingPayments;
            ViewState["HasOutstandingCreditPayments"] = outstandingPayments.Rows.Count > 0;
            foreach (DataRow payment in outstandingPayments.Rows)
            {
                DataRow row = rows.NewRow();
                row["CreditPaymentId"] = Convert.ToInt32(payment["CreditPayment_Id"]);
                row["DeliveryId"] = Convert.ToString(payment["Delivery_ID"]);
                row["DeliveryDate"] = payment["DeliveryDate"];
                row["Remarks"] = GetDeliveryRemarks(payment);
                row["PaymentId"] = Convert.ToInt32(payment["Payment_ID"]);
                row["CreditPaymentDate"] = Convert.ToDateTime(payment["CreditPayment_Date"]);
                decimal amountReceived = Convert.ToDecimal(payment["Total_Amount_Settled"]);
                row["CreditAmount"] = Convert.ToDecimal(payment["Total_Amount"]);
                row["AmountDue"] = Convert.ToDecimal(payment["amount_due"]);
                row["AmountPaid"] = amountReceived > 0 ? amountReceived : decimal.Zero;
                row["AmountPaidBaseline"] = amountReceived;
                row["PaymentMode"] = Convert.ToString(payment["SettlementPaymentMode"]);
                row["SettlementDate"] = payment["Date_Settled"];
                rows.Rows.Add(row);
            }

            return rows;
        }

        protected void DdlEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindSettlementGrid(CreateSettlementRows(DdlEmployee.SelectedValue));
        }

        private void BindSettlementGrid(DataTable rows)
        {
            ViewState["dtCreditSettlementRows"] = rows;
            GrdCreditSettlements.DataSource = rows;
            GrdCreditSettlements.DataBind();
        }

        protected void GrdCreditSettlements_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                DataTable footerPayments = ViewState["OutstandingCreditPayments"] as DataTable;
                DataTable rows = ViewState["dtCreditSettlementRows"] as DataTable;
                bool hasAvailableBalance = false;
                if (footerPayments != null && rows != null)
                {
                    foreach (DataRow payment in footerPayments.Rows)
                    {
                        if (GetRemainingAmount(payment, rows, -1) > 0)
                        {
                            hasAvailableBalance = true;
                            break;
                        }
                    }
                }

                ((Button)e.Row.FindControl("BtnAddSettlementRow")).Enabled = hasAvailableBalance;
                return;
            }

            if (e.Row.RowType != DataControlRowType.DataRow)
            {
                return;
            }

            DropDownList deliveryId = (DropDownList)e.Row.FindControl("DdlDeliveryId");
            deliveryId.Items.Add(new ListItem("-- Select --", ""));
            DataTable outstandingPayments = ViewState["OutstandingCreditPayments"] as DataTable;
            if (outstandingPayments != null)
            {
                HashSet<string> deliveryIds = new HashSet<string>();
                DataTable rows = ViewState["dtCreditSettlementRows"] as DataTable;
                string selectedDeliveryOption = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DeliveryId"));
                foreach (DataRow payment in outstandingPayments.Rows)
                {
                    string id = Convert.ToString(payment["Delivery_ID"]);
                    if ((GetRemainingAmount(payment, rows, -1) > 0 || id == selectedDeliveryOption) && deliveryIds.Add(id))
                    {
                        deliveryId.Items.Add(new ListItem(id, id));
                    }
                }
            }

            string selectedDeliveryId = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DeliveryId"));
            if (!string.IsNullOrEmpty(selectedDeliveryId) && deliveryId.Items.FindByValue(selectedDeliveryId) != null)
            {
                deliveryId.SelectedValue = selectedDeliveryId;
            }

            DropDownList paymentMode = (DropDownList)e.Row.FindControl("DdlSettlementPaymentMode");
            paymentMode.Items.Add(new ListItem("-- Select --", ""));
            paymentMode.Items.Add(new ListItem("Cash", "CASH"));
            paymentMode.Items.Add(new ListItem("PAYTM", "PAYTM"));
            paymentMode.Items.Add(new ListItem("UPI", "UPI"));
            paymentMode.Items.Add(new ListItem("CHEQUE", "CHEQUE"));

            string selectedMode = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PaymentMode"));
            if (!string.IsNullOrEmpty(selectedMode) && paymentMode.Items.FindByValue(selectedMode) != null)
            {
                paymentMode.SelectedValue = selectedMode;
            }

            string Date_Settled = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SettlementDate"));
            
            TextBox TxtRowSettlementDate = (TextBox)e.Row.FindControl("TxtRowSettlementDate");
            if (Date_Settled!=null && !string.IsNullOrEmpty(Date_Settled))
            {
                TxtRowSettlementDate.Text = Convert.ToDateTime(Date_Settled).ToString("yyyy-MM-dd");
            }

        }

        private decimal GetRemainingAmount(DataRow payment, DataTable rows, int excludedRowIndex)
        {
            decimal remainingAmount = Convert.ToDecimal(payment["pair_amount_due"]);
            string deliveryId = Convert.ToString(payment["Delivery_ID"]);
            int paymentId = Convert.ToInt32(payment["Payment_ID"]);

            if (rows == null)
            {
                return remainingAmount;
            }

            for (int i = 0; i < rows.Rows.Count; i++)
            {
                if (i == excludedRowIndex || Convert.ToString(rows.Rows[i]["DeliveryId"]) != deliveryId ||
                    rows.Rows[i]["PaymentId"] == DBNull.Value || Convert.ToInt32(rows.Rows[i]["PaymentId"]) != paymentId)
                {
                    continue;
                }

                decimal amountPaid;
                decimal amountPaidBaseline = Convert.ToDecimal(rows.Rows[i]["AmountPaidBaseline"]);
                if (decimal.TryParse(Convert.ToString(rows.Rows[i]["AmountPaid"], CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out amountPaid) && amountPaid > amountPaidBaseline)
                {
                    remainingAmount -= amountPaid - amountPaidBaseline;
                }
            }

            return Math.Max(0, remainingAmount);
        }

        private DataRow FindOutstandingPayment(int creditPaymentId)
        {
            DataTable outstandingPayments = ViewState["OutstandingCreditPayments"] as DataTable;
            if (outstandingPayments == null)
            {
                return null;
            }

            foreach (DataRow payment in outstandingPayments.Rows)
            {
                if (Convert.ToInt32(payment["CreditPayment_Id"]) == creditPaymentId)
                {
                    return payment;
                }
            }

            return null;
        }

        private void RecalculateAmountDue(DataTable rows)
        {
            for (int i = 0; i < rows.Rows.Count; i++)
            {
                if (string.IsNullOrEmpty(Convert.ToString(rows.Rows[i]["DeliveryId"])) || rows.Rows[i]["CreditPaymentId"] == DBNull.Value)
                {
                    continue;
                }

                DataRow payment = FindOutstandingPayment(Convert.ToInt32(rows.Rows[i]["CreditPaymentId"]));
                if (payment == null)
                {
                    continue;
                }

                decimal remainingAmount = Convert.ToDecimal(payment["amount_due"]);
                string deliveryId = Convert.ToString(rows.Rows[i]["DeliveryId"]);
                int paymentId = Convert.ToInt32(rows.Rows[i]["PaymentId"]);
                for (int previousRowIndex = 0; previousRowIndex < i; previousRowIndex++)
                {
                    if (Convert.ToString(rows.Rows[previousRowIndex]["DeliveryId"]) != deliveryId ||
                        rows.Rows[previousRowIndex]["PaymentId"] == DBNull.Value ||
                        Convert.ToInt32(rows.Rows[previousRowIndex]["PaymentId"]) != paymentId)
                    {
                        continue;
                    }

                    decimal previousAmountPaid;
                    decimal previousBaseline = Convert.ToDecimal(rows.Rows[previousRowIndex]["AmountPaidBaseline"]);
                    int previousCreditPaymentId = Convert.ToInt32(rows.Rows[previousRowIndex]["CreditPaymentId"]);
                    if (decimal.TryParse(Convert.ToString(rows.Rows[previousRowIndex]["AmountPaid"], CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out previousAmountPaid))
                    {
                        decimal amountToSubtract = previousCreditPaymentId == Convert.ToInt32(rows.Rows[i]["CreditPaymentId"])
                            ? previousAmountPaid
                            : Math.Max(0, previousAmountPaid - previousBaseline);
                        remainingAmount -= amountToSubtract;
                    }
                }

                rows.Rows[i]["AmountDue"] = Math.Max(0, remainingAmount).ToString("0.00", CultureInfo.InvariantCulture);
            }
        }

        private DataTable CaptureSettlementRows()
        {
            DataTable rows = (DataTable)ViewState["dtCreditSettlementRows"];
            for (int i = 0; i < GrdCreditSettlements.Rows.Count; i++)
            {
                GridViewRow gridRow = GrdCreditSettlements.Rows[i];
                rows.Rows[i]["DeliveryId"] = ((DropDownList)gridRow.FindControl("DdlDeliveryId")).SelectedValue;
                rows.Rows[i]["AmountDue"] = ((TextBox)gridRow.FindControl("TxtAmountDue")).Text.Trim();
                rows.Rows[i]["AmountPaid"] = ((TextBox)gridRow.FindControl("TxtAmountPaid")).Text.Trim();
                rows.Rows[i]["SettlementDate"] = ((TextBox)gridRow.FindControl("TxtRowSettlementDate")).Text.Trim();
                rows.Rows[i]["PaymentMode"] = ((DropDownList)gridRow.FindControl("DdlSettlementPaymentMode")).SelectedValue;
                rows.Rows[i]["Selected"] = ((CheckBox)gridRow.FindControl("ChkSelectSettlement")).Checked;
            }

            return rows;
        }

        protected void TxtAmountPaid_TextChanged(object sender, EventArgs e)
        {
            DataTable rows = CaptureSettlementRows();
            RecalculateAmountDue(rows);
            BindSettlementGrid(rows);
        }

        protected void DdlDeliveryId_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList deliveryId = (DropDownList)sender;
            GridViewRow gridRow = (GridViewRow)deliveryId.NamingContainer;
            int rowIndex = gridRow.RowIndex;
            DataTable rows = CaptureSettlementRows();
            DataTable outstandingPayments = ViewState["OutstandingCreditPayments"] as DataTable;
            string selectedDeliveryId = deliveryId.SelectedValue;
            if (string.IsNullOrEmpty(selectedDeliveryId))
            {
                rows.Rows[rowIndex]["CreditPaymentId"] = DBNull.Value;
                rows.Rows[rowIndex]["DeliveryId"] = string.Empty;
                rows.Rows[rowIndex]["DeliveryDate"] = DBNull.Value;
                rows.Rows[rowIndex]["Remarks"] = string.Empty;
                rows.Rows[rowIndex]["PaymentId"] = DBNull.Value;
                rows.Rows[rowIndex]["CreditPaymentDate"] = DBNull.Value;
                rows.Rows[rowIndex]["CreditAmount"] = string.Empty;
                rows.Rows[rowIndex]["AmountDue"] = string.Empty;
                rows.Rows[rowIndex]["AmountPaid"] = string.Empty;
                rows.Rows[rowIndex]["AmountPaidBaseline"] = 0m;
                rows.Rows[rowIndex]["SettlementDate"] = TxtSettlementDate.Text;
                rows.Rows[rowIndex]["PaymentMode"] = string.Empty;
                RecalculateAmountDue(rows);
                BindSettlementGrid(rows);
                return;
            }

            int currentCreditPaymentId;
            int.TryParse(((HiddenField)gridRow.FindControl("HdnCreditPaymentId")).Value, out currentCreditPaymentId);

            DataRow selectedPayment = null;
            DataRow matchingPayment = null;
            if (outstandingPayments != null)
            {
                foreach (DataRow payment in outstandingPayments.Rows)
                {
                    if (Convert.ToString(payment["Delivery_ID"]) != selectedDeliveryId || GetRemainingAmount(payment, rows, rowIndex) <= 0)
                    {
                        continue;
                    }

                    if (matchingPayment == null)
                    {
                        matchingPayment = payment;
                    }

                    if (currentCreditPaymentId > 0 &&
                        Convert.ToInt32(payment["CreditPayment_Id"]) == currentCreditPaymentId)
                    {
                        selectedPayment = payment;
                        break;
                    }
                }

                if (selectedPayment == null)
                {
                    selectedPayment = matchingPayment;
                }
            }

            if (selectedPayment == null)
            {
                LblSettlementMessage.Text = "Select a delivery with an outstanding credit payment.";
                LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
                return;
            }

            rows.Rows[rowIndex]["CreditPaymentId"] = Convert.ToInt32(selectedPayment["CreditPayment_Id"]);
            rows.Rows[rowIndex]["DeliveryId"] = selectedDeliveryId;
            rows.Rows[rowIndex]["DeliveryDate"] = selectedPayment["DeliveryDate"];
            rows.Rows[rowIndex]["Remarks"] = GetDeliveryRemarks(selectedPayment);
            rows.Rows[rowIndex]["PaymentId"] = Convert.ToInt32(selectedPayment["Payment_ID"]);
            rows.Rows[rowIndex]["CreditPaymentDate"] = Convert.ToDateTime(selectedPayment["CreditPayment_Date"]);
            rows.Rows[rowIndex]["CreditAmount"] = Convert.ToDecimal(selectedPayment["Total_Amount"]).ToString("0.00", CultureInfo.InvariantCulture);
            rows.Rows[rowIndex]["AmountDue"] = Convert.ToDecimal(selectedPayment["amount_due"]).ToString("0.00", CultureInfo.InvariantCulture);
            decimal amountReceived = Convert.ToDecimal(selectedPayment["Total_Amount_Settled"]);
            rows.Rows[rowIndex]["AmountPaid"] = amountReceived > 0 ? amountReceived.ToString("0.00", CultureInfo.InvariantCulture) : string.Empty;
            rows.Rows[rowIndex]["AmountPaidBaseline"] = amountReceived;
            rows.Rows[rowIndex]["PaymentMode"] = Convert.ToString(selectedPayment["SettlementPaymentMode"]);
            rows.Rows[rowIndex]["SettlementDate"] = selectedPayment["Date_Settled"] == DBNull.Value
                ? string.Empty
                : Convert.ToDateTime(selectedPayment["Date_Settled"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            RecalculateAmountDue(rows);
            BindSettlementGrid(rows);
        }

        protected void BtnAddSettlementRow_Click(object sender, EventArgs e)
        {
            DataTable rows = CaptureSettlementRows();
            if (rows.Rows.Count == 0)
            {
                return;
            }

            DataRow newRow = rows.NewRow();
            newRow.ItemArray = (object[])rows.Rows[rows.Rows.Count - 1].ItemArray.Clone();
            DataRow lastCredit = newRow["CreditPaymentId"] == DBNull.Value
                ? null
                : FindOutstandingPayment(Convert.ToInt32(newRow["CreditPaymentId"]));
            if (lastCredit == null || GetRemainingAmount(lastCredit, rows, -1) <= 0)
            {
                DataTable outstandingPayments = ViewState["OutstandingCreditPayments"] as DataTable;
                foreach (DataRow payment in outstandingPayments.Rows)
                {
                    if (GetRemainingAmount(payment, rows, -1) > 0)
                    {
                        newRow["CreditPaymentId"] = Convert.ToInt32(payment["CreditPayment_Id"]);
                        newRow["DeliveryId"] = Convert.ToString(payment["Delivery_ID"]);
                        newRow["DeliveryDate"] = payment["DeliveryDate"];
                        newRow["Remarks"] = GetDeliveryRemarks(payment);
                        newRow["PaymentId"] = Convert.ToInt32(payment["Payment_ID"]);
                        newRow["CreditPaymentDate"] = Convert.ToDateTime(payment["CreditPayment_Date"]);
                        newRow["CreditAmount"] = Convert.ToDecimal(payment["Total_Amount"]).ToString("0.00", CultureInfo.InvariantCulture);
                        newRow["AmountDue"] = Convert.ToDecimal(payment["amount_due"]).ToString("0.00", CultureInfo.InvariantCulture);
                        break;
                    }
                }
            }

            newRow["AmountPaid"] = string.Empty;
            newRow["AmountPaidBaseline"] = 0m;
            newRow["SettlementDate"] = TxtSettlementDate.Text;
            newRow["PaymentMode"] = string.Empty;
            newRow["Selected"] = false;
            rows.Rows.Add(newRow);
            RecalculateAmountDue(rows);
            BindSettlementGrid(rows);
        }

        protected void BtnDeleteSettlementRow_Click(object sender, EventArgs e)
        {
            DataTable rows = CaptureSettlementRows();
            for (int i = rows.Rows.Count - 1; i >= 0; i--)
            {
                if (Convert.ToBoolean(rows.Rows[i]["Selected"]))
                {
                    rows.Rows.RemoveAt(i);
                }
            }

            RecalculateAmountDue(rows);
            BindSettlementGrid(rows);
        }

        //protected void BtnUpdateRow_Click(object sender, EventArgs e)
        //{
        //    LblSettlementMessage.Text = string.Empty;
        //    if (DdlEmployee.SelectedValue == "0")
        //    {
        //        LblSettlementMessage.Text = "Select an employee before updating settlements.";
        //        LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
        //        return;
        //    }

        //    DataTable rows = CaptureSettlementRows();
        //    Dictionary<string, CreditSettlementPayment> settlementsByCredit = new Dictionary<string, CreditSettlementPayment>();
        //    for (int i = 0; i < GrdCreditSettlements.Rows.Count; i++)
        //    {
        //        string amountPaidText = ((TextBox)GrdCreditSettlements.Rows[i].FindControl("TxtAmountPaid")).Text.Trim();
        //        if (string.IsNullOrEmpty(amountPaidText))
        //        {
        //            continue;
        //        }

        //        decimal amountPaid;
        //        if (!decimal.TryParse(amountPaidText, NumberStyles.Number, CultureInfo.InvariantCulture, out amountPaid) || amountPaid <= 0)
        //        {
        //            LblSettlementMessage.Text = "Enter a valid payment amount greater than zero.";
        //            LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
        //            return;
        //        }

        //        decimal amountPaidBaseline = Convert.ToDecimal(rows.Rows[i]["AmountPaidBaseline"]);
        //        if (amountPaid < amountPaidBaseline)
        //        {
        //            LblSettlementMessage.Text = "Amount paid cannot be less than the amount already settled.";
        //            LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
        //            return;
        //        }

        //        amountPaid -= amountPaidBaseline;
        //        if (amountPaid == 0)
        //        {
        //            continue;
        //        }

        //        if (string.IsNullOrEmpty(Convert.ToString(rows.Rows[i]["DeliveryId"])))
        //        {
        //            LblSettlementMessage.Text = "Select a delivery with an outstanding credit payment.";
        //            LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
        //            return;
        //        }

        //        HiddenField creditPaymentId = (HiddenField)GrdCreditSettlements.Rows[i].FindControl("HdnCreditPaymentId");
        //        int creditPaymentIdValue = Convert.ToInt32(creditPaymentId.Value);
        //        string creditKey = Convert.ToString(creditPaymentIdValue, CultureInfo.InvariantCulture);
        //        DataRow outstandingPayment = FindOutstandingPayment(creditPaymentIdValue);
        //        if (outstandingPayment == null)
        //        {
        //            LblSettlementMessage.Text = "The selected delivery no longer has an outstanding credit payment.";
        //            LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
        //            return;
        //        }

        //        string paymentMode = Convert.ToString(rows.Rows[i]["PaymentMode"]);
        //        if (string.IsNullOrEmpty(paymentMode))
        //        {
        //            LblSettlementMessage.Text = "Select a payment mode for each settlement amount.";
        //            LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
        //            return;
        //        }

        //        decimal amountDue = GetRemainingAmount(outstandingPayment, rows, i);
        //        if (amountPaid > amountDue)
        //        {
        //            LblSettlementMessage.Text = "The amount paid cannot be greater than the remaining amount due.";
        //            LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
        //            return;
        //        }

        //        DateTime settlementDate;
        //        if (!DateTime.TryParseExact(Convert.ToString(rows.Rows[i]["SettlementDate"]), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out settlementDate) || settlementDate.Date > DateTime.Today)
        //        {
        //            LblSettlementMessage.Text = "Enter a valid settlement date that is not in the future.";
        //            LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
        //            return;
        //        }

        //        string settlementKey = creditKey + "|" + paymentMode + "|" + settlementDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        //        CreditSettlementPayment settlement;
        //        if (settlementsByCredit.TryGetValue(settlementKey, out settlement))
        //        {
        //            settlement.AmountReceived += amountPaid;
        //        }
        //        else
        //        {
        //            settlementsByCredit.Add(settlementKey, new CreditSettlementPayment
        //            {
        //                CreditPaymentId = creditPaymentIdValue,
        //                DeliveryId = Convert.ToInt32(rows.Rows[i]["DeliveryId"]),
        //                PaymentId = Convert.ToInt32(rows.Rows[i]["PaymentId"]),
        //                CreditPaymentDate = Convert.ToDateTime(rows.Rows[i]["CreditPaymentDate"]),
        //                AmountReceived = amountPaid,
        //                PaymentMode = paymentMode,
        //                SettlementDate = settlementDate.Date
        //            });
        //        }
        //    }

        //    ArrayList settlements = new ArrayList();
        //    foreach (CreditSettlementPayment settlement in settlementsByCredit.Values)
        //    {
        //        settlements.Add(settlement);
        //    }

        //    if (settlements.Count == 0)
        //    {
        //        LblSettlementMessage.Text = "Enter an amount paid for at least one outstanding credit.";
        //        LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
        //        return;
        //    }

        //    int rowsAffected = new ClsDeliveryInformation().UpdateCreditPaymentsReceived(settlements);
        //    BindSettlementGrid(CreateSettlementRows(DdlEmployee.SelectedValue));
        //    LblSettlementMessage.Text = rowsAffected > 0 ? "Settlement amounts updated." : "No settlement amounts were updated.";
        //    LblSettlementMessage.CssClass = rowsAffected > 0 ? "d-block px-3 pt-3 text-success" : "d-block px-3 pt-3 text-danger";
        //}

        private void BindEmployees()
        {
            DataTable employees = new ClsEmployeeMaster().GetEmployeeMaster();
            DdlEmployee.Items.Clear();
            DdlEmployee.Items.Add(new ListItem("-- Select Employee --", "0"));

            foreach (DataRow employee in employees.Rows)
            {
                string employeeId = Convert.ToString(employee["emp_code"]);
                string employeeName = Convert.ToString(employee["emp_name"]);
                DdlEmployee.Items.Add(new ListItem(employeeId + " - " + employeeName, employeeId));
            }
        }

        protected void BtnSave_Click(object sender, EventArgs e)
        {

            LblSettlementMessage.Text = string.Empty;
            if (DdlEmployee.SelectedValue == "0")
            {
                LblSettlementMessage.Text = "Select an employee before updating settlements.";
                LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
                return;
            }

            DataTable rows = CaptureSettlementRows();
            Dictionary<string, CreditSettlementPayment> settlementsByCredit = new Dictionary<string, CreditSettlementPayment>();
            for (int i = 0; i < GrdCreditSettlements.Rows.Count; i++)
            {
                CheckBox ChkSelectSettlement = (CheckBox)GrdCreditSettlements.Rows[i].FindControl("ChkSelectSettlement");
                if (ChkSelectSettlement.Checked == true)
                {
                    string amountPaidText = ((TextBox)GrdCreditSettlements.Rows[i].FindControl("TxtAmountPaid")).Text.Trim();
                    if (string.IsNullOrEmpty(amountPaidText))
                    {
                        continue;
                    }

                    decimal amountPaid;
                    if (!decimal.TryParse(amountPaidText, NumberStyles.Number, CultureInfo.InvariantCulture, out amountPaid) || amountPaid <= 0)
                    {
                        LblSettlementMessage.Text = "Enter a valid payment amount greater than zero.";
                        LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
                        return;
                    }

                    decimal amountPaidBaseline = Convert.ToDecimal(rows.Rows[i]["AmountPaidBaseline"]);
                    if (amountPaid < amountPaidBaseline)
                    {
                        LblSettlementMessage.Text = "Amount paid cannot be less than the amount already settled.";
                        LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
                        return;
                    }

                    amountPaid -= amountPaidBaseline;
                    if (amountPaid == 0)
                    {
                        continue;
                    }

                    if (string.IsNullOrEmpty(Convert.ToString(rows.Rows[i]["DeliveryId"])))
                    {
                        LblSettlementMessage.Text = "Select a delivery with an outstanding credit payment.";
                        LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
                        return;
                    }

                    HiddenField creditPaymentId = (HiddenField)GrdCreditSettlements.Rows[i].FindControl("HdnCreditPaymentId");
                    int creditPaymentIdValue = Convert.ToInt32(creditPaymentId.Value);
                    string creditKey = Convert.ToString(creditPaymentIdValue, CultureInfo.InvariantCulture);
                    DataRow outstandingPayment = FindOutstandingPayment(creditPaymentIdValue);
                    if (outstandingPayment == null)
                    {
                        LblSettlementMessage.Text = "The selected delivery no longer has an outstanding credit payment.";
                        LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
                        return;
                    }

                    string paymentMode = Convert.ToString(rows.Rows[i]["PaymentMode"]);
                    if (string.IsNullOrEmpty(paymentMode))
                    {
                        LblSettlementMessage.Text = "Select a payment mode for each settlement amount.";
                        LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
                        return;
                    }

                    decimal amountDue = GetRemainingAmount(outstandingPayment, rows, i);
                    if (amountPaid > amountDue)
                    {
                        LblSettlementMessage.Text = "The amount paid cannot be greater than the remaining amount due.";
                        LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
                        return;
                    }

                    DateTime settlementDate;
                    if (!DateTime.TryParseExact(Convert.ToString(rows.Rows[i]["SettlementDate"]), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out settlementDate) || settlementDate.Date > DateTime.Today)
                    {
                        LblSettlementMessage.Text = "Enter a valid settlement date that is not in the future.";
                        LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
                        return;
                    }

                    string settlementKey = creditKey + "|" + paymentMode + "|" + settlementDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    CreditSettlementPayment settlement;
                    if (settlementsByCredit.TryGetValue(settlementKey, out settlement))
                    {
                        settlement.AmountReceived += amountPaid;
                    }
                    else
                    {
                        settlementsByCredit.Add(settlementKey, new CreditSettlementPayment
                        {
                            CreditPaymentId = creditPaymentIdValue,
                            DeliveryId = Convert.ToInt32(rows.Rows[i]["DeliveryId"]),
                            PaymentId = Convert.ToInt32(rows.Rows[i]["PaymentId"]),
                            CreditPaymentDate = Convert.ToDateTime(rows.Rows[i]["CreditPaymentDate"]),
                            AmountReceived = amountPaid,
                            PaymentMode = paymentMode,
                            SettlementDate = settlementDate.Date
                        });
                    }
                }
            }

            ArrayList settlements = new ArrayList();
            foreach (CreditSettlementPayment settlement in settlementsByCredit.Values)
            {
                settlements.Add(settlement);
            }

            if (settlements.Count == 0)
            {
                LblSettlementMessage.Text = "Enter an amount paid for at least one outstanding credit.";
                LblSettlementMessage.CssClass = "d-block px-3 pt-3 text-danger";
                return;
            }

            int rowsAffected = new ClsDeliveryInformation().UpdateCreditPaymentsReceived(settlements);
            BindSettlementGrid(CreateSettlementRows(DdlEmployee.SelectedValue));
            LblSettlementMessage.Text = rowsAffected > 0 ? "Settlement amounts updated." : "No settlement amounts were updated.";
            LblSettlementMessage.CssClass = rowsAffected > 0 ? "d-block px-3 pt-3 text-success" : "d-block px-3 pt-3 text-danger";
        }

        //}

        protected void BtnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CreditSettlements.aspx", true);
        }
    }
}