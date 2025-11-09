using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var wishlist = await _wishlistService.GetWishlistAsync(User);
            return Ok(wishlist);
        }

        [HttpGet("ids")]
        public async Task<IActionResult> GetWishlistIds()
        {
            var wishlistIds = await _wishlistService.GetWishlistIdsAsync(User);
            return Ok(wishlistIds);
        }

        [HttpPost("toggle/{productId}")]
        public async Task<IActionResult> ToggleWishlist(int productId)
        {
            var isFavorited = await _wishlistService.ToggleWishlistAsync(productId, User);
            return Ok(new { isFavorited });
        }
    }
}
