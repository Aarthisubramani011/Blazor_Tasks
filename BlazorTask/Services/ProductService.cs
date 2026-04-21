using BlazorTask.Model;
namespace BlazorTask.Services
{
    public class ProductService
    {
        private readonly List<Product> Products = new ();
        public  IEnumerable<Product> GetAll() => Products;

        public IEnumerable<Product> GetById(int id )
        {
            return Products.Where(p => p.Id == id); 

        }

    }
}

      