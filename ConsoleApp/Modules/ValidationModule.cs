namespace ConsoleApp.Modules
{
    public static class ValidationModule
    {
        public static bool IsValidNumber(int n, int min, int max) => n >= min && n <= max;
        public static bool IsValidArray(int[] arr) => arr != null && arr.Length > 0;
    }
}