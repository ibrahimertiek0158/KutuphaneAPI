using Business.Abstract;
using Business.Constants;
using Core.Aspects.Autofac.Caching;
using Core.Entities.Concrete;
using Core.Utilities.Business;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.DTOs;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace Business.Concrete
{
    public class BookManager : IBookService
    {
        IBookDal _bookDal;
        ICategoryService _categoryService;

        public BookManager(IBookDal bookDal, ICategoryService categoryService)
        {
            _bookDal = bookDal;
            _categoryService = categoryService;
        }

        public IResult Add(Book book)
        {
            IResult result = BusinessRules.Run(
                CheckIfBookNameExists(book.BookName),
                CheckIfBookCountOfCategoryCorrect(book.CategoryId),
                CheckIfCategoryExists(book.CategoryId));

            if (result != null)
            {
                return result;
            }
            _bookDal.Add(book);

            return new SuccessResult(Messages.BookAdded);
        }
        public IResult Update(Book book)
        {
            _bookDal.Update(book);
            return new SuccessResult(Messages.BookUpdated);
        }

        //public IResult Delete(Book book)
        //{
        //    _bookDal.Delete(book);
        //    return new SuccessResult(Messages.BookDeleted);
        //}
        public IResult CheckIfCategoryExists(int categoryId)
        {
            var category = _categoryService.GetById(categoryId);
            if (category == null)
            {
                return new ErrorResult("Kategori bulunamadı.");
            }
            return new SuccessResult();
        }

        public IResult CheckIfBookCountOfCategoryCorrect(int categoryId)
        {
            var bookCount = _bookDal.GetAll(b => b.CategoryId == categoryId).Count;
            if (bookCount >= 10)
            {
                return new ErrorResult("Bu kategoride maksimum kitap sayısına ulaşıldı.");
            }
            return new SuccessResult();
        }

        public IResult CheckIfBookNameExists(object bookName)
        {
            var result = _bookDal.GetAll(b => b.BookName == bookName).Any();
            if (result)
            {
                return new ErrorResult(Messages.BookNameAlreadyExists);
            }
            return new SuccessResult();
        }

        [CacheAspect]

        public IDataResult<List<Book>> GetAll()
        {
            return new SuccessDataResult<List<Book>>(_bookDal.GetAll(), Messages.BooksListed);
        }

        public IDataResult<List<Book>> GetAllByCategoryId(int id)
        {
            return new SuccessDataResult<List<Book>>(_bookDal.GetAll(b => b.CategoryId == id));
        }

        [CacheAspect]

        public IDataResult<Book> GetById(int id)
        {
            return new SuccessDataResult<Book>(_bookDal.Get(b => b.BookId == id));

        }

        public IDataResult<List<BookDetailDto>> GetBookDetails()
        {
            return new SuccessDataResult<List<BookDetailDto>>(_bookDal.GetBookDetails());
        }

        public IDataResult<Book> GetByStockQuantity(int stockQuantity)
        {
            return new SuccessDataResult<Book>(_bookDal.Get(b => b.StockQuantity == stockQuantity));
        }

        public IDataResult<Book> GetByPageCount(int pageCount)
        {
            return new SuccessDataResult<Book>(_bookDal.Get(b => b.PageCount == pageCount));
        }

        public IDataResult<Book> GetByAvaliableQuantity(int availableQuantity)
        {
            return new SuccessDataResult<Book>(_bookDal.Get(b => b.AvailableQuantity == availableQuantity));
        }

        IDataResult<List<BookDetailDto>> IBookService.GetBookDetails()
        {
            throw new NotImplementedException();
        }

        
    }
}
