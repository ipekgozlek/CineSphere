using System;
using System.Collections.Generic;
using System.Text;

namespace CineSphere.EntityLayer.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Icon { get; set; }
        public bool IsActive { get; set; }
        public List<Movie> Movies { get; set; }

    }
}
