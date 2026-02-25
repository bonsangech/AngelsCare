namespace AngelsCare.Models
{
    public class Patient
    {
        //Propriétés
        public int Id { get; set; }

        public string NumeroDossier { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set;} = string.Empty;

        public DateTime? DateNaissance { get; set; }

        public string? Telephone { get; set; }
        public string? Email { get; set; }

        public string? AdresseLigne1 { get; set; }
        public string? Ville { get; set; }
        public string? Province { get; set;}
        public string? CodePostal { get; set;}

        public bool EstActif {  get; set; } = true;
        public DateTime? CreatedAt { get; set; }

        //Navigations
        public int DossierMedicalId { get; set; }
        public DossierMedical? DossierMedical { get; set; } = default!;
        public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
    }
}
