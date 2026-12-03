using AuctionService.Data;
using AuctionService.DTOs;
using AuctionService.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.Controllers;

[ApiController]
[Route("api/auctions")]
public class AuctionsController(AuctionDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuctionDto>>> GetAuctions([FromQuery] DateTime? date)
    {
        var query = context.Auctions.Include(a => a.Item).AsQueryable();

        if (date.HasValue)
        {
            query = query.Where(a => a.UpdatedAt > date.Value);
        }

        var auctions = await query
            .OrderBy(a => a.Item.Make)
            .ThenBy(a => a.Item.Model)
            .ToListAsync();

        return Ok(auctions.Select(ToDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AuctionDto>> GetAuctionById(string id)
    {
        var auction = await context.Auctions
            .Include(a => a.Item)
            .FirstOrDefaultAsync(a => a.Id == id);

        return auction is null ? NotFound() : Ok(ToDto(auction));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<AuctionDto>> CreateAuction(CreateAuctionDto dto)
    {
        var auction = new Auction
        {
            ReservePrice = dto.ReservePrice,
            Seller = User.Identity?.Name,
            AuctionEnd = dto.AuctionEnd,
            Status = Status.Live,
            Item = new Item
            {
                Make = dto.Make,
                Model = dto.Model,
                Year = dto.Year,
                Color = dto.Color,
                Mileage = dto.Mileage,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl
            }
        };

        context.Auctions.Add(auction);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAuctionById), new { id = auction.Id }, ToDto(auction));
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<ActionResult<AuctionDto>> UpdateAuction(string id, UpdateAuctionDto dto)
    {
        var auction = await context.Auctions
            .Include(a => a.Item)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (auction is null) return NotFound();
        if (!IsSeller(auction)) return Forbid();
        if (auction.CurrentHighBid > 0) return BadRequest("An auction with bids cannot be updated.");

        if (dto.Make is not null) auction.Item.Make = dto.Make;
        if (dto.Model is not null) auction.Item.Model = dto.Model;
        if (dto.Description is not null) auction.Item.Description = dto.Description;
        if (dto.Year.HasValue) auction.Item.Year = dto.Year.Value;
        if (dto.Color is not null) auction.Item.Color = dto.Color;
        if (dto.Mileage.HasValue) auction.Item.Mileage = dto.Mileage.Value;

        auction.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        return Ok(ToDto(auction));
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuction(string id)
    {
        var auction = await context.Auctions
            .Include(a => a.Item)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (auction is null) return NotFound();
        if (!IsSeller(auction)) return Forbid();
        if (auction.CurrentHighBid > 0) return BadRequest("An auction with bids cannot be deleted.");

        context.Auctions.Remove(auction);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [Authorize]
    [HttpPost("test")]
    public ActionResult<string> TestAuth()
    {
        return Ok(User.Identity?.Name);
    }

    private bool IsSeller(Auction auction)
    {
        return string.Equals(auction.Seller, User.Identity?.Name, StringComparison.Ordinal);
    }

    private static AuctionDto ToDto(Auction auction)
    {
        return new AuctionDto
        {
            Id = auction.Id,
            ReservePrice = auction.ReservePrice ?? 0,
            Seller = auction.Seller,
            Winner = auction.Winner,
            SoldAmount = auction.SoldAmount,
            CurrentHighBid = auction.CurrentHighBid,
            CreatedAt = auction.CreatedAt,
            UpdatedAt = auction.UpdatedAt,
            AuctionEnd = auction.AuctionEnd,
            Status = auction.Status.ToString(),
            Make = auction.Item.Make,
            Model = auction.Item.Model,
            Description = auction.Item.Description,
            Year = auction.Item.Year,
            Color = auction.Item.Color,
            Mileage = auction.Item.Mileage,
            ImageUrl = auction.Item.ImageUrl
        };
    }
}
