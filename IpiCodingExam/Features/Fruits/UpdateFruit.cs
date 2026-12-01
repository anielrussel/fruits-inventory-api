using IpiCodingExam.Data;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IpiCodingExam.Features.Fruits
{
    public class UpdateFruit
    {
        public record Command(int Id, string Name, string Type, float Price, int Stock) : IRequest<Response>;

        public record Response(int Id, string Name, string Type, float Price, int Stock);

        public class Handler(AppDbContext context) : IRequestHandler<Command, Response>
        {
            public async Task<Response?> Handle(Command request, CancellationToken cancellationToken)
            {
                var fruit = await context.Fruits.FindAsync(request.Id);

                if (fruit == null)
                {
                    return null;
                }

                fruit.Name = request.Name;
                fruit.Type = request.Type;
                fruit.Price = request.Price;
                fruit.Stock = request.Stock;

                context.Fruits.Update(fruit);

                await context.SaveChangesAsync(cancellationToken);

                return new Response(fruit.Id, fruit.Name, fruit.Type, fruit.Price, fruit.Stock);
            }
        }
    }

    [ApiController]
    [Route("api/fruits")]
    [Tags("Fruits")]
    public class UpdateFruitController(ISender sender) : ControllerBase
    {
        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateFruit.Response>> UpdateFruit(int id, [FromBody] UpdateFruitRequest request)
        {
            var command = new UpdateFruit.Command(
                Id: id,
                Name: request.Name,
                Type: request.Type,
                Price: request.Price,
                Stock: request.Stock
            );

            if (id != command.Id)
            {
                return BadRequest("ID in URL does not match ID in request body.");
            }
            var response = await sender.Send(command);

            if (response == null)
            {
                return NotFound("Fruit not found.");
            }

            return Ok(response);
        }
    }

    public record UpdateFruitRequest(string Name, string Type, float Price, int Stock);
}
