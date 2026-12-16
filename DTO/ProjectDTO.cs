namespace DTO
{
    public class ProjectDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public List<int> BusinessCategoryIds { get; set; } = new();
    }
}