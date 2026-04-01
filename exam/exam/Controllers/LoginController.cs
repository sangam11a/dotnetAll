using exam.Data;
using exam.Models.Entities;
using exam.Repository.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace exam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginRepository _loginRepository;

        public LoginController( ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllData()
        {
            var data = await _loginRepository.GetAllData();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> PostData([FromBody] Login login)
        {
            if (login == null)
                return BadRequest("Login data is null.");

            var data = await _loginRepository.AddData(login);
            return Ok(data);
        }
    }
}
