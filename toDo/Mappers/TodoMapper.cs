using toDo.Models;
using toDo.ViewModels;
using toDo.enums;

namespace toDo.Mappers
{
    public static class TodoMapper
    {
        public static Todo GetTodoFromtoDoVM(toDoAddVM vm)
        {
            return new Todo
            {
                Libelle = vm.Libelle,
                DateLimite = vm.DateLimite.Value,  
                Statut = (State)vm.Statut.Value,   
                Description = vm.Description
            };
        }
    }
}
