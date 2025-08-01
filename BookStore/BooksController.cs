using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using BookStore;

public class BooksController : ApiController
{
    // GET: api/books
    public IHttpActionResult Get(string img = null, string category = null, string search = null)
    {
        var books = BookData.GetBooks();

        // Lấy chi tiết sách theo img
        if (!string.IsNullOrEmpty(img))
        {
            var book = books.FirstOrDefault(b => b.ImageUrl == img);
            if (book == null)
                return NotFound();

            return Ok(book);
        }

        // ✅ Lọc theo danh mục nếu có
        if (!string.IsNullOrEmpty(category))
        {
            books = books.Where(b =>
                !string.IsNullOrEmpty(b.Category) &&
                b.Category.Trim().ToLower() == category.Trim().ToLower()
            ).ToList();
        }

        // ✅ Tìm kiếm gần đúng theo tên sách nếu có
        if (!string.IsNullOrEmpty(search))
        {
            books = books.Where(b =>
                !string.IsNullOrEmpty(b.Title) &&
                b.Title.ToLower().Contains(search.Trim().ToLower())
            ).ToList();
        }

        return Ok(books);
    }
}
