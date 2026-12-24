<%@ Page Title="Delivery Information" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DeliveryInformationAdmin.aspx.cs" Inherits="InventoryManagement.DeliveryInformationAdmin" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Load jQuery first -->
    <script src="Scripts/jquery-3.7.0.min.js"></script>
    <!-- Load Popper.js (required for Bootstrap dropdowns) -->
    <script src="Scripts/popper.min.js"></script>
    <!-- Load Bootstrap JavaScript -->
    <script src="Scripts/bootstrap.bundle.min.js"></script>

    <link href="Custom_CSS/CustomStyles.css" rel="stylesheet" />

    <asp:UpdatePanel ID="AjaxUpdatePanel" runat="server">
        <ContentTemplate>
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
                            <asp:Label ID="LblDate" runat="server" Text="Delivery Date:" class="form-label mb-0 text-nowrap"></asp:Label>
                            <div>
                                <asp:TextBox ID="TxtDeliveryDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm"
                                    AutoPostBack="true" OnTextChanged="TxtDeliveryDate_TextChanged" TabIndex="1"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidatorTxtDeliveryDate" runat="server" ControlToValidate="TxtDeliveryDate" ErrorMessage="Delivery Date is required." CssClass="text-danger" Display="Dynamic" />
                            </div>
                        </div>

                        <div class="col-md-4 col-sm-6 d-flex align-items-center gap-2">
                            <asp:Label ID="LblEmployee" runat="server" Text="Employee ID:" class="form-label mb-0 text-nowrap"></asp:Label>
                            <div class="flex-grow-1">
                                <asp:DropDownList ID="DdlEmployeeId" runat="server" AutoPostBack="true" EnableViewState="true"
                                    CssClass="form-select form-select-sm" OnSelectedIndexChanged="DdlEmployeeId_SelectedIndexChanged" TabIndex="2">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidatorDdlEmployeeId" runat="server" ControlToValidate="DdlEmployeeId" InitialValue="" ErrorMessage="Employee ID is required." CssClass="text-danger" Display="Dynamic" />
                                <asp:HiddenField ID="HdnFieldRoleId" runat="server" EnableViewState="true" Value="" />
                            </div>
                        </div>

                        <div class="col-auto ms-lg-auto">
                            <div class="px-3 py-1 border rounded bg-white">
                                <asp:Label ID="LblDelivery_Id" runat="server" Text="Delivery ID:" class="form-label mb-0 text-nowrap"></asp:Label>
                                <asp:Label ID="LblDeliveryId" runat="server" Text="" class="form-label mb-0 text-nowrap"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="section-box shadow">
                    <div class="table-responsive">
                        <asp:GridView ID="GrdDeliveryInfo" runat="server" AutoGenerateColumns="false" EnableViewState="true" ShowHeaderWhenEmpty="true"
                            ShowFooter="true" OnRowDataBound="GrdDeliveryInfo_RowDataBound" CssClass="table table-striped table-bordered table-hover">
                            <Columns>
                                <asp:TemplateField HeaderText="" HeaderStyle-CssClass="bg-primary text-white" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemTemplate>
                                        <div class="form-check">
                                            <input id="GrdCheckBoxSelect" runat="server" class="form-check-input" type="checkbox" value="">
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Product" HeaderStyle-CssClass="bg-primary text-white">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="GrdDdlProduct" runat="server" AutoPostBack="true" OnSelectedIndexChanged="GrdDdlProduct_SelectedIndexChanged"
                                            EnableViewState="true" class="form-select form-select-sm" TabIndex="1">
                                        </asp:DropDownList>
                                        <asp:HiddenField ID="GrdHdnFieldFlexiPrice" runat="server" EnableViewState="true" />
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Button ID="btnAddRow" runat="server" Text="Add Row" OnClick="btnAddRow_Click" class="btn btn-info btn-sm btn-add-row" />
                                        <asp:Button ID="btnDeleteRow" runat="server" Text="Delete Row" OnClick="btnDeleteRow_Click" class="btn btn-info btn-sm btn-delete-row" />
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Quantity" HeaderStyle-CssClass="bg-primary text-white" FooterStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:TextBox ID="GrdTxtQuantity" runat="server" TextMode="Number" EnableViewState="true"
                                            min="0" oninput="validity.valid||(value='');" onkeydown="return event.key !== '-';"
                                            class="form-control form-control-sm alignRight del-qty" TabIndex="2">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label ID="lblTotalDeliveryQty" runat="server" class="form-label alignFooterTextRight"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Online" HeaderStyle-CssClass="bg-primary text-white" FooterStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:TextBox ID="GrdTxtOnlineQty" runat="server" TextMode="Number" EnableViewState="true"
                                            min="0" oninput="validity.valid||(value='');" onkeydown="return event.key !== '-';"
                                            class="form-control form-control-sm alignRight del-online" TabIndex="3">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label ID="lblTotalOnlineQty" runat="server" class="form-label alignFooterTextRight"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Price" HeaderStyle-CssClass="bg-primary text-white">
                                    <ItemTemplate>
                                        <asp:TextBox ID="GrdTxtPrice" runat="server" TextMode="Number" ReadOnly="true" EnableViewState="true"
                                            min="0" oninput="validity.valid||(value='');" onkeydown="return event.key !== '-';"
                                            class="form-control form-control-sm alignRight del-price" TabIndex="4">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Total Amount" HeaderStyle-CssClass="bg-primary text-white" FooterStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:TextBox ID="GrdTxtTotalAmount" runat="server" TextMode="Number" EnableViewState="true" ReadOnly="true"
                                            min="0" oninput="validity.valid||(value='');" onkeydown="return event.key !== '-';"
                                            class="form-control form-control-sm alignRight del-total" TabIndex="5">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label ID="lblTotalDeliveryAmt" runat="server" class="form-label alignFooterTextRight"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Comments" HeaderStyle-CssClass="bg-primary text-white">
                                    <ItemTemplate>
                                        <asp:TextBox ID="GrdTxtRemarks" runat="server" EnableViewState="true" class="form-control form-control-sm" TabIndex="6"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle CssClass="removeGridFooterBorder" />
                        </asp:GridView>
                    </div>
                </div>

                <hr />

                <div class="section-box shadow">
                    <div class="table-responsive">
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
                                        <asp:DropDownList ID="GrdDdlExpenseCategory" runat="server" AutoPostBack="false" EnableViewState="true"
                                            class="form-select form-select-sm" TabIndex="2">
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Button ID="btnExpenseAddRow" runat="server" Text="Add Row" OnClick="btnExpenseAddRow_Click" class="btn btn-info btn-sm btn-add-row" />
                                        <asp:Button ID="btnExpenseDeleteRow" runat="server" Text="Delete Row" OnClick="btnExpenseDeleteRow_Click" class="btn btn-info btn-sm btn-delete-row" />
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
                                            class="form-control form-control-sm alignRight exp-amt" TabIndex="5">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label ID="lblTotalExpenseAmt" runat="server" class="form-label alignFooterTextRight"></asp:Label>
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
                            <FooterStyle CssClass="removeGridFooterBorder" />
                        </asp:GridView>
                    </div>
                </div>

                <hr />

                <div class="row g-3 mb-3 align-items-stretch">
                    <div class="col-lg-5 col-md-12">
                        <div class="section-box mb-0 shadow">
                            <asp:GridView ID="GrdPaymentMode" runat="server" AutoGenerateColumns="false" EnableViewState="true" ShowHeaderWhenEmpty="true"
                                ShowFooter="true" OnRowDataBound="GrdPaymentMode_RowDataBound" Width="100%" CssClass="table table-striped table-bordered table-hover w-100 mb-0">
                                <Columns>
                                    <asp:TemplateField HeaderText="" HeaderStyle-CssClass="bg-primary text-white" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                        <ItemTemplate>
                                            <div class="form-check">
                                                <input id="GrdCheckBoxSelect" runat="server" class="form-check-input" type="checkbox" value="">
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Payment Mode" HeaderStyle-CssClass="bg-primary text-white">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="GrdDdlPaymentMode" runat="server" AutoPostBack="false" EnableViewState="true"
                                                class="form-select form-select-sm pay-mode" TabIndex="1" onchange="if (!checkDuplicateProduct('GrdPaymentMode',this)) return false;">
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Button ID="btnPaymentAddRow" runat="server" Text="Add Row" OnClick="btnPaymentAddRow_Click" class="btn btn-info btn-sm btn-add-row" />
                                            <asp:Button ID="btnPaymentDeleteRow" runat="server" Text="Delete Row" OnClick="btnPaymentDeleteRow_Click" class="btn btn-info btn-sm btn-delete-row" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Amount" HeaderStyle-CssClass="bg-primary text-white" FooterStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:TextBox ID="GrdTxtAmount" runat="server" TextMode="Number" EnableViewState="true"
                                                min="0" oninput="validity.valid||(value='');" onkeydown="return event.key !== '-';"
                                                class="form-control form-control-sm alignRight pay-amt" TabIndex="2">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotalPaymentAmt" runat="server" class="form-label alignFooterTextRight"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <FooterStyle CssClass="removeGridFooterBorder" />
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-lg-4 col-md-6">
                        <div class="h-100 mb-0">
                            <asp:Label ID="LblRemarks" runat="server" Text="Remarks:" class="form-label"></asp:Label>
                            <asp:TextBox ID="TxtRemarks" runat="server" TextMode="MultiLine" EnableViewState="true" TabIndex="10"
                                class="form-control form-control-sm" Columns="20" Rows="5">
                            </asp:TextBox>

                        </div>
                    </div>

                    <div class="col-lg-3 col-md-6">
                        <div class="h-100 mb-0">
                            <ul class="list-group summary-list">
                                <li class="list-group-item">
                                    <span class="summary-label">Total Amount:</span>
                                    <span class="summary-amount text-primary">
                                        <asp:Label ID="LblSummaryTotalAmount" runat="server" CssClass="mb-0"></asp:Label>
                                    </span>
                                </li>
                                <li class="list-group-item">
                                    <span class="summary-label">Online Amount:</span>
                                    <span class="summary-amount text-info">
                                        <asp:Label ID="LblSummaryOnlineAmount" runat="server" CssClass="mb-0"></asp:Label>
                                    </span>
                                </li>
                                <li class="list-group-item">
                                    <span class="summary-label">Expense Amount:</span>
                                    <span class="summary-amount text-warning">
                                        <asp:Label ID="LblSummaryExpenseAmount" runat="server" CssClass="mb-0"></asp:Label>
                                    </span>
                                </li>
                                <li class="list-group-item">
                                    <span class="summary-label">Final Amount:</span>
                                    <span class="summary-amount text-success">
                                        <asp:Label ID="LblSummaryFinalAmount" runat="server" CssClass="mb-0"></asp:Label>
                                    </span>
                                </li>
                                <li class="list-group-item">
                                    <span class="summary-label">Shortage Amount:</span>
                                    <span class="summary-amount text-danger">
                                        <asp:Label ID="LblSummaryShortageAmount" runat="server" CssClass="mb-0"></asp:Label>
                                    </span>
                                </li>
                            </ul>

                            <div style="height: 2%;"></div>

                            <ul class="list-group summary-list">
                                <li class="list-group-item">
                                    <span class="summary-label">Total Cash:</span>
                                    <span class="summary-amount text-success">
                                        <asp:Label ID="LblSummaryTotalCash" runat="server" CssClass="mb-0"></asp:Label>
                                    </span>
                                </li>
                                <li class="list-group-item">
                                    <span class="summary-label">Total Non-Cash:</span>
                                    <span class="summary-amount text-success">
                                        <asp:Label ID="LblSummaryTotalNonCash" runat="server" CssClass="mb-0"></asp:Label>
                                    </span>
                                </li>
                            </ul>
                        </div>
                    </div>
                </div>

                <hr />

                <div class="text-center">
                    <div class="row p-2">
                        <div class="col-12">
                            <asp:Button ID="BtnSave" runat="server" Text="Save" OnClick="BtnSave_Click" class="btn btn-primary btn-sm" />
                            <asp:Button ID="BtnModify" runat="server" Text="Update" OnClick="BtnModify_Click" class="btn btn-primary btn-sm" />
                            <asp:Button ID="BtnDelete" runat="server" Text="Delete" OnClientClick="showDeleteConfirmMessage(); return false;" OnClick="BtnDelete_Click" class="btn btn-danger btn-sm" />
                            <asp:Button ID="BtnFreeze" runat="server" Text="Freeze" OnClick="BtnFreeze_Click" class="btn btn-info btn-sm" Visible="false"/>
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

                <script type="text/javascript">
                    function showMandatoryMessage(message) {
                        document.getElementById('mandatoryMessageContent').innerText = message;
                        var modal = bootstrap.Modal.getOrCreateInstance(document.getElementById('mandatoryMessageModal'));
                        modal.show();
                    }

                    function showErrorMessage(message) {
                        document.getElementById('errorMessageContent').innerText = message;
                        var modal = bootstrap.Modal.getOrCreateInstance(document.getElementById('errorMessageModal'));
                        modal.show();
                    }

                    function showSuccessMessage(message, alertType) {
                        document.getElementById('successMessageContent').innerText = message;
                        var titleEl = document.getElementById('successMessageModalLabel');
                        var btnEl = document.getElementById('btnAlert');

                        if (alertType === "Error") {
                            titleEl.innerText = alertType;
                            titleEl.className = "modal-title text-danger";
                            btnEl.className = "btn btn-danger";
                        } else {
                            titleEl.innerText = "Success!";
                            titleEl.className = "modal-title text-success";
                            btnEl.className = "btn btn-success";
                        }

                        var modal = bootstrap.Modal.getOrCreateInstance(document.getElementById('successMessageModal'));
                        modal.show();
                    }

                    function showDeleteConfirmMessage() {
                        var modal = bootstrap.Modal.getOrCreateInstance(document.getElementById('confirmDeleteModal'));
                        modal.show();
                    }

                    // Delegated click handlers (survive UpdatePanel partial postbacks)
                    $(document).on('click', '#btnConfirmDelete', function () {
                        var modalEl = document.getElementById('confirmDeleteModal');
                        var modal = bootstrap.Modal.getInstance(modalEl);
                        if (modal) modal.hide();
                        __doPostBack('<%= BtnDelete.UniqueID %>', '');
                    });

                    $(document).on('click', '#btnAlert', function () {
                        // Only trigger Reset if it was a Success alert (not an Error alert)
                        if (!$(this).hasClass('btn-danger')) {
                            var modalEl = document.getElementById('successMessageModal');
                            var modal = bootstrap.Modal.getInstance(modalEl);
                            if (modal) modal.hide();

                            // Clean up any leftover modal backdrop before postback
                            $('.modal-backdrop').remove();
                            $('body').removeClass('modal-open').css('overflow', '');

                            document.getElementById('<%= BtnReset.ClientID %>').click();
                        }
                    });
                </script>

                <script type="text/javascript">
                    $(document).ready(function () {

                        // Helper function to safely parse numbers
                        function parseNum(val) {
                            let num = parseFloat(val);
                            return isNaN(num) ? 0 : num;
                        }

                        // Main calculation function
                        function calculateAll() { 
                            debugger;
                            let totalDeliveryQty = 0;
                            let totalOnlineQty = 0;
                            let totalDeliveryAmt = 0;
                            let calculatedOnlineAmt = 0;

                            // 1. Delivery Information Grid Calculations
                            $('[id$=GrdDeliveryInfo] tr:has(.del-qty)').each(function () {
                                let qty = parseNum($(this).find('.del-qty').val());
                                let onlineQty = parseNum($(this).find('.del-online').val());
                                let price = parseNum($(this).find('.del-price').val());

                                // Row Total Amount = Quantity * Price
                                let rowTotal = qty * price;
                                $(this).find('.del-total').val(rowTotal.toFixed(2));

                                // Calculate Online Amount for this row (Online Qty * Price)
                                calculatedOnlineAmt += (onlineQty * price);

                                // Accumulate running totals
                                totalDeliveryQty += qty;
                                totalOnlineQty += onlineQty;
                                totalDeliveryAmt += rowTotal;
                            });

                            // Update Delivery Footer Totals
                            $('[id$=lblTotalDeliveryQty]').text(totalDeliveryQty);
                            $('[id$=lblTotalOnlineQty]').text(totalOnlineQty);
                            $('[id$=lblTotalDeliveryAmt]').text(totalDeliveryAmt.toFixed(2));

                            // 2. Payment Grid Running Total
                            let totalPaymentAmt = 0;
                            let nonOnlinePaymentAmt = 0;
                            let totalCashAmount = 0;
                            let totalNonCashPayment = 0;

                            $('[id$="GrdPaymentMode"] tr:has(.pay-amt)').each(function (index) {
                                if (index === 0) {
                                    // Freeze and update the first row for Online payment
                                    //$(this).find('.pay-mode').val('Online').prop('disabled', true);
                                    $(this).find('.pay-amt').val(calculatedOnlineAmt.toFixed(2)); //.prop('readonly', true);
                                    totalPaymentAmt += calculatedOnlineAmt;
                                } else {
                                    // Add cash/other payments for Shortage calculation
                                    let payAmt = parseNum($(this).find('.pay-amt').val());
                                    totalPaymentAmt += payAmt;
                                    nonOnlinePaymentAmt += payAmt;

                                    if ($(this).find('.pay-mode').val() == 'CASH') {
                                        totalCashAmount += payAmt;
                                    } else if ($(this).find('.pay-mode').val() != 'CASH') {
                                        totalNonCashPayment += payAmt;
                                    }
                                }
                            });

                            $('[id$=lblTotalPaymentAmt]').text(totalPaymentAmt.toFixed(2));

                            // 3. Expense Details Grid Running Total
                            let totalExpenseAmt = 0;
                            $('[id$=GrdExpenses] tr:has(.exp-amt)').each(function () {
                                let expAmt = parseNum($(this).find('.exp-amt').val());
                                totalExpenseAmt += expAmt;
                            });

                            $('[id$=lblTotalExpenseAmt]').text(totalExpenseAmt.toFixed(2));

                            // 4. Overall Summary Calculations
                            // Formula: Total Amount - Online Amount - Expense Amount = Final Amount
                            let finalAmount = totalDeliveryAmt - calculatedOnlineAmt - totalExpenseAmt;

                            // 5. Shortage Amount Calculation
                            // Compares physical/other payments collected against the expected Final Amount
                            let shortageAmount = nonOnlinePaymentAmt - finalAmount;

                            // Update Summary Badges/Inputs
                            $('[id$=LblSummaryTotalAmount]').text(totalDeliveryAmt.toFixed(2));
                            $('[id$=LblSummaryOnlineAmount]').text(calculatedOnlineAmt.toFixed(2));
                            $('[id$=LblSummaryExpenseAmount]').text(totalExpenseAmt.toFixed(2));
                            $('[id$=LblSummaryFinalAmount]').text(finalAmount.toFixed(2));
                            $('[id$=LblSummaryShortageAmount]').text(shortageAmount.toFixed(2));
                            $('[id$=LblSummaryTotalCash]').text(totalCashAmount.toFixed(2));
                            $('[id$=LblSummaryTotalNonCash]').text(totalNonCashPayment.toFixed(2));
                        }

                        // Trigger calculation on any input change across all 3 grids
                        $(document).on('input change', '.del-qty, .del-online, .del-price, .pay-amt, .exp-amt', function () {
                            calculateAll();
                        });

                        // Optional: Re-trigger calculation when rows are added or deleted
                        $(document).on('click', '.btn-add-row, .btn-delete-row', function () {
                            setTimeout(calculateAll, 50);
                        });

                        // Run once on page load to initialize values
                        calculateAll();

                        // Re-run automatically after every ASP.NET UpdatePanel partial postback
                        if (typeof Sys !== 'undefined' && Sys.WebForms && Sys.WebForms.PageRequestManager) {
                            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                                calculateAll();
                            });
                        }
                    });

                    function checkDuplicateProduct(gridViewId, ddl) {
                        var selectedValue = ddl.value;

                        // Ignore empty/default placeholder selection
                        if (selectedValue === "" || selectedValue === "0") {
                            return true;
                        }

                        // Get the parent GridView table
                        var grid;

                        if (gridViewId == "GrdDeliveryInfo") {
                            grid = document.getElementById('<%= GrdDeliveryInfo.ClientID %>');
                        } else if (gridViewId == "GrdPaymentMode") {
                            grid = document.getElementById('<%= GrdPaymentMode.ClientID %>');
                        } else if (gridViewId == "GrdExpenses") {
                            grid = document.getElementById('<%= GrdExpenses.ClientID %>');
                        }

                        if (!grid) return true;

                        // Find all product dropdowns inside the GridView
                        var dropdowns;
                        var duplicateCount = 0;

                        if (gridViewId == "GrdDeliveryInfo") {
                            dropdowns = grid.querySelectorAll("select[id*='GrdDdlProduct']");
                        } else if (gridViewId == "GrdPaymentMode") {
                            dropdowns = grid.querySelectorAll("select[id*='GrdDdlPaymentMode']");
                        } else if (gridViewId == "GrdExpenses") {
                            dropdowns = grid.querySelectorAll("select[id*='GrdDdlExpenseCategory']");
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
            </main>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
