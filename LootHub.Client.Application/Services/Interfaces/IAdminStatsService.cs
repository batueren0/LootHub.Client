using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Stats;

namespace LootHub.Client.Application.Services.Interfaces;

public interface IAdminStatsService
{
    Task<ServiceResult<SalesStatsResponse>> GetSalesAsync(int days, CancellationToken ct = default);
}
