using System;
using System.Collections.Generic;
using System.Text;

namespace CineSphere.EntityLayer.Entities
{
    public class Review
    {
        public int ReviewId { get; set; }
        public string ReviewTitle { get; set; }
        public string ReviewComment { get; set; }
        public int ReviewRating { get; set; }
        public DateTime ReviewDate { get; set; }
        public DateTime? ReviewUpdatedDate { get; set; }
        public bool ReviewContainsSpoiler { get; set; }
        public bool ReviewIsApproved { get; set; }
        public bool ReviewIsFeatured { get; set; }
        public bool ReviewStatus { get; set; }

        public int MovieId { get; set; }
        public Movie Movie { get; set; }

        public int AppUserId { get; set; }
        public AppUser AppUser { get; set; }

    }
}
