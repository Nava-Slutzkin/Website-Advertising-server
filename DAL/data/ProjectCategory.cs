namespace DAL.data
{
    public class ProjectCategory
    {
        public int ProjectId { get; set; }
        public Project Project { get; set; }

        public int BusinessCategoryId { get; set; }
        public BusinessCategory BusinessCategory { get; set; }
    }
}