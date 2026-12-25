using CineSphere.DataAccessLayer.Abstract;
using CineSphere.DataAccessLayer.Context;
using CineSphere.DataAccessLayer.Repositories;
using CineSphere.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;


namespace CineSphere.DataAccessLayer.EntityFramework
{
    public class EfMovieDal : GenericRepository<Movie>, IMovieDal
    {
        private readonly MovieContext _context;
        public EfMovieDal(MovieContext context) : base(context)
        {
            _context = context;
        }

        public List<Movie> GetAllMoviesWithCategory()
        {
            var values = _context.Movies.Include(x => x.Category).ToList();
            return values;
        }
    }
}
