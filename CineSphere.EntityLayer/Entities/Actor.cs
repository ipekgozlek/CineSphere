using System;
using System.Collections.Generic;
using System.Text;

namespace CineSphere.EntityLayer.Entities
{
    public class Review
    {
        public int ActorId { get; set; }
        public string ActorName { get; set; }
        public string ActorSurname { get; set; }
        public string ActorImageUrl { get; set; }
        public string ActorBiography { get; set; }
        public DateTime? ActorBirthDate { get; set; }
        public string ActorBirthPlace { get; set; }
        public string ActorNationality { get; set; }
        public bool ActorStatus { get; set; }

       
    }
}
