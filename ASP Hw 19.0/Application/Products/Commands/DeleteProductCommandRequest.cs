using MediatR;

namespace ASP_Hw_19._0.Application.Products.Commands
{
    public record DeleteProductCommandRequest(int Id) : IRequest<bool>;

}
