<%@ Page Title="Tài khoản của bạn" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Account.aspx.cs" Inherits="BookStore.Account" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <style>
    .account-container {
      max-width: 400px;
      margin: 10px auto;
      background: #fff;
      padding: 30px;
      border-radius: 8px;
      box-shadow: 0 0 10px rgba(0,0,0,0.1);
      font-family: Arial, sans-serif;
    }

    .account-container h2 {
      text-align: center;
      margin-bottom: 20px;
    }

    .account-container label {
      display: block;
      margin-top: 10px;
      font-weight: bold;
    }

    .account-container input[type="text"],
    .account-container input[type="email"],
    .account-container input[type="tel"],
    .account-container input[type="date"] {
      width: 100%;
      padding: 10px 12px;
      margin-top: 4px;
      border: 1px solid #ccc;
      border-radius: 4px;
      box-sizing: border-box;
    }

    .account-container input[type="submit"],
    .account-container asp\:Button {
      margin-top: 15px;
      width: 100%;
      background-color: #28a745;
      color: white;
      padding: 10px;
      border: none;
      font-weight: bold;
      border-radius: 4px;
      cursor: pointer;
    }

    .account-container .logout-btn {
      background-color: #dc3545;
    }

    .account-container .message {
      text-align: center;
      margin-top: 15px;
      color: green;
    }

    .error {
      color: red;
      font-size: 12px;
      margin-top: 2px;
      min-height: 14px;
    }
  </style>

  <div class="account-container">
    <h2>Thông tin tài khoản</h2>

    <label>Họ tên</label>
    <input type="text" id="txtHoTen" runat="server" />
    <div class="error"><asp:Label ID="errHoTen" runat="server" /></div>

    <label>Số điện thoại</label>
    <input type="tel" id="txtSDT" runat="server" />
    <div class="error"><asp:Label ID="errSDT" runat="server" /></div>

    <label>Email</label>
    <input type="email" id="txtEmail" runat="server" />
    <div class="error"><asp:Label ID="errEmail" runat="server" /></div>

    <label>Ngày sinh</label>
    <input type="date" id="txtNgaySinh" runat="server" />
    <div class="error"><asp:Label ID="errNgaySinh" runat="server" /></div>

    <label>Địa chỉ</label>
    <input type="text" id="txtDiaChi" runat="server" />
    <div class="error"><asp:Label ID="errDiaChi" runat="server" /></div>

    <asp:Button ID="btnCapNhat" runat="server" Text="Cập nhật thông tin" OnClick="btnCapNhat_Click" />

    <asp:Button ID="btnDangXuat" runat="server" Text="Đăng xuất" CssClass="logout-btn" OnClick="btnDangXuat_Click" />

    <asp:Label ID="lblMessage" runat="server" CssClass="message" />
  </div>
</asp:Content>
