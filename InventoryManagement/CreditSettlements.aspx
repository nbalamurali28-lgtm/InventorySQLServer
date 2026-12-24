<%@ Page Title="Credit Settlements" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CreditSettlements.aspx.cs" Inherits="InventoryManagement.CreditSettlements" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="Scripts/jquery-3.7.0.min.js"></script>
    <script src="Scripts/popper.min.js"></script>
    <script src="Scripts/bootstrap.bundle.min.js"></script>

    <link href="Custom_CSS/CustomStyles.css" rel="stylesheet" />

    <main class="shadow p-3 mb-5 bg-white rounded pageBody">
        <div class="section-box bg-white py-2 px-3 mb-3">
            <div class="row g-3 align-items-center">
                <div class="col-12">
                    <h4 id="title" class="mb-0 fw-bold"><%: Title %></h4>
                </div>
            </div>
        </div>

        <div class="section-box shadow p-3">
            <div class="row g-3">
                <div class="col-md-6">
                    <asp:Label ID="LblEmployee" runat="server" AssociatedControlID="DdlEmployee" Text="Employee:" CssClass="form-label"></asp:Label>
                    <asp:Label ID="Label1" runat="server" AssociatedControlID="DdlEmployee" Text="Employee:" CssClass="form-label"></asp:Label>
                    <asp:DropDownList ID="DdlEmployee" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="DdlEmployee_SelectedIndexChanged">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidatorDdlEmployee" runat="server" ControlToValidate="DdlEmployee" InitialValue="0" ErrorMessage="Please select an employee." CssClass="text-danger" Display="Dynamic" />
                </div>
                <!--
                <div class="col-md-6">
                    <asp:Label ID="LblSettlementDate" runat="server" AssociatedControlID="TxtSettlementDate" Text="Date:" CssClass="form-label"></asp:Label>
                    <asp:TextBox ID="TxtSettlementDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidatorTxtSettlementDate" runat="server" ControlToValidate="TxtSettlementDate" ErrorMessage="Please select a date." CssClass="text-danger" Display="Dynamic" />
                </div>
                -->
            </div>
        </div>

        <div class="section-box shadow mt-3">
            <asp:Label ID="LblSettlementMessage" runat="server" CssClass="d-block px-3 pt-3" EnableViewState="false"></asp:Label>
            <div class="table-responsive">
                <asp:GridView ID="GrdCreditSettlements" runat="server" AutoGenerateColumns="false" EnableViewState="true" ShowHeaderWhenEmpty="true"
                    ShowFooter="true" OnRowDataBound="GrdCreditSettlements_RowDataBound" CssClass="table table-striped table-bordered table-hover mb-0">
                    <Columns>
                        <asp:TemplateField HeaderText="" HeaderStyle-CssClass="bg-primary text-white" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                            <ItemTemplate>
                                <div class="form-check">
                                    <asp:CheckBox ID="ChkSelectSettlement" runat="server" CssClass="form-check-input" />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delivery ID" HeaderStyle-CssClass="bg-primary text-white">
                            <ItemTemplate>
                                <asp:DropDownList ID="DdlDeliveryId" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DdlDeliveryId_SelectedIndexChanged" CssClass="form-select form-select-sm"></asp:DropDownList>
                                <asp:HiddenField ID="HdnCreditPaymentId" runat="server" Value='<%# Eval("CreditPaymentId") %>' />
                                <asp:HiddenField ID="HdnPaymentId" runat="server" Value='<%# Eval("PaymentId") %>' />
                                <asp:HiddenField ID="HdnCreditPaymentDate" runat="server" Value='<%# Eval("CreditPaymentDate", "{0:yyyy-MM-dd}") %>' />
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Button ID="BtnAddSettlementRow" runat="server" Text="Add Row" OnClick="BtnAddSettlementRow_Click" CausesValidation="false" CssClass="btn btn-info btn-sm" />
                                <asp:Button ID="BtnDeleteSettlementRow" runat="server" Text="Delete Row" OnClick="BtnDeleteSettlementRow_Click" CausesValidation="false" CssClass="btn btn-info btn-sm" />
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delivery Date" HeaderStyle-CssClass="bg-primary text-white">
                            <ItemTemplate>
                                <span class="form-control form-control-sm"><%#: Eval("DeliveryDate", "{0:MM/dd/yyyy}") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Remarks" HeaderStyle-CssClass="bg-primary text-white">
                            <ItemTemplate>
                                <div class="form-control form-control-sm text-wrap" style="min-width: 180px; white-space: pre-line;"><%#: Eval("Remarks") %></div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Credit Amount" HeaderStyle-CssClass="bg-primary text-white">
                            <ItemTemplate>
                                <asp:TextBox ID="TxtCreditAmount" runat="server" Text='<%# Eval("CreditAmount") %>' ReadOnly="true" CssClass="form-control form-control-sm text-end"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Amount Due" HeaderStyle-CssClass="bg-primary text-white">
                            <ItemTemplate>
                                <asp:TextBox ID="TxtAmountDue" runat="server" Text='<%# Eval("AmountDue") %>' ReadOnly="true" TextMode="Number" min="0" step="0.01" CssClass="form-control form-control-sm text-end"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Amount Paid" HeaderStyle-CssClass="bg-primary text-white">
                            <ItemTemplate>
                                <asp:TextBox ID="TxtAmountPaid" runat="server" Text='<%# Eval("AmountPaid") %>' TextMode="Number" min="0" step="0.01" AutoPostBack="true" OnTextChanged="TxtAmountPaid_TextChanged" CssClass="form-control form-control-sm text-end"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Date Settlement" HeaderStyle-CssClass="bg-primary text-white">
                            <ItemTemplate>
                                <asp:TextBox ID="TxtRowSettlementDate" runat="server" Text='<%# Eval("SettlementDate") %>' TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Mode of Payment" HeaderStyle-CssClass="bg-primary text-white">
                            <ItemTemplate>
                                <asp:DropDownList ID="DdlSettlementPaymentMode" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle CssClass="removeGridFooterBorder" />
                </asp:GridView>
            </div>
        </div>
        <hr/>
                        <div class="text-center">
                    <div class="row p-2">
                        <div class="col-12">
                            
                            <asp:Button ID="BtnSave" runat="server" Text="Save" OnClick="BtnSave_Click" class="btn btn-primary btn-sm" />
                            <asp:Button ID="BtnReset" runat="server" Text="Reset" OnClick="BtnReset_Click" class="btn btn-secondary btn-sm" />
                        </div>
                    </div>
                </div>
    </main>
</asp:Content>

