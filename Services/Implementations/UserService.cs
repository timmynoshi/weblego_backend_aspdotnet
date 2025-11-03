using Microsoft.EntityFrameworkCore;
using weblego_backend_aspdotnet.Authentication;
using weblego_backend_aspdotnet.Data;
using weblego_backend_aspdotnet.Models.Auth;
using weblego_backend_aspdotnet.Models.Entities;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly WebLegoContext _context;

        public UserService(WebLegoContext context)
        {
            _context = context;
        }

        public async Task<UserProfileResponseDto?> GetUserProfileAsync(int userId)
        {
            var userAccount = await _context.TaiKhoans
                .Include(tk => tk.IdNdNavigation) // Eager load NguoiDung
                .FirstOrDefaultAsync(tk => tk.IdNd == userId);

            if (userAccount == null || userAccount.IdNdNavigation == null)
            {
                return null;
            }

            var user = userAccount.IdNdNavigation;

            // Find the province ID based on the ward ID
            string? provinceId = null;
            if (!string.IsNullOrEmpty(user.Phuong))
            {
                var ward = await _context.PhuongXas.FindAsync(user.Phuong);
                if (ward != null)
                {
                    provinceId = ward.IdTinhTp;
                }
            }

            return new UserProfileResponseDto
            {
                Id = user.IdNd,
                Username = userAccount.TenDangNhap,
                Email = userAccount.Email,
                FullName = user.HoTen,
                DateOfBirth = user.NgaySinh,
                PhoneNumber = user.SoDienThoai,
                Address = user.DiaChi,
                Ward = user.Phuong,
                Role = userAccount.VaiTro,
                ProvinceId = provinceId
            };
        }

        public async Task<bool> UpdateUserProfileAsync(int userId, UpdateUserProfileRequestDto request)
        {
            var userAccount = await _context.TaiKhoans
                .Include(tk => tk.IdNdNavigation)
                .FirstOrDefaultAsync(tk => tk.IdNd == userId);

            if (userAccount == null || userAccount.IdNdNavigation == null)
            {
                return false;
            }

            // Update NguoiDung entity
            var user = userAccount.IdNdNavigation;
            user.HoTen = request.FullName;
            user.NgaySinh = request.DateOfBirth;
            user.SoDienThoai = request.PhoneNumber;
            user.DiaChi = request.Address;
            user.Phuong = request.Ward;

            // Update TaiKhoan entity
            userAccount.Email = request.Email;

            // Update password if a new one is provided
            if (!string.IsNullOrWhiteSpace(request.NewPassword))
            {
                userAccount.MatKhau = PasswordHelper.HashPassword(request.NewPassword);
            }

            _context.TaiKhoans.Update(userAccount);
            _context.NguoiDungs.Update(user);

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
