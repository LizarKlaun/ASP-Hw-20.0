using ASP_Hw_19._0.Domain;
using AutoMapper;

namespace ASP_Hw_19._0.Application.Products.Mappings
{
    public class ProductMapper : Profile
    {
        public ProductMapper()
        {
            CreateMap<UpdateProductCommandRequest, Product>();
        }
    }
}
