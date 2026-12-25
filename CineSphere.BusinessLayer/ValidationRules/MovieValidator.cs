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
            RuleFor(x => x.CategoryId)
                           .GreaterThan(0).WithMessage("Bir kategori seçin");

            RuleFor(x => x.MovieOverview)
                .NotEmpty().WithMessage("Kısa özet zorunludur");

            RuleFor(x => x.MoviePosterUrl)
                .NotEmpty().WithMessage("Afiş adresi zorunludur");

            RuleFor(x => x.MovieDuration)
                .InclusiveBetween(1, 600).WithMessage("Süre 1 ile 600 dakika arasında olmalıdır");

            RuleFor(x => x.MovieImdbRating)
                .InclusiveBetween(0, 10).WithMessage("IMDb puanı 0 ile 10 arasında olmalıdır");

            RuleFor(x => x.MovieAgeRating)
                .NotEmpty().WithMessage("Yaş sınırını seçin");
        }
    }
}