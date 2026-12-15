namespace DAL.data
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public List<ProjectCategory> ProjectCategories { get; set; } = new();
    }
}