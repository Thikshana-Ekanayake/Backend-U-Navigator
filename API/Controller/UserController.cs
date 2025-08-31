using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using u_navigator_backend.Application.Interfaces.Auth;
using u_navigator_backend.Infrastructure.Storage;
using u_navigator_backend.Application.Interfaces.User;

namespace u_navigator_backend.API.Controllers
{
    [Route("api/user")]
    [ApiController]
    [Authorize] // Require authentication for all endpoints in this controller
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IUserGeneralService _userGeneralService;
        public UserController(IUserService userService, IUserGeneralService userGeneralService)
        {
            _userService = userService;
            _userGeneralService = userGeneralService;
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { message = "id is required" });

            var user = await _userService.GetUserByIdAsync(id);
            if (user is null)
                return NotFound(new { message = "User not found" });

            return Ok(user);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { message = "Invalid token" });

            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(user);
        }

        // POST /api/user/profile-image
        [HttpPost("profile-image")]
        [Consumes("multipart/form-data")]
        [RequestFormLimits(MultipartBodyLengthLimit = 10_000_000)] // 10MB
        public async Task<IActionResult> UploadProfileImage([FromForm] IFormFile image, CancellationToken ct)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized(new { message = "Invalid token" });

            var (fileId, contentType, size, url) = await _userGeneralService.UploadProfileImageAsync(userId, image, ct);
            return Ok(new { fileId, contentType, size, url });
        }

        // GET /api/user/profile-image/{id}  -> stream from GridFS (same style as CommunityPostController)
        [AllowAnonymous] // optional; keep if you want everyone to view profile pics
        [HttpGet("profile-image/{id}")]
        public async Task<IActionResult> GetProfileImage(string id, [FromServices] IProfileImageStore imageStore, CancellationToken ct)
        {
            var res = await imageStore.DownloadAsync(id, ct);
            if (res is null) return NotFound();
            Response.Headers["Cache-Control"] = "public,max-age=86400";
            return File(res.Value.Stream, res.Value.ContentType);
        }

        // DELETE /api/user/profile-image
        [HttpDelete("profile-image")]
        public async Task<IActionResult> DeleteProfileImage(CancellationToken ct)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized(new { message = "Invalid token" });

            var ok = await _userGeneralService.DeleteProfileImageAsync(userId, ct);
            return ok ? NoContent() : NotFound();
        }

    }
}