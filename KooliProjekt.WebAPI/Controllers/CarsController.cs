using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.Cars;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace KooliProjekt.WebAPI.Controllers
{
    public class CarsController : AdminApiControllerBase
    {
        private readonly IMediator _mediator;

        public CarsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("List")]
        public async Task<IActionResult> List(int page, int pageSize)
        {
            var query = new ListCarsQuery
            {
                Page = page,
                PageSize = pageSize
            };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpGet("Get/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var query = new GetCarQuery { Id = id };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] SaveCarCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteCarCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpPost("AddFile")]
        public async Task<IActionResult> AddFile(int id, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File is required");
            }

            var extension = Path.GetExtension(file.FileName);
            var fileName = Guid.NewGuid().ToString() + extension;
            using var inputStream = file.OpenReadStream();

            var command = new AddFileCommand();
            command.CarId = id;
            command.FileName = fileName;
            command.InputStream = inputStream;

            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpGet("ListFiles")]
        public async Task<IActionResult> ListFiles(int id)
        {
            var query = new ListFilesQuery { CarId = id };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpGet("GetFile")]
        public async Task<IActionResult> GetFile(int id, string fileName)
        {
            var query = new GetFileCommand { CarId = id, FileName = fileName };
            var result = await _mediator.Send(query);

            if (result.HasErrors)
            {
                return Result(result);
            }

            if (result.Value == null)
            {
                return NotFound();
            }

            var contentTypeProvider = new FileExtensionContentTypeProvider();
            if (!contentTypeProvider.TryGetContentType(fileName, out var contentType))
            {
                contentType = "application/octet-stream";
            }

            return File(result.Value, contentType);
        }

        [HttpDelete("DeleteFile")]
        public async Task<IActionResult> DeleteFile(int id, string fileName)
        {
            var command = new DeleteFileCommand { CarId = id, FileName = fileName };
            var result = await _mediator.Send(command);

            return Result(result);
        }
    }
}