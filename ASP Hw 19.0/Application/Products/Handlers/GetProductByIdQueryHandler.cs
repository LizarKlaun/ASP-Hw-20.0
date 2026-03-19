using ASP_Hw_19._0.Application.Products.Queries;
using ASP_Hw_19._0.Domain;
using ASP_Hw_19._0.Infrastructure.Data;
using MediatR;

namespace ASP_Hw_19._0.Application.Products.Handlers
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQueryRequest, Product?>
    {
        private readonly AppDbContext _context;

        public GetProductByIdQueryHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> Handle(GetProductByIdQueryRequest request, CancellationToken cancellationToken)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
        }
    }
}
