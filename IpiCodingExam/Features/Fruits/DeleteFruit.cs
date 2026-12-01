using IpiCodingExam.Data;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IpiCodingExam.Features.Fruits
{
    public class DeleteFruit
    {
        public record Command(int Id) : IRequest<Response>;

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

                context.Fruits.Remove(fruit);

                await context.SaveChangesAsync(cancellationToken);

                return new Response(fruit.Id, fruit.Name, fruit.Type, fruit.Price, fruit.Stock);
            }
        }
    }

    [ApiController]
    [Route("api/fruits")]
    [Tags("Fruits")]
    public class DeleteFruitController(ISender sender) : ControllerBase
    {
        [HttpDelete("{id}")]
        public async Task<ActionResult<DeleteFruit.Response>> DeleteFruit(int id)
        {
            var response = await sender.Send(new DeleteFruit.Command(id));

            if (response == null)
            {
                return NotFound("Fruit not found");
            }

            return Ok(response);
        }
    }
}
