using ToDoListApi.Models;

namespace ToDoListApi.Data;

public static class TodoStore
{
    public static List<TodoItem> Todos { get; set; } = new();
}