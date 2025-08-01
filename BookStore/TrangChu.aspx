<%@ Page Title="Trang Chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="BookStore.TrangChu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- ✅ Banner -->
    <div class="banner-wrapper">
        <img src="Images/Banner.png" alt="Banner" class="banner-img" />
    </div>

    <!-- ✅ Tiêu đề danh mục -->
    <h2 id="lblCurrentCategory" class="category-title"></h2>

    <!-- ✅ Danh sách sách sẽ được render tại đây -->
    <div id="book-list" class="book-list"></div>

    <style>
        /* Banner CSS */
        .banner-wrapper {
            width: 85%;
            margin: 0 auto 30px auto;
            text-align: center;
        }

        .banner-img {
            max-width: 100%;
            height: auto;
            border-radius: 8px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.2);
        }

        .category-title {
            font-size: 20px;
            font-weight: bold;
            margin-bottom: 20px;
            text-align: center;
            display: block;
            color: #333;
        }

        .book-list {
            display: flex;
            flex-wrap: wrap;
            gap: 20px;
            justify-content: center;
        }

        .book-card {
            width: 180px;
            border: 1px solid #ddd;
            border-radius: 8px;
            padding: 10px;
            box-shadow: 2px 2px 5px rgba(0,0,0,0.1);
            text-align: center;
            position: relative;
            background-color: white;
            text-decoration: none;
            color: inherit;
        }

        .book-img {
            width: 100%;
            height: 220px;
            object-fit: cover;
            margin-bottom: 10px;
        }

        .discount-badge {
            position: absolute;
            top: 8px;
            left: 8px;
            background-color: red;
            color: white;
            padding: 4px 6px;
            border-radius: 50%;
            font-size: 12px;
        }

        .old-price {
            text-decoration: line-through;
            color: gray;
            margin-right: 6px;
        }

        .new-price {
            font-weight: bold;
            color: red;
        }

        .category {
            color: #555;
            font-size: 12px;
            margin-bottom: 4px;
            text-transform: uppercase;
        }
    </style>

    <!-- ✅ Gọi API và render sách -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script>
        $(function () {
            const params = new URLSearchParams(window.location.search);
            const category = params.get('cat');
            const search = params.get('q');

            // Tạo query string cho API
            let queryParams = [];
            if (category) queryParams.push('category=' + encodeURIComponent(category));
            if (search) queryParams.push('search=' + encodeURIComponent(search));

            let apiUrl = '/api/books';
            if (queryParams.length > 0) apiUrl += '?' + queryParams.join('&');

            $.ajax({
                url: apiUrl,
                method: 'GET',
                success: function (books) {
                    let title = 'Tất cả sách';
                    if (category && search) {
                        title = 'Danh mục: ' + category + ' | Kết quả: ' + search;
                    } else if (category) {
                        title = 'Danh mục: ' + category;
                    } else if (search) {
                        title = 'Kết quả tìm kiếm: ' + search;
                    }

                    $('#lblCurrentCategory').text(title);

                    let html = '';
                    books.forEach(book => {
                        html += `
                            <a href='ChiTietSanPham.aspx?img=${book.ImageUrl}' class="book-card">
                                <div class="discount-badge">-${book.DiscountPercent}%</div>
                                <img class="book-img" src='${book.ImageUrl}' alt="Book Cover" />
                                <p class="category">${book.Category}</p>
                                <h3>${book.Title}</h3>
                                <p class="price">
                                    <span class="old-price">${numberWithCommas(book.OldPrice)} VNĐ</span>
                                    <span class="new-price">${numberWithCommas(book.NewPrice)} VNĐ</span>
                                </p>
                            </a>
                        `;
                    });

                    $('#book-list').html(html);
                },
                error: function (err) {
                    console.error(err);
                }
            });
        });

        // Format số có dấu ,
        function numberWithCommas(x) {
            return x.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
        }
    </script>

</asp:Content>
