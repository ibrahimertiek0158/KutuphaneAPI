using Core.Entities.Concrete;
using Core.Utilities.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface ICategoryService
    {
        IDataResult<List<Category>> GetAll();
        IDataResult<Category> GetById(int bookCategoryId);
        IDataResult<List<Category>> Add(Category category);
        IDataResult<List<Category>> Update(Category category);
        IDataResult<List<Category>> Delete(Category category);
    }
}
