using Application.DTOs.Coupons;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CouponsController : ControllerBase
{
    private readonly ICouponService _couponService;

    public CouponsController(ICouponService couponService)
    {
        _couponService = couponService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyList<CouponDto>>> GetAll(CancellationToken cancellationToken)
    {
        var coupons = await _couponService.GetCouponsAsync(cancellationToken);
        return Ok(new { data = coupons });
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CouponDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var coupon = await _couponService.GetCouponAsync(id, cancellationToken);
        if (coupon is null) return NotFound();
        return Ok(new { data = coupon });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CouponDto>> Create([FromBody] CouponCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        var created = await _couponService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, new { data = created });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CouponDto>> Update(Guid id, [FromBody] CouponCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        var updated = await _couponService.UpdateAsync(id, dto, cancellationToken);
        if (updated is null) return NotFound();
        return Ok(new { data = updated });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _couponService.DeleteAsync(id, cancellationToken);
        if (!deleted) return NotFound();
        return NoContent();
    }

    [HttpPost("apply")]
    [Authorize]
    public async Task<ActionResult<CouponApplyResultDto>> Apply([FromBody] CouponApplyRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _couponService.ApplyAsync(request, cancellationToken);
        if (result is null) return BadRequest(new { error = "Invalid or inapplicable coupon." });
        return Ok(new { data = result });
    }
}