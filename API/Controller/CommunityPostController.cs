using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using u_navigator_backend.Application.DTOs;
using u_navigator_backend.Application.DTOs.Posts;
using u_navigator_backend.Application.Interfaces;
using u_navigator_backend.Application.Interfaces.Posts;

namespace u_navigator_backend.API.Controllers
{
    [Route("api/communityPost")]
    [ApiController]
    //[Authorize]
    public class CommunityPostController : ControllerBase
    {
        private readonly ICommunityPostService _service;
        public CommunityPostController(ICommunityPostService service) => _service = service;

        // CREATE (multipart/form-data). Image is optional and only validated if present.
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestFormLimits(MultipartBodyLengthLimit = 10_000_000)] // 10MB
        public async Task<IActionResult> Create([FromForm] CreateCommunityPostForm form, CancellationToken ct)
        {
            var created = await _service.CreateFromFileAsync(form, ct);
            return CreatedAtAction(nameof(GetAll), null, created);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetByUserId(string userId)
            => Ok(await _service.GetByUserIdAsync(userId));
    }
}