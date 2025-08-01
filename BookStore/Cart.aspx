<%@ Page Title="Giỏ Hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="BookStore.Cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <style>
    .cart-container {
      max-width: 800px;
      margin: 20px auto;
      background: #fff;
      padding: 30px;
      border-radius: 8px;
      box-shadow: 0 0 10px rgba(0,0,0,0.1);
      font-family: Arial, sans-serif;
    }

    .cart-container h2 {
      text-align: center;
      margin-bottom: 20px;
    }

    .cart-table {
      width: 100%;
      border-collapse: collapse;
      margin-bottom: 20px;
    }

    .cart-table th, .cart-table td {
      border: 1px solid #ddd;
      padding: 8px 12px;
      text-align: center;
    }

    .cart-table th {
      background-color: #5b75f9;
      color: white;
    }

    .total {
      text-align: right;
      font-weight: bold;
      font-size: 18px;
      margin-top: 10px;
    }

    .btn-checkout {
      display: block;
      width: 200px;
      margin: 20px auto 0 auto;
      padding: 10px;
      background: #5b75f9;
      color: white;
      text-align: center;
      text-decoration: none;
      border-radius: 4px;
    }

    .qty-btn {
      margin: 0 5px;
      padding: 2px 8px;
      background: #5b75f9;
      color: #fff;
      border: none;
      border-radius: 4px;
      cursor: pointer;
    }
  </style>

  <div class="cart-container">
    <h2>GIỎ HÀNG</h2>

    <asp:GridView ID="gvCart" runat="server" CssClass="cart-table" AutoGenerateColumns="False" OnRowCommand="gvCart_RowCommand">
      <Columns>
        <asp:TemplateField HeaderText="Chọn">
          <ItemTemplate>
            <asp:CheckBox ID="chkChon" runat="server" Checked="true" AutoPostBack="true" OnCheckedChanged="chkChon_CheckedChanged" />
          </ItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="TenSach" HeaderText="Tên Sách" />
        
        <asp:TemplateField HeaderText="Số Lượng">
          <ItemTemplate>
            <asp:LinkButton ID="btnGiam" runat="server" CommandName="Giam" CommandArgument='<%# Container.DataItemIndex %>' CssClass="qty-btn">-</asp:LinkButton>
            <%# Eval("SoLuong") %>
            <asp:LinkButton ID="btnTang" runat="server" CommandName="Tang" CommandArgument='<%# Container.DataItemIndex %>' CssClass="qty-btn">+</asp:LinkButton>
          </ItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="DonGia" HeaderText="Đơn Giá" DataFormatString="{0:N0}" />
        <asp:BoundField DataField="ThanhTien" HeaderText="Thành Tiền" DataFormatString="{0:N0}" />

        <asp:TemplateField HeaderText="Xóa">
          <ItemTemplate>
            <asp:LinkButton ID="btnXoa" runat="server" CommandName="Xoa" CommandArgument='<%# Container.DataItemIndex %>'>Xóa</asp:LinkButton>
          </ItemTemplate>
        </asp:TemplateField>
      </Columns>
    </asp:GridView>

    <div class="total">
      Tổng cộng: <asp:Label ID="lblTongTien" runat="server" Text="0"></asp:Label> đ
    </div>

    <asp:Button ID="btnThanhToan" runat="server" Text="Thanh toán" CssClass="btn-checkout" OnClick="btnThanhToan_Click" />

  </div>
</asp:Content>
