using Microsoft.EntityFrameworkCore;
using PinkCoin.Data;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Services;

public class TransferService : ITransferService
{
    private readonly AppDbContext _db;

    public TransferService(AppDbContext db) => _db = db;

    public async Task<List<Transfer>> GetTransfersAsync(int userId, DateOnly? from, DateOnly? to)
    {
        var query = _db.Transfers
            .Include(t => t.FromAccount)
            .Include(t => t.ToAccount)
            .Where(t => t.UserId == userId);

        if (from.HasValue) query = query.Where(t => t.TransferDate >= from.Value);
        if (to.HasValue) query = query.Where(t => t.TransferDate <= to.Value);

        return await query.OrderByDescending(t => t.TransferDate).ToListAsync();
    }

    public async Task<Transfer> CreateTransferAsync(Transfer transfer)
    {
        transfer.CreatedAt = DateTime.UtcNow;

        var fromAcc = await _db.Accounts.FindAsync(transfer.FromAccountId)
            ?? throw new InvalidOperationException("Счёт-источник не найден");
        var toAcc = await _db.Accounts.FindAsync(transfer.ToAccountId)
            ?? throw new InvalidOperationException("Счёт-назначение не найден");

        fromAcc.Balance -= transfer.Amount;
        toAcc.Balance += transfer.Amount;

        _db.Transfers.Add(transfer);
        await _db.SaveChangesAsync();
        return transfer;
    }

    public async Task DeleteTransferAsync(int transferId)
    {
        var transfer = await _db.Transfers.FindAsync(transferId);
        if (transfer == null) return;

        var fromAcc = await _db.Accounts.FindAsync(transfer.FromAccountId);
        var toAcc = await _db.Accounts.FindAsync(transfer.ToAccountId);
        if (fromAcc != null) fromAcc.Balance += transfer.Amount;
        if (toAcc != null) toAcc.Balance -= transfer.Amount;

        _db.Transfers.Remove(transfer);
        await _db.SaveChangesAsync();
    }
}
