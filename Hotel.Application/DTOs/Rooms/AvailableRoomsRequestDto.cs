using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.Rooms
{
    public class AvailableRoomsRequestDto
    {
        [Required] public DateTime Start { get; set; }
        [Required] public DateTime End { get; set; }
        public string? Type { get; set; }
    }
    
}
