using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore13.Entities
{
    public class Dog
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Breed { get; set; } = "";
        public bool IsAdopted { get; set; } = false;
        public int? AdopterId { get; set; }
    }
}
