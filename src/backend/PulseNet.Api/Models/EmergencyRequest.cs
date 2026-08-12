namespace PulseNet.Api.Models
{
    public class EmergencyRequest
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        // Paramedic/Ambulance Information
        public string ParamedicId { get; set; } = string.Empty;
        public string AmbulanceNumber { get; set; } = string.Empty;

        // Unstructured Voice Input from Mobile App
        public string RawVoiceText { get; set; } = string.Empty;

        // Parsed Triage Data (Will be filled by AI Agent)
        public string? Gender { get; set; }
        public int? EstimatedAge { get; set; }
        public string PrimaryTrauma { get; set; } = string.Empty; // e.g., Head Injury, Cardiac, Bleeding
        public string PriorityLevel { get; set; } = "Pending AI"; // Critical, Urgent, Moderate

        // GPS Location
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        // Workflow Status
        public string Status { get; set; } = "Pending_AI"; // Pending_AI, AI_Proposed, Approved, Rerouted
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}