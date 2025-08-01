<%@ Page Title="Danh sách đơn hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderSummary.aspx.cs" Inherits="BookStore.OrderSummary" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <style>
    .order-wrapper {
      max-width: 1200px;
      margin: 40px auto;
      background: #fff;
      padding: 30px;
      border-radius: 10px;
      box-shadow: 0 0 10px rgba(0,0,0,0.1);
      font-family: 'Segoe UI', sans-serif;
    }

    .order-header {
      font-size: 26px;
      font-weight: bold;
      color: #007bff;
      margin-bottom: 20px;
      text-align: center;
    }

    .order-grid {
      width: 100%;
      border-collapse: collapse;
    }

    .order-grid th, .order-grid td {
      border: 1px solid #ddd;
      padding: 12px;
      font-size: 14px;
      text-align: center;
    }

    .order-grid th {
      background-color: #007bff;
      color: white;
    }

    .status-label {
      padding: 4px 10px;
      border-radius: 20px;
      font-size: 13px;
      font-weight: bold;
      display: inline-block;
    }

    .status-confirmed { background-color: #ffc107; color: black; }
    .status-shipping { background-color: #17a2b8; color: white; }
    .status-done { background-color: #28a745; color: white; }
    .status-error { background-color: #dc3545; color: white; }

    .order-note {
      margin-top: 25px;
      text-align: center;
      font-style: italic;
      color: #555;
    }
  </style>

  <div class="order-wrapper">
    <div class="order-header">📦 Danh sách đơn hàng</div>

    <asp:GridView ID="gvOrderSummary" runat="server" CssClass="order-grid" AutoGenerateColumns="False">
      <Columns>
        <asp:BoundField DataField="MaDon" HeaderText="Mã Đơn" />
        <asp:BoundField DataField="DiaChi" HeaderText="Địa Chỉ" />
        <asp:BoundField DataField="SanPhamStr" HeaderText="Sản Phẩm" HtmlEncode="False" />
        <asp:BoundField DataField="SoLuong" HeaderText="SL" />
        <asp:BoundField DataField="GiaTri" HeaderText="Giá Trị" DataFormatString="{0:N0}" />
        <asp:TemplateField HeaderText="Trạng Thái">
          <ItemTemplate>
            <%# GetStatusLabel(Eval("TrangThai").ToString()) %>
          </ItemTemplate>
        </asp:TemplateField>
      </Columns>
    </asp:GridView>

    <div class="order-note">
      Tổng cộng: <asp:Label ID="lblTongTien" runat="server" Text="0"></asp:Label> đ
    </div>
  </div>
</asp:Content>
