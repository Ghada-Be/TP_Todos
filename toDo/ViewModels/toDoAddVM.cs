using System;
using System.ComponentModel.DataAnnotations;

namespace toDo.ViewModels
{
    public class toDoAddVM
    {
        [Required(ErrorMessage = "Le libellé est obligatoire.")]
        public string Libelle { get; set; }

        [Required(ErrorMessage = "La date limite est obligatoire.")]
        public DateTime? DateLimite { get; set; }

        [Required(ErrorMessage = "Le statut est obligatoire.")]
        public int? Statut { get; set; }

        [Required(ErrorMessage = "La description est obligatoire.")]
        public string Description { get; set; }
    }
}
