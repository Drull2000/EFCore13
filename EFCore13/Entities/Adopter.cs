using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore13.Entities
{
    public class Adopter
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
    }
}
