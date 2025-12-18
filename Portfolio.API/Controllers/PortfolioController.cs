using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using System.Threading.Tasks;

namespace Portfolio.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IGitHubService _service;

        public PortfolioController(IGitHubService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _service.GetPortfolioAsync();
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string? name, string? language, string? user)
        {
            var result = await _service.SearchRepositoriesAsync(name, language, user);
            return Ok(result);
        }
    }
}