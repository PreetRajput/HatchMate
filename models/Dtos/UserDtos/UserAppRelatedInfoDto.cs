using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace models.Dtos.UserDtos
{
    public class UserAppRelatedInfoDto
    {
        [System.ComponentModel.DataAnnotations.MaxLength(100)]
        public string? Username { get; set; }

    }
}
