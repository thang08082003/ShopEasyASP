using System.Security.Claims;
using Application.DTOs.Wishlist;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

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

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WishlistItemDto>>> Get(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var items = await _wishlistService.GetWishlistAsync(userId, cancellationToken);
        return Ok(items);
    }

    [HttpPost("{productId:guid}")]
    public async Task<ActionResult<WishlistItemDto>> Add(Guid productId, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var item = await _wishlistService.AddAsync(userId, productId, cancellationToken);
        return Ok(item);
    }

    [HttpDelete("{productId:guid}")]
    public async Task<IActionResult> Remove(Guid productId, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var removed = await _wishlistService.RemoveAsync(userId, productId, cancellationToken);
        if (!removed) return NotFound();
        return NoContent();
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }
        throw new UnauthorizedAccessException("User id is missing in token.");
    }
}
