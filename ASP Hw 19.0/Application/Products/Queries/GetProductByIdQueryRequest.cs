using ASP_Hw_19._0.Domain;
using MediatR;

namespace ASP_Hw_19._0.Application.Products.Queries
{
    public record GetProductByIdQueryRequest(int Id) : IRequest<Product?>;
}
