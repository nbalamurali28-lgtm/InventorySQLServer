using InventoryManagement.IL;
using System;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagement
{
    public partial class DailyTransactionReport : Page
    {
        private readonly ClsDeliveryInformation objDeliveryInformation = new ClsDeliveryInformation();
        private decimal footerTotalQuantity;
        private decimal footerTotalAmount;
        private decimal footerPaymentTotal;
        private decimal footerExpenseTotal;
        private decimal onlinePaymentTotal;
        private decimal tot_onlinePaymentTotal;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TxtReportDate.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                LoadReport(DateTime.Today);
            }
        }

        protected void BtnView_Click(object sender, EventArgs e)
        {
            DateTime reportDate;
            if (!DateTime.TryParseExact(TxtReportDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out reportDate))
            {
                LblMessage.Text = "Please select a valid date.";
                return;
            }

            LblMessage.Text = string.Empty;
            LoadReport(reportDate);
        }

        private void LoadReport(DateTime reportDate)
        {
            LblPrintDate.Text = "As of: " + reportDate.ToString("dd-MMM-yyyy");
            DataSet reportData = objDeliveryInformation.GetDailyTransactionReport(reportDate);

            footerTotalQuantity = 0;
            footerTotalAmount = 0;
            footerPaymentTotal = SumColumn(reportData.Tables[1], "Total Amount");
            footerExpenseTotal = SumColumn(reportData.Tables[2], "Amount");
            onlinePaymentTotal = SumColumn(reportData.Tables[3], "Total Amount");
            tot_onlinePaymentTotal = SumPaymentModes(reportData.Tables[1], "UPI", "PAYTM", "CARD", "BANK_TRANSFER");
            decimal cashTotal = SumPaymentModes(reportData.Tables[1], "CASH");
            decimal otherPaymentTotal = SumPaymentModes(reportData.Tables[1], "CHEQUE");
            decimal creditTotal = SumPaymentModes(reportData.Tables[1], "CREDIT");

            GrdProducts.DataSource = reportData.Tables[0];
            GrdProducts.DataBind();

            GrdPayments.DataSource = reportData.Tables[1];
            GrdPayments.DataBind();

            GrdExpenses.DataSource = reportData.Tables[2];
            GrdExpenses.DataBind();

            GrdOnlinePayments.DataSource = reportData.Tables[3];
            GrdOnlinePayments.DataBind();

            GrdtotOnlinePayments.DataSource = reportData.Tables[4];
            GrdtotOnlinePayments.DataBind();
            LbltotOnlinePaymentTotal.Text = tot_onlinePaymentTotal.ToString("N2", CultureInfo.CurrentCulture);

            LblDeliveredTotal.Text = footerTotalAmount.ToString("N2", CultureInfo.CurrentCulture);
            LblExpenseTotal.Text = footerExpenseTotal.ToString("N2", CultureInfo.CurrentCulture);
            LblTotalOnlineAmount.Text = tot_onlinePaymentTotal.ToString("N2", CultureInfo.CurrentCulture);
            LblCashTotal.Text = cashTotal.ToString("N2", CultureInfo.CurrentCulture);
            LblOtherPaymentTotal.Text = otherPaymentTotal.ToString("N2", CultureInfo.CurrentCulture);
            LblCreditTotal.Text = creditTotal.ToString("N2", CultureInfo.CurrentCulture);

            decimal balance = cashTotal - (footerTotalAmount - (footerExpenseTotal + tot_onlinePaymentTotal + otherPaymentTotal + creditTotal));
            if (balance > 0)
            {
                LblBalanceDescription.Text = "Excess payment";
                LblFinalTotal.CssClass = "fw-bold text-primary";
            }
            else if (balance < 0)
            {
                LblBalanceDescription.Text = "Shortage amount";
                LblFinalTotal.CssClass = "fw-bold text-danger";
            }
            else
            {
                LblBalanceDescription.Text = "Amount";
                LblFinalTotal.CssClass = "fw-bold text-dark";
            }

            LblFinalTotal.Text = balance.ToString("N2", CultureInfo.CurrentCulture);
            PnlSummary.Visible = true;
        }

        private static decimal SumColumn(DataTable table, string columnName)
        {
            decimal total = 0;
            foreach (DataRow row in table.Rows)
            {
                if (row[columnName] != DBNull.Value)
                {
                    total += Convert.ToDecimal(row[columnName]);
                }
            }

            return total;
        }

        private static decimal SumPaymentModes(DataTable table, params string[] paymentModes)
        {
            decimal total = 0;
            foreach (DataRow row in table.Rows)
            {
                string paymentMode = Convert.ToString(row["PaymentMode"]);
                for (int i = 0; i < paymentModes.Length; i++)
                {
                    if (string.Equals(paymentMode, paymentModes[i], StringComparison.OrdinalIgnoreCase))
                    {
                        if (row["Total Amount"] != DBNull.Value)
                        {
                            total += Convert.ToDecimal(row["Total Amount"]);
                        }

                        break;
                    }
                }
            }

            return total;
        }

        protected void GrdProducts_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                foreach (TableCell cell in e.Row.Cells)
                {
                    cell.CssClass = "bg-primary text-white";
                }
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //decimal deliveredQuantity = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ActualDelivered"));
                //decimal deliveredQuantity = Math.Round(Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ActualDelivered")), 0);
                decimal deliveredQuantity = Math.Truncate(Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ActualDelivered")));
                decimal unitPrice = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Price"));
                footerTotalQuantity += deliveredQuantity;
                footerTotalAmount += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Total Amount"));
                string productName = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ProductName"));
                e.Row.Cells[0].Text = HttpUtility.HtmlEncode(productName) + " (" +
                    deliveredQuantity.ToString("N0", CultureInfo.CurrentCulture) + " x " +
                    unitPrice.ToString("N2", CultureInfo.CurrentCulture) + ")";
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.CssClass = "grid-total-row";
                //e.Row.Cells[0].Text = "Total (" + footerTotalQuantity.ToString("N2", CultureInfo.CurrentCulture) + ")";
                e.Row.Cells[0].Text = "Total ";
                e.Row.Cells[1].Text = footerTotalAmount.ToString("N2", CultureInfo.CurrentCulture);
            }
        }

        protected void GrdPayments_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.CssClass = "grid-total-row";
                e.Row.Cells[0].Text = "Total";
                e.Row.Cells[1].Text = footerPaymentTotal.ToString("N2", CultureInfo.CurrentCulture);
            }
        }

        protected void GrdExpenses_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.CssClass = "grid-total-row";
                e.Row.Cells[0].Text = "Total";
                e.Row.Cells[1].Text = footerExpenseTotal.ToString("N2", CultureInfo.CurrentCulture);
            }
        }

        protected void GrdOnlinePayments_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.CssClass = "grid-total-row";
                e.Row.Cells[0].Text = "Total";
                e.Row.Cells[1].Text = onlinePaymentTotal.ToString("N2", CultureInfo.CurrentCulture);
            }
        }
    }
}
