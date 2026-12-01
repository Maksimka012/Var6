namespace Common
{
    public class News
    {
        public string Name {  get; set; }
        public string Tag { get; set; }
        public DateTime Date { get; set; }
        public string Src { get; set; }
        public News(string name, string tag, DateTime date, string src)
        {
            Name = name;
            Tag = tag;
            Date = date;
            Src = src;
        }
    }
}
