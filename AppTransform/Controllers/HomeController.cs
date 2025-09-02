using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AppTransform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AppTransform.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var people = new List<Person>
            {
                new Person { Id = 1, Name = "João Silva", Email = "joao@email.com", Phone = "(11) 99999-1111", City = "São Paulo" },
                new Person { Id = 2, Name = "Maria Santos", Email = "maria@email.com", Phone = "(21) 88888-2222", City = "Rio de Janeiro" },
                new Person { Id = 3, Name = "Pedro Costa", Email = "pedro@email.com", Phone = "(31) 77777-3333", City = "Belo Horizonte" },
                new Person { Id = 4, Name = "Ana Oliveira", Email = "ana@email.com", Phone = "(41) 66666-4444", City = "Curitiba" },
                new Person { Id = 5, Name = "Carlos Pereira", Email = "carlos@email.com", Phone = "(51) 55555-5555", City = "Porto Alegre" },
                new Person { Id = 6, Name = "Fernanda Lima", Email = "fernanda@email.com", Phone = "(85) 44444-6666", City = "Fortaleza" },
                new Person { Id = 7, Name = "Roberto Alves", Email = "roberto@email.com", Phone = "(62) 33333-7777", City = "Goiânia" },
                new Person { Id = 8, Name = "Juliana Rocha", Email = "juliana@email.com", Phone = "(81) 22222-8888", City = "Recife" },
                new Person { Id = 9, Name = "Marcos Ferreira", Email = "marcos@email.com", Phone = "(71) 11111-9999", City = "Salvador" },
                new Person { Id = 10, Name = "Camila Souza", Email = "camila@email.com", Phone = "(61) 99999-0000", City = "Brasília" },
                new Person { Id = 11, Name = "Rafael Barbosa", Email = "rafael@email.com", Phone = "(47) 88888-1111", City = "Florianópolis" },
                new Person { Id = 12, Name = "Larissa Mendes", Email = "larissa@email.com", Phone = "(27) 77777-2222", City = "Vitória" },
                new Person { Id = 13, Name = "Diego Cardoso", Email = "diego@email.com", Phone = "(65) 66666-3333", City = "Cuiabá" },
                new Person { Id = 14, Name = "Patrícia Gomes", Email = "patricia@email.com", Phone = "(84) 55555-4444", City = "Natal" },
                new Person { Id = 15, Name = "Thiago Martins", Email = "thiago@email.com", Phone = "(98) 44444-5555", City = "São Luís" }
            };
            return View(people);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
