using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace KooliProjekt.WebAPI.Controllers
{
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("AvailableCars")]
        public async Task<IActionResult> AvailableCars([FromQuery] AvailableCarsQuery query)
        {
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpGet("MyProfile")]
        public async Task<IActionResult> MyProfile()
        {
            var result = await _mediator.Send(new MyProfileQuery());

            return Result(result);
        }

        [HttpGet("MyRentals")]
        public async Task<IActionResult> MyRentals([FromQuery] MyRentalsQuery query)
        {
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpGet("MyInvoice")]
        public async Task<IActionResult> MyInvoice([FromQuery] MyInvoiceQuery query)
        {
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpPost("StartRental")]
        public async Task<IActionResult> StartRental([FromBody] StartRentalCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpGet("MyActiveRental")]
        public async Task<IActionResult> MyActiveRental()
        {
            var result = await _mediator.Send(new MyActiveRentalQuery());

            return Result(result);
        }

        [HttpPost("EndRental")]
        public async Task<IActionResult> EndRental([FromBody] EndRentalCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpPost("Register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpPost("UpdateMyProfile")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateMyProfileCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpDelete("DeleteMyAccount")]
        public async Task<IActionResult> DeleteMyAccount()
        {
            var result = await _mediator.Send(new DeleteMyAccountCommand());

            return Result(result);
        }
    }
}