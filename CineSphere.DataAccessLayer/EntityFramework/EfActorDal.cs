using CineSphere.DataAccessLayer.Abstract;
using CineSphere.DataAccessLayer.Context;
using CineSphere.DataAccessLayer.Repositories;
using CineSphere.EntityLayer.Entities;


namespace CineSphere.DataAccessLayer.EntityFramework
{
    public class EfActorDal : GenericRepository<Actor>, IActorDal
    {
        public EfActorDal(MovieContext context) : base(context)
        {
        }
    }
}
