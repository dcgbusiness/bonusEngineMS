namespace BonusEngineMS.Shared;

public static class ApplicationConstants
{
    public static class Headers
    {
        public static string SIGNATURE = "signature";
        public static string TOKEN = "access_token";
    }

    public enum CallbackType
    {
        BALANCE,
        UPDATE_BONUS,
        ALLOCATE_BONUS
    }
}
