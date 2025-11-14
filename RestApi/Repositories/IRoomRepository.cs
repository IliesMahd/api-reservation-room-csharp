using RestApi.Entities;

namespace RestApi.Repositories;

public interface IRoomRepository
{
    Task<Room?> GetByIdAsync(int id);
    Task<Room?> GetByIdWithReservationsAsync(int id);
    Task<IEnumerable<Room>> GetAllAsync();
    Task<Room> CreateAsync(Room room);
    Task<Room> UpdateAsync(Room room);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
