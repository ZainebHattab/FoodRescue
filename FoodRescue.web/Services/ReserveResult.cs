namespace FoodRescue.web.Services;

public class ReserveResult
{
    public bool Succeeded { get; private init; }
    public string? Error { get; private init; }
    public int ReservationId { get; private init; }

    public static ReserveResult Ok(int reservationId) =>
        new() { Succeeded = true, ReservationId = reservationId };

    public static ReserveResult Fail(string error) =>
        new() { Succeeded = false, Error = error };
}