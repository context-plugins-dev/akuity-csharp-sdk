using Akuity.Models;

namespace Akuity.Requests.AuthService;

/// <summary>
/// The inputs of the AuthServiceGetDeviceToken operation.
/// </summary>
public sealed record AuthServiceGetDeviceTokenRequest
{
    public required AkuityAuthV1GetDeviceTokenRequest Body { get; init; }
}
