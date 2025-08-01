<%@ Page Title="Đăng ký" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="BookStore.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <style>
    body {
      background-color: #f0f0f0;
      font-family: Arial, sans-serif;
    }

    .form-container {
      max-width: 400px;
      margin: 10px auto;
      background: #fff;
      padding: 30px;
      border-radius: 8px;
      box-shadow: 0 0 10px rgba(0,0,0,0.1);
    }

    .form-container h2 {
      text-align: center;
      margin-bottom: 20px;
    }

    .form-container label {
      display: block;
      margin-top: 10px;
      font-weight: bold;
    }

    .form-container input[type="text"],
    .form-container input[type="password"],
    .form-container input[type="email"],
    .form-container input[type="tel"],
    .form-container input[type="date"] {
      width: 100%;
      padding: 10px 12px;
      margin-top: 4px;
      border: 1px solid #ccc;
      border-radius: 4px;
      box-sizing: border-box;
    }

    .form-container .error {
      color: red;
      font-size: 12px;
      margin-top: 2px;
      min-height: 14px;
    }

    .form-container input[type="submit"],
    .form-container asp\:Button {
      margin-top: 15px;
      width: 100%;
      background-color: #5b75f9;
      color: white;
      padding: 10px;
      border: none;
      font-weight: bold;
      border-radius: 4px;
      cursor: pointer;
    }

    .form-container p {
      text-align: center;
      margin-top: 15px;
    }

    .form-container a {
      color: #5b75f9;
      text-decoration: none;
    }

    .form-container a:hover {
      text-decoration: underline;
    }

    @media (max-width: 500px) {
  .form-container {
    padding: 20px;
  }
  .form-container input {
    font-size: 16px;
  }
}
  </style>

  <div class="form-container">
    <h2>Đăng ký tài khoản</h2>

    <label>Tên đăng nhập</label>
    <input type="text" id="txtUsername" runat="server" />
    <div class="error"><asp:Label ID="errUsername" runat="server" /></div>

    <label>Mật khẩu</label>
    <input type="password" id="txtPassword" runat="server" />
    <div class="error"><asp:Label ID="errPassword" runat="server" /></div>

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

    <asp:Button ID="btnDangKy" runat="server" Text="Đăng ký" CssClass="submit-btn" OnClick="btnDangKy_Click" />

    <p>Bạn đã có tài khoản? <a href="Login.aspx">Đăng nhập</a></p>
  </div>
</asp:Content>