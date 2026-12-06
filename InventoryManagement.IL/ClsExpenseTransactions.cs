using System.Data.SqlClient;
using System;
using System.Collections;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;

namespace InventoryManagement.IL
{
    public class ClsExpenseTransactions
    {
        public ClsUtility objUtilitiy = new ClsUtility();
        StringBuilder sqlQueryBuilder;
        SqlCommand objSqlCommand;

        public DataSet GetMasters()
        {
            DataSet ds;
            try
            {
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("SELECT expense_id, expense_name FROM expense_master ORDER BY expense_name;");
                sqlQueryBuilder.Append("SELECT PayModeId, PayModeName FROM paymode_master ORDER BY PayModeName;");

                objSqlCommand = new SqlCommand(sqlQueryBuilder.ToString());

                ds = objUtilitiy.GetDataSet(objSqlCommand);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }

        public DataSet GetExpenseTransactions(string ExpenseDate)
        {
            DataSet ds;
            try
            {
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("SELECT expense_master_id, amount, description, payment_method, expense_id, Comments ");
                sqlQueryBuilder.Append("FROM expense_transaction WHERE Delivery_ID is null and expense_date = @ExpenseDate ORDER BY expense_id;");

                objSqlCommand = new SqlCommand(sqlQueryBuilder.ToString());
                objSqlCommand.Parameters.AddWithValue("@ExpenseDate", ExpenseDate);

                ds = objUtilitiy.GetDataSet(objSqlCommand);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }

        public int InsertTransaction(ArrayList arrListExpenseDetail)
        {
            int rowsAffected = 0;

            try
            {
                sqlQueryBuilder = new StringBuilder();
                objUtilitiy.BeginTransaction();

                // Expense Table Query
                sqlQueryBuilder = new StringBuilder();
                sqlQueryBuilder.Append("INSERT INTO expense_transaction (expense_master_id, expense_date, amount, ");
                sqlQueryBuilder.Append("description, payment_method, created_by, created_dt, Comments) VALUES (@expense_master_id, ");
                sqlQueryBuilder.Append("@expense_date, @amount, @description, @payment_method, @created_by, @created_dt, @Comments);");

                for (int i = 0; i < arrListExpenseDetail.Count; i++)
                {
                    ExpensesInfo objExpenseInfo = (ExpensesInfo)arrListExpenseDetail[i];

                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@expense_master_id", objExpenseInfo.expense_master_id);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@expense_date", objExpenseInfo.expense_date);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@amount", objExpenseInfo.amount);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@description", objExpenseInfo.description);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@payment_method", objExpenseInfo.payment_method);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_by", objExpenseInfo.created_by);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_dt", objExpenseInfo.created_dt);
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@Comments", objExpenseInfo.Comments);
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

        public int UpdateTransaction(ArrayList arrListExpenseDetail)
        {
            int rowsAffected = 0;

            try
            {
                string ExpenseDate = "";

                if (arrListExpenseDetail.Count > 0)
                {
                    ExpensesInfo objExpenseInfo = (ExpensesInfo)arrListExpenseDetail[0];
                    ExpenseDate = objExpenseInfo.expense_date;

                    objUtilitiy.BeginTransaction();

                    // Expense Table Query
                    sqlQueryBuilder = new StringBuilder();
                    sqlQueryBuilder.Append("DELETE FROM expense_transaction WHERE Delivery_ID is null and expense_date = @ExpenseDate;");
                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@ExpenseDate", ExpenseDate);
                    rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();

                    sqlQueryBuilder = new StringBuilder();
                    sqlQueryBuilder.Append("INSERT INTO expense_transaction (expense_master_id, expense_date, amount, ");
                    sqlQueryBuilder.Append("description, payment_method, created_by, created_dt, Comments) VALUES (@expense_master_id, ");
                    sqlQueryBuilder.Append("@expense_date, @amount, @description, @payment_method, @created_by, @created_dt, @Comments);");

                    for (int i = 0; i < arrListExpenseDetail.Count; i++)
                    {
                        objExpenseInfo = (ExpensesInfo)arrListExpenseDetail[i];

                        objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                        objUtilitiy.sqlCommand.Parameters.AddWithValue("@expense_master_id", objExpenseInfo.expense_master_id);
                        objUtilitiy.sqlCommand.Parameters.AddWithValue("@expense_date", objExpenseInfo.expense_date);
                        objUtilitiy.sqlCommand.Parameters.AddWithValue("@amount", objExpenseInfo.amount);
                        objUtilitiy.sqlCommand.Parameters.AddWithValue("@description", objExpenseInfo.description);
                        objUtilitiy.sqlCommand.Parameters.AddWithValue("@payment_method", objExpenseInfo.payment_method);
                        objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_by", objExpenseInfo.created_by);
                        objUtilitiy.sqlCommand.Parameters.AddWithValue("@created_dt", objExpenseInfo.created_dt);
                        objUtilitiy.sqlCommand.Parameters.AddWithValue("@Comments", objExpenseInfo.Comments);
                        rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();
                    }

                    objUtilitiy.CommitTransaction();
                }
            }
            catch (Exception)
            {
                objUtilitiy.RollbackTransaction();
                rowsAffected = 0;
            }

            return rowsAffected;
        }

        public int DeleteTransaction(string ExpenseDate)
        {
            int rowsAffected = 0;

            try
            {
                if (!string.IsNullOrWhiteSpace(ExpenseDate))
                {
                    objUtilitiy.BeginTransaction();

                    sqlQueryBuilder = new StringBuilder();
                    sqlQueryBuilder.Append("DELETE FROM expense_transaction WHERE Delivery_ID is null and expense_date = @ExpenseDate;");

                    objUtilitiy.sqlCommand.CommandText = sqlQueryBuilder.ToString();
                    objUtilitiy.sqlCommand.Parameters.AddWithValue("@ExpenseDate", ExpenseDate);
                    rowsAffected += objUtilitiy.ExecuteNonQueryTransaction();

                    objUtilitiy.CommitTransaction();
                }
            }
            catch (Exception)
            {
                objUtilitiy.RollbackTransaction();
                rowsAffected = 0;
            }

            return rowsAffected;
        }
    }

    public class ExpensesInfo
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
        public string expense_id { get; set; }
        public string Comments { get; set; }
        public string TransactionType { get; set; }
    }
}