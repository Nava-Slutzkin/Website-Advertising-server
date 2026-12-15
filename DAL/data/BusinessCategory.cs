namespace DAL.data
{
    public class BusinessCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public List<Business> Businesses { get; set; } = new();
        public List<ProjectCategory> ProjectCategories { get; set; } = new();
    }
}