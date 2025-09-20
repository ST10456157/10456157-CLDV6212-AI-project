using _10456157_CLDV6212_AI_project.Models;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace _10456157_CLDV6212_AI_project.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public ProfileController(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        [HttpGet]
        public IActionResult Create() => View(new Profile());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Profile profile)
        {
            if (!ModelState.IsValid) return View(profile);

            var client = _httpClientFactory.CreateClient();
            var functionUrl = _config["ProfileFunction:Url"]; // store URL + key here

            var payload = JsonSerializer.Serialize(profile);
            var content = new StringContent(payload, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(functionUrl, content);
            if (response.IsSuccessStatusCode)
            {
                // optionally read returned id
                return RedirectToAction(nameof(Success));
            }

            // If function failed, add model error for troubleshooting
            ModelState.AddModelError(string.Empty, "Unable to save profile. Try again later.");
            return View(profile);
        }
        public IActionResult Success() => View();

        }
    }
