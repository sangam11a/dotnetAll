using exam.Data;
using exam.Models.Entities;
using exam.Models.ModelDTOs.Login;
using exam.Repository.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace exam.Repository.Implementation
{
    public class LoginRepository : ILoginRepository

    {
        private readonly ApplicationDbContext _context;
        public LoginRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Login>> GetAllData()
        {
            var data = await _context.Logins.ToListAsync();
            return data;
        }
        public async Task<CreateLoginDTO> AddData(Login login)
        {
            var data = await _context.Logins.AddAsync(login);
            await _context.SaveChangesAsync();
            var dtoData = new CreateLoginDTO { username=login.username,
            password=login.password };
            return dtoData;
        }
    }
}
