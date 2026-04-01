using exam.Models.ModelDTOs.Login;
using Microsoft.AspNetCore.Mvc;

namespace exam.Models.ModelDtoInterface.Login
{
    public interface ILoginDTO
    {
        Task<CreateLoginDTO> GetLoginDetails();
        Task<IActionResult> AddLoginDetail();
        //Task
    }
}
