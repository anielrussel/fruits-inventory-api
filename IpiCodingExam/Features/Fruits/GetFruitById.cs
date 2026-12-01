using IpiCodingExam.Data;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IpiCodingExam.Features.Fruits
{
    public class GetFruitById
    {
        public record Query(int Id) : IRequest<Response?>;

        public record Response(int Id, string Name, string Type, float Price, int Stock);

        public class Handler(AppDbContext context) : IRequestHandler<Query, Response?>
        {
            public async Task<Response?> Handle(Query request, CancellationToken cancellationToken)
            {
                var fruit = await context.Fruits.FindAsync(request.Id);
                if (fruit == null)
                {
                    return null;
                }
                return new Response(fruit.Id, fruit.Name, fruit.Type, fruit.Price, fruit.Stock);
            }
        }
    }

    [ApiController]
    [Route("api/fruits")]
    [Tags("Fruits")]
    public class GetFruitByIdController(ISender sender) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<ActionResult<GetFruitById.Response>> GetFruitById(int id)
        {
            var response = await sender.Send(new GetFruitById.Query(id));

            if (response == null)
            {
                return NotFound("Fruit not found.");
            }

            return Ok(response);
        }
    }
}
