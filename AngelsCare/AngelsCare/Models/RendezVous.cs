using AngelsCare.Enums;

namespace AngelsCare.Models
{
    public class RendezVous
    {
        // Propriétés
        public int Id { get; set; }

        public DateTime DateHeureDebut { get; set; }
        public DateTime DateHeureFin { get; set; }

        public StatutRendezVous Statut { get; set; }

        public string? Motif { get; set; }
        public string? NotesReception { get; set; }

        // Clés étrangères
        public int PatientId { get; set; }
        public int MedecinId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigations
        public Patient Patient { get; set; } = default!;
        public Medecin Medecin { get; set; } = default!;

        public Consultation? Consultation { get; set; }
    }
}