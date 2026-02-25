namespace AngelsCare.Models
{
    public class Medecin
    {
        // Propriétés
        public int Id { get; set; }

        public string NumeroLicence { get; set; } = string.Empty;

        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;

        public string Specialite { get; set; } = string.Empty;

        public string? Telephone { get; set; }
        public string? Email { get; set; }

        public bool EstActif { get; set; } = true;

        public string? IdentityUserId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigations
        public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
    }
}