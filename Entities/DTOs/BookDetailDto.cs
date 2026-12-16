using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs
{
    public class BookDetailDto : IDto
    {
        public int BookId { get; set; }
        public string ISBN { get; set; }
        public string Bookname { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public DateTime PublicationDate { get; set; }
        public int PageCount { get; set; }
        public int LanguageId { get; set; }
        public int StockQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public byte Status { get; set; } = 1;

    }
}
