namespace UCCD_App.Dto
{
    public class WishlistDto
    {
        public int CourseId { get; set; }
    }

    public class WishlistReturnDto
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public decimal Price { get; set; }
    }
}