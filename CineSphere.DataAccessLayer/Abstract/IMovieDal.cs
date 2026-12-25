
using CineSphere.EntityLayer.Entities;
namespace CineSphere.DataAccessLayer.Abstract
{
    public interface IMovieDal : IGenericDal<Movie>
    {
        List<Movie> GetAllMoviesWithCategory();
    }
}
