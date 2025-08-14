using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using u_navigator_backend.Application.DTOs;
using u_navigator_backend.Application.DTOs.Posts;
using u_navigator_backend.Application.Interfaces;
using u_navigator_backend.Application.Interfaces.Posts;

namespace u_navigator_backend.API.Controllers
{
    [Route("api/community")]
    [ApiController]
    //[Authorize]
    public class CommunityPostController : ControllerBase
    {
        private readonly ICommunityPostService _postService;

        public CommunityPostController(ICommunityPostService postService)
        {
            _postService = postService;
        }

        // POST: /api/community
        [HttpPost]
        public async Task<IActionResult> CreatePost([FromBody] CreateCommunityPostDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized(new { message = "Invalid token" });

            await _postService.AddPostAsync(dto, userId);
            return Ok(new { message = "Post created successfully" });
        }

        // GET: /api/community/degree/{degreeId}
        [HttpGet("degree/{degreeId}")]
        public async Task<IActionResult> GetPostsByDegree(string degreeId)
        {
            var posts = await _postService.GetPostsByDegreeAsync(degreeId);
            return Ok(posts);
        }

        // GET: /api/community/user
        [HttpGet("user")]
        public async Task<IActionResult> GetUserPosts()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized(new { message = "Invalid token" });

            var posts = await _postService.GetPostsByUserAsync(userId);
            return Ok(posts);
        }
    }
}
