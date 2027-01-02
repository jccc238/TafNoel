using Microsoft.AspNetCore.Mvc;
using Pubs.API.Authors;
using Pubs.API.Sales;

using Pubs.Application.Authors;
using Pubs.Application.Titles;
using Pubs.Application.Sales;
using Pubs.Domain.Exceptions;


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


        [HttpGet("{id}/details")]
        public async Task<ActionResult<TitleDetailsResponse>> GetDetails(string id, [FromServices] GetTitleDetailsUseCase useCase, CancellationToken ct)
        {
            try
            {
                TitleDto? title = await useCase.ExecuteAsync(id, ct);

                
                TitleDetailsResponse response = TitleDetailsResponse.FromDto(title);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (TitleNotFoundException ex)

            {
                return NotFound(new { message = ex.Message });
            }

        }

        [HttpGet("{id}/authors")]
        public async Task<ActionResult<IReadOnlyList<AuthorResponse>>> GetAuthors(string id, [FromServices] GetTitleAuthorsUseCase useCase, CancellationToken ct)
        {
            IReadOnlyList<AuthorDto> authors = await useCase.ExecuteAsync(id, ct);

            List<AuthorResponse> responseList = new List<AuthorResponse>();
            foreach (AuthorDto item in authors)
            {
                AuthorResponse dto = AuthorResponse.FromDto(item);
                responseList.Add(dto);
            }

            return Ok(responseList);
        }


        [HttpGet("{id}/sales")]
        public async Task<ActionResult<IReadOnlyList<SaleResponse>>> GetSales(
        string id,
        [FromServices] GetTitleSalesUseCase useCase,
        CancellationToken ct)
        {
            IReadOnlyList<SaleDto> dtos = await useCase.ExecuteAsync(id, ct);

            List<SaleResponse> responses = new List<SaleResponse>();
            foreach (SaleDto dto in dtos)
            {
                responses.Add(SaleResponse.FromDto(dto));
            }
            return Ok(responses);
        }

    }
}