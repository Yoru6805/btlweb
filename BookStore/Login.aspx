<%@ Page Title="Đăng nhập" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="BookStore.Login" %>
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
  </style>
  <div class="form-container">
    <h2>Đăng nhập</h2>
<label>Tên đăng nhập</label>
<input type="text" id="txtUsername" runat="server" />
<div class="error"><asp:Label ID="errUsername" runat="server" /></div>

<label>Mật khẩu</label>
<input type="password" id="txtPassword" runat="server" />
<div class="error"><asp:Label ID="errPassword" runat="server" /></div>

<asp:Button ID="btnDangNhap" runat="server" Text="Đăng nhập" OnClick="btnDangNhap_Click" />
      <asp:Label ID="lblTest" runat="server" ForeColor="Red"></asp:Label>

    <p>Bạn chưa có tài khoản? <a href="Register.aspx">Đăng ký</a></p>
  </div>
</asp:Content>