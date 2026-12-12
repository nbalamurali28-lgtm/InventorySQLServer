<%@ Page Title="Expense Transactions" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ExpenseTransactions.aspx.cs" Inherits="InventoryManagement.ExpenseTransactions" %>

<%@ Register Src="~/GridColumnFilter.ascx" TagPrefix="uc" TagName="GridColumnFilter" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Load jQuery first -->
    <script src="Scripts/jquery-3.7.0.min.js"></script>
    <!-- Load Popper.js (required for Bootstrap dropdowns) -->
    <script src="Scripts/popper.min.js"></script>
    <!-- Load Bootstrap JavaScript -->
    <script src="Scripts/bootstrap.bundle.min.js"></script>

    <link href="Custom_CSS/CustomStyles.css" rel="stylesheet" />

    <script>
        function calculateExpenseRunningTotal() {
            $(document).ready(function () {
                // Attach keypress event to TotalAmount textboxes
                $("[id*=GrdExpenses] [id*=GrdTxtExpenseAmount]").on("keyup", function () {
                    var totalExpenses = 0;

                    // Iterate through all TotalAmount textboxes to calculate the total
                    $("[id*=GrdExpenses] [id*=GrdTxtExpenseAmount]").each(function () {
                        totalExpenses += parseFloat($(this).val()) || 0;
                    });

                    // Update the footer label with the expense total amount
                    $("[id*=LblFooterExpenseTotal]").text("Total: " + totalExpenses.toFixed(2));
                });
            });
        }

        // Call the functions to attach the events
        calculateExpenseRunningTotal();
    </script>

    <script type="text/javascript">
        function checkDuplicateProduct(gridViewId, ddl) {
            var selectedValue = ddl.value;

            // Ignore empty/default placeholder selection
            if (selectedValue === "" || selectedValue === "0") {
                return true;
            }

            // Get the parent GridView table
            var grid;
            debugger;
            if (gridViewId == "GrdExpenses") {
                grid = document.getElementById('<%= GrdExpenses.ClientID %>');
            }

            if (!grid) return true;

            // Find all product dropdowns inside the GridView
            var dropdowns;
            var duplicateCount = 0;

            if (gridViewId == "GrdExpenses") {
                dropdowns = grid.querySelectorAll("select[id*='GrdDdlExpenseName']");
            }

            for (var i = 0; i < dropdowns.length; i++) {
                if (dropdowns[i].value === selectedValue) {
                    duplicateCount++;
                }
            }

            if (duplicateCount > 1) {
                var productText = ddl.options[ddl.selectedIndex].text;
                //alert("Duplicate entry: '" + productText + "' is already selected in another row.");
                showErrorMessage("Duplicate Entry: '" + productText + "' is already selected in another row.");

                // Reset the newly changed dropdown back to default
                ddl.value = ""; // Change to "0" if your default item value is "0"
                ddl.focus();
                return false;
            }

            return true;
        }
    </script>

    <main class="shadow p-3 mb-5 bg-white rounded pageBody">

        <div class="section-box bg-white py-2 px-3 mb-3">
            <div class="row g-3 align-items-center">
                <!-- Page Title -->
                <div class="col-auto">
                    <h4 id="title" class="mb-0 fw-bold"><%: Title %></h4>
                </div>

                <!-- Vertical Divider (Desktop) -->
                <div class="col-auto d-none d-lg-block">
                    <div class="vr h-100"></div>
                </div>

                <div class="col-auto d-flex align-items-center gap-2">
                    <asp:Label ID="LblDate" runat="server" Text="Expense Date:" class="form-label mb-0 text-nowrap"></asp:Label>
                    <div>
                        <asp:TextBox ID="TxtExpenseDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm" TabIndex="1"
                            AutoPostBack="true" OnTextChanged="TxtExpenseDate_TextChanged"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidatorTxtExpenseDate" runat="server" ControlToValidate="TxtExpenseDate" ErrorMessage="Expense Date is required." CssClass="text-danger" Display="Dynamic" />
                    </div>
                </div>
                <div class="col-auto ms-lg-auto">
                    <div class="px-3 py-1 border rounded bg-white">
                        <asp:Label ID="LblExpense_Id" runat="server" Text="Expense ID:" class="form-label mb-0 text-nowrap" Visible="false"></asp:Label>
                        <asp:Label ID="LblExpenseId" runat="server" Text="" class="form-label" Visible="false"></asp:Label>
                    </div>
                </div>
            </div>
        </div>

        <div class="section-box shadow">
            <div class="table-responsive">
                <!-- Attach reusable column filter to GrdExpenses (skipping column 0 checkbox) -->
                <uc:GridColumnFilter ID="ExpenseGridFilter" runat="server" TargetGridViewID="GrdExpenses" SkipColumnIndexes="0,2,4,5"></uc:GridColumnFilter>

                <asp:GridView ID="GrdExpenses" runat="server" AutoGenerateColumns="false" EnableViewState="true" ShowHeaderWhenEmpty="true"
                    ShowFooter="true" OnRowDataBound="GrdExpenses_RowDataBound" Width="100%" CssClass="table table-striped table-bordered table-hover">
                    <Columns>
                        <asp:TemplateField HeaderText="" HeaderStyle-CssClass="bg-primary text-white" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                            <ItemTemplate>
                                <div class="form-check">
                                    <input id="GrdCheckBoxSelect" runat="server" class="form-check-input" type="checkbox" value="" tabindex="1">
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Expense Name" HeaderStyle-CssClass="bg-primary text-white">
                            <ItemTemplate>
                                <asp:DropDownList ID="GrdDdlExpenseName" runat="server" AutoPostBack="false" EnableViewState="true"
                                    class="form-select form-select-sm" TabIndex="2">
                                </asp:DropDownList>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Button ID="btnExpenseAddRow" runat="server" Text="Add Row" OnClick="btnExpenseAddRow_Click" class="btn btn-info btn-sm" />
                                <asp:Button ID="btnExpenseDeleteRow" runat="server" Text="Delete Row" OnClick="btnExpenseDeleteRow_Click" class="btn btn-info btn-sm" />
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Description" HeaderStyle-CssClass="bg-primary text-white" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <asp:TextBox ID="GrdTxtExpenseDescription" runat="server" TextMode="SingleLine" EnableViewState="true"
                                    class="form-control form-control-sm" TabIndex="3">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Payment Mode" HeaderStyle-CssClass="bg-primary text-white">
                            <ItemTemplate>
                                <asp:DropDownList ID="GrdDdlExpensePaymentMode" runat="server" AutoPostBack="false" EnableViewState="true" class="form-select form-select-sm" TabIndex="4">
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Amount" HeaderStyle-CssClass="bg-primary text-white" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <asp:TextBox ID="GrdTxtExpenseAmount" runat="server" TextMode="Number" EnableViewState="true"
                                    min="0" oninput="validity.valid||(value='');" onkeydown="return event.key !== '-';"
                                    class="form-control form-control-sm alignRight" TabIndex="5">
                                </asp:TextBox>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="LblFooterExpenseTotal" runat="server" class="form-label alignFooterTextRight"></asp:Label>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Comments" HeaderStyle-CssClass="bg-primary text-white" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <asp:TextBox ID="GrdTxtExpenseComments" runat="server" TextMode="SingleLine" EnableViewState="true"
                                    class="form-control form-control-sm" TabIndex="6">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <hr />

        <div class="text-center">
            <div class="row p-2">
                <div class="col-12">
                    <asp:Button ID="BtnSave" runat="server" Text="Save" OnClick="BtnSave_Click" class="btn btn-primary btn-sm" />
                    <asp:Button ID="BtnModify" runat="server" Text="Modify" OnClick="BtnModify_Click" class="btn btn-primary btn-sm" />
                    <asp:Button ID="BtnDelete" runat="server" Text="Delete" OnClientClick="showDeleteConfirmMessage(); return false;" OnClick="BtnDelete_Click" class="btn btn-danger btn-sm" />
                    <asp:Button ID="BtnReset" runat="server" Text="Reset" OnClick="BtnReset_Click" class="btn btn-secondary btn-sm" />
                </div>
            </div>
        </div>

        <div class="modal fade" id="mandatoryMessageModal" tabindex="-1" aria-labelledby="mandatoryMessageModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title text-danger" id="mandatoryMessageModalLabel">Please fill the mandatory field!</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <p id="mandatoryMessageContent">This is a mandatory message.</p>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-primary" data-bs-dismiss="modal">OK</button>
                    </div>
                </div>
            </div>
        </div>

        <div class="modal fade" id="errorMessageModal" tabindex="-1" aria-labelledby="mandatoryMessageModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title text-danger" id="errorMessageModalLabel">Error!</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <p id="errorMessageContent">This is a error message.</p>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-primary" data-bs-dismiss="modal">OK</button>
                    </div>
                </div>
            </div>
        </div>

        <div class="modal fade" id="successMessageModal" tabindex="-1" aria-labelledby="successMessageModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title text-success" id="successMessageModalLabel">Success!</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <p id="successMessageContent">Saved successfully!</p>
                    </div>
                    <div class="modal-footer">
                        <button id="btnAlert" type="button" class="btn btn-success" data-bs-dismiss="modal">OK</button>
                    </div>
                </div>
            </div>
        </div>

        <div class="modal fade" id="confirmDeleteModal" tabindex="-1" aria-labelledby="confirmDeleteModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title text-danger" id="confirmDeleteModalLabel">Confirm Delete</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <p>Are you sure you want to delete this record?</p>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                        <button id="btnConfirmDelete" type="button" class="btn btn-danger">Delete</button>
                    </div>
                </div>
            </div>
        </div>

        <div>
            <asp:HiddenField ID="HFieldTransactionType" runat="server" />
        </div>
        <script>
            function showMandatoryMessage(message) {
                // Set the message content dynamically
                document.getElementById('mandatoryMessageContent').innerText = message;
                // Show the modal
                var modal = new bootstrap.Modal(document.getElementById('mandatoryMessageModal'));
                modal.show();
            }

            function showErrorMessage(message) {
                // Set the message content dynamically
                document.getElementById('errorMessageContent').innerText = message;
                // Show the modal
                var modal = new bootstrap.Modal(document.getElementById('errorMessageModal'));
                modal.show();
            }

            function showSuccessMessage(message, alertType) {
                // Set the message content dynamically
                document.getElementById('successMessageContent').innerText = message;
                if (alertType == "Error") {
                    document.getElementById('successMessageModalLabel').innerText = alertType;
                    document.getElementById('successMessageModalLabel').className = "modal-title text-danger";
                    document.getElementById('btnAlert').className = "btn btn-danger";
                }
                // Show the modal
                var modal = new bootstrap.Modal(document.getElementById('successMessageModal'));
                modal.show();
            }

            function showDeleteConfirmMessage() {
                // Show the delete confirmation modal
                var modal = new bootstrap.Modal(document.getElementById('confirmDeleteModal'));
                modal.show();
            }

            document.addEventListener('DOMContentLoaded', function () {
                document.getElementById('btnConfirmDelete').addEventListener('click', function () {
                    __doPostBack('<%= BtnDelete.UniqueID %>', '');
                });
            });

            // Trigger Reset button click when OK button in successMessageModal is clicked
            document.getElementById('btnAlert').addEventListener('click', function () {
                document.getElementById('<%= BtnReset.ClientID %>').click();
            });

        </script>
    </main>
</asp:Content>
