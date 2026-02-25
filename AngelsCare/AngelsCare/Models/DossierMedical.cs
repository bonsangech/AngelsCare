namespace AngelsCare.Models
{
    public class DossierMedical
    {
        // Propriétés
        public int Id { get; set; }

        public int PatientId { get; set; }

        public string? Allergies { get; set; }
        public string? ConditionsConnues { get; set; }
        public string? GroupeSanguin { get; set; }

        public string? ContactUrgenceNom { get; set; }
        public string? ContactUrgenceTel { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigations
        public Patient Patient { get; set; } = default!;
        public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
    }
}
