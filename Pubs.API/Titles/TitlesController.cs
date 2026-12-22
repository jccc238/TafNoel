using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Pubs.Application.Titles;
using Pubs.Domain.Entities;

namespace Pubs.API.Titles
{
    [ApiController]
    [Route("api/titles")]
    public class TitlesController : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<TitleResponse>>> GetAll(
            [FromServices] GetTitlesUseCase useCase, CancellationToken ct)
        {
            IReadOnlyList<TitleDto> titles = await useCase.ExecuteAsync(ct);
            List<TitleResponse> responseList = new List<TitleResponse>();
            foreach (TitleDto item in titles)
            {
                TitleResponse dto = TitleResponse.FromDto(item);
                responseList.Add(dto);
            }
            return Ok(responseList);
        }
    }
}