using CineSphere.DataAccessLayer.Abstract;
using CineSphere.DataAccessLayer.Context;
using CineSphere.DataAccessLayer.Repositories;
using CineSphere.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineSphere.DataAccessLayer.EntityFramework
{
    public class EfCategoryDal : GenericRepository<Category>, ICategoryDal
    {
        public EfCategoryDal(MovieContext context) : base(context)
        {
        }
    }
}
