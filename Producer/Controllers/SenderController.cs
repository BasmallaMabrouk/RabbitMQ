using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Producer.Services;
using Shared.Massages;

namespace Producer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SenderController : ControllerBase
    {
        private readonly IRabbitMQServices _rabbitMQServices;
        public SenderController(Services.IRabbitMQServices rabbitMQServices)
        {
            _rabbitMQServices = rabbitMQServices;
        }
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] FirstDemoMassage message)
        {
            try { 
            await _rabbitMQServices.Publish(message);
            return Ok("Message sent to RabbitMQ"); }
            catch (Exception ex)
            {
                return BadRequest($"Error sending message: {ex.Message}");
            }
        }
    }
}
