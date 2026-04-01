using exam.Models.Entities;
using exam.Models.ModelDTOs.Login;
using Microsoft.AspNetCore.Mvc;

namespace exam.Repository.Interface
{
    public interface ILoginRepository
    {
        public Task<List<Login>>  GetAllData();
        public Task<CreateLoginDTO> AddData(Login login);
    }
}
