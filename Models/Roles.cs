namespace e_commerce.Models
{
    // Nombres de los roles, en un solo lugar para no escribirlos a mano en cada [Authorize]
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Cliente = "Cliente";
    }
}
