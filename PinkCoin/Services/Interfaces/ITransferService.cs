using PinkCoin.Models;

namespace PinkCoin.Services.Interfaces;

public interface ITransferService
{
    Task<List<Transfer>> GetTransfersAsync(int userId, DateOnly? from = null, DateOnly? to = null);
    Task<Transfer> CreateTransferAsync(Transfer transfer);
    Task DeleteTransferAsync(int transferId);
}
