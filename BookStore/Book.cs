using System;
using System.Collections.Generic;

namespace BookStore
{
    public class Book
    {
        public string Title { get; set; }
        public string Category { get; set; }
        public string ImageUrl { get; set; }
        public decimal OldPrice { get; set; }
        public int DiscountPercent { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public int PublishYear { get; set; }
        public string Language { get; set; }
        public int PageCount { get; set; }
        public string Description { get; set; }

        public decimal NewPrice => OldPrice * (100 - DiscountPercent) / 100;
    }

    public static class BookData
    {
        public static List<Book> GetBooks()
        {
            return new List<Book>
            {
                new Book {
                    Title = "Trưởng Thành Đôi Khi Cũng Khóc",
                    Category = "SÁCH TÂM LÝ - KỸ NĂNG",
                    ImageUrl = "/Images/sach01.jpg",
                    OldPrice = 116000,
                    DiscountPercent = 12,
                    Author = "Tác giả A",
                    Publisher = "NXB Trẻ",
                    PublishYear = 2023,
                    Language = "Tiếng Việt",
                    PageCount = 200,
                    Description = "Cuốn sách mang đến bài học trưởng thành, đối mặt với khó khăn và tìm thấy sự mạnh mẽ."
                },
                new Book {
                    Title = "Minh Triết Về Nỗi Sợ",
                    Category = "SÁCH TÂM LÝ - KỸ NĂNG",
                    ImageUrl = "/Images/sach02.jpg",
                    OldPrice = 109000,
                    DiscountPercent = 20,
                    Author = "Tác giả B",
                    Publisher = "NXB Văn Học",
                    PublishYear = 2024,
                    Language = "Tiếng Việt",
                    PageCount = 180,
                    Description = "Khơi gợi góc khuất tâm trí, hiểu nỗi sợ và biến nó thành động lực."
                },
                new Book {
                    Title = "Cậu Đừng Khóc...",
                    Category = "SÁCH VĂN HỌC",
                    ImageUrl = "/Images/sach03.jpg",
                    OldPrice = 102000,
                    DiscountPercent = 20,
                    Author = "Tác giả C",
                    Publisher = "NXB Kim Đồng",
                    PublishYear = 2023,
                    Language = "Tiếng Việt",
                    PageCount = 250,
                    Description = "Câu chuyện nhẹ nhàng về tuổi trẻ, giọt nước mắt trở thành hy vọng."
                },
                new Book {
                    Title = "Kinh Niên Lưu Ảnh",
                    Category = "SÁCH VĂN HỌC",
                    ImageUrl = "/Images/sach04.jpg",
                    OldPrice = 139000,
                    DiscountPercent = 20,
                    Author = "Tác giả D",
                    Publisher = "NXB Hội Nhà Văn",
                    PublishYear = 2023,
                    Language = "Tiếng Việt",
                    PageCount = 220,
                    Description = "Những thước phim lưu giữ ký ức, tuổi trẻ và tình yêu."
                },
                new Book {
                    Title = "15 Nguyên Tắc Vàng...",
                    Category = "SÁCH TÂM LÝ - KỸ NĂNG",
                    ImageUrl = "/Images/sach05.jpg",
                    OldPrice = 179000,
                    DiscountPercent = 20,
                    Author = "Tác giả E",
                    Publisher = "NXB Tổng Hợp",
                    PublishYear = 2023,
                    Language = "Tiếng Việt",
                    PageCount = 300,
                    Description = "15 nguyên tắc phát triển bản thân giúp bạn thành công hơn mỗi ngày."
                },
                new Book {
                    Title = "Tìm Tôi Trong Một Tinh Cầu Khác",
                    Category = "SÁCH TÂM LÝ - KỸ NĂNG",
                    ImageUrl = "/Images/sach06.jpg",
                    OldPrice = 125000,
                    DiscountPercent = 20,
                    Author = "Tác giả F",
                    Publisher = "NXB Văn Học",
                    PublishYear = 2024,
                    Language = "Tiếng Việt",
                    PageCount = 240,
                    Description = "Một hành trình tìm kiếm bản ngã giữa vũ trụ rộng lớn."
                },
                new Book {
                    Title = "BTS – Những Bước Chân Chinh Phục Thế Giới",
                    Category = "SÁCH TIỂU SỬ - HỒI KÝ",
                    ImageUrl = "/Images/sach07.jpg",
                    OldPrice = 129000,
                    DiscountPercent = 20,
                    Author = "Tác giả G",
                    Publisher = "NXB Thế Giới",
                    PublishYear = 2023,
                    Language = "Tiếng Việt",
                    PageCount = 190,
                    Description = "Câu chuyện hành trình vươn ra thế giới của nhóm nhạc BTS."
                },
                new Book {
                    Title = "Sau Ánh Hào Quang",
                    Category = "SÁCH TÂM LÝ - KỸ NĂNG",
                    ImageUrl = "/Images/sach08.jpg",
                    OldPrice = 81000,
                    DiscountPercent = 20,
                    Author = "Tác giả H",
                    Publisher = "NXB Trẻ",
                    PublishYear = 2022,
                    Language = "Tiếng Việt",
                    PageCount = 180,
                    Description = "Những bài học quý giá ẩn sau sự nổi tiếng và thành công."
                },
                new Book {
                    Title = "Đừng Để Sự Mẫn Cảm Làm Hại Bạn",
                    Category = "SÁCH TÂM LÝ - KỸ NĂNG",
                    ImageUrl = "/Images/sach09.jpg",
                    OldPrice = 109000,
                    DiscountPercent = 20,
                    Author = "Tác giả I",
                    Publisher = "NXB Phụ Nữ",
                    PublishYear = 2023,
                    Language = "Tiếng Việt",
                    PageCount = 200,
                    Description = "Học cách kiểm soát cảm xúc và sự nhạy cảm để sống an yên."
                },
                new Book {
                    Title = "Vì Con Gái Tôi Có Thể Đánh Bại Cả Ma Vương",
                    Category = "SÁCH LIGHT NOVEL",
                    ImageUrl = "/Images/sach10.jpg",
                    OldPrice = 102000,
                    DiscountPercent = 20,
                    Author = "Tác giả J",
                    Publisher = "NXB Kim Đồng",
                    PublishYear = 2023,
                    Language = "Tiếng Việt",
                    PageCount = 320,
                    Description = "Một câu chuyện phiêu lưu đầy cảm xúc về tình cha con."
                },
                new Book {
                    Title = "Ma Quỷ Loạn Cõi Trần",
                    Category = "SÁCH VĂN HỌC",
                    ImageUrl = "/Images/sach11.jpg",
                    OldPrice = 129000,
                    DiscountPercent = 15,
                    Author = "Tác giả K",
                    Publisher = "NXB Văn Học",
                    PublishYear = 2025,
                    Language = "Tiếng Việt",
                    PageCount = 280,
                    Description = "Những mảng tối ẩn sâu trong lòng người giữa cõi đời nhiễu nhương."
                },
                new Book {
                    Title = "Hoàng Tử Bé-Phiên Bản Tô Màu Văn Hóa Việt Nam",
                    Category = "SÁCH VĂN HỌC",
                    ImageUrl = "/Images/sach12.jpg",
                    OldPrice = 129000,
                    DiscountPercent = 15,
                    Author = "Antoine de Saint-Exupéry",
                    Publisher = "NXB Kim Đồng",
                    PublishYear = 2025,
                    Language = "Tiếng Việt",
                    PageCount = 100,
                    Description = "Phiên bản đặc biệt tô màu gắn với văn hóa Việt Nam."
                },
                new Book {
                    Title = "Nỗ Lực Từng Chút, Ngòi Bút Nở Hoa",
                    Category = "SÁCH VĂN HỌC",
                    ImageUrl = "/Images/sach13.jpg",
                    OldPrice = 159000,
                    DiscountPercent = 15,
                    Author = "Tác giả L",
                    Publisher = "NXB Trẻ",
                    PublishYear = 2025,
                    Language = "Tiếng Việt",
                    PageCount = 220,
                    Description = "Hành trình viết lách đầy cảm hứng, gieo mầm cho ước mơ."
                },
                new Book {
                    Title = "Quý Ngài Ronaphee",
                    Category = "SÁCH VĂN HỌC",
                    ImageUrl = "/Images/sach14.jpg",
                    OldPrice = 175000,
                    DiscountPercent = 15,
                    Author = "Tác giả M",
                    Publisher = "NXB Văn Học",
                    PublishYear = 2025,
                    Language = "Tiếng Việt",
                    PageCount = 280,
                    Description = "Một câu chuyện bí ẩn và lôi cuốn về Quý Ngài Ronaphee."
                },
                new Book {
                    Title = "Đặt Xuống Bộn Bề Thu Lại An Nhiên",
                    Category = "SÁCH VĂN HỌC",
                    ImageUrl = "/Images/sach15.jpg",
                    OldPrice = 85000,
                    DiscountPercent = 10,
                    Author = "Tác giả N",
                    Publisher = "NXB Trẻ",
                    PublishYear = 2025,
                    Language = "Tiếng Việt",
                    PageCount = 180,
                    Description = "Cuốn sách giúp bạn tìm lại sự bình yên giữa bộn bề."
                },
                new Book {
                    Title = "Ánh Sao Bên Tôi – Tập 1 – Tặng Kèm Sticker Tem",
                    Category = "SÁCH VĂN HỌC",
                    ImageUrl = "/Images/sach16.jpg",
                    OldPrice = 175000,
                    DiscountPercent = 15,
                    Author = "Tác giả O",
                    Publisher = "NXB Kim Đồng",
                    PublishYear = 2025,
                    Language = "Tiếng Việt",
                    PageCount = 200,
                    Description = "Tập truyện nhẹ nhàng, đáng yêu với sticker kèm theo."
                },
                new Book {
                    Title = "Sốt Cao Không Hạ – Tập 1 – Tặng Kèm Bookmark",
                    Category = "SÁCH VĂN HỌC",
                    ImageUrl = "/Images/sach17.jpg",
                    OldPrice = 219000,
                    DiscountPercent = 15,
                    Author = "Tác giả P",
                    Publisher = "NXB Kim Đồng",
                    PublishYear = 2025,
                    Language = "Tiếng Việt",
                    PageCount = 230,
                    Description = "Truyện hấp dẫn, tặng kèm bookmark xinh xắn."
                },
                new Book {
                    Title = "Bất Tuần – Tập 2 – Tặng Kèm Sticker Tem",
                    Category = "SÁCH VĂN HỌC",
                    ImageUrl = "/Images/sach18.jpg",
                    OldPrice = 185000,
                    DiscountPercent = 15,
                    Author = "Tác giả Q",
                    Publisher = "NXB Kim Đồng",
                    PublishYear = 2025,
                    Language = "Tiếng Việt",
                    PageCount = 250,
                    Description = "Tập tiếp theo với tình tiết gay cấn, tặng kèm sticker."
                },
                new Book {
                    Title = "Nụ Cười Đáng Thương",
                    Category = "SÁCH VĂN HỌC",
                    ImageUrl = "/Images/sach19.jpg",
                    OldPrice = 119000,
                    DiscountPercent = 15,
                    Author = "Tác giả R",
                    Publisher = "NXB Văn Học",
                    PublishYear = 2025,
                    Language = "Tiếng Việt",
                    PageCount = 210,
                    Description = "Câu chuyện đượm buồn và đầy trăn trở."
                },
                new Book {
                    Title = "Bạn Đang Mang Vết Thương Của Ai?",
                    Category = "SÁCH VĂN HỌC",
                    ImageUrl = "/Images/sach20.jpg",
                    OldPrice = 115000,
                    DiscountPercent = 15,
                    Author = "Tác giả S",
                    Publisher = "NXB Văn Học",
                    PublishYear = 2025,
                    Language = "Tiếng Việt",
                    PageCount = 220,
                    Description = "Hành trình chữa lành vết thương tâm hồn."
                },
            };
        }
    }
}
