using IpiCodingExam.Data;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IpiCodingExam.Features.Fruits
{
    public class GetAllFruits
    {
        public record Query : IRequest<IEnumerable<Response>>;

        public record Response(int Id, string Name, string Type, float Price, int Stock);

        public class Handler(AppDbContext context) : IRequestHandler<Query, IEnumerable<Response>>
        {
            public async Task<IEnumerable<Response>> Handle(Query request, CancellationToken cancellationToken)
            {
                var fruits = await context.Fruits.ToListAsync(cancellationToken);
                return fruits.Select(f => new Response(f.Id, f.Name, f.Type, f.Price, f.Stock));
            }
        }
    }

    [ApiController]
    [Route("api/fruits")]
    [Tags("Fruits")]
    public class GetAllFruitsController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetAllFruits.Response>>> GetAllFruits()
        {
            var response = await sender.Send(new GetAllFruits.Query());
            return Ok(response);
        }
    }
}
