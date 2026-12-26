using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace models.Dtos.PetDtos
{
    public class PetInfoDto
    {
        [System.ComponentModel.DataAnnotations.MaxLength(50)]
        public string? PetName { get; set; }
        [System.ComponentModel.DataAnnotations.MaxLength(50)]
        public string? Pet_Type { get; set; }
        public int Pet_Level { get; set; }
    }
}
