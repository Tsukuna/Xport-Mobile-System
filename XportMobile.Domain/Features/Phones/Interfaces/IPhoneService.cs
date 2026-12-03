using XportMobile.Domain.Features.Phones.Models;
using XportMobile.Shared;

namespace XportMobile.Domain.Features.Phones.Interfaces;

public interface IPhoneService
{
    Task<Result<List<PhoneDto>>> GetPhonesAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<Result<PhoneDto>> GetPhoneByIdAsync(int id, CancellationToken ct = default);
    Task<Result<PhoneDto>> CreatePhoneAsync(CreatePhoneRequest request, CancellationToken ct = default);
    Task<Result<PhoneDto>> UpdatePhoneAsync(int id, UpdatePhoneRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeactivatePhoneAsync(int id, CancellationToken ct = default);
}
