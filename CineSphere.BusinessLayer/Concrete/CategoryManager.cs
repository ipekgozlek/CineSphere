using CineSphere.BusinessLayer.Abstract;
using CineSphere.DataAccessLayer.Abstract;
using CineSphere.EntityLayer.Entities;
using FluentValidation;


namespace CineSphere.BusinessLayer.Concrete
{
    public class CategoryManager : ICategoryService
    {
        private readonly ICategoryDal _categoryDal;
        private readonly IValidator<Category> _validator;

        public CategoryManager(ICategoryDal categoryDal, IValidator<Category> validator)
        {
            _categoryDal = categoryDal;
            _validator = validator;
        }

        public void TCreate(Category entity)
        {
            _validator.ValidateAndThrow(entity);
            _categoryDal.Create(entity);
        }

        public void TDelete(int id)
        {
          if (id > 0)
          {
            _categoryDal.Delete(id);
          }
          else
          {
            //Hata mesajı
          }
        }

        public List<Category> TGetAll()
        {
            return _categoryDal.GetAll();
        }

        public Category TGetById(int id)
        {
            return _categoryDal.GetById(id);
        }

        public void TUpdate(Category entity)
        {
            if (entity.Icon != null && entity.CategoryName != null && entity.CategoryName.Length > 2)
            {
                _categoryDal.Update(entity);
            }
            else
            {
                //Hata mesajı
            }
        }
    }
}
