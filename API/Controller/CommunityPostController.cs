using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using u_navigator_backend.Application.DTOs;
using u_navigator_backend.Application.DTOs.Posts;
using u_navigator_backend.Application.Interfaces;
using u_navigator_backend.Application.Interfaces.Posts;
using u_navigator_backend.Infrastructure.Storage;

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

        // GET /api/communityPost/image/{id} -> streams the image from GridFS
        [HttpGet("image/{id}")]
        public async Task<IActionResult> GetImage(string id, [FromServices] IImageStore imageStore,
            CancellationToken ct)
        {
            var res = await imageStore.DownloadAsync(id, ct);
            if (res is null) return NotFound();

            // Browser cache hint (optional)
            Response.Headers["Cache-Control"] = "public,max-age=86400";
            return File(res.Value.Stream, res.Value.ContentType);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetByUserId(string userId)
            => Ok(await _service.GetByUserIdAsync(userId));

        [HttpGet("by-degree/{degreeId}")]
        public async Task<IActionResult> GetByDegreeId(string degreeId)
            => Ok(await _service.GetByDegreeIdAsync(degreeId));
    }
}
 
    
