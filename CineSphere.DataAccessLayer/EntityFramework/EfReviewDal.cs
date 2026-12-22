using CineSphere.DataAccessLayer.Abstract;
using CineSphere.DataAccessLayer.Context;
using CineSphere.DataAccessLayer.Repositories;
using CineSphere.EntityLayer.Entities;


namespace CineSphere.DataAccessLayer.EntityFramework
{
    public class EfReviewDal : GenericRepository<Review>, IReviewDal
    {
        public EfReviewDal(MovieContext context) : base(context)
        {
        }
    }

    
}
