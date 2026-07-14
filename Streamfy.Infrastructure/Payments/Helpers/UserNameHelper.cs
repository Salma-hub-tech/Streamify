namespace Streamfy.Infrastructure.Payments.Helpers;

public static class UserNameHelper
{
    public static (string FirstName, string LastName) Split(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return ("User", "");

        var parts = fullName.Trim().Split(' ', 2);

        return parts.Length == 1
            ? (parts[0], "")
            : (parts[0], parts[1]);
    }
}