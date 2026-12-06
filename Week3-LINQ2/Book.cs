using System;
using System.Collections.Generic;
using System.Text;

namespace Week3_LINQ2
{
    public class Book
    {
        public long BookId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public decimal Price { get; set; }
        public int CopiesInStock { get; set; }
        public override string ToString()
        {
            return $"Id:{BookId}, Title:{Title}, Genre:{Genre}, Price:{Price}, CopiesInStock:{CopiesInStock}";

        }
        public override bool Equals(object? obj)
        {
            Book b = obj as Book;
            return BookId == b.BookId && Title == b.Title && Genre == b.Genre && Price == b.Price && CopiesInStock == b.CopiesInStock;
        }
    }
}
