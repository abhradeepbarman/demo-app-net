using DemoApp.Db;
using DemoApp.Dto;
using Microsoft.AspNetCore.Mvc;
using DemoApp.Models;

namespace DemoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        public DbContext _dbContext; 

        public UserController(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<User> Post([FromBody] UserRequestModel model)
        {
            try
            {
                var newUser = new User
                {
                    Name = model.Name,
                    Email = model.Email,
                    Address = model.Address,
                };

                await _dbContext.Users.InsertOneAsync(newUser);
                return newUser;
            }
            catch (Exception ex) {
                throw new Exception(ex.Message);
            }
        }
    }
}
