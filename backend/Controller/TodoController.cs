using Microsoft.AspNetCore.Mvc;
using ToDoListApi.Data;
using ToDoListApi.Models;

namespace ToDoListApi.Controller;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<TodoItem>> GetAll()
    {
        return Ok(TodoStore.Todos);
    }

    [HttpGet("{id}")]
    public ActionResult<TodoItem> GetById(int id)
    {
        var todo = TodoStore.Todos.FirstOrDefault(t => t.Id == id);
        if (todo == null) return NotFound();
        return Ok(todo);
    }

    [HttpPost]
    public ActionResult<TodoItem> Create(TodoItem item)
    {
        item.Id = TodoStore.Todos.Count + 1;
        TodoStore.Todos.Add(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, TodoItem updated)
    {
        var todo = TodoStore.Todos.FirstOrDefault(t => t.Id == id);
        if (todo == null) return NotFound();

        todo.Title = updated.Title;
        todo.IsDone = updated.IsDone;
        
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var todo = TodoStore.Todos.FirstOrDefault(t => t.Id == id);
        if (todo == null) return NotFound();

        TodoStore.Todos.Remove(todo);
        return NoContent();
    }
}