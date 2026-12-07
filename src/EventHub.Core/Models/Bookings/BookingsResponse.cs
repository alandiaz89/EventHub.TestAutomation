using EventHub.Core.Models.Events;

namespace EventHub.Core.Models.Bookings;

public sealed record BookingsResponse(bool Success, IReadOnlyList<BookingItem>? Data, Pagination? Pagination);

public sealed record BookingItem(
    int Id,
    int EventId,
    string? CustomerName,
    string? CustomerEmail,
    string? CustomerPhone,
    int Quantity,
    string? TotalPrice,
    string? Status,
    string? BookingRef,
    EventItem? Event
);

public sealed record Pagination(int Total, int Page, int Limit, int TotalPages);
