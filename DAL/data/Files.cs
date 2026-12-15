namespace DAL.data
{
    public enum FileType
    {
        Image = 1,
        Video = 2,
        Link = 3 
    }

    public class Files
    {
        public int Id { get; set; }
        public string FilePath { get; set; } = "";
        public FileType Type { get; set; }

        public int BusinessId { get; set; }
        public Business Business { get; set; } = null!;
    }
}