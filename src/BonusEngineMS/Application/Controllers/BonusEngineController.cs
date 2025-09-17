using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using BonusEngineMS.Application.BonusEngine.CallbackRequest;
using BonusEngineMS.Application.BonusEngine.CallbackResponse;
using BonusEngineMS.Application.BonusEngine.Contract;
using BonusEngineMS.Application.Controllers.Filter;
using BonusEngineMS.Application.Controllers.Shared;
using BonusEngineMS.Application.Gamemanagement.Response;
using BonusEngineMS.Application.Sportsbook.Response;
using BonusEngineMS.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.Annotations;

namespace BonusEngineMS.Application.Controllers;

public class BonusEngineController : BaseController
{
    private readonly IOptions<BonusEngineOptions> _bonusEngineOptions;
    private readonly IBonusEngineService _bonusEngineService;
    private readonly ILogger<BonusEngineController> _logger;

    public BonusEngineController(
        ILogger<BonusEngineController> logger,
        IBonusEngineService bonusEngineService,
        IOptions<BonusEngineOptions> bonusEngineOptions
    )
    {
        _logger = logger;
        _bonusEngineService = bonusEngineService;
        _bonusEngineOptions = bonusEngineOptions;
    }

    [EnableRateLimiting("GamesRateLimiter")]
    [ServiceFilter(typeof(ValidateBonusEngineAuthentication))]
    [HttpGet("bonus-engine/casino/game-providers")]
    [ProducesResponseType(typeof(IEnumerable<GameProviderDTO>), StatusCodes.Status200OK)]
    [SwaggerOperation(
        Summary = "Gets the game providers",
        Description = "Returns a list of casino game providers.",
        Tags = new[] { "Game Providers" }
    )]
    public async Task<IActionResult> BonusEngineCasinoGameProviders()
    {
        var gameProviders = await _bonusEngineService.GetGameProviders();

        return Ok(gameProviders);
    }

    [EnableRateLimiting("GamesRateLimiter")]
    [ServiceFilter(typeof(ValidateBonusEngineAuthentication))]
    [HttpGet("bonus-engine/casino/games")]
    [ProducesResponseType(typeof(IEnumerable<GameDTO>), StatusCodes.Status200OK)]
    [SwaggerOperation(
        Summary = "Gets the games",
        Description = "Returns a list of games.",
        Tags = new[] { "Games" }
    )]
    public async Task<IActionResult> BonusEngineCasinoGames([FromQuery] String? gameProvider)
    {
        var games = await _bonusEngineService.GetGames(gameProvider);

        return Ok(games);
    }

    [EnableRateLimiting("SportsRateLimiter")]
    [ServiceFilter(typeof(ValidateBonusEngineAuthentication))]
    [HttpGet("bonus-engine/sportsbook/sports")]
    [ProducesResponseType(typeof(IEnumerable<AvailableSportsResponse>), StatusCodes.Status200OK)]
    [SwaggerOperation(
        Summary = "Gets the sports",
        Description = "Returns a list of sports.",
        Tags = new[] { "Sports" }
    )]
    public async Task<IActionResult> BonusEngineSportsbookSport()
    {
        var sports = await _bonusEngineService.GetSportsbookSports();

        return Ok(sports);
    }

    [EnableRateLimiting("SportsRateLimiter")]
    [ServiceFilter(typeof(ValidateBonusEngineAuthentication))]
    [HttpGet("bonus-engine/sportsbook/categories")]
    [ProducesResponseType(
        typeof(IEnumerable<MicroserviceCategoryResponse>),
        StatusCodes.Status200OK
    )]
    [SwaggerOperation(
        Summary = "Gets the list of sport categories",
        Description = "Returns a list of games.",
        Tags = new[] { "Sport Categories" }
    )]
    public async Task<IActionResult> BonusEngineSportsbookCategories(
        [FromQuery] string sportId,
        [FromQuery] string? categoryId
    )
    {
        var categories = await _bonusEngineService.GetSportsbookCategories(sportId, categoryId);

        return Ok(categories);
    }

    [EnableRateLimiting("SportsRateLimiter")]
    [ServiceFilter(typeof(ValidateBonusEngineAuthentication))]
    [HttpGet("bonus-engine/sportsbook/championship")]
    [ProducesResponseType(
        typeof(IEnumerable<MicroserviceChampionshipResponse>),
        StatusCodes.Status200OK
    )]
    [SwaggerOperation(
        Summary = "Gets the list of championships",
        Description = "Returns a list of championships.",
        Tags = new[] { "Championships" }
    )]
    public async Task<IActionResult> BonusEngineSportsbookChampionship(
        [FromQuery] string sportId,
        [FromQuery] string categoryId,
        [FromQuery] string? championshipId
    )
    {
        var championships = await _bonusEngineService.GetSportsbookChampionships(
            sportId,
            categoryId,
            championshipId
        );

        return Ok(championships);
    }

    [EnableRateLimiting("SportsRateLimiter")]
    [ServiceFilter(typeof(ValidateBonusEngineAuthentication))]
    [HttpGet("bonus-engine/sportsbook/events")]
    [ProducesResponseType(typeof(IEnumerable<MicroserviceEventsResponse>), StatusCodes.Status200OK)]
    [SwaggerOperation(
        Summary = "Gets the list of sport events",
        Description = "Returns a list of events.",
        Tags = new[] { "Events" }
    )]
    public async Task<IActionResult> BonusEngineSportsbookEvents(
        [FromQuery] string sportId,
        [FromQuery] string categoryId,
        [FromQuery] string championshipId
    )
    {
        var events = await _bonusEngineService.GetSportsbookEvents(
            sportId,
            categoryId,
            championshipId
        );

        return Ok(events);
    }

    [EnableRateLimiting("SportsRateLimiter")]
    [ServiceFilter(typeof(ValidateBonusEngineAuthentication))]
    [HttpGet("bonus-engine/sportsbook/events/markets")]
    [ProducesResponseType(typeof(IEnumerable<MicroserviceEventsResponse>), StatusCodes.Status200OK)]
    [SwaggerOperation(
        Summary = "Gets the list of sport events",
        Description = "Returns a list of events.",
        Tags = new[] { "Events" }
    )]
    public async Task<IActionResult> BonusEngineSportsbookEvents([FromQuery] string eventId)
    {
        var events = await _bonusEngineService.GetEventMarkets(eventId);

        return Ok(events);
    }

    [HttpPost("bonus-engine/callback/balance")]
    [ProducesResponseType(typeof(BonusEngineCallbackBalanceResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> BonusEngineCallbackBalance(
        [FromBody] JsonElement balanceRequest
    )
    {
        var bonusEngineCallbackBalanceResponse = await _bonusEngineService.HandleBalanceCallback(
            balanceRequest,
            Request.Headers["Signature"].FirstOrDefault() ?? string.Empty
        );

        return Ok(bonusEngineCallbackBalanceResponse);
    }

    [HttpPost("bonus-engine/callback/updateBonus")]
    [ProducesResponseType(typeof(BonusEngineCallbackUpdateBonusResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> BonusEngineCallbackUpdateBonus(
        [FromBody] JsonElement balanceRequest
    )
    {
        var bonusEngineCallbackBalanceResponse =
            await _bonusEngineService.HandleUpdateBonusCallback(
                balanceRequest,
                Request.Headers["Signature"].FirstOrDefault() ?? string.Empty
            );

        return Ok(bonusEngineCallbackBalanceResponse);
    }

    [HttpPost("bonus-engine/callback/bonusAllocation")]
    [ProducesResponseType(
        typeof(BonusEngineCallbackAllocateBonusResponse),
        StatusCodes.Status200OK
    )]
    public async Task<IActionResult> BonusEngineCallbackBonusAllocation(
        [FromBody] JsonElement balanceRequest
    )
    {
        var bonusEngineCallbackBalanceResponse =
            await _bonusEngineService.HandleAllocateBonusCallback(
                balanceRequest,
                Request.Headers["Signature"].FirstOrDefault() ?? string.Empty
            );

        return Ok(bonusEngineCallbackBalanceResponse);
    }
}
