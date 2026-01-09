using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace PortfolioAdminApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProxyController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private const string PrivateApiBase = "https://macserv.mactech.net.in/MacomVoCast/api";

        public ProxyController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        // 🔹 GET
        [HttpGet("{section}")]
        public async Task<IActionResult> Get(string section)
        {
            var response = await _httpClient.GetAsync($"{PrivateApiBase}/{section}");
            var content = await response.Content.ReadAsStringAsync();
            return Content(content, response.Content.Headers.ContentType?.ToString());
        }

        // 🔹 POST
        [HttpPost("{section}")]
        public async Task<IActionResult> Post(string section)
        {
            var body = await new StreamReader(Request.Body).ReadToEndAsync();
            var content = new StringContent(body, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{PrivateApiBase}/{section}", content);
            var result = await response.Content.ReadAsStringAsync();
            return Content(result, response.Content.Headers.ContentType?.ToString());
        }

        // 🔹 PUT
        [HttpPost("{section}/update")]
        public async Task<IActionResult> PostUpdate(string section)
        {
            var body = await new StreamReader(Request.Body).ReadToEndAsync();
            var content = new StringContent(body, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{PrivateApiBase}/{section}/update", content);
            var result = await response.Content.ReadAsStringAsync();
            return Content(result, response.Content.Headers.ContentType?.ToString());
        }

        [HttpPost("{section}/{id}")]
        public async Task<IActionResult> PostWithId(string section, int id)
        {
            var body = await new StreamReader(Request.Body).ReadToEndAsync();
            var content = new StringContent(body, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{PrivateApiBase}/{section}/{id}", content);
            var result = await response.Content.ReadAsStringAsync();

            return Content(result, response.Content.Headers.ContentType?.ToString());
        }
        [HttpPost("{section}/{id}/update")]
        public async Task<IActionResult> PostUpdateWithId(string section, int id)
        {
            var body = await new StreamReader(Request.Body).ReadToEndAsync();
            var content = new StringContent(body, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{PrivateApiBase}/{section}/{id}/update", content);
            var result = await response.Content.ReadAsStringAsync();

            return Content(result, response.Content.Headers.ContentType?.ToString());
        }






        // 🔹 DELETE
        [HttpDelete("{section}/{id}")]
        public async Task<IActionResult> Delete(string section, int id)
        {
            var response = await _httpClient.DeleteAsync($"{PrivateApiBase}/{section}/{id}");
            var result = await response.Content.ReadAsStringAsync();
            return Content(result, response.Content.Headers.ContentType?.ToString());
        }

        [HttpPost("{section}/{id}/delete")]
        public async Task<IActionResult> PostDelete(string section, int id)
        {
            var response = await _httpClient.PostAsync($"{PrivateApiBase}/{section}/{id}/delete", null);
            var result = await response.Content.ReadAsStringAsync();
            return Content(result, response.Content.Headers.ContentType?.ToString());
        }



    }
}
