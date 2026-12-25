using CineSphere.DataAccessLayer.Abstract;
using CineSphere.EntityLayer.Entities;


namespace CineSphere.BusinessLayer.Abstract
{
    public interface IMovieService : IGenericService<Movie>
    {
        public List<Movie> TGetAllMoviesWithCategory();
    }
}
