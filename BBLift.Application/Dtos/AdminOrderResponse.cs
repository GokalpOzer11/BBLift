using BBLift.Domain.Enums;

namespace BBLift.Application.Dtos;

public record AdminOrderResponse(
    Guid Id,
    Guid AppUserId,
    string UserFullName,
    string UserEmail,
    Guid MembershipPackageId,
    string PackageName,
    decimal TotalAmount,
    string Currency,
    OrderStatus Status,
    DateTimeOffset CreatedOn,
    Guid? PaymentId,
    PaymentMethod? Method,
    PaymentStatus? PaymentState
);