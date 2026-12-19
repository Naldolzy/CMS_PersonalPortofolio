using CMS_PersonalPortofolio.DataAccess.Models;
using CMS_PersonalPortofolio.DTO.Account;
using CMS_PersonalPortofolio.Repository.Interfaces;
using CMS_PersonalPortofolio.Service.Helpers;
using CMS_PersonalPortofolio.Service.Interfaces;

namespace CMS_PersonalPortofolio.Service.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<(bool Success, string Message, UserDTO? User)> LoginAsync(LoginDTO loginDto)
        {
            if (string.IsNullOrWhiteSpace(loginDto.Email) || string.IsNullOrWhiteSpace(loginDto.Password))
            {
                return (false, "Email dan password tidak boleh kosong.", null);
            }

            var user = await _userRepository.GetByEmailAsync(loginDto.Email.Trim());
            if (user == null || !user.IsActive || !PasswordHasherHelper.VerifyPassword(loginDto.Password, user.password))
            {
                return (false, "Email atau password tidak sesuai.", null);
            }

            // Auto-upgrade password lama yang masih plain text ke PBKDF2 hash
            if (!PasswordHasherHelper.IsHashed(user.password))
            {
                user.password = PasswordHasherHelper.HashPassword(loginDto.Password);
                await _userRepository.SaveChangesAsync();
            }

            var userDto = new UserDTO
            {
                UserID = user.id,
                Name = user.name,
                Email = user.email,
                Role = user.role,
                CreatedAt = user.created_at ?? DateTime.Now
            };

            return (true, "Login berhasil.", userDto);
        }

        public async Task<(bool Success, string Message)> RegisterAsync(RegisterDTO registerDto)
        {
            if (string.IsNullOrWhiteSpace(registerDto.Name) ||
                string.IsNullOrWhiteSpace(registerDto.Email) ||
                string.IsNullOrWhiteSpace(registerDto.Password))
            {
                return (false, "Data pendaftaran tidak lengkap.");
            }

            string normalizedEmail = registerDto.Email.Trim();
            bool exists = await _userRepository.IsExistsByEmail(normalizedEmail);
            if (exists)
            {
                return (false, "Email ini sudah terdaftar. Silakan gunakan email lain.");
            }

            var newUser = new Users
            {
                name = registerDto.Name.Trim(),
                email = normalizedEmail,
                password = PasswordHasherHelper.HashPassword(registerDto.Password),
                role = await _userRepository.GetUserCountAsync() == 0 ? "admin" : "editor",
                created_at = DateTime.Now
            };

            await _userRepository.AddAsync(newUser);
            await _userRepository.SaveChangesAsync();

            return (true, "Pendaftaran berhasil! Silakan masuk menggunakan akun baru Anda.");
        }
    }
}
