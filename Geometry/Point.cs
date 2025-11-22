using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Geometry
{
    public record Point(int X, int Y)
    {
        [Key]
        public int ID { get; set; }
    }
}
