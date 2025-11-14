using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestApi.Entities.dto;
using RestApi.Services;

namespace RestApi.Controllers;

[ApiController]
[Route("api/reservation")]
[Authorize] // Tous les endpoints nécessitent une authentification
public class ReservationController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationDto createReservationDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Utilisateur non authentifié" });
            }

            var reservation = await _reservationService.CreateReservationAsync(userId, createReservationDto);
            return Ok(new
            {
                message = "Réservation créée avec succès",
                reservation = new
                {
                    reservation.Id,
                    reservation.RoomId,
                    reservation.StartDate,
                    reservation.EndDate
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetUserReservations()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Utilisateur non authentifié" });
            }

            var reservations = await _reservationService.GetUserReservationsAsync(userId);
            return Ok(reservations.Select(r => new
            {
                r.Id,
                r.RoomId,
                RoomName = r.Room.Name,
                r.StartDate,
                r.EndDate
            }));
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReservation(int id)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Utilisateur non authentifié" });
            }

            var result = await _reservationService.DeleteReservationAsync(id, userId);
            if (result)
            {
                return Ok(new { message = "Réservation supprimée avec succès" });
            }
            return NotFound(new { message = "Réservation non trouvée" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
