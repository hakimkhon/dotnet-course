public static class StringExtensions
{
    public static string IsBlank(this string? value) =>
        (value == null || value.Trim() == "") ? "true" : "false";

    public static string RemoveSpaces(this string value) => value.RemoveSpaces();

    public static string ToInitials(this string value) => value.ToInitials();
}
