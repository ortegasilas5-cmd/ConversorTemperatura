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
            ViewBag.Resultado = temperatura.Resultado;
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
            ViewBag.Resultado = temperatura.Resultado;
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
            ViewBag.Resultado = temperatura.Resultado;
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
            ViewBag.Resultado = temperatura.Resultado;
            return View(temperatura);
        }

        // Celsius para Rankine
        public IActionResult CelsiusRankine()
        {
            return View(new Temperatura());
        }

        [HttpPost]
        public IActionResult CelsiusRankine(Temperatura temperatura)
        {
            temperatura.Resultado = (temperatura.Valor + 273.15) * 9 / 5;
            ViewBag.Resultado = temperatura.Resultado;
            return View(temperatura);
        }

        // Rankine para Celsius
        public IActionResult RankineCelsius()
        {
            return View(new Temperatura());
        }

        [HttpPost]
        public IActionResult RankineCelsius(Temperatura temperatura)
        {
            temperatura.Resultado = (temperatura.Valor * 5 / 9) - 273.15;
            ViewBag.Resultado = temperatura.Resultado;
            return View(temperatura);
        }

        // Celsius para Réaumur
        public IActionResult CelsiusReaumur()
        {
            return View(new Temperatura());
        }

        [HttpPost]
        public IActionResult CelsiusReaumur(Temperatura temperatura)
        {
            temperatura.Resultado = temperatura.Valor * 4 / 5;
            ViewBag.Resultado = temperatura.Resultado;
            return View(temperatura);
        }

        // Réaumur para Celsius
        public IActionResult ReaumurCelsius()
        {
            return View(new Temperatura());
        }

        [HttpPost]
        public IActionResult ReaumurCelsius(Temperatura temperatura)
        {
            temperatura.Resultado = temperatura.Valor * 5 / 4;
            ViewBag.Resultado = temperatura.Resultado;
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
