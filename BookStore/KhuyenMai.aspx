<%@ Page Title="Khuyến mãi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="KhuyenMai.aspx.cs" Inherits="BookStore.KhuyenMai" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <style>
    .promo-header {
      text-align: center;
      margin: 30px 0;
    }

    .promo-header h2 {
      color: #e63946;
      font-size: 30px;
      margin-bottom: 10px;
    }

    .promo-header p {
      color: #ff6f00;
      font-weight: bold;
      font-size: 18px;
    }

    .promo-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(270px, 1fr));
      gap: 20px;
      padding: 20px;
    }

    .promo-card {
      background: #fff8e1;
      border-radius: 10px;
      box-shadow: 0 2px 10px rgba(0,0,0,0.1);
      padding: 20px;
      transition: 0.3s;
      border: 1px solid #f2c94c;
    }

    .promo-card:hover {
      transform: translateY(-4px);
    }

    .promo-title {
      font-size: 16px;
      font-weight: bold;
      margin-bottom: 5px;
      color: #d84315;
    }

    .promo-info {
      font-size: 14px;
      margin-bottom: 8px;
      color: #555;
    }

    .promo-discount {
      font-weight: bold;
      color: #e53935;
      margin-bottom: 10px;
    }

    .promo-btn {
      display: inline-block;
      padding: 8px 12px;
      background: #e63946;
      color: white;
      border-radius: 6px;
      text-decoration: none;
      font-size: 14px;
      font-weight: bold;
    }

    .promo-note {
      text-align: center;
      margin: 30px;
      font-size: 17px;
      color: #d84315;
      font-weight: bold;
    }
  </style>

  <div class="promo-header">
    <h2>🔥 ƯU ĐÃI HẤP DẪN MỖI NGÀY</h2>
    <p>Không mua là tiếc, săn ngay hôm nay!</p>
  </div>

  <div class="promo-grid">
    <%-- Ví dụ lặp mã khuyến mãi từ C# --%>
    <asp:Repeater ID="rptKhuyenMai" runat="server">
      <ItemTemplate>
        <div class="promo-card">
          <div class="promo-title"><%# Eval("TenSach") %></div>
          <div class="promo-info">Tác giả: <%# Eval("TacGia") %></div>
          <div class="promo-info">Giá gốc: <%# Eval("GiaGoc", "{0:N0}") %> đ</div>
          <div class="promo-discount">🔥 Giá KM: <%# Eval("GiaKhuyenMai", "{0:N0}") %> đ (-<%# Eval("TiLeGiam", "{0:P0}") %>)</div>
          <a href="#" class="promo-btn">Lấy mã</a>
        </div>
      </ItemTemplate>
    </asp:Repeater>
  </div>

  <div class="promo-note">
    ⚡ Số lượng có hạn – Săn càng sớm càng có lợi!
  </div>
</asp:Content>
