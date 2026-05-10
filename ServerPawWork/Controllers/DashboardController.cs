// Controllers/DashboardController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerPawWork.Data;

namespace ServerPawWork.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/dashboard
        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            var userId = int.Parse(User.FindFirst("userId")!.Value);
            var today = DateTime.Today;

            // Gọi song song tất cả query — không chờ từng cái
            var petsTask = _context.Pets
                                    .Where(p => p.OwnerId == userId)
                                    .ToListAsync();

            var bookingsTask = _context.Bookings
                                    .Where(b => b.Pet.OwnerId == userId
                                             && b.WorkDate == DateOnly.FromDateTime(today))
                                    .Include(b => b.Shift)
                                    .Include(b => b.Pet)
                                    .ToListAsync();

            var notificationsTask = _context.Notifications
                                    .Where(n => n.UserId == userId)
                                    .OrderByDescending(n => n.CreatedAt)
                                    .Take(10) // chỉ lấy 10 cái mới nhất
                                    .ToListAsync();

            var walletTask = _context.Wallets
                                    .Where(w => w.OwnerId == userId)
                                    .FirstOrDefaultAsync();

            // Chờ tất cả xong cùng lúc
            await Task.WhenAll(petsTask, bookingsTask, notificationsTask, walletTask);

            var pets = await petsTask;
            var bookings = await bookingsTask;
            var notifications = await notificationsTask;
            var wallet = await walletTask;

            // Tính đánh giá trung bình
            var petIds = pets.Select(p => p.PetId).ToList();
            var avgRating = await _context.PetRatings
                                .Where(r => petIds.Contains(r.PetId))
                                .AverageAsync(r => (double?)r.Stars) ?? 0;

            // Build response
            var result = new
            {
                // ── Thông tin user ──
                userId,
                fullName = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value,

                // ── Stats ──
                stats = new
                {
                    totalPets = pets.Count,
                    todayBookings = bookings.Count,
                    walletBalance = wallet?.BalanceVnd ?? 0,
                    averageRating = Math.Round(avgRating, 1),
                    unreadNotifs = notifications.Count(n => !n.IsRead)
                },

                // ── Pets ──
                pets = pets.Select(p => new
                {
                    petId = p.PetId,
                    name = p.Name,
                    breed = p.Breed,
                    species = p.Species,
                    status = p.Status,
                    health = p.Health,
                    photoUrl = p.PhotoUrl,
                    vaccinated = p.Vaccinated,
                }),

                // ── Lịch hôm nay ──
                todaySchedules = bookings.Select(b => new
                {
                    bookingId = b.BookingId,
                    petName = b.Pet.Name,
                    petPhoto = b.Pet.PhotoUrl,
                    shiftName = b.Shift?.ShiftName,
                    startTime = b.Shift?.StartTime,
                    endTime = b.Shift?.EndTime,
                    status = b.Status,
                    bookingDate = b.WorkDate,
                }),

                // ── Thông báo ──
                notifications = notifications.Select(n => new
                {
                    notificationId = n.NotifId,
                    title = n.Title,
                    message = n.Title,
                    icon = n.Icon,
                    isRead = n.IsRead,
                    createdAt = n.CreatedAt,
                }),

                // ── Ví ──
                wallet = wallet == null ? null : new
                {
                    walletId = wallet.WalletId,
                    balanceVND = wallet.BalanceVnd,
                    thisMonthIncome = wallet.ThisMonthIncome,
                    thisMonthExpense = wallet.ThisMonthExpense,
                    lastMonthIncome = wallet.LastMonthIncome,
                    lastMonthExpense = wallet.LastMonthExpense,
                }
            };

            return Ok(result);
        }
    }
}