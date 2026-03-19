using ASP_Hw_19._0.Application.Products.Commands;
using ASP_Hw_19._0.Domain;
using ASP_Hw_19._0.Infrastructure.Data;
using AutoMapper;
using MediatR;

namespace ASP_Hw_19._0.Application.Products.Handlers
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommandRequest, Product?>
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public UpdateProductCommandHandler(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Product?> Handle(UpdateProductCommandRequest request, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
            if (product == null) return null;

            _mapper.Map(request, product); // обновляем свойства
            await _context.SaveChangesAsync(cancellationToken);
            return product;
        }
    }
}
