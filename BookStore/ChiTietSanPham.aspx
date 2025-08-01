<%@ Page Title="Chi Tiết Sản Phẩm" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChiTietSanPham.aspx.cs" Inherits="BookStore.ChiTietSanPham" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="product-detail-container">

        <!-- Hình ảnh + Badge -->
        <div class="product-image-wrapper">
            <img id="bookImg" src="#" alt="Book Cover" class="product-image" />
            <span id="bookDiscount" class="discount-badge">-0%</span>
        </div>

        <!-- Thông tin chi tiết -->
        <div class="product-info-wrapper">
            <h1 id="bookTitle" class="product-title">Tên sách</h1>

            <div class="price-block">
                <span class="old-price"><span id="bookOldPrice">0</span> VNĐ</span>
                <span class="new-price"><span id="bookNewPrice">0</span> VNĐ</span>
            </div>

            <table class="info-table">
                <tr><td> Thể loại:</td><td><span id="bookCategory"></span></td></tr>
                <tr><td> Tác giả:</td><td><span id="bookAuthor"></span></td></tr>
                <tr><td> Nhà XB:</td><td><span id="bookPublisher"></span></td></tr>
                <tr><td> Năm XB:</td><td><span id="bookPublishYear"></span></td></tr>
                <tr><td> Ngôn ngữ:</td><td><span id="bookLanguage"></span></td></tr>
                <tr><td> Số trang:</td><td><span id="bookPageCount"></span></td></tr>
            </table>

            <p id="bookDescription" class="book-description"></p>

            <div class="quantity-cart-wrapper">
                <div class="quantity-group">
                    <button type="button" id="btnDecrease" class="qty-btn">-</button>
                    <input type="number" id="quantity" value="1" min="1" class="qty-input" />
                    <button type="button" id="btnIncrease" class="qty-btn">+</button>
                </div>
                <button id="btnAddToCart" class="add-to-cart-btn">
                    Thêm vào giỏ hàng
                </button>
                <button id="btnCheckoutNow" class="checkout-now-btn">
                    Thanh toán ngay
                </button>
            </div>
        </div>

    </div>

    <!-- STYLE -->
    <style>
        .product-detail-container {
            display: flex;
            flex-wrap: wrap;
            max-width: 1200px;
            margin: 50px auto;
            gap: 50px;
        }

        .product-image-wrapper {
            flex: 1;
            min-width: 300px;
            position: relative;
        }

        .product-image {
            width: 100%;
            border-radius: 10px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
        }

        .discount-badge {
            position: absolute;
            top: 10px;
            left: 10px;
            background: crimson;
            color: #fff;
            padding: 8px 12px;
            border-radius: 50%;
            font-weight: bold;
            font-size: 14px;
        }

        .product-info-wrapper {
            flex: 2;
            min-width: 300px;
        }

        .product-title {
            font-size: 28px;
            color: #222;
            margin-bottom: 20px;
            font-weight: 700;
        }

        .price-block {
            margin-bottom: 20px;
        }

        .old-price {
            text-decoration: line-through;
            color: #999;
            margin-right: 12px;
            font-size: 18px;
        }

        .new-price {
            color: #E91E63;
            font-weight: bold;
            font-size: 26px;
        }

        .info-table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 30px;
            font-size: 16px;
        }

        .info-table td {
            padding: 8px 0;
            vertical-align: top;
            color: #555;
        }

        .info-table td:first-child {
            width: 150px;
            font-weight: 600;
        }

        .book-description {
            line-height: 1.6;
            color: #444;
            margin-bottom: 30px;
            white-space: pre-line;
        }

        .quantity-cart-wrapper {
            display: flex;
            align-items: center;
            gap: 20px;
        }

        .quantity-group {
            display: flex;
            align-items: center;
            border: 1px solid #ccc;
            border-radius: 6px;
            overflow: hidden;
        }

        .qty-btn {
            background: #f0f0f0;
            border: none;
            padding: 10px 15px;
            cursor: pointer;
            font-size: 18px;
        }

        .qty-input {
            width: 60px;
            text-align: center;
            border: none;
            outline: none;
        }

        .add-to-cart-btn {
            background: #4CAF50;
            color: white;
            border: none;
            padding: 14px 30px;
            border-radius: 6px;
            font-size: 16px;
            cursor: pointer;
            transition: background 0.3s ease;
        }

        .add-to-cart-btn:hover {
            background: #45a049;
        }

        .checkout-now-btn {
            background: #FF5722;
            color: white;
            border: none;
            padding: 14px 30px;
            border-radius: 6px;
            font-size: 16px;
            cursor: pointer;
            transition: background 0.3s ease;
        }

        .checkout-now-btn:hover {
            background: #e64a19;
        }

        @media (max-width: 768px) {
            .product-detail-container {
                flex-direction: column;
            }
            .product-image {
                max-width: 100%;
            }
        }
    </style>

    <!-- SCRIPT (API + xử lý) -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <!-- ✅ Gán biến đăng nhập -->
    <script>
        var isLoggedIn = <%= Session["User"] != null ? "true" : "false" %>;
    </script>

    <script>
        $(function () {
            const params = new URLSearchParams(window.location.search);
            const img = params.get("img");
            let currentBook = null;

            if (img) {
                $.ajax({
                    url: "/api/books",
                    method: "GET",
                    data: { img: img },
                    success: function (book) {
                        if (book) {
                            currentBook = book;
                            $("#bookImg").attr("src", book.ImageUrl);
                            $("#bookDiscount").text("-" + book.DiscountPercent + "%");
                            $("#bookTitle").text(book.Title);
                            $("#bookOldPrice").text(book.OldPrice.toLocaleString());
                            $("#bookNewPrice").text(book.NewPrice.toLocaleString());
                            $("#bookCategory").text(book.Category);
                            $("#bookAuthor").text(book.Author);
                            $("#bookPublisher").text(book.Publisher);
                            $("#bookPublishYear").text(book.PublishYear);
                            $("#bookLanguage").text(book.Language);
                            $("#bookPageCount").text(book.PageCount);
                            $("#bookDescription").text(book.Description);
                        } else {
                            $("#bookTitle").text("Không tìm thấy sách!");
                        }
                    }
                });
            }

            $("#btnIncrease").click(() => {
                let qty = parseInt($("#quantity").val()) || 1;
                $("#quantity").val(qty + 1);
            });

            $("#btnDecrease").click(() => {
                let qty = parseInt($("#quantity").val()) || 1;
                if (qty > 1) $("#quantity").val(qty - 1);
            });

            $("#btnAddToCart").click(() => {
                if (!isLoggedIn) {
                    alert("Bạn chưa đăng nhập!");
                    return;
                }

                const qty = parseInt($("#quantity").val()) || 1;
                if (!currentBook) {
                    alert("Không có sách để thêm!");
                    return;
                }

                alert("Đã thêm vào giỏ hàng!");
                window.location.href = "Cart.aspx?img=" + encodeURIComponent(currentBook.ImageUrl) + "&qty=" + qty;
            });

            $("#btnCheckoutNow").click(() => {
                if (!isLoggedIn) {
                    alert("Bạn chưa đăng nhập!");
                    return;
                }

                const qty = parseInt($("#quantity").val()) || 1;
                if (!currentBook) {
                    alert("Không có sách để đặt hàng!");
                    return;
                }

                alert("Chuyển sang đặt hàng!");
                window.location.href = "DatHang.aspx?img=" + encodeURIComponent(currentBook.ImageUrl) + "&qty=" + qty;
            });
        });
    </script>

</asp:Content>
