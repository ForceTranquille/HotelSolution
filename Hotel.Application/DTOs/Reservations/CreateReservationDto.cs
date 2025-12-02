using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Hotel.Application.DTOs.Reservations
{

    public class CreateReservationDto
    {
        [JsonPropertyName("clientId")]
        public Guid ClientId { get; set; }

        [JsonPropertyName("preferredRoomId")]
        public Guid? PreferredRoomId { get; set; }

        [JsonPropertyName("startDate")]
        public DateTime StartDate { get; set; }

        [JsonPropertyName("nights")]
        public int Nights { get; set; }
    }
}