using Domain_DAL_BLL_.Features.UserFeature;
using Domain_DAL_BLL_.Models.UserModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentataion_layer_webApi_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserServices _service;
        private readonly ILogger<UserServices> _logger;

        public UserController(UserServices service, ILogger<UserServices> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsersAsync()
        {
            _logger.LogInformation("GetUsersAsync() => Fetching all users");// making log

            var response = await _service.GetUsersAsync(new UserListRequestModel());
            if (response is null)
            {
                _logger.LogWarning("GetUsersAsync() => Fetching fail");
                return StatusCode(StatusCodes.Status500InternalServerError, response);
                
            }

            if(response.IsSuccess)
            {
                _logger.LogInformation("GetUsersAsync() => Fetching all users successfully");
                return Ok(response);
            }

            _logger.LogWarning("GetUsersAsync() => Fetching fail");
            return StatusCode(StatusCodes.Status500InternalServerError, response);

        }

        // api/User/edit/1 or api/User/1
        [HttpGet("edit/{id}")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser([FromRoute] int id)
        {
            var response = await _service.GetUserAsync(new UserEditRequestModel { Id = id });
            if (response is null)
            {
                return NotFound(response);
            }

            return response.IsSuccess ? Ok(response) : NotFound(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserAsync([FromBody] UserCreateRequestModel? request)
        {
            if (request is null)
            {
                return BadRequest("Request body is required.");
            }

            var response = await _service.CreateUserAsync(request);
            if (response is null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }



        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchUserAsync([FromRoute] int id, [FromBody] UserPatchRequestModel? request)
        {
            if (request is null)
            {
                return BadRequest("Request body is required.");
            }

            int ID = id;
            var response = await _service.PatchUser(ID, request);
            if (response is null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }

        // Delete by route id
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserAsync([FromRoute] int id)
        {
            var deleteRequest = new UserDeleteRequestModel { Id = id };
            var response = await _service.DeleteUser(deleteRequest);
            if (response is null)
            {
                return NotFound(response);
            }

            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }
    }
}
