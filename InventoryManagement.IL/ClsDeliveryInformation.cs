using System.Data.SqlClient;
using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace InventoryManagement.IL
{
    public class ClsDeliveryInformation
    {
        public ClsUtility objUtilitiy = new ClsUtility();
        StringBuilder sqlQueryBuilder;
        SqlCommand objMySqlCommand;

        public DataSet GetMasters()
        {
            DataSet ds;
            try
            {
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("EXEC DEL_INF_GET_MASTERS;");

                objMySqlCommand = new SqlCommand(sqlQueryBuilder.ToString());

                ds = objUtilitiy.GetDataSet(objMySqlCommand);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }

        public DataSet GetMastersDelivery()
        {
            DataSet ds;
            try
            {
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("EXEC DEL_INF_GET_MASTERS_DELIVERY;");

                objMySqlCommand = new SqlCommand(sqlQueryBuilder.ToString());

                ds = objUtilitiy.GetDataSet(objMySqlCommand);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }

        public DataSet GetDeliveryDetails(string DeliveryDate, string EmployeeId)
        {
            DataSet ds;
            try
            {
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("EXEC DEL_INF_GET_DELIVERY_INFORMATION @DeliveryDate, @EmployeeId;");

                objMySqlCommand = new SqlCommand(sqlQueryBuilder.ToString());
                objMySqlCommand.Parameters.AddWithValue("@DeliveryDate", DeliveryDate);
                objMySqlCommand.Parameters.AddWithValue("@EmployeeId", EmployeeId);

                ds = objUtilitiy.GetDataSet(objMySqlCommand);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }

        public DataTable GetOutstandingCreditPayments(string employeeId)
        {
            try
            {
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("SELECT CP.CreditPayment_Id, CP.Delivery_ID, CP.Payment_ID, CP.CreditPayment_Date, ");
                sqlQueryBuilder.Append("DI.DeliveryDate, DI.Remarks, ");
                sqlQueryBuilder.Append("(SELECT MAX(ISNULL(CP2.Amount, 0)) FROM CreditPayment AS CP2 ");
                sqlQueryBuilder.Append("WHERE CP2.Delivery_ID = CP.Delivery_ID AND CP2.Payment_ID = CP.Payment_ID) AS Total_Amount, ");
                sqlQueryBuilder.Append("ISNULL(CP.Amount_Received, 0) AS Total_Amount_Settled, ");
                sqlQueryBuilder.Append("CP.SettlementPaymentMode, CP.Date_Settled, ");
                sqlQueryBuilder.Append("(SELECT MAX(ISNULL(CP2.Amount, 0)) FROM CreditPayment AS CP2 ");
                sqlQueryBuilder.Append("WHERE CP2.Delivery_ID = CP.Delivery_ID AND CP2.Payment_ID = CP.Payment_ID) - ");
                sqlQueryBuilder.Append("ISNULL((SELECT SUM(ISNULL(CP2.Amount_Received, 0)) FROM CreditPayment AS CP2 ");
                sqlQueryBuilder.Append("WHERE CP2.Delivery_ID = CP.Delivery_ID AND CP2.Payment_ID = CP.Payment_ID ");
                sqlQueryBuilder.Append("AND CP2.CreditPayment_Id < CP.CreditPayment_Id), 0) AS amount_due, ");
                sqlQueryBuilder.Append("(SELECT MAX(ISNULL(CP2.Amount, 0)) - SUM(ISNULL(CP2.Amount_Received, 0)) ");
                sqlQueryBuilder.Append("FROM CreditPayment AS CP2 WHERE CP2.Delivery_ID = CP.Delivery_ID AND CP2.Payment_ID = CP.Payment_ID) AS pair_amount_due ");
                sqlQueryBuilder.Append("FROM CreditPayment AS CP ");
                sqlQueryBuilder.Append("INNER JOIN delivery_inf AS DI ON DI.Delivery_ID = CP.Delivery_ID ");
                sqlQueryBuilder.Append("WHERE DI.EmployeeID = @EmployeeId ");
                sqlQueryBuilder.Append("AND EXISTS (SELECT 1 FROM CreditPayment AS CP2 ");
                sqlQueryBuilder.Append("WHERE CP2.Delivery_ID = CP.Delivery_ID AND CP2.Payment_ID = CP.Payment_ID ");
                sqlQueryBuilder.Append("GROUP BY CP2.Delivery_ID, CP2.Payment_ID ");
                sqlQueryBuilder.Append("HAVING MAX(ISNULL(CP2.Amount, 0)) <> SUM(ISNULL(CP2.Amount_Received, 0))) ");
                sqlQueryBuilder.Append("ORDER BY CP.CreditPayment_Id;");

                objMySqlCommand = new SqlCommand(sqlQueryBuilder.ToString());
                objMySqlCommand.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = Convert.ToInt32(employeeId);
                return objUtilitiy.GetDataTable(objMySqlCommand);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public int UpdateCreditPaymentsReceived(ArrayList settlements)
        {
            if (settlements == null || settlements.Count == 0)
            {
                return 0;
            }

            int rowsAffected = 0;
            try
            {
                objUtilitiy.BeginTransaction();
                foreach (CreditSettlementPayment settlement in settlements)
                {
                    sqlQueryBuilder = new StringBuilder();
                    sqlQueryBuilder.Append("INSERT INTO CreditPayment ");
                    sqlQueryBuilder.Append("(CreditPayment_Date, Delivery_ID, Payment_ID, Amount, Amount_Received, ");
                    sqlQueryBuilder.Append("SettlementPaymentMode, Amount_Settled, Date_Settled) ");
                    sqlQueryBuilder.Append("SELECT @CreditPaymentDate, @DeliveryId, @PaymentId, 0, @AmountReceived, ");
                    sqlQueryBuilder.Append("@SettlementPaymentMode, ");
                    sqlQueryBuilder.Append("CASE WHEN (SELECT SUM(ISNULL(CP.Amount_Received, 0)) FROM CreditPayment AS CP ");
                    sqlQueryBuilder.Append("WHERE CP.Delivery_ID = @DeliveryId AND CP.Payment_ID = @PaymentId) + @AmountReceived >= ");
                    sqlQueryBuilder.Append("(SELECT MAX(ISNULL(CP.Amount, 0)) FROM CreditPayment AS CP ");
                    sqlQueryBuilder.Append("WHERE CP.Delivery_ID = @DeliveryId AND CP.Payment_ID = @PaymentId) THEN 'Y' ELSE 'N' END, ");
                    sqlQueryBuilder.Append("@SettlementDate ");
                    sqlQueryBuilder.Append("WHERE @AmountReceived <= (SELECT MAX(ISNULL(CP.Amount, 0)) - SUM(ISNULL(CP.Amount_Received, 0)) ");
                    sqlQueryBuilder.Append("FROM CreditPayment AS CP WHERE CP.Delivery_ID = @DeliveryId AND CP.Payment_ID = @PaymentId);");

                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.Add("@CreditPaymentDate", SqlDbType.Date).Value = settlement.CreditPaymentDate.Date;
                    objUtilitiy.sqlCommand.Parameters.Add("@DeliveryId", SqlDbType.Int).Value = settlement.DeliveryId;
                    objUtilitiy.sqlCommand.Parameters.Add("@PaymentId", SqlDbType.Int).Value = settlement.PaymentId;
                    objUtilitiy.sqlCommand.Parameters.Add("@AmountReceived", SqlDbType.Decimal).Value = settlement.AmountReceived;
                    objUtilitiy.sqlCommand.Parameters.Add("@SettlementPaymentMode", SqlDbType.VarChar, 30).Value = settlement.PaymentMode;
                    objUtilitiy.sqlCommand.Parameters.Add("@SettlementDate", SqlDbType.DateTime2).Value = settlement.SettlementDate;

                    int insertedRows = objUtilitiy.ExecuteNonQueryTransaction();
                    if (insertedRows != 1)
                    {
                        throw new InvalidOperationException("The credit balance changed or no longer has the entered amount outstanding.");
                    }

                    sqlQueryBuilder = new StringBuilder();
                    sqlQueryBuilder.Append("UPDATE CreditPayment SET Amount_Settled = CASE WHEN ");
                    sqlQueryBuilder.Append("(SELECT SUM(ISNULL(CP.Amount_Received, 0)) FROM CreditPayment AS CP ");
                    sqlQueryBuilder.Append("WHERE CP.Delivery_ID = CreditPayment.Delivery_ID AND CP.Payment_ID = CreditPayment.Payment_ID) >= ");
                    sqlQueryBuilder.Append("(SELECT MAX(ISNULL(CP.Amount, 0)) FROM CreditPayment AS CP ");
                    sqlQueryBuilder.Append("WHERE CP.Delivery_ID = CreditPayment.Delivery_ID AND CP.Payment_ID = CreditPayment.Payment_ID) ");
                    sqlQueryBuilder.Append("THEN 'Y' ELSE 'N' END WHERE Delivery_ID = @DeliveryId AND Payment_ID = @PaymentId;");
                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.Add("@DeliveryId", SqlDbType.Int).Value = settlement.DeliveryId;
                    objUtilitiy.sqlCommand.Parameters.Add("@PaymentId", SqlDbType.Int).Value = settlement.PaymentId;
                    objUtilitiy.ExecuteNonQueryTransaction();

                    sqlQueryBuilder = new StringBuilder();
                    sqlQueryBuilder.Append("UPDATE delivery_item_payment SET Amount_Settled = CASE WHEN ");
                    sqlQueryBuilder.Append("(SELECT SUM(ISNULL(CP.Amount_Received, 0)) FROM CreditPayment AS CP ");
                    sqlQueryBuilder.Append("WHERE CP.Delivery_ID = delivery_item_payment.Delivery_ID ");
                    sqlQueryBuilder.Append("AND CP.Payment_ID = delivery_item_payment.Payment_ID) >= ");
                    sqlQueryBuilder.Append("(SELECT MAX(ISNULL(CP.Amount, 0)) FROM CreditPayment AS CP ");
                    sqlQueryBuilder.Append("WHERE CP.Delivery_ID = delivery_item_payment.Delivery_ID ");
                    sqlQueryBuilder.Append("AND CP.Payment_ID = delivery_item_payment.Payment_ID) ");
                    sqlQueryBuilder.Append("THEN 'Y' ELSE 'N' END ");
                    sqlQueryBuilder.Append("WHERE Delivery_ID = @DeliveryId AND Payment_ID = @PaymentId;");
                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.Add("@DeliveryId", SqlDbType.Int).Value = settlement.DeliveryId;
                    objUtilitiy.sqlCommand.Parameters.Add("@PaymentId", SqlDbType.Int).Value = settlement.PaymentId;
                    objUtilitiy.ExecuteNonQueryTransaction();

                    string receiptRemark = "Amount Received: " + settlement.AmountReceived.ToString("0.00", CultureInfo.InvariantCulture) +
                        " dated " + settlement.SettlementDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    sqlQueryBuilder = new StringBuilder();
                    sqlQueryBuilder.Append("UPDATE delivery_inf SET Remarks = CASE ");
                    sqlQueryBuilder.Append("WHEN NULLIF(LTRIM(RTRIM(Remarks)), '') IS NULL THEN @ReceiptRemark ");
                    sqlQueryBuilder.Append("ELSE Remarks + CHAR(13) + CHAR(10) + @ReceiptRemark END ");
                    sqlQueryBuilder.Append("WHERE Delivery_ID = @DeliveryId;");
                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.Add("@ReceiptRemark", SqlDbType.VarChar, 1000).Value = receiptRemark;
                    objUtilitiy.sqlCommand.Parameters.Add("@DeliveryId", SqlDbType.Int).Value = settlement.DeliveryId;
                    int updatedDeliveryRows = objUtilitiy.ExecuteNonQueryTransaction();
                    if (updatedDeliveryRows != 1)
                    {
                        throw new InvalidOperationException("The delivery remarks could not be updated for the saved credit payment.");
                    }

                    rowsAffected += insertedRows;
                }

                objUtilitiy.CommitTransaction();
            }
            catch (Exception)
            {
                objUtilitiy.RollbackTransaction();
                throw;
            }

            return rowsAffected;
        }

        public DataTable GetDeliveryInfoPaymentsReport(string FromDate, string ToDate)
        {
            DataTable dt;
            try
            {
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("EXEC DEL_INF_DELIVERY_INFO_PAYMENTS_REPORT @FromDate, @ToDate;");

                objMySqlCommand = new SqlCommand(sqlQueryBuilder.ToString());
                objMySqlCommand.Parameters.AddWithValue("@FromDate", FromDate);
                objMySqlCommand.Parameters.AddWithValue("@ToDate", ToDate);

                dt = objUtilitiy.GetDataTable(objMySqlCommand);
            }
            catch (Exception)
            {
                throw;
            }

            return dt;
        }

        public DataTable GetDeliveryInfoProductsReport(string FromDate, string ToDate)
        {
            DataTable dt;
            try
            {
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("EXEC DEL_INF_DELIVERY_INFO_PRODUCTS_REPORT @FromDate, @ToDate;");

                objMySqlCommand = new SqlCommand(sqlQueryBuilder.ToString());
                objMySqlCommand.Parameters.AddWithValue("@FromDate", FromDate);
                objMySqlCommand.Parameters.AddWithValue("@ToDate", ToDate);

                dt = objUtilitiy.GetDataTable(objMySqlCommand);
            }
            catch (Exception)
            {
                throw;
            }

            return dt;
        }

        public DataSet GetDailyTransactionReport(DateTime reportDate)
        {
            sqlQueryBuilder = new StringBuilder();
            sqlQueryBuilder.Append("SELECT P.ProductName, SUM(ISNULL(DID.ActualDelivered, 0)) AS ActualDelivered, ");
            sqlQueryBuilder.Append("ISNULL(DID.Price, 0) AS Price, ");
            sqlQueryBuilder.Append("CAST(SUM(ISNULL(DID.ActualDelivered, 0) * ISNULL(DID.Price, 0)) AS decimal(15, 2)) AS [Total Amount] ");
            sqlQueryBuilder.Append("FROM delivery_inf AS DI ");
            sqlQueryBuilder.Append("INNER JOIN delivery_item_details AS DID ON DID.Delivery_ID = DI.Delivery_ID ");
            sqlQueryBuilder.Append("INNER JOIN product AS P ON P.ProductID = DID.ProductID ");
            sqlQueryBuilder.Append("WHERE DI.DeliveryDate >= @ReportDate AND DI.DeliveryDate < DATEADD(day, 1, @ReportDate) ");
            sqlQueryBuilder.Append("GROUP BY P.ProductID, P.ProductName, DID.Price ORDER BY P.ProductName, DID.Price;");

            sqlQueryBuilder.Append("SELECT PAY.PaymentMode, SUM(PAY.Amount) AS [Total Amount] ");
            sqlQueryBuilder.Append("FROM delivery_item_payment AS PAY ");
            sqlQueryBuilder.Append("INNER JOIN delivery_inf AS DI ON DI.Delivery_ID = PAY.Delivery_ID ");
            sqlQueryBuilder.Append("WHERE DI.DeliveryDate >= @ReportDate AND DI.DeliveryDate < DATEADD(day, 1, @ReportDate) ");
            sqlQueryBuilder.Append("GROUP BY PAY.PaymentMode ORDER BY PAY.PaymentMode;");

            sqlQueryBuilder.Append("SELECT CASE WHEN NULLIF(LTRIM(RTRIM(EMP.emp_name)), '') IS NULL ");
            sqlQueryBuilder.Append("THEN EM.expense_name ELSE EMP.emp_name + ' / ' + EM.expense_name END AS [Expense], ");
            sqlQueryBuilder.Append("ET.amount AS [Amount] ");
            sqlQueryBuilder.Append("FROM expense_transaction AS ET ");
            sqlQueryBuilder.Append("LEFT JOIN expense_master AS EM ON EM.expense_id = ET.expense_master_id ");
            sqlQueryBuilder.Append("LEFT JOIN delivery_inf AS DI ON DI.Delivery_ID = ET.Delivery_ID ");
            sqlQueryBuilder.Append("LEFT JOIN employee_master AS EMP ON EMP.emp_code = DI.EmployeeID ");
            sqlQueryBuilder.Append("WHERE ET.expense_date = @ReportDate ORDER BY EMP.emp_name, EM.expense_name, ET.expense_id;");

            sqlQueryBuilder.Append("SELECT EMP.emp_name AS [Employee Name], SUM(PAY.Amount) AS [Total Amount] ");
            sqlQueryBuilder.Append("FROM delivery_item_payment AS PAY ");
            sqlQueryBuilder.Append("INNER JOIN delivery_inf AS DI ON DI.Delivery_ID = PAY.Delivery_ID ");
            sqlQueryBuilder.Append("INNER JOIN employee_master AS EMP ON EMP.emp_code = PAY.EmployeeID ");
            sqlQueryBuilder.Append("WHERE DI.DeliveryDate >= @ReportDate AND DI.DeliveryDate < DATEADD(day, 1, @ReportDate) ");
            sqlQueryBuilder.Append("AND PAY.PaymentMode ='BANK_TRANSFER'");
            sqlQueryBuilder.Append("GROUP BY EMP.emp_code, EMP.emp_name HAVING SUM(PAY.Amount) <> 0 ORDER BY EMP.emp_name;");

            sqlQueryBuilder.Append("SELECT EMP.emp_name AS [Employee Name], SUM(PAY.Amount) AS [Total onlineAmount] ");
            sqlQueryBuilder.Append("FROM delivery_item_payment AS PAY ");
            sqlQueryBuilder.Append("INNER JOIN delivery_inf AS DI ON DI.Delivery_ID = PAY.Delivery_ID ");
            sqlQueryBuilder.Append("INNER JOIN employee_master AS EMP ON EMP.emp_code = PAY.EmployeeID ");
            sqlQueryBuilder.Append("WHERE DI.DeliveryDate >= @ReportDate AND DI.DeliveryDate < DATEADD(day, 1, @ReportDate) ");
            sqlQueryBuilder.Append("AND PAY.PaymentMode in ('UPI','PAYTM','CARD','BANK_TRANSFER')");
            sqlQueryBuilder.Append("GROUP BY EMP.emp_code, EMP.emp_name HAVING SUM(PAY.Amount) <> 0 ORDER BY EMP.emp_name;");

            objMySqlCommand = new SqlCommand(sqlQueryBuilder.ToString());
            objMySqlCommand.Parameters.Add("@ReportDate", SqlDbType.Date).Value = reportDate.Date;
            return objUtilitiy.GetDataSet(objMySqlCommand);
        }

        public int InsertTransaction(ArrayList arrListDeliveryInfo, ArrayList arrListDeliveryDetail, ArrayList arrListPaymentDetail, ArrayList arrListExpenseDetail)
        {
            int rowsAffected = 0;

            try
            {
                int Delivery_ID = 0;

                objUtilitiy.BeginTransaction();

                for (int i = 0; i < arrListDeliveryInfo.Count; i++)
                {
                    DeliveryMaster objDeliveryMaster = (DeliveryMaster)arrListDeliveryInfo[i];

                    // Master Table Query
                    sqlQueryBuilder = new StringBuilder();
                    sqlQueryBuilder.Append("INSERT INTO delivery_inf (DeliveryDate, EmployeeID, Total_Amount, ");
                    sqlQueryBuilder.Append("Total_Quantity, Remarks, CreatedBy, created_at) OUTPUT INSERTED.Delivery_ID VALUES (@DeliveryDate, ");
                    sqlQueryBuilder.Append("@EmployeeID, @Total_Amount, @Total_Quantity, @Remarks, @CreatedBy, @created_at);");

                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@DeliveryDate", objDeliveryMaster.DeliveryDate);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@EmployeeID", objDeliveryMaster.EmployeeID);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Total_Amount", objDeliveryMaster.TotalAmount);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Total_Quantity", objDeliveryMaster.TotalQuantity);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Remarks", objDeliveryMaster.Remarks);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@CreatedBy", objDeliveryMaster.CreatedBy);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_at", objDeliveryMaster.created_at);
                    Delivery_ID = Convert.ToInt32(objUtilitiy.ExecuteScalarTransaction());
                    rowsAffected++;
                }

                // Detail Table Query
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("INSERT INTO delivery_item_details (Delivery_ID, DeliveryDate, EmployeeID, ");
                sqlQueryBuilder.Append("ProductID, ActualDelivered, OnlineQuantity, Price, Remarks, created_at) VALUES (@Delivery_ID, ");
                sqlQueryBuilder.Append("@DeliveryDate, @EmployeeID, @ProductID, @ActualDelivered, @OnlineQuantity, @Price, @Remarks, @created_at);");

                for (int i = 0; i < arrListDeliveryDetail.Count; i++)
                {
                    DeliveryDetails objDeliveryDetails = (DeliveryDetails)arrListDeliveryDetail[i];

                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Delivery_ID", Delivery_ID);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@DeliveryDate", objDeliveryDetails.DeliveryDate);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@EmployeeID", objDeliveryDetails.EmployeeID);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@ProductID", objDeliveryDetails.ProductId);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@ActualDelivered", objDeliveryDetails.Quantity);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@OnlineQuantity", objDeliveryDetails.OnlineQuantity);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Price", objDeliveryDetails.Price);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Remarks", objDeliveryDetails.Remarks);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_at", objDeliveryDetails.created_at);
                    rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();
                }

                for (int i = 0; i < arrListPaymentDetail.Count; i++)
                {
                    PaymentDetails objPaymentDetails = (PaymentDetails)arrListPaymentDetail[i];
                    rowsAffected += InsertPaymentDetails(objPaymentDetails, Delivery_ID);
                }

                // Expense Table Query
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("INSERT INTO expense_transaction (expense_master_id, expense_date, amount, ");
                sqlQueryBuilder.Append("description, payment_method, created_by, created_dt, Delivery_ID, Comments) VALUES (@expense_master_id, ");
                sqlQueryBuilder.Append("@expense_date, @amount, @description, @payment_method, @created_by, @created_dt, @Delivery_ID, @Comments);");

                for (int i = 0; i < arrListExpenseDetail.Count; i++)
                {
                    ExpenseDetails objExpenseDetails = (ExpenseDetails)arrListExpenseDetail[i];

                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@expense_master_id", objExpenseDetails.expense_master_id);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@expense_date", objExpenseDetails.expense_date);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@amount", objExpenseDetails.amount);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@description", objExpenseDetails.description);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@payment_method", objExpenseDetails.payment_method);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_by", objExpenseDetails.created_by);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_dt", objExpenseDetails.created_dt);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Delivery_ID", Delivery_ID);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Comments", objExpenseDetails.Comments);
                    rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();
                }

                objUtilitiy.CommitTransaction();
            }
            catch (Exception)
            {
                objUtilitiy.RollbackTransaction();
                rowsAffected = 0;
            }

            return rowsAffected;
        }

        public int UpdateTransaction(ArrayList arrListDeliveryInfo, ArrayList arrListDeliveryDetail, ArrayList arrListPaymentDetail, ArrayList arrListExpenseDetail)
        {
            int rowsAffected = 0;

            try
            {
                string Delivery_ID = "";

                objUtilitiy.BeginTransaction();

                for (int i = 0; i < arrListDeliveryInfo.Count; i++)
                {
                    DeliveryMaster objDeliveryMaster = (DeliveryMaster)arrListDeliveryInfo[i];
                    Delivery_ID = objDeliveryMaster.DeliveryId;

                    // Master Table Query
                    sqlQueryBuilder = new StringBuilder();
                    sqlQueryBuilder.Append("UPDATE delivery_inf SET DeliveryDate = @DeliveryDate, EmployeeID = @EmployeeID, Total_Amount = @Total_Amount, ");
                    sqlQueryBuilder.Append("Total_Quantity = @Total_Quantity, Remarks = @Remarks, CreatedBy = @CreatedBy, created_at = @created_at ");
                    sqlQueryBuilder.Append("WHERE Delivery_ID = @Delivery_ID;");

                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Delivery_ID", Delivery_ID);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@DeliveryDate", objDeliveryMaster.DeliveryDate);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@EmployeeID", objDeliveryMaster.EmployeeID);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Total_Amount", objDeliveryMaster.TotalAmount);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Total_Quantity", objDeliveryMaster.TotalQuantity);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Remarks", objDeliveryMaster.Remarks);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@CreatedBy", objDeliveryMaster.CreatedBy);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_at", objDeliveryMaster.created_at);
                    rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();
                }

                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("DELETE FROM delivery_item_details WHERE Delivery_ID = @Delivery_ID;");
                objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                objUtilitiy.sqlCommand.Parameters.AddWithValue("@Delivery_ID", Delivery_ID);
                rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();

                // Detail Table Query
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("INSERT INTO delivery_item_details (Delivery_ID, DeliveryDate, EmployeeID, ");
                sqlQueryBuilder.Append("ProductID, ActualDelivered, OnlineQuantity, Price, Remarks, created_at) VALUES (@Delivery_ID, ");
                sqlQueryBuilder.Append("@DeliveryDate, @EmployeeID, @ProductID, @ActualDelivered, @OnlineQuantity, @Price, @Remarks, @created_at);");

                for (int i = 0; i < arrListDeliveryDetail.Count; i++)
                {
                    DeliveryDetails objDeliveryDetails = (DeliveryDetails)arrListDeliveryDetail[i];

                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Delivery_ID", objDeliveryDetails.DeliveryId);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@DeliveryDate", objDeliveryDetails.DeliveryDate);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@EmployeeID", objDeliveryDetails.EmployeeID);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@ProductID", objDeliveryDetails.ProductId);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@ActualDelivered", objDeliveryDetails.Quantity);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@OnlineQuantity", objDeliveryDetails.OnlineQuantity);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Price", objDeliveryDetails.Price);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Remarks", objDeliveryDetails.Remarks);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_at", objDeliveryDetails.created_at);
                    rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();
                }

                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("DELETE FROM CreditPayment WHERE Delivery_ID = @Delivery_ID;");
                objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                objUtilitiy.sqlCommand.Parameters.AddWithValue("@Delivery_ID", Delivery_ID);
                rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();

                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("DELETE FROM delivery_item_payment WHERE Delivery_ID = @Delivery_ID;");
                objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                objUtilitiy.sqlCommand.Parameters.AddWithValue("@Delivery_ID", Delivery_ID);
                rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();

                for (int i = 0; i < arrListPaymentDetail.Count; i++)
                {
                    PaymentDetails objPaymentDetails = (PaymentDetails)arrListPaymentDetail[i];
                    rowsAffected += InsertPaymentDetails(objPaymentDetails, Convert.ToInt32(Delivery_ID));
                }

                // Expense Table Query
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("DELETE FROM expense_transaction WHERE Delivery_ID = @Delivery_ID;");
                objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                objUtilitiy.sqlCommand.Parameters.AddWithValue("@Delivery_ID", Delivery_ID);
                rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();

                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("INSERT INTO expense_transaction (expense_master_id, expense_date, amount, ");
                sqlQueryBuilder.Append("description, payment_method, created_by, created_dt, Delivery_ID, Comments) VALUES (@expense_master_id, ");
                sqlQueryBuilder.Append("@expense_date, @amount, @description, @payment_method, @created_by, @created_dt, @Delivery_ID, @Comments);");

                for (int i = 0; i < arrListExpenseDetail.Count; i++)
                {
                    ExpenseDetails objExpenseDetails = (ExpenseDetails)arrListExpenseDetail[i];

                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@expense_master_id", objExpenseDetails.expense_master_id);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@expense_date", objExpenseDetails.expense_date);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@amount", objExpenseDetails.amount);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@description", objExpenseDetails.description);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@payment_method", objExpenseDetails.payment_method);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_by", objExpenseDetails.created_by);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_dt", objExpenseDetails.created_dt);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Delivery_ID", objExpenseDetails.Delivery_ID);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Comments", objExpenseDetails.Comments);
                    rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();
                }

                objUtilitiy.CommitTransaction();
            }
            catch (Exception)
            {
                objUtilitiy.RollbackTransaction();
                rowsAffected = 0;
            }

            return rowsAffected;
        }

        private int InsertPaymentDetails(PaymentDetails paymentDetails, int deliveryId)
        {
            sqlQueryBuilder = new StringBuilder();
            sqlQueryBuilder.Append("INSERT INTO delivery_item_payment (Delivery_ID, DeliveryDate, EmployeeID, ");
            sqlQueryBuilder.Append("PaymentMode, Amount, created_at) OUTPUT INSERTED.Payment_ID VALUES (@Delivery_ID, ");
            sqlQueryBuilder.Append("@DeliveryDate, @EmployeeID, @PaymentMode, @Amount, @created_at);");

            objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
            objUtilitiy.sqlCommand.Parameters.AddWithValue("@Delivery_ID", deliveryId);
            objUtilitiy.sqlCommand.Parameters.AddWithValue("@DeliveryDate", paymentDetails.DeliveryDate);
            objUtilitiy.sqlCommand.Parameters.AddWithValue("@EmployeeID", paymentDetails.EmployeeID);
            objUtilitiy.sqlCommand.Parameters.AddWithValue("@PaymentMode", paymentDetails.PaymentMode);
            objUtilitiy.sqlCommand.Parameters.AddWithValue("@Amount", paymentDetails.Amount);
            objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_at", paymentDetails.created_at);
            int paymentId = Convert.ToInt32(objUtilitiy.ExecuteScalarTransaction());
            int rowsAffected = 1;

            if (string.Equals(paymentDetails.PaymentMode, "CREDIT", StringComparison.OrdinalIgnoreCase))
            {
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("INSERT INTO CreditPayment (CreditPayment_Date, Delivery_ID, Payment_ID, Amount) ");
                sqlQueryBuilder.Append("VALUES (@CreditPayment_Date, @Delivery_ID, @Payment_ID, @Amount);");

                objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                objUtilitiy.sqlCommand.Parameters.Add("@CreditPayment_Date", SqlDbType.Date).Value = DateTime.Parse(paymentDetails.DeliveryDate, CultureInfo.InvariantCulture).Date;
                objUtilitiy.sqlCommand.Parameters.Add("@Delivery_ID", SqlDbType.Int).Value = deliveryId;
                objUtilitiy.sqlCommand.Parameters.Add("@Payment_ID", SqlDbType.Int).Value = paymentId;
                objUtilitiy.sqlCommand.Parameters.Add("@Amount", SqlDbType.Decimal).Value = decimal.Parse(paymentDetails.Amount, CultureInfo.InvariantCulture);
                rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();
            }

            return rowsAffected;
        }

        public int DeleteTransaction(string Delivery_ID)
        {
            int rowsAffected = 0;

            try
            {
                objUtilitiy.BeginTransaction();

                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("DELETE FROM CreditPayment WHERE Delivery_ID = @Delivery_ID;");
                sqlQueryBuilder.Append("DELETE FROM delivery_item_details WHERE Delivery_ID = @Delivery_ID;");
                sqlQueryBuilder.Append("DELETE FROM delivery_item_payment WHERE Delivery_ID = @Delivery_ID;");
                sqlQueryBuilder.Append("DELETE FROM expense_transaction WHERE Delivery_ID = @Delivery_ID;");
                sqlQueryBuilder.Append("DELETE FROM delivery_inf WHERE Delivery_ID = @Delivery_ID;");

                objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                objUtilitiy.sqlCommand.Parameters.AddWithValue("@Delivery_ID", Delivery_ID);
                rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();

                objUtilitiy.CommitTransaction();
            }
            catch (Exception)
            {
                objUtilitiy.RollbackTransaction();
                rowsAffected = 0;
            }

            return rowsAffected;
        }

        public int FreezeTransaction(string Delivery_ID)
        {
            int rowsAffected = 0;

            try
            {
                objUtilitiy.BeginTransaction();

                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("UPDATE delivery_inf SET FreezeRecord = 1 WHERE Delivery_ID = @Delivery_ID;");

                objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                objUtilitiy.sqlCommand.Parameters.AddWithValue("@Delivery_ID", Delivery_ID);
                rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();

                objUtilitiy.CommitTransaction();
            }
            catch (Exception)
            {
                objUtilitiy.RollbackTransaction();
                rowsAffected = 0;
            }

            return rowsAffected;
        }
    }

    public class CreditSettlementPayment
    {
        public int CreditPaymentId { get; set; }
        public int DeliveryId { get; set; }
        public int PaymentId { get; set; }
        public DateTime CreditPaymentDate { get; set; }
        public decimal AmountReceived { get; set; }
        public string PaymentMode { get; set; }
        public DateTime SettlementDate { get; set; }
    }

    public class DeliveryMaster
    {
        public string DeliveryId { get; set; }
        public string DeliveryDate { get; set; }
        public string EmployeeID { get; set; }
        public string TotalQuantity { get; set; }
        public string Remarks { get; set; }
        public string TotalAmount { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string TransactionType { get; set; }
    }

    public class DeliveryDetails
    {
        public string DeliveryId { get; set; }
        public string DeliveryDate { get; set; }
        public string EmployeeID { get; set; }
        public string ProductId { get; set; }
        public string Quantity { get; set; }
        public string OnlineQuantity { get; set; }
        public string Price { get; set; }
        public string TotalAmount { get; set; }
        public string Remarks { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string TransactionType { get; set; }
    }

    public class PaymentDetails
    {
        public string DeliveryId { get; set; }
        public string DeliveryDate { get; set; }
        public string EmployeeID { get; set; }
        public string PaymentMode { get; set; }
        public string Amount { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string TransactionType { get; set; }
    }

    public class ExpenseDetails
    {
        public string expense_master_id { get; set; }
        public string expense_date { get; set; }
        public string amount { get; set; }
        public string description { get; set; }
        public string payment_method { get; set; }
        public string reference_number { get; set; }
        public string created_by { get; set; }
        public string created_dt { get; set; }
        public string updated_by { get; set; }
        public string updated_dt { get; set; }
        public string Delivery_ID { get; set; }
        public string Comments { get; set; }
        public string TransactionType { get; set; }
    }
}