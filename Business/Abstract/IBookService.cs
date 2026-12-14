using Core.Entities.Concrete;
using Core.Utilities.Results;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IBookService
    {
        IDataResult<List<Book>> GetAll();
        IDataResult<List<Book>> GetAllByCategoryId(int id);
        IDataResult<List<BookDetailDto>> GetBookDetails();
        IDataResult<Book> GetById(int bookId);
        IResult Add(Book book);
        IResult Update(Book book);
        //IResult Delete(Book book); *Şuanlık Kapattım Yanlışlıkla birşeyleri silmemek için

        IDataResult<Book> GetByStockQuantity(int stockQuantity);
        IDataResult<Book> GetByPageCount(int pageCount);
        IDataResult<Book> GetByAvaliableQuantity(int availableQuantity);




    }
}
