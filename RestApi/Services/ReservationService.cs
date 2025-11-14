using RestApi.Entities;
using RestApi.Entities.dto;
using RestApi.Repositories;

namespace RestApi.Services;

public interface IReservationService
{
    Task<Reservation> CreateReservationAsync(int userId, CreateReservationDto createReservationDto);
    Task<IEnumerable<Reservation>> GetUserReservationsAsync(int userId);
    Task<bool> DeleteReservationAsync(int id, int userId);
}

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IRoomRepository _roomRepository;

    public ReservationService(IReservationRepository reservationRepository, IRoomRepository roomRepository)
    {
        _reservationRepository = reservationRepository;
        _roomRepository = roomRepository;
    }

    public async Task<Reservation> CreateReservationAsync(int userId, CreateReservationDto createReservationDto)
    {
        if (createReservationDto.EndDate <= createReservationDto.StartDate)
        {
            throw new Exception("La date de fin doit être postérieure à la date de début.");
        }

        var roomExists = await _roomRepository.ExistsAsync(createReservationDto.RoomId);
        if (!roomExists)
        {
            throw new Exception("La salle spécifiée n'existe pas.");
        }

        var isAvailable = await _reservationRepository.IsRoomAvailableAsync(
            createReservationDto.RoomId,
            createReservationDto.StartDate,
            createReservationDto.EndDate
        );

        if (!isAvailable)
        {
            throw new Exception("La salle n'est pas disponible pour les dates demandées.");
        }

        var reservation = new Reservation
        {
            UserId = userId,
            RoomId = createReservationDto.RoomId,
            StartDate = createReservationDto.StartDate,
            EndDate = createReservationDto.EndDate
        };

        return await _reservationRepository.CreateAsync(reservation);
    }

    public async Task<IEnumerable<Reservation>> GetUserReservationsAsync(int userId)
    {
        return await _reservationRepository.GetByUserIdAsync(userId);
    }

    public async Task<bool> DeleteReservationAsync(int id, int userId)
    {
        var reservation = await _reservationRepository.GetByIdAsync(id);

        if (reservation == null)
        {
            throw new Exception("La réservation n'existe pas.");
        }

        if (reservation.UserId != userId)
        {
            throw new Exception("Vous n'êtes pas autorisé à supprimer cette réservation.");
        }

        return await _reservationRepository.DeleteAsync(id);
    }
}
