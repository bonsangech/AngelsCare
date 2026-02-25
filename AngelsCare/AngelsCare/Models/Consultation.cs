namespace AngelsCare.Models
{
    public class Consultation
    {
        // Propriétés
        public int Id { get; set; }

        public DateTime DateConsultation { get; set; }

        public string? Observations { get; set; }
        public string? Diagnostic { get; set; }
        public string? PlanTraitement { get; set; }

        // Clés étrangères
        public int RendezVousId { get; set; }
        public int DossierMedicalId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigations
        public RendezVous RendezVous { get; set; } = default!;
        public DossierMedical DossierMedical { get; set; } = default!;
    }
}