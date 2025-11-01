using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AiTradingBotAPI.controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class TradingController : ControllerBase
    {
        private readonly ILogger<TradingController> _logger;

        public TradingController(ILogger<TradingController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Trading controller is working");
        }
    }
}