using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AppTransform.Data;
using AppTransform.Models;
using AppTransform.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AppTransform.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly IPersonService _personService;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, IPersonService personService)
        {
            _logger = logger;
            _context = context;
            _personService = personService;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("Accessing Index page");
            var people = _personService.GetAll();
            _logger.LogInformation($"Retrieved {people.Count} people from database");
            return View(people);
        }

        public IActionResult Create()
        {
            _logger.LogInformation("Accessing Create page");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Person person)
        {
            _logger.LogInformation($"Attempting to create person: {person.Name}");
            if (ModelState.IsValid)
            {
                _context.People.Add(person);
                _context.SaveChanges();
                _logger.LogInformation($"Person created successfully: {person.Name}");
                return RedirectToAction("Index");
            }
            _logger.LogWarning($"Failed to create person due to validation errors: {person.Name}");
            return View(person);
        }

        public IActionResult Edit(int id)
        {
            _logger.LogInformation($"Accessing Edit page for person ID: {id}");
            var person = _context.People.Find(id);
            if (person == null)
            {
                _logger.LogWarning($"Person not found for ID: {id}");
                return NotFound();
            }
            return View(person);
        }

        [HttpPost]
        public IActionResult Edit(Person person)
        {
            _logger.LogInformation($"Attempting to edit person ID: {person.Id}");
            if (ModelState.IsValid)
            {
                _context.People.Update(person);
                _context.SaveChanges();
                _logger.LogInformation($"Person updated successfully: {person.Name}");
                return RedirectToAction("Index");
            }
            _logger.LogWarning($"Failed to update person due to validation errors: {person.Name}");
            return View(person);
        }

        public IActionResult Delete(int id)
        {
            _logger.LogInformation($"Attempting to delete person ID: {id}");
            var person = _context.People.Find(id);
            if (person != null)
            {
                _context.People.Remove(person);
                _context.SaveChanges();
                _logger.LogInformation($"Person deleted successfully: {person.Name}");
            }
            else
            {
                _logger.LogWarning($"Person not found for deletion, ID: {id}");
            }
            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            _logger.LogInformation("Accessing Privacy page");
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            _logger.LogError($"Error page accessed with RequestId: {requestId}");
            return View(new ErrorViewModel { RequestId = requestId });
        }
    }
}
