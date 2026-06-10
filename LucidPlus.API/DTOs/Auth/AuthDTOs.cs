namespace LucidPlus.API.DTOs.Auth;

public record RegisterRequest(
    string FullName,
    string Email,
    string Password,
    string Role // "Owner" or "Renter"
);

public record LoginRequest(
    string Email,
    string Password
);

public record AuthResponse(
    string Token,
    string UserId,
    string FullName,
    string Email,
    string Role
);

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword
);
