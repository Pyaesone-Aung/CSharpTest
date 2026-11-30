using Database_EFcore_DBFirst.AppDbContextModels;
using Features.UserFeature;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace Controllers
{
    // api/User
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _service;

        public UserController()
        {
            _service = new UserService();
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var response = _service.GetUsers(new UserListRequestModel());
            if (response is null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Empty response from UserService.");
            }

            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }

        // api/User/edit/1 or api/User/1
        [HttpGet("edit/{id}")]
        [HttpGet("{id}")]
        public IActionResult GetUser([FromRoute] int id)
        {
            var response = _service.GetUser(new UserEditRequestModel { Id = id });
            if (response is null)
            {
                return NotFound();
            }

            return response.IsSuccess ? Ok(response) : NotFound(response);
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] UserCreateRequestModel? request)
        {
            if (request is null)
            {
                return BadRequest("Request body is required.");
            }

            var response = _service.CreateUser(request);
            if (response is null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Empty response from UserService.");
            }

            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }

        [HttpPut]
        public IActionResult UpsertUsers()
        {
            return Ok("Update users");
        }

        [HttpPatch("{id}")]
        public IActionResult PatchUser([FromRoute] int id, [FromBody] UserPatchRequestModel? request)
        {
            if (request is null)
            {
                return BadRequest("Request body is required.");
            }

            request.Id = id;
            var response = _service.PatchUser(request);
            if (response is null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Empty response from UserService.");
            }

            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }

        // Delete by route id
        [HttpDelete("{id}")]
        public IActionResult DeleteUser([FromRoute] int id)
        {
            var deleteRequest = new UserDeleteRequestModel { Id = id };
            var response = _service.DeleteUser(deleteRequest);
            if (response is null)
            {
                return NotFound();
            }

            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }
    }
}