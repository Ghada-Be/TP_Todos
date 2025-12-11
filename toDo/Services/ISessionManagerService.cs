using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using toDo.Models;

namespace toDo.Services
{
    public interface ISessionManagerService
    {
        void Save(List<Todo> list, HttpContext context);
        List<Todo> Load(HttpContext context);
    }
}
