using CineSphere.DataAccessLayer.Abstract;
using CineSphere.DataAccessLayer.Context;
using CineSphere.DataAccessLayer.Repositories;
using CineSphere.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineSphere.DataAccessLayer.EntityFramework
{
    public class EfCategoryDal : GenericRepository<Category>, ICategoryDal
    {
        private readonly MovieContext _context;

        public EfCategoryDal(MovieContext context) : base(context)
        {
            _context = context;
        }

        public override List<Category> GetAll()
        {
            return _context.Categories.Include(x => x.Movies).ToList();
        }
    }
}
