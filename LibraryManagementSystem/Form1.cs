namespace LibraryManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LibraryContext context = new LibraryContext();
            context.Authors.Add(new Author { Name = "J.K. Rowling" });
            context.Categories.Add(new Category { CategoryName = "Fantasy" });
            context.Books.Add(new Book { Title = "HP 1", AuthorId = 2, CategoryId = 2 });
            context.SaveChanges();
            var result = from b in context.Books
                         join a in context.Authors on b.AuthorId equals a.AuthorId
                         select new { b.Title, a.Name };

            var results = from b in context.Books
                         join c in context.Categories on b.CategoryId equals c.CategoryId
                         select new { b.Title, c.CategoryName };

            var resultt = from a in context.Authors
                         join b in context.Books on a.AuthorId equals b.AuthorId into bookGroup
                         select new { a.Name, BookCount = bookGroup.Count() };

            var ressult = from a in context.Authors
                         join b in context.Books on a.AuthorId equals b.AuthorId into bookGroup
                         from bg in bookGroup.DefaultIfEmpty()
                         select new { a.Name, BookName = bg.Title ?? "No Book" };






        }
    }
}
