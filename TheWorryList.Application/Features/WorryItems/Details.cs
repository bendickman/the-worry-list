using MediatR;
using TheWorryList.Application.Core;
using TheWorryList.Domain;
using TheWorryList.Persistence;
using Microsoft.EntityFrameworkCore;

namespace TheWorryList.Application.Features.WorryItems
{
    public class Details
    {
        public class Query : IRequest<Result<WorryItemDto>>
        {
            public Guid Id { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<WorryItemDto>>
        {
            private readonly DataContext _context;

            public Handler(
                DataContext context)
            {
                _context = context;
            }

            public async Task<Result<WorryItemDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var worryItemDto = await _context
                .WorryItems
                .Select(WorryItemMappings.ToDto)
                .FirstOrDefaultAsync(wi => wi.Id == request.Id);

                return Result<WorryItemDto>.Success(worryItemDto);
            }
        }

    }
}