using System.ComponentModel.DataAnnotations;

namespace PulseNet.Api.DTOs
{
    public class CreateEmergencyRequestDto
    {
        [Required]
        public string ParamedicId { get; set; } = string.Empty;

        [Required]
        public string AmbulanceNumber { get; set; } = string.Empty;

        [Required]
        public string RawVoiceText { get; set; } = string.Empty;

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }
    }
}