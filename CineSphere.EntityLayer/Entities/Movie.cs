using System;
using System.Collections.Generic;
using System.Text;

namespace CineSphere.EntityLayer.Entities
{
    public class Movie
    {
        public int MovieId { get; set; }
        public string MovieTitle { get; set; }
        public string MovieOriginalTitle { get; set; }
        public string MovieDescription { get; set; }
        public string MovieOverview { get; set; }
        public string MoviePosterUrl { get; set; }
        public string MovieBackdropUrl { get; set; }
        public string MovieTrailerUrl { get; set; }
        public DateTime MovieReleaseDate { get; set; }
        public int MovieDuration { get; set; }
        public decimal MovieImdbRating { get; set; }
        public string MovieAgeRating { get; set; }
        public string MovieLanguage { get; set; }
        public string MovieCountry { get; set; }
        public decimal? MovieBudget { get; set; }
        public decimal? MovieBoxOffice { get; set; }
        public bool MovieIsFeatured { get; set; }
        public bool MovieIsTrending { get; set; }
        public int MovieViewCount { get; set; }
        public bool MovieStatus { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }

    }
}
