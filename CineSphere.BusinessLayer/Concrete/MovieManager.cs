using CineSphere.BusinessLayer.Abstract;
using CineSphere.DataAccessLayer.Abstract;
using CineSphere.EntityLayer.Entities;
using FluentValidation;

namespace CineSphere.BusinessLayer.Concrete
{
    public class MovieManager : IMovieService
    {
        private readonly IMovieDal _movieDal;
        private readonly IValidator<Movie> _validator;

        public MovieManager(IMovieDal movieDal, IValidator<Movie> validator)
        {
            _movieDal = movieDal;
            _validator = validator;
        }

        public void TCreate(Movie entity)
        {
            Normalize(entity);
            _validator.ValidateAndThrow(entity);
            _movieDal.Create(entity);
        }

        public void TDelete(int id)
        {
            if (id > 0)
            {
                _movieDal.Delete(id);
            }
        }

        public List<Movie> TGetAll()
        {
            return _movieDal.GetAll();
        }
        public List<Movie> TGetAllMoviesWithCategory()
        {
            return _movieDal.GetAllMoviesWithCategory();
        }

        public Movie TGetById(int id)
        {
            return _movieDal.GetById(id);
        }

        public void TUpdate(Movie entity)
        {
            Normalize(entity);
            _validator.ValidateAndThrow(entity);
            _movieDal.Update(entity);
        }

     
        private static void Normalize(Movie movie)
        {
            movie.MovieTitle = movie.MovieTitle?.Trim() ?? "";
            movie.MovieOriginalTitle = movie.MovieOriginalTitle?.Trim() ?? "";
            movie.MovieOverview = movie.MovieOverview?.Trim() ?? "";
            movie.MovieDescription = movie.MovieDescription?.Trim() ?? "";
            movie.MoviePosterUrl = movie.MoviePosterUrl?.Trim() ?? "";
            movie.MovieBackdropUrl = movie.MovieBackdropUrl?.Trim() ?? "";
            movie.MovieTrailerUrl = movie.MovieTrailerUrl?.Trim() ?? "";
            movie.MovieAgeRating = movie.MovieAgeRating?.Trim() ?? "";
            movie.MovieLanguage = movie.MovieLanguage?.Trim() ?? "";
            movie.MovieCountry = movie.MovieCountry?.Trim() ?? "";
        }
    }
}
