using toDo.enums;

namespace toDo.Models
{
    public class Todo
    {
        public string Libelle { get; set; }
        public DateTime DateLimite { get; set; }
        public State Statut { get; set; }
        public string Description { get; set; }
    }
}
