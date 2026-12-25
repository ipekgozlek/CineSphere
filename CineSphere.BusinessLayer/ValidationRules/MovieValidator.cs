using CineSphere.EntityLayer.Entities;
using FluentValidation;


namespace CineSphere.BusinessLayer.ValidationRules
{
    public class MovieValidator : AbstractValidator<Movie>
    {
        public MovieValidator()
        {
            RuleFor(x => x.MovieTitle).NotEmpty().WithMessage("Film adını boş geçemezsiniz")
                .MinimumLength(3).WithMessage("Lütfen en az 3 karakter veri girişi yapınız")
                .MaximumLength(50).WithMessage("Lütfen en fazla 50 karakter veri girişi yapınız");
            RuleFor(x=>x.MovieImdbRating).LessThan(1).WithMessage("IMDB puanı 1'den küçük olamaz").GreaterThan(10).WithMessage("IMDB puanı 10'dan büyük olamaz");
        }
    }
}