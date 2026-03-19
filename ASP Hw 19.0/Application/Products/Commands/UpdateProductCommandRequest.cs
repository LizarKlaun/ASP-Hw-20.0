using ASP_Hw_19._0.Domain;
using MediatR;

namespace ASP_Hw_19._0.Application.Products.Commands
{
    public record UpdateProductCommandRequest(int Id, string Name, decimal Price) : IRequest<Product?>;

}
