using System.Security.Claims;
using Application.DTOs.Cart;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CartItemDto>>> Get(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var items = await _cartService.GetCartAsync(userId, cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<CartItemDto>> AddOrUpdate([FromBody] CartUpdateRequestDto request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var item = await _cartService.AddOrUpdateAsync(userId, request, cancellationToken);
        return Ok(item);
    }

    [HttpDelete("{productId:guid}")]
    public async Task<IActionResult> Remove(Guid productId, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var removed = await _cartService.RemoveAsync(userId, productId, cancellationToken);
        if (!removed) return NotFound();
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> Clear(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        await _cartService.ClearAsync(userId, cancellationToken);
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
