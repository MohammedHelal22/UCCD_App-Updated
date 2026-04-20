using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UCCD_App.Dto;
using UCCD_App.Services;

namespace UCCD_App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        // ADD to Wishlist
        [HttpPost]
        public async Task<IActionResult> AddToWishlist([FromBody] WishlistDto dto)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(studentId))
                return Unauthorized();

            await _wishlistService.AddToWishlistAsync(studentId, dto);

            return Ok(new { message = "Added to wishlist" });
        }

        // GET Wishlist
        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(studentId))
                return Unauthorized();

            var result = await _wishlistService.GetStudentWishlistAsync(studentId);

            return Ok(result);
        }

        // DELETE from Wishlist
        [HttpDelete("{courseId}")]
        public async Task<IActionResult> RemoveFromWishlist(int courseId)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(studentId))
                return Unauthorized();

            var removed =
                await _wishlistService.RemoveFromWishlistAsync(studentId, courseId);

            if (!removed)
                return NotFound(new { message = "Course not found in wishlist" });

            return Ok(new { message = "Removed from wishlist" });
        }
    }
}

