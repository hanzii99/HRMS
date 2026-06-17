using HRMS.Shared.DTO;
using System.Net.Http.Json;

namespace HRMS.Client.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;

        public AuthService(HttpClient http)
        {
            _http = http;
        }

        public async Task<LoginResponseDto?> Login(LoginDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/Auth/login", dto);

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<LoginResponseDto>();

            return null;
        }

        public async Task<bool> Register(RegisterDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/Auth/register", dto);
            return response.IsSuccessStatusCode;
        }
    }
}