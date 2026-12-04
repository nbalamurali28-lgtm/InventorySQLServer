<%@ Page Title="Expenses Master" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ExpensesMaster.aspx.cs" Inherits="InventoryManagement.ExpensesMaster" %>

<%@ Register Src="~/GridColumnFilter.ascx" TagPrefix="uc" TagName="GridColumnFilter" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Load jQuery first -->
    <script src="Scripts/jquery-3.7.0.min.js"></script>
    <!-- Load Popper.js (required for Bootstrap dropdowns) -->
    <script src="Scripts/popper.min.js"></script>
    <!-- Load Bootstrap JavaScript -->
    <script src="Scripts/bootstrap.bundle.min.js"></script>

    <style type="text/css">
        .pageBody {
            width: 98%;
            margin: 1% 0% 0% 1%;
        }

        .validator-message {
            color: #dc3545;
            font-size: 0.875rem;
            margin-top: 0.25rem;
            display: block;
        }
    </style>

    <main class="shadow p-3 mb-5 bg-white rounded pageBody">
        <h4 id="title"><%: Title %></h4>

        <div class="table-responsive">
            <!-- Attach reusable column filter to GridView -->
            <uc:GridColumnFilter ID="ExpenseGridFilter" runat="server" TargetGridViewID="grdExpenseMaster" SkipColumnIndexes="0"></uc:GridColumnFilter>

            <asp:GridView ID="grdExpenseMaster" runat="server" AutoGenerateColumns="false" EnableViewState="true"
                AllowSorting="true" AllowPaging="true" PageSize="6" DataKeyNames="expense_id"
                OnRowEditing="grdExpenseMaster_RowEditing" OnRowUpdating="grdExpenseMaster_RowUpdating"
                OnRowCancelingEdit="grdExpenseMaster_RowCancelingEdit" OnRowDeleting="grdExpenseMaster_RowDeleting"
                OnRowDataBound="grdExpenseMaster_RowDataBound" OnPageIndexChanging="grdExpenseMaster_PageIndexChanging"
                CssClass="table table-striped table-bordered table-hover">
                <Columns>
                    <asp:TemplateField HeaderText="expense_id" HeaderStyle-CssClass="bg-primary text-white">
                        <ItemTemplate><%# Eval("expense_id") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:Label ID="lblGrdexpense_id" runat="server" CssClass="form-control form-control-sm" Text='<%# Eval("expense_id") %>'></asp:Label>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="expense_code" HeaderStyle-CssClass="bg-primary text-white">
                        <ItemTemplate><%# Eval("expense_code") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="grdTxtexpense_code" runat="server" class="form-control form-control-sm" Text='<%# Bind("expense_code") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="expense_name" HeaderStyle-CssClass="bg-primary text-white">
                        <ItemTemplate><%# Eval("expense_name") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="grdTxtexpense_name" runat="server" class="form-control form-control-sm" Text='<%# Bind("expense_name") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="bg-primary text-white">
                        <ItemTemplate><%# GetStatusText(Eval("is_active")) %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="grdDdlStatus" runat="server" class="form-select form-select-sm">
                                <asp:ListItem Text="Active" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="true" HeaderStyle-CssClass="bg-primary text-white" />
                </Columns>
                <PagerSettings Visible="true" Mode="NumericFirstLast" Position="Bottom" />
                <PagerStyle CssClass="table-secondary text-white" HorizontalAlign="Right" />
            </asp:GridView>
        </div>

        <div class="container">
            <div class="row p-2">
                <div class="col-2">
                    <asp:Label ID="lblexpense_id" runat="server" Text="Expense Id" class="form-label"></asp:Label></div>
                <div class="col-4">
                    <asp:Label ID="lblExpenseIdValue" runat="server" CssClass="form-control form-control-sm"></asp:Label></div>
                <div class="col-6"></div>
            </div>
            <div class="row p-2">
                <div class="col-2">
                    <asp:Label ID="lblExpenseCode" runat="server" Text="Expense Code" class="form-label"></asp:Label></div>
                <div class="col-4">
                    <asp:TextBox ID="txtExpenseCode" runat="server" class="form-control form-control-sm"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvExpenseCode" runat="server"
                        ControlToValidate="txtExpenseCode"
                        Display="Dynamic"
                        CssClass="validator-message"
                        ErrorMessage="Expense Code is required."
                        ValidationGroup="Save" />
                </div>
                <div class="col-6"></div>
            </div>
            <div class="row p-2">
                <div class="col-2">
                    <asp:Label ID="lblExpenseName" runat="server" Text="Expense Name" class="form-label"></asp:Label></div>
                <div class="col-4">
                    <asp:TextBox ID="txtExpenseName" runat="server" class="form-control form-control-sm"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvExpenseName" runat="server"
                        ControlToValidate="txtExpenseName"
                        Display="Dynamic"
                        CssClass="validator-message"
                        ErrorMessage="Expense Name is required."
                        ValidationGroup="Save" />
                </div>
                <div class="col-6"></div>
            </div>
            <div class="row p-2">
                <div class="col-2">
                    <asp:Label ID="lblStatus" runat="server" Text="Status" class="form-label"></asp:Label></div>
                <div class="col-4">
                    <asp:DropDownList ID="ddlStatus" runat="server" class="form-select form-select-sm">
                        <asp:ListItem Text="Active" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Inactive" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-6"></div>
            </div>
            <div class="row p-2">
                <div class="col-2"></div>
                <div class="col-4">
                    <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" ValidationGroup="Save" class="btn btn-primary btn-sm" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" class="btn btn-secondary btn-sm" />
                </div>
                <div class="col-6"></div>
            </div>
        </div>

        <asp:HiddenField ID="HFieldTransactionType" runat="server" />
    </main>
</asp:Content>
