using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace WarehouseMonitor
{
    public static class AuthOptions
    {
        // Издатель токена (обычно URL вашего API)
        public const string ISSUER = "WarehouseMonitorAPI";

        // Потребитель токена (кто будет использовать токен, обычно URL клиента)
        public const string AUDIENCE = "WarehouseMonitorClient";

        // Ключ шифрования (должен быть минимум 32 символа, можно сгенерировать GUID)
        // ВАЖНО: в реальном проекте хранить в appsettings.json!
        private const string KEY = "{20C91DC6-F516-4E66-9D78-977C8AB566C1}";

        // Время жизни токена в минутах
        public const int LIFETIME = 120; 

        // Метод, возвращающий симметричный ключ шифрования
        public static SymmetricSecurityKey GetSymmetricSecurityKey()
        {
            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KEY));
        }
    }
}