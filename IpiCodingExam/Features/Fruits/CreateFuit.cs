using IpiCodingExam.Data;
using IpiCodingExam.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IpiCodingExam.Features.Fruits
{
    public class CreateFruit
    {
        public record Command(string Name, string Type, float Price, int Stock) : IRequest<Response>;

        public record Response(int Id, string Name, string Type, float Price, int Stock);

        public class Handler(AppDbContext context) : IRequestHandler<Command, Response>
        {
            public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
            {
                var fruit = new Fruit
                {
                    Name = request.Name,
                    Type = request.Type,
                    Price = request.Price,
                    Stock = request.Stock
                };

                context.Fruits.Add(fruit);

                await context.SaveChangesAsync(cancellationToken);

                return new Response(fruit.Id, fruit.Name, fruit.Type, fruit.Price, fruit.Stock);
            }
        }
    }

    [ApiController]
    [Route("api/fruits")]
    [Tags("Fruits")]
    public class CreateFruitController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<CreateFruit.Response>> CreateFruit(CreateFruit.Command command)
        {
            var response = await sender.Send(command);
            return Created($"api/fruits/{response.Id}", response);
        }
    }
}
