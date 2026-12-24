<%@ Page Title="Daily Sales Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DailyTransactionReport.aspx.cs" Inherits="InventoryManagement.DailyTransactionReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style type="text/css">
        .ledger-grid th {
            background-color: #2d9ed7;
            color: #fff;
            text-align: center;
        }

        .ledger-grid th,
        .payment-detail-grid th {
            -webkit-print-color-adjust: exact;
            print-color-adjust: exact;
        }

        .print-report-date {
            display: none;
        }

        .ledger-grid th,
        .ledger-grid td,
        .payment-detail-grid th,
        .payment-detail-grid td {
            border-color: #d5dce2;
        }

        .online-payment-grid th {
            text-align: center !important;
        }

        .report-section-divider {
            border: 0;
            border-top: 1px solid #d5dce2;
            opacity: 1;
            margin: 1.5rem 0;
        }

        .payment-summary-grid {
            width: 50%;
        }

        @media (max-width: 991.98px) {
            .payment-summary-grid {
                width: 100%;
            }
        }

        .ledger-grid .grid-total-row td,
        .payment-detail-grid .grid-total-row td {
            font-weight: bold;
        }

            .ledger-grid .grid-total-row td:first-child,
            .payment-detail-grid .grid-total-row td:first-child {
                text-align: left !important;
            }

            .ledger-grid .grid-total-row td:last-child,
            .payment-detail-grid .grid-total-row td:last-child {
                text-align: right !important;
            }

        @media print {
            @page {
                size: landscape;
                margin: 5mm;
            }

            nav,
            .report-controls,
            .report-actions {
                display: none !important;
            }

            html,
            body,
            .body-content {
                width: 100% !important;
                margin: 0 !important;
                padding: 0 !important;
            }

            .daily-transaction-page {
                width: 100% !important;
                max-width: none !important;
                margin: 0 !important;
                padding: 0 !important;
                box-shadow: none !important;
                font-size: 7pt !important;
                line-height: 1.1 !important;
            }

                .daily-transaction-page h4 {
                    margin: 0 0 1mm !important;
                    font-size: 11pt !important;
                }

            .print-report-date {
                display: block !important;
                margin-bottom: 2mm !important;
                font-size: 8pt !important;
                font-weight: bold;
            }

            .daily-transaction-page h5 {
                margin: 1mm 0 !important;
                font-size: 8pt !important;
            }

            .daily-transaction-page hr {
                margin: 1mm 0 !important;
            }

            .ledger-columns {
                display: flex !important;
                flex-wrap: nowrap !important;
                gap: 2mm !important;
                margin: 0 0 2mm !important;
            }

                .ledger-columns > section {
                    flex: 0 0 calc(50% - 1mm) !important;
                    width: calc(50% - 1mm) !important;
                    max-width: calc(50% - 1mm) !important;
                }

            .daily-transaction-page > .mt-4 {
                margin-top: 2mm !important;
            }

            .table-responsive {
                overflow: visible !important;
            }

            .ledger-grid,
            .payment-detail-grid,
            .daily-transaction-page .table {
                width: 100% !important;
                margin-bottom: 1mm !important;
                border-collapse: collapse !important;
                font-size: 6.5pt !important;
            }

                .ledger-grid thead,
                .payment-detail-grid thead {
                    display: table-header-group;
                }

                .ledger-grid tr,
                .payment-detail-grid tr,
                .daily-transaction-page .table tr {
                    break-inside: avoid;
                    page-break-inside: avoid;
                }

                .ledger-grid th {
                    background-color: #2d9ed7 !important;
                    color: #fff !important;
                    text-align: center !important;
                }

                .ledger-grid th,
                .ledger-grid td,
                .payment-detail-grid th,
                .payment-detail-grid td,
                .daily-transaction-page .table th,
                .daily-transaction-page .table td {
                    padding: 1px 3px !important;
                    border: 1px solid #d5dce2 !important;
                    -webkit-print-color-adjust: exact;
                    print-color-adjust: exact;
                }

            .daily-transaction-page,
            .daily-transaction-page * {
                font-size: 12pt !important;
            }
        }
    </style>
    <main class="shadow p-3 mb-5 bg-white rounded daily-transaction-page" style="width: 98%; margin: 1% 0 0 1%;">
        <h4><%: Title %></h4>
        <div class="print-report-date">
            <asp:Label ID="LblPrintDate" runat="server" />
        </div>

        <div class="row p-2 align-items-center report-controls">
            <div class="col-auto">
                <asp:Label ID="LblReportDate" runat="server" AssociatedControlID="TxtReportDate" Text="Date:" CssClass="form-label mb-0" />
            </div>
            <div class="col-auto">
                <asp:TextBox ID="TxtReportDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm" />
            </div>
            <div class="col-auto">
                <asp:Button ID="BtnView" runat="server" Text="View" CssClass="btn btn-primary btn-sm" OnClick="BtnView_Click" />
            </div>
            <div class="col-auto report-actions">
                <button type="button" class="btn btn-primary btn-sm" onclick="window.print();">Print</button>
                <!-- <button type="button" class="btn btn-secondary btn-sm" onclick="emailDailyTransaction();">Email</button> -->
            </div>
            <div class="col-auto text-muted small">Report refreshes automatically every 10 minutes.</div>
            <div class="col-12">
                <asp:Label ID="LblMessage" runat="server" CssClass="text-danger" />
            </div>
        </div>

        <hr />
        <div class="row g-3 mb-4 ledger-columns">
            <section class="col-12 col-lg-6">
                <!--<h4>Credit</h4>-->
                <div class="table-responsive">
                    <asp:GridView ID="GrdProducts" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                        EmptyDataText="No delivered products found for this date." ShowHeaderWhenEmpty="true"
                        OnRowDataBound="GrdProducts_RowDataBound" CssClass="table table-striped table-bordered ledger-grid">
                        <Columns>
                            <asp:BoundField DataField="ProductName" HeaderText="Total Sales " />
                            <asp:BoundField DataField="Total Amount" HeaderText="Amount" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                        </Columns>
                    </asp:GridView>
                </div>
            </section>

            <section class="col-12 col-lg-6">
                <!--<h5>Debit</h5>-->
                <div class="table-responsive">
                    <asp:GridView ID="GrdExpenses" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                        EmptyDataText="No expenses found for this date." ShowHeaderWhenEmpty="true"
                        OnRowDataBound="GrdExpenses_RowDataBound" CssClass="table table-striped table-bordered ledger-grid">
                        <Columns>
                            <asp:BoundField DataField="Expense" HeaderText="Total Expenses" />
                            <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                        </Columns>
                    </asp:GridView>
                </div>

                <section class="mt-4">
                    <h4>Total Online Payments</h4>
                    <div class="table-responsive">
                        <asp:GridView ID="GrdOnlinePayments" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                            EmptyDataText="No online payments found for this date." ShowHeaderWhenEmpty="true"
                            OnRowDataBound="GrdOnlinePayments_RowDataBound"
                            CssClass="table table-striped table-bordered ledger-grid payment-detail-grid online-payment-grid">
                            <Columns>
                                <asp:BoundField DataField="Employee Name" HeaderText="Employee Name" />
                                <asp:BoundField DataField="Total Amount" HeaderText="Online Amount" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </section>
            </section>
        </div>

        <hr class="report-section-divider" />
        <div class="row g-3 mb-4 ledger-columns">
            <!--
            <section class="col-12 col-lg-6">
                <h5>Payment Details</h5>
                <div class="table-responsive">
                    <asp:GridView ID="GrdPayments" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                        EmptyDataText="No payments found for this date." ShowHeaderWhenEmpty="true"
                        OnRowDataBound="GrdPayments_RowDataBound"
                        CssClass="table table-striped table-bordered payment-detail-grid">
                        <Columns>
                            <asp:BoundField DataField="PaymentMode" HeaderText="Payment Mode" />
                            <asp:BoundField DataField="Total Amount" HeaderText="Amount" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                        </Columns>
                    </asp:GridView>
                </div>
            </section>
            -->

            <!--
            <section class="col-12 col-lg-6">
                <h5>All Online Payments</h5>
                <div class="table-responsive">
                    <asp:GridView ID="GrdtotOnlinePayments" runat="server" AutoGenerateColumns="false"
                        EmptyDataText="No online payments found for this date." ShowHeaderWhenEmpty="true"
                        CssClass="table table-striped table-bordered payment-detail-grid online-payment-grid">
                        <Columns>
                            <asp:BoundField DataField="Employee Name" HeaderText="Employee Name" />
                            <asp:BoundField DataField="Total onlineAmount" HeaderText="Online Amount" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="text-end fw-bold">
                    Total Online Payment (All / UPI): <asp:Label ID="LbltotOnlinePaymentTotal" runat="server" />
                </div>
            </section>
            -->
        </div>

        <asp:Panel ID="PnlSummary" runat="server" Visible="false" CssClass="mt-4">
            <hr class="report-section-divider" />
            <h4>Payment Details</h4>
            <div class="table-responsive payment-summary-grid">
                <table class="table table-striped table-bordered payment-detail-grid">
                    <tbody>
                        <tr>
                            <th>Total Amount</th>
                            <td class="text-end">
                                <asp:Label ID="LblDeliveredTotal" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Total Expense</th>
                            <td class="text-end">
                                <asp:Label ID="LblExpenseTotal" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Total online payment - ALL / UPI</th>
                            <td class="text-end">
                                <asp:Label ID="LblTotalOnlineAmount" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Total Cash</th>
                            <td class="text-end">
                                <asp:Label ID="LblCashTotal" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Total Others</th>
                            <td class="text-end">
                                <asp:Label ID="LblOtherPaymentTotal" runat="server" /></td>
                        </tr>
                        <tr>
                            <th>Total Credit</th>
                            <td class="text-end">
                                <asp:Label ID="LblCreditTotal" runat="server" /></td>
                        </tr>
                        <tr class="fw-bold">
                            <th>
                                <asp:Label ID="LblBalanceDescription" runat="server" Text="Shortage / Excess payment" /></th>
                            <td class="text-end">
                                <asp:Label ID="LblFinalTotal" runat="server" CssClass="fw-bold" /></td>
                        </tr>
                    </tbody>
                </table>
            </div>

        </asp:Panel>

        <script type="text/javascript">
            window.setInterval(function () {
                var refreshButton = document.getElementById('<%= BtnView.ClientID %>');
                if (refreshButton) {
                    refreshButton.click();
                }
            }, 10 * 60 * 1000);

            function getGridText(gridId) {
                var grid = document.getElementById(gridId);
                if (!grid) {
                    return 'No records';
                }

                return Array.prototype.map.call(grid.rows, function (row) {
                    return Array.prototype.map.call(row.cells, function (cell) {
                        return cell.innerText.trim();
                    }).join(' | ');
                }).join('\n');
            }


            function emailDailyTransaction() {
                var reportDate = document.getElementById('<%= TxtReportDate.ClientID %>').value;
                var body = 'Daily Sales Report - ' + reportDate + '\n\n' +
                    'Delivered Products\n' + getGridText('<%= GrdProducts.ClientID %>') + '\n\n' +
                    'Payments\n' + getGridText('<%= GrdPayments.ClientID %>') + '\n\n' +
                    'Expenses\n' + getGridText('<%= GrdExpenses.ClientID %>') + '\n\n' +
                    'Consolidated Summary\n' +
                    'Delivered Products - Total Amount: ' + document.getElementById('<%= LblDeliveredTotal.ClientID %>').innerText + '\n' +

                    'Total Expense Amount: ' + document.getElementById('<%= LblExpenseTotal.ClientID %>').innerText + '\n' +
                    'Final Total Amount: ' + document.getElementById('<%= LblFinalTotal.ClientID %>').innerText;

                window.location.href = 'mailto:?subject=' + encodeURIComponent('Daily Sales Report - ' + reportDate) +
                    '&body=' + encodeURIComponent(body);
            }


        </script>
    </main>
</asp:Content>
