using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Text.Json;
using toDo.Models;

namespace toDo.Services
{
    public class SessionManagerService : ISessionManagerService
    {
        public void Save(List<Todo> list, HttpContext context)
        {
            var json = JsonSerializer.Serialize(list);
            context.Session.SetString("todos", json);
        }

        public List<Todo> Load(HttpContext context)
        {
            var json = context.Session.GetString("todos");
            return json == null ? new List<Todo>() : JsonSerializer.Deserialize<List<Todo>>(json);
        }
    }
}
