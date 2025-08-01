<%@ Page Title="Liên hệ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="BookStore.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">
        <h2 id="title"><%: Title %></h2>
        <h3>Thông tin liên hệ của Nhà Sách</h3>

        <address>
            <strong>Địa chỉ:</strong><br />
            123 Đường A, Xã B,<br />
            Quận C, TP. Hà Nội<br />
        </address>

        <address>
            <strong>Điện thoại:</strong> 0123 456 789<br />
            <strong>Email hỗ trợ:</strong> <a href="mailto:support@nhasachviet.vn">support@mdhdbookstore.vn</a><br />
            <strong>Email kinh doanh:</strong> <a href="mailto:sales@nhasachviet.vn">sales@mdhdbookstore.vn</a><br />
        </address>

        <address>
            <strong>Thời gian làm việc:</strong><br />
            Thứ 2 - Thứ 6: 8:00 - 17:00<br />
            Thứ 7: 8:00 - 12:00<br />
            Chủ nhật: Nghỉ<br />
        </address>
    </main>
</asp:Content>

