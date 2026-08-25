using ConversorTemperatura.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ConversorTemperatura.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // Celsius para Fahrenheit
        public IActionResult CelsiusFahrenheit()
        {
            return View(new Temperatura());
        }

        [HttpPost]
        public IActionResult CelsiusFahrenheit(Temperatura temperatura)
        {
            temperatura.Resultado = (temperatura.Valor * 9 / 5) + 32;

            return View(temperatura);
        }

        // Fahrenheit para Celsius
        public IActionResult FahrenheitCelsius()
        {
            return View(new Temperatura());
        }

        [HttpPost]
        public IActionResult FahrenheitCelsius(Temperatura temperatura)
        {
            temperatura.Resultado = (temperatura.Valor - 32) * 5 / 9;

            return View(temperatura);
        }

        // Celsius para Kelvin
        public IActionResult CelsiusKelvin()
        {
            return View(new Temperatura());
        }

        [HttpPost]
        public IActionResult CelsiusKelvin(Temperatura temperatura)
        {
            temperatura.Resultado = temperatura.Valor + 273.15;

            return View(temperatura);
        }

        // Kelvin para Celsius
        public IActionResult KelvinCelsius()
        {
            return View(new Temperatura());
        }

        [HttpPost]
        public IActionResult KelvinCelsius(Temperatura temperatura)
        {
            temperatura.Resultado = temperatura.Valor - 273.15;

            return View(temperatura);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
