namespace GORTEN
{
    public static class CurrentUser
    {
        public static Models.User User { get; set; }
        public static bool IsAccountant => User?.RoleName == "Бухгалтер";
        public static bool IsUser => User?.RoleName == "Пользователь";
    }
}