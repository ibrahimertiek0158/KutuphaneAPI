using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities.Concrete
{
    public class Book:IEntity
    {
        public int BookId { get; set; }
        public string ISBN { get; set; }
        public string BookName { get; set; }
        public string Author { get; set; }
        public string ? Description { get; set; }
        public int CategoryId { get; set; }
        public DateTime PublicationDate { get; set; }
        public int PageCount { get; set; }
        public int LanguageId { get; set; }
        public int StockQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public bool Status { get; set; }

    }
}
