using Microsoft.EntityFrameworkCore;
using weblego_backend_aspdotnet.Authentication;
using weblego_backend_aspdotnet.Configurations;
using weblego_backend_aspdotnet.Data;
using weblego_backend_aspdotnet.Models.Auth;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly WebLegoContext _context;
        private readonly JwtSettings _jwtSettings;

        public AuthService(WebLegoContext context, JwtSettings jwtSettings)
        {
            _context = context;
            _jwtSettings = jwtSettings;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
        {            var userAccount = await _context.TaiKhoans
                                            .Include(tk => tk.IdNdNavigation)
                                            .FirstOrDefaultAsync(tk => tk.TenDangNhap == request.Username);

            if (userAccount == null || !PasswordHelper.VerifyPassword(request.Password, userAccount.MatKhau))
            {
                return null; // Return null to indicate failed login
            }

            // Generate JWT token
            var token = JwtHelper.GenerateJwtToken(
                userAccount.IdNd.ToString(),
                userAccount.Email,
                _jwtSettings
            );

            var userProfile = new UserProfileResponseDto
            {
                Username = userAccount.TenDangNhap,
                Email = userAccount.Email,
                Role = userAccount.VaiTro,
                // Map other fields from userAccount.IdNdNavigation if needed
                FullName = userAccount.IdNdNavigation.HoTen,
                DateOfBirth = userAccount.IdNdNavigation.NgaySinh,
                PhoneNumber = userAccount.IdNdNavigation.SoDienThoai,
                Address = userAccount.IdNdNavigation.DiaChi,
                Ward = userAccount.IdNdNavigation.Phuong
            };

            var response = new LoginResponseDto
            {
                Token = token,
                UserProfile = userProfile
            };

            // Update last login time
            userAccount.LanDangNhapCuoi = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return response;
        }

        public async Task<bool> RegisterAsync(RegisterRequestDto request)
        {
            // Check if username or email already exists
            if (await _context.TaiKhoans.AnyAsync(tk => tk.TenDangNhap == request.Username || tk.Email == request.Email))
            {
                return false; // User already exists
            }

            // Create a new NguoiDung entity
            var newUser = new Models.Entities.NguoiDung
            {
                HoTen = request.FullName,
                NgaySinh = request.DateOfBirth,
                SoDienThoai = request.PhoneNumber,
                DiaChi = request.Address,
                Phuong = request.Ward
            };

            _context.NguoiDungs.Add(newUser);
            await _context.SaveChangesAsync(); // Save to get the new user's ID

            // Create a new TaiKhoan entity
            var newUserAccount = new Models.Entities.TaiKhoan
            {
                IdNd = newUser.IdNd,
                TenDangNhap = request.Username,
                Email = request.Email,
                MatKhau = PasswordHelper.HashPassword(request.Password),
                VaiTro = "customer", // Default role
                LoaiTk = "local", // Set account type to local
                NgayTao = DateTime.UtcNow,
                TrangThai = true // Active
            };

            _context.TaiKhoans.Add(newUserAccount);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
