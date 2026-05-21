using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVCTodoApp.Models;

namespace MVCTodoApp.Controllers
{
    public class HomeController : Controller
    {
        static List<TaskItem> _tasks = new List<TaskItem>();
        private static int _nextId = 1;


        public IActionResult Index()
        {
            return View(_tasks);
        }

        [HttpPost]
        public IActionResult AddTask(string title)
        {
            if (!string.IsNullOrWhiteSpace(title))
            {
                _tasks.Add(new TaskItem { Id = _nextId++, Title = title, IsCompleted = false });

            }
            return RedirectToAction("Index");

        }

        [HttpPost]
        public IActionResult CompleteTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = true;
            }
            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult Edit(int id)
        {

            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if(task==null)
            {
                return NotFound();

            }
            return View(task);
        }

        [HttpPost]
        public IActionResult Edit(TaskItem UpdateTask)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == UpdateTask.Id);
            if(task!=null)
            {
                task.Title = UpdateTask.Title;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeletTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if(task!=null)
            {
                _tasks.Remove(task);
            }
            return RedirectToAction("Index");
        }
    }
}
