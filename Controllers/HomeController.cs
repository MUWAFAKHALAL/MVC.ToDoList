using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using MVC.ToDoList.Data;
using MVC.ToDoList.Models;
using Task = MVC.ToDoList.Models.Task;

namespace MVC.ToDoList.Controllers
{
    [Authorize] // Require login for all actions
    public class HomeController : Controller
    {
        private readonly ToDoContext context;
        private readonly UserManager<ApplicationUser> userManager; 

        public HomeController(ToDoContext context, UserManager<ApplicationUser> userManager)
        {
            this.context = context;
            this.userManager = userManager;
        }

        public IActionResult Index(string id)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? ""; 
            if (string.IsNullOrEmpty(currentUserId))
            {
                return RedirectToAction("Login", "Account");
            }

            var filters = new Filters(id);
            ViewBag.Filters = filters;
            ViewBag.Categories = context.Categories.ToList();
            ViewBag.Statuses = context.Statuses.ToList();
            ViewBag.DueFilters = Filters.DueFilterValues;

            IQueryable<Task> query = context.Tasks
                .Include(t => t.Category)
                .Include(t => t.Status)
                .Where(t => t.UserId == currentUserId); 

            if (filters.HasCategory) { query = query.Where(t => t.CategoryId == filters.CategoryId); }
            if (filters.HasStatus) { query = query.Where(t => t.StatusId == filters.StatusId); }
            if (filters.HasDue)
            {
                var today = DateTime.Today;
                if (filters.IsPast) { query = query.Where(t => t.DueDate < today); }
                else if (filters.IsFuture) { query = query.Where(t => t.DueDate > today); }
                else if (filters.IsToday) { query = query.Where(t => t.DueDate == today); }
            }

            var tasks = query.OrderBy(t => t.DueDate).ToList();

       
            foreach (var task in tasks)
            {
                if (task.Overdue && task.StatusId != "delayed")
                {
                    task.StatusId = "delayed";
                }
            }
            if (tasks.Any(t => t.StatusId == "delayed"))
            {
                context.SaveChanges();
                ViewBag.Statuses = context.Statuses.ToList();
            }

            return View(tasks);
        }

        [HttpGet]
        public IActionResult Add()
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            ViewBag.Categories = context.Categories.ToList();
            ViewBag.Statuses = context.Statuses.ToList();
            var task = new Task { StatusId = "open", UserId = currentUserId ?? "" };
            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Task task, string categoryName)
        {
            var currentUserId = userManager.GetUserId(User); 
            Console.WriteLine($"Add POST: Current UserId = '{currentUserId}'"); 

            if (string.IsNullOrEmpty(currentUserId))
            {
                TempData["Error"] = "Authentication error. Please login again.";
                return RedirectToAction("Login", "Account");
            }

  
            task.UserId = currentUserId;

         
            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                categoryName = categoryName.Trim();
                var existing = context.Categories.FirstOrDefault(c =>
                    c.Name.ToLower() == categoryName.ToLower());

                if (existing != null)
                {
                    task.CategoryId = existing.CategoryId;
                }
                else
                {
                    try
                    {
                       
                        string slug = categoryName.ToLowerInvariant().Replace(" ", "-").Replace("'", "").Trim('-');
                        string newId = Guid.NewGuid().ToString("N")[..8] + "-" + slug;

                        var newCategory = new Category { CategoryId = newId, Name = categoryName };
                        context.Categories.Add(newCategory);
                        context.SaveChanges(); 
                        task.CategoryId = newId;
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", $"Failed to add new category '{categoryName}': {ex.Message}");
                        ViewBag.Categories = context.Categories.ToList();
                        ViewBag.Statuses = context.Statuses.ToList();
                        return View(task);
                    }
                }
            }
            else
            {
                task.CategoryId = ""; 
            }

            
            if (task.DueDate.HasValue)
            {
                if (task.DueDate < DateTime.Today)
                {
                    task.StatusId = "delayed"; 
                }
                else
                {
                    task.StatusId = "open"; 
                }
            }
            else
            {
                task.StatusId = "open"; 
            }
            
            if (task.DueDate.HasValue && task.DueDate < DateTime.Today)
            {
                TempData["Warning"] = "Past due date detected. Status set to 'Delayed'.";
            }
                        
      
            ModelState.Remove(nameof(task.UserId));
            ModelState.Remove(nameof(task.CategoryId)); 
            if (ModelState.IsValid)
            {
                context.Tasks.Add(task);
                context.SaveChanges();
                TempData["Success"] = "Task added successfully!";
                return RedirectToAction("Index");
            }
            else
            {
               
                TempData["Error"] = "Validation failed. Check fields.";
                ViewBag.Categories = context.Categories.ToList();
                ViewBag.Statuses = context.Statuses.ToList();
                return View(task);
            }
        }

        [HttpGet]
        public IActionResult Edit(string id, int taskId)
        {
           string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var task = context.Tasks
                .Include(t => t.Category)
                .Include(t => t.Status)
                .FirstOrDefault(t => t.Id == taskId && t.UserId == currentUserId); 

            if (task == null)
            {
                TempData["Error"] = "Task not found.";
                return RedirectToAction("Index", new { ID = id });
            }

            ViewBag.Categories = context.Categories.ToList();
            ViewBag.Statuses = context.Statuses.ToList();
            ViewBag.FilterId = id;
            return View(task);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Task task, string categoryName, string filterId)
        {
            var currentUserId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(currentUserId))
            {
                TempData["Error"] = "Authentication error. Please login again.";
                return RedirectToAction("Login", "Account");
            }
            task.UserId = currentUserId; 

            var updatedTask = context.Tasks.Find(task.Id);
            if (updatedTask == null || updatedTask.UserId != currentUserId)
            {
                TempData["Error"] = "Task not found.";
                return RedirectToAction("Index", new { ID = filterId ?? "" });
            }


            updatedTask.Description = task.Description ?? updatedTask.Description;
            updatedTask.DueDate = task.DueDate;
            updatedTask.StatusId = task.StatusId ?? updatedTask.StatusId;

     
            string finalCategoryId = updatedTask.CategoryId ?? "";
            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                categoryName = categoryName.Trim();
                var existing = context.Categories.FirstOrDefault(c => c.Name.ToLower() == categoryName.ToLower());
                if (existing != null)
                {
                    finalCategoryId = existing.CategoryId;
                }
                else
                {
                    try
                    {
                        string slug = categoryName.ToLowerInvariant().Replace(" ", "-").Replace("'", "").Trim('-');
                        string newId = Guid.NewGuid().ToString("N")[..8] + "-" + slug;
                        
                        var newCategory = new Category { CategoryId = newId, Name = categoryName };
                        context.Categories.Add(newCategory);
                        context.SaveChanges();
                        finalCategoryId = newId;
                    }
                    catch (Exception ex)
                    {
                        TempData["Error"] = $"Category add failed: {ex.Message}";
                        ViewBag.Categories = context.Categories.ToList();
                        ViewBag.Statuses = context.Statuses.ToList();
                        ViewBag.FilterId = filterId;
                        return View(updatedTask);
                    }
                }
            }
            updatedTask.CategoryId = finalCategoryId;

            if (updatedTask.DueDate.HasValue)
            {
                if (updatedTask.DueDate < DateTime.Today && updatedTask.StatusId != "completed")
                {
                    updatedTask.StatusId = "delayed"; 
                }
                else if (updatedTask.StatusId == "delayed") 
                {
                    updatedTask.StatusId = "open"; 
                }
        
            }


            context.Entry(updatedTask).State = EntityState.Modified;

            try
            {
                int saved = context.SaveChanges();
                if (saved > 0)
                {
                    TempData["Success"] = "Task updated successfully!";
                }
                else
                {
                    TempData["Error"] = "No changes detected.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Update failed: {ex.Message}";
                ViewBag.Categories = context.Categories.ToList();
                ViewBag.Statuses = context.Statuses.ToList();
                ViewBag.FilterId = filterId;
                return View(updatedTask);
            }

            return RedirectToAction("Index", new { ID = filterId ?? "" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string id, string taskId)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            if (int.TryParse(taskId, out int parsedId))
            {
                var task = context.Tasks.FirstOrDefault(t => t.Id == parsedId && t.UserId == currentUserId);
                if (task != null)
                {
                    context.Tasks.Remove(task);
                    context.SaveChanges();
                }
            }
            return RedirectToAction("Index", new { ID = id });
        }

        [HttpPost]
        public IActionResult MarkComplete([FromRoute] string id, Task selected)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            if (int.TryParse(selected.Id.ToString(), out int parsedId))
            {
                selected = context.Tasks.FirstOrDefault(t => t.Id == parsedId && t.UserId == currentUserId)!;
                
                if (selected != null)
                {
                    selected.StatusId = "completed";
                    context.SaveChanges();
                }
            }
            return RedirectToAction("Index", new { ID = id });
        }

        [HttpPost]
        public IActionResult DeleteComplete(string id)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var toDelete = context.Tasks.Where(t => t.StatusId == "completed" && t.UserId == currentUserId).ToList();
            
            foreach (var task in toDelete)
            {
                context.Tasks.Remove(task);
            }
            context.SaveChanges();
            return RedirectToAction("Index", new { ID = id });
        }

        [HttpPost]
        public IActionResult DeleteDelayed(string id)
        {
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var toDelete = context.Tasks.Where(t => t.StatusId == "delayed" && t.UserId == currentUserId).ToList();
            
            foreach (var task in toDelete)
            {
                context.Tasks.Remove(task);
            }
            context.SaveChanges();
            return RedirectToAction("Index", new { ID = id });
        }

        [HttpPost]
        public IActionResult Filter(string[] filter)
        {
            string id = string.Join('-', filter);
            return RedirectToAction("Index", new { ID = id });
        }

        [HttpPost]
        public IActionResult AddCategory(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Category name cannot be empty.";
                return RedirectToAction("Index");
            }

            try
            {
  
                string categoryId = name.ToLowerInvariant().Replace(" ", "-").Replace("'", "").Trim();
                if (string.IsNullOrEmpty(categoryId) || context.Categories.Any(c => c.CategoryId == categoryId))
                {
                    TempData["Error"] = "Invalid or duplicate category name.";
                    return RedirectToAction("Index");
                }

                var newCategory = new Category { CategoryId = categoryId, Name = name };
                context.Categories.Add(newCategory);
                context.SaveChanges();

                TempData["Success"] = $"Category '{name}' added successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to add category: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteCategory(string categoryId)
        {
            var category = context.Categories.FirstOrDefault(c => c.CategoryId == categoryId);
            if (category != null)
            {
   
                var usedTasks = context.Tasks.Where(t => t.CategoryId == categoryId).ToList();
                foreach (var task in usedTasks)
                {
                    task.CategoryId = "";
                }
                context.Categories.Remove(category);
                context.SaveChanges();
                

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true });
                }
            }
            
            return RedirectToAction("Index");
        }
    }
}