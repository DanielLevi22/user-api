using Microsoft.AspNetCore.Mvc;
using users_api.Db;
using users_api.Dtos;
using users_api.Model;

namespace users_api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserMemory _db;

        public UserController(UserMemory db)
        {
            _db = db;
        }

    
        [HttpGet]
        [ProducesResponseType(typeof(List<UserResponseDto>), 200)]
        public IActionResult GetUsers()
        {
            var users = _db.GetUsers()
                .Select(u => new UserResponseDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Age = u.Age
                }).ToList();

            return Ok(users);
        }

     
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UserResponseDto), 200)]
        [ProducesResponseType(404)]
        public IActionResult GetUserById(Guid id)
        {
            var user = _db.GetUserById(id);
            if (user == null)
                return NotFound("Usuario não encontrado");

            var response = new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Age = user.Age
            };

            return Ok(response);
        }

 
        [HttpPost]
        [ProducesResponseType(typeof(UserResponseDto), 201)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult CreateUser([FromBody] UserCreateDto userDto)
        {
            try
            {
                var newUser = new User
                {
                    Name = userDto.Name,
                    Email = userDto.Email,
                    Age = userDto.Age
                };

                var createdUser = _db.CreateUser(newUser);

                var response = new UserResponseDto
                {
                    Id = createdUser.Id,
                    Name = createdUser.Name,
                    Email = createdUser.Email,
                    Age = createdUser.Age
                };

                return CreatedAtAction(nameof(GetUserById), new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

  
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult UpdateUser(Guid id, [FromBody] UserUpdateDto updateDto)
        {
            try
            {
                var userUpdate = new User
                {
                    Name = updateDto.Name,
                    Age = updateDto.Age
                };

                _db.UpdateUser(id, userUpdate);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult DeleteUser(Guid id)
        {
            try
            {
                _db.DeleteUser(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
