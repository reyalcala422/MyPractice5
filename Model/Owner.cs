namespace MyPractice5.Model
{
    public class Owner
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public ICollection<Brand> Brands { get; set; } = new List<Brand>();
    }
}
