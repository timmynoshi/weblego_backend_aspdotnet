using Microsoft.EntityFrameworkCore;
using weblego_backend_aspdotnet.Authentication;
using weblego_backend_aspdotnet.Data;
using weblego_backend_aspdotnet.Models.Auth;
using weblego_backend_aspdotnet.Models.DTOs;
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

        public async Task<IEnumerable<AdminUserDto>> GetAdminUsersAsync()
        {
            var accounts = await _context.TaiKhoans
                .Include(tk => tk.IdNdNavigation!)
                    .ThenInclude(nd => nd.PhuongNavigation!)
                        .ThenInclude(px => px.IdTinhTpNavigation)
                .OrderByDescending(tk => tk.NgayTao)
                .ToListAsync();

            return accounts.Select(tk =>
            {
                var user = tk.IdNdNavigation;
                var ward = user?.PhuongNavigation;
                var province = ward?.IdTinhTpNavigation;

                return new AdminUserDto
                {
                    AccountId = tk.IdTk,
                    UserId = tk.IdNd,
                    Username = tk.TenDangNhap,
                    Email = tk.Email,
                    FullName = user?.HoTen,
                    DateOfBirth = user?.NgaySinh,
                    PhoneNumber = user?.SoDienThoai,
                    Address = user?.DiaChi,
                    WardCode = user?.Phuong,
                    WardName = ward?.TenPhuongXa,
                    ProvinceId = ward?.IdTinhTp,
                    ProvinceName = province?.TenTinhTp,
                    Role = tk.VaiTro,
                    AccountType = tk.LoaiTk,
                    IsActive = tk.TrangThai ?? false,
                    CreatedAt = tk.NgayTao,
                    LastLoginAt = tk.LanDangNhapCuoi
                };
            }).ToList();
        }

        public async Task<bool> CreateAdminUserAsync(CreateAdminUserRequestDto request)
        {
            if (await _context.TaiKhoans.AnyAsync(tk => tk.TenDangNhap == request.Username || tk.Email == request.Email))
            {
                return false;
            }

            var user = new NguoiDung
            {
                HoTen = request.FullName,
                NgaySinh = request.DateOfBirth,
                SoDienThoai = request.PhoneNumber,
                DiaChi = request.Address,
                Phuong = request.WardCode,
            };

            _context.NguoiDungs.Add(user);
            await _context.SaveChangesAsync();

            var account = new TaiKhoan
            {
                IdNd = user.IdNd,
                TenDangNhap = request.Username,
                Email = request.Email,
                MatKhau = PasswordHelper.HashPassword(request.Password),
                VaiTro = request.Role ?? "customer",
                LoaiTk = request.AccountType ?? "local",
                TrangThai = true,
                NgayTao = DateTime.UtcNow,
            };

            _context.TaiKhoans.Add(account);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAdminUserAsync(int accountId, UpdateAdminUserRequestDto request)
        {
            var account = await _context.TaiKhoans
                .Include(tk => tk.IdNdNavigation)
                .FirstOrDefaultAsync(tk => tk.IdTk == accountId);

            if (account == null)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                account.Email = request.Email;
            }

            if (!string.IsNullOrWhiteSpace(request.Role))
            {
                account.VaiTro = request.Role;
            }

            if (account.IdNdNavigation != null)
            {
                var user = account.IdNdNavigation;
                user.HoTen = request.FullName ?? user.HoTen;
                user.NgaySinh = request.DateOfBirth ?? user.NgaySinh;
                user.SoDienThoai = request.PhoneNumber ?? user.SoDienThoai;
                user.DiaChi = request.Address ?? user.DiaChi;
                user.Phuong = string.IsNullOrWhiteSpace(request.WardCode) ? user.Phuong : request.WardCode;
            }

            _context.TaiKhoans.Update(account);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ToggleAdminUserStatusAsync(int accountId, bool isActive)
        {
            var account = await _context.TaiKhoans.FirstOrDefaultAsync(tk => tk.IdTk == accountId);

            if (account == null)
            {
                return false;
            }

            account.TrangThai = isActive;
            _context.TaiKhoans.Update(account);

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
