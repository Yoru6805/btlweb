<%@ Page Title="Đặt Hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DatHang.aspx.cs" Inherits="BookStore.DatHang" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .form-group { margin-bottom: 15px; }
        .form-label { font-weight: bold; }
        .form-control { width: 100%; padding: 8px; }
        .submit-btn { background-color: #ff0000; color: white; padding: 10px 20px; border: none; cursor: pointer; }
        .submit-btn:hover { background-color: #cc0000; }
        .info-box { background-color: #e6ffe6; padding: 10px; border-left: 4px solid #00cc00; }
    </style>

    <h2>Thông tin đặt hàng</h2>
    <div class="form-group">
        <label class="form-label">Họ và tên *</label>
        <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" required></asp:TextBox>
    </div>
    <div class="form-group">
        <label class="form-label">Địa chỉ email *</label>
        <asp:TextBox ID="txtDiaChi" runat="server" CssClass="form-control" required></asp:TextBox>
    </div>
    <div class="form-group">
        <label class="form-label">Số điện thoại *</label>
        <asp:TextBox ID="txtSDT" runat="server" CssClass="form-control" required></asp:TextBox>
    </div>
    <div class="form-group">
        <label class="form-label">Tỉnh/Thành phố *</label>
        <asp:DropDownList ID="ddlTinhThanhPho" runat="server" CssClass="form-control">
            <asp:ListItem Value="">Chọn Tỉnh/Thành phố</asp:ListItem>
            <asp:ListItem Value="Hà Nội">Hà Nội</asp:ListItem>
            <asp:ListItem Value="TP.HCM">TP.HCM</asp:ListItem>
        </asp:DropDownList>
    </div>
    <div class="form-group">
        <label class="form-label">Xã/Phường/Thị trấn *</label>
        <asp:DropDownList ID="ddlXaPhuong" runat="server" CssClass="form-control">
            <asp:ListItem Value="">Chọn Xã/Phường</asp:ListItem>
            
        </asp:DropDownList>
    </div>
    <div class="form-group">
        <label class="form-label">Ghi chú đơn hàng (tùy chọn)</label>
        <asp:TextBox ID="txtGhiChu" runat="server" CssClass="form-control" TextMode="Multiline" Rows="3"></asp:TextBox>
    </div>
    <div class="form-group">
        <asp:CheckBox ID="chkGiaoHangDiaChiKhac" runat="server" Text="Giao hàng đến địa chỉ khác?" />
    </div>
    <div class="info-box">
        <p>Đơn hàng của bạn</p>
    <asp:Repeater ID="rptCartItems" runat="server">
        <ItemTemplate>
            <p><strong>Sản phẩm:</strong> <%# Eval("TenSach") %></p>
            <p><strong>Số lượng:</strong> <%# Eval("SoLuong") %></p>
            <p><strong>Đơn giá:</strong> <%# Eval("DonGia", "{0:N0}") %> đ</p>
            <p><strong>Thành tiền:</strong> <%# Eval("ThanhTien", "{0:N0}") %> đ</p>
            <hr />
        </ItemTemplate>
    </asp:Repeater>
    <b>Tổng cộng:</b> <asp:Label ID="lblTongTien" runat="server" Text=""></asp:Label>

    <p>Mã đơn hàng sẽ được thông báo sau khi hoàn tất đơn hàng.</p>
    </div>
    <asp:Button ID="btnThanhToan" runat="server" Text="Đặt hàng" CssClass="submit-btn" OnClick="btnThanhToan_Click" />
</asp:Content>
