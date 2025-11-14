using RestApi.Entities;
using RestApi.Entities.dto;
using RestApi.Repositories;

namespace RestApi.Services;

public interface IRoomService
{
    Task<Room> CreateRoomAsync(CreateRoomDto createRoomDto);
    Task<IEnumerable<Room>> GetAllRoomsAsync();
    Task<bool> DeleteRoomAsync(int id);
    Task<Room?> GetRoomByIdAsync(int id);
}

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;

    public RoomService(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public async Task<Room> CreateRoomAsync(CreateRoomDto createRoomDto)
    {
        if (createRoomDto.Capacity <= 0)
        {
            throw new Exception("La capacité de la salle doit être supérieure à 0.");
        }

        var room = new Room
        {
            Name = createRoomDto.Name,
            Capacity = createRoomDto.Capacity
        };

        return await _roomRepository.CreateAsync(room);
    }

    public async Task<IEnumerable<Room>> GetAllRoomsAsync()
    {
        return await _roomRepository.GetAllAsync();
    }

    public async Task<Room?> GetRoomByIdAsync(int id)
    {
        return await _roomRepository.GetByIdAsync(id);
    }

    public async Task<bool> DeleteRoomAsync(int id)
    {
        var exists = await _roomRepository.ExistsAsync(id);
        if (!exists)
        {
            throw new Exception("La salle n'existe pas.");
        }

        return await _roomRepository.DeleteAsync(id);
    }
}
