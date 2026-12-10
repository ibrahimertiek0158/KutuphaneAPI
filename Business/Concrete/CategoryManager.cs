using Business.Abstract;
using Core.Entities.Concrete;
using Core.Utilities.Results;
using DataAccess.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class CategoryManager : ICategoryService
    {
        ICategoryDal _categoryDal;

        public CategoryManager(ICategoryDal categoryDal)
        {
            _categoryDal = categoryDal;
        }

        public IDataResult<List<Category>> Add(Category category)
        {
            _categoryDal.Add(category);
            return new SuccessDataResult<List<Category>>(new List<Category> { category });
        }

        public IDataResult<List<Category>> Delete()
        {
            _categoryDal.Delete();
            return new SuccessDataResult<List<Category>>(new List<Category>());
        }

        public IDataResult<List<Category>> GetAll()
        {
            return new SuccessDataResult<List<Category>>(_categoryDal.GetAll());
        }

        public IDataResult<Category> GetById(int bookCategoryId)
        {
            return new SuccessDataResult<Category>(_categoryDal.Get(c => c.CategoryId == categoryId));
        }

        public IDataResult<List<Category>> Update()
        {
            throw new NotImplementedException();
        }
    }
}
