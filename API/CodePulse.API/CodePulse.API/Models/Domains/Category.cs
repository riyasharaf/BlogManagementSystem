namespace CodePulse.API.Models.Domains
{
    public class Category
    {
        public Guid id { get; set; }

        public string Name { get; set; }    

        public string UrlHandle { get; set; }

        public ICollection<BlogPost> BlogPosts { get; set; }
    }
}
