namespace Srmp.Api.Extensions
{
    public static class StringExtensions
    {
        // so typing % or _ searches for those characters instead of acting as wildcards
        public static string EscapeLikePattern(this string value)
        {
            return value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
        }
    }
}
