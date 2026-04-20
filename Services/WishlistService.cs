using UCCD_App.Dto;
using UCCD_App.Models;
using UCCD_App.Repo;

namespace UCCD_App.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepo _wishlistRepo;

        public WishlistService(IWishlistRepo wishlistRepo)
        {
            _wishlistRepo = wishlistRepo;
        }

        public async Task AddToWishlistAsync(string studentId, WishlistDto dto)
        {
            var wishlist = new Wishlist
            {
                StudentId = studentId,
                CourseId = dto.CourseId
            };

            await _wishlistRepo.AddAsync(wishlist);
        }

        public async Task<List<WishlistReturnDto>> GetStudentWishlistAsync(string studentId)
        {
            var wishlists = await _wishlistRepo.GetByStudentIdAsync(studentId);

            if (wishlists == null || !wishlists.Any())
            {
                return new List<WishlistReturnDto>();
            }

            return wishlists.Select(w => new WishlistReturnDto
            {
                Id = w.Id,
                CourseId = w.CourseId,
                CourseName = w.Course?.Name ?? "",
                Price = w.Course?.Price ?? 0
            }).ToList();
        }

        // ✅ DELETE from Wishlist
        public async Task<bool> RemoveFromWishlistAsync(string studentId, int courseId)
        {
            var wishlistItem =
                await _wishlistRepo.GetByStudentAndCourseAsync(studentId, courseId);

            if (wishlistItem == null)
                return false;

            await _wishlistRepo.DeleteAsync(wishlistItem);
            return true;
        }
    }
}








