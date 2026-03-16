using clean_architecture_demo_v2_app.Blogs.Queries.GetBlogs;
using MediatR;

namespace clean_architecture_demo_v2_app.Blogs.Commands.CreateBlog
{
    public class CreateBlogCommand : IRequest<BlogVm>
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Author { get; set; }
    }
}