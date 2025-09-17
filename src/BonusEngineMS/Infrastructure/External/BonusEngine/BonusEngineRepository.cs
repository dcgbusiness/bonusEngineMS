using System.Security.Cryptography;
using System.Text;
using BonusEngineMS.Application.BonusEngine.Contract;
using BonusEngineMS.Application.BonusEngine.Request;
using BonusEngineMS.Application.BonusEngine.Response;
using BonusEngineMS.Configuration;
using BonusEngineMS.Infrastructure.Shared;
using BonusEngineMS.Shared;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace BonusEngineMS.Infrastructure.External.BonusEngine;

/// <summary>
/// Implementation of the Bonus Engine repository for interacting with external bonus engine system.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="BonusEngineRepository"/> class.
/// </remarks>
/// <param name="httpClient">The HTTP client used for making requests.</param>
/// <param name="logger">The logger for logging information and errors.</param>
/// <param name="bonusEngineOptions">The options for the bonus engine configuration.</param>
public class BonusEngineRepository(
    HttpClient httpClient,
    ILogger<BonusEngineRepository> logger,
    IOptions<BonusEngineOptions> bonusEngineOptions
) : IBonusEngineRepository
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly IOptions<BonusEngineOptions> _bonusEngineOptions = bonusEngineOptions;
    private readonly ILogger<BonusEngineRepository> _logger = logger;
    private static string _accessToken = string.Empty;

    /// <inheritdoc />
    public async Task<string> GetAccessToken()
    {
        if (string.IsNullOrEmpty(_accessToken))
        {
            AccessTokenRequest? accessTokenRequest =
                new()
                {
                    ClientId = _bonusEngineOptions.Value.ClientId,
                    ProjectId = _bonusEngineOptions.Value.ProjectId,
                    ClientSecret = _bonusEngineOptions.Value.SecretCode
                };

            HttpRequestMessage? httpRequest =
                new(
                    HttpMethod.Post,
                    $"{_bonusEngineOptions.Value.Url}{_bonusEngineOptions.Value.AccessTokenUrl}"
                )
                {
                    Content = new StringContent(
                        JsonConvert.SerializeObject(accessTokenRequest),
                        Encoding.UTF8,
                        "application/json"
                    )
                };

            httpRequest.Headers.Add(
                ApplicationConstants.Headers.SIGNATURE,
                SignRequest(accessTokenRequest, _bonusEngineOptions.Value.PrivateKey)
            );

            string? responseBody = await _httpClient.SendAsyncData(httpRequest, _logger);

            AccessTokenResponse? accessTokenResponse =
                JsonSerializer.Deserialize<AccessTokenResponse>(responseBody);

            _accessToken = accessTokenResponse?.AccessToken ?? string.Empty;
        }

        return _accessToken;
    }

    /// <inheritdoc />
    public async Task<LoginResponse?> Login(LoginRequest request)
    {
        HttpRequestMessage? httpRequest =
            new(HttpMethod.Post, _bonusEngineOptions.Value.Url + _bonusEngineOptions.Value.LoginUrl)
            {
                Content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json"
                )
            };

        httpRequest.Headers.Add(
            ApplicationConstants.Headers.SIGNATURE,
            SignRequest(request, _bonusEngineOptions.Value.PrivateKey)
        );
        httpRequest.Headers.Add(ApplicationConstants.Headers.TOKEN, await GetAccessToken());

        string? response = await _httpClient.SendAsyncData(httpRequest, _logger);

        LoginResponse? login = JsonSerializer.Deserialize<LoginResponse>(response);

        return login;
    }

    /// <inheritdoc />
    public async Task<DepositResponse?> Deposit(DepositRequest request)
    {
        string? requestUrl =
            $"{_bonusEngineOptions.Value.Url}{_bonusEngineOptions.Value.DepositUrl}";

        HttpRequestMessage? httpRequest =
            new(HttpMethod.Post, requestUrl)
            {
                Content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json"
                )
            };

        httpRequest.Headers.Add(
            ApplicationConstants.Headers.SIGNATURE,
            SignRequest(request, _bonusEngineOptions.Value.PrivateKey)
        );
        httpRequest.Headers.Add(ApplicationConstants.Headers.TOKEN, await GetAccessToken());

        string? response = await _httpClient.SendAsyncData(httpRequest, _logger);

        DepositResponse? deposit = JsonSerializer.Deserialize<DepositResponse>(response);

        return deposit;
    }

    /// <inheritdoc />
    public async Task<WithdrawResponse?> Withdraw(WithdrawRequest request)
    {
        string? requestUrl =
            $"{_bonusEngineOptions.Value.Url}{_bonusEngineOptions.Value.WithdrawUrl}";

        HttpRequestMessage? httpRequest =
            new(HttpMethod.Post, requestUrl)
            {
                Content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json"
                )
            };

        httpRequest.Headers.Add(
            ApplicationConstants.Headers.SIGNATURE,
            SignRequest(request, _bonusEngineOptions.Value.PrivateKey)
        );
        httpRequest.Headers.Add(ApplicationConstants.Headers.TOKEN, await GetAccessToken());

        string? response = await _httpClient.SendAsyncData(httpRequest, _logger);

        WithdrawResponse? withdraw = JsonSerializer.Deserialize<WithdrawResponse>(response);

        return withdraw;
    }

    /// <inheritdoc />
    public async Task<WithdrawRequestResponse?> WithdrawRequest(WithdrawRequestRequest request)
    {
        string? requestUrl =
            $"{_bonusEngineOptions.Value.Url}{_bonusEngineOptions.Value.WithdrawRequestUrl}";

        HttpRequestMessage? httpRequest =
            new(HttpMethod.Post, requestUrl)
            {
                Content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json"
                )
            };

        httpRequest.Headers.Add(
            ApplicationConstants.Headers.SIGNATURE,
            SignRequest(request, _bonusEngineOptions.Value.PrivateKey)
        );
        httpRequest.Headers.Add(ApplicationConstants.Headers.TOKEN, await GetAccessToken());

        string? response = await _httpClient.SendAsyncData(httpRequest, _logger);

        WithdrawRequestResponse? withdrawRequestResponse =
            JsonSerializer.Deserialize<WithdrawRequestResponse>(response);

        return withdrawRequestResponse;
    }

    /// <inheritdoc />
    public async Task<BonusEngineActivateBonusResponse?> ActivateBonus(ActivateBonusRequest request)
    {
        string? requestUrl =
            $"{_bonusEngineOptions.Value.Url}{_bonusEngineOptions.Value.ActivateBonusUrl}";

        HttpRequestMessage? httpRequest =
            new(HttpMethod.Post, requestUrl)
            {
                Content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json"
                )
            };

        httpRequest.Headers.Add(
            ApplicationConstants.Headers.SIGNATURE,
            SignRequest(request, _bonusEngineOptions.Value.PrivateKey)
        );
        httpRequest.Headers.Add(ApplicationConstants.Headers.TOKEN, await GetAccessToken());

        string? response = await _httpClient.SendAsyncData(httpRequest, _logger);

        BonusEngineActivateBonusResponse? bonus =
            JsonSerializer.Deserialize<BonusEngineActivateBonusResponse>(response);

        return bonus;
    }

    /// <inheritdoc />
    public async Task<GetActiveListCampaignsResponse?> GetAvailableCampaigns(
        BonusEngineGetListOfCampaignsRequest request
    )
    {
        string? requestUrl =
            $"{_bonusEngineOptions.Value.Url}{_bonusEngineOptions.Value.GetAvailableBonusesUrl}";

        HttpRequestMessage? httpRequest =
            new(HttpMethod.Post, requestUrl)
            {
                Content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json"
                )
            };

        httpRequest.Headers.Add(
            ApplicationConstants.Headers.SIGNATURE,
            SignRequest(requestBody: request, _bonusEngineOptions.Value.PrivateKey)
        );
        httpRequest.Headers.Add(ApplicationConstants.Headers.TOKEN, await GetAccessToken());

        string? response = await _httpClient.SendAsyncData(httpRequest, _logger);

        GetActiveListCampaignsResponse? availableBonuses =
            JsonSerializer.Deserialize<GetActiveListCampaignsResponse>(response);

        return availableBonuses;
    }

    /// <inheritdoc />
    public async Task<GetAvailableBonusesForPlayerResponse?> GetAvailableBonusesForPlayer(
        GetAvailableBonusesForPlayerRequest request
    )
    {
        string? requestUrl =
            $"{_bonusEngineOptions.Value.Url}{_bonusEngineOptions.Value.GetPlayersAvailableBonusesUrl}";

        HttpRequestMessage? httpRequest =
            new(HttpMethod.Post, requestUrl)
            {
                Content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json"
                )
            };

        httpRequest.Headers.Add(
            ApplicationConstants.Headers.SIGNATURE,
            SignRequest(request, _bonusEngineOptions.Value.PrivateKey)
        );
        httpRequest.Headers.Add(ApplicationConstants.Headers.TOKEN, await GetAccessToken());

        string? response = await _httpClient.SendAsyncData(httpRequest, _logger);

        GetAvailableBonusesForPlayerResponse? availableBonuses =
            JsonConvert.DeserializeObject<GetAvailableBonusesForPlayerResponse>(response);

        return availableBonuses;
    }

    /// <inheritdoc />
    public async Task<BonusEngineCancelBonusResponse?> CancelBonus(CancelBonusRequest request)
    {
        string? requestUrl =
            $"{_bonusEngineOptions.Value.Url}{_bonusEngineOptions.Value.CancelBonusUrl}";

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, requestUrl)
        {
            Content = new StringContent(
                JsonConvert.SerializeObject(request),
                Encoding.UTF8,
                "application/json"
            )
        };

        httpRequest.Headers.Add(
            ApplicationConstants.Headers.SIGNATURE,
            SignRequest(request, _bonusEngineOptions.Value.PrivateKey)
        );
        httpRequest.Headers.Add(ApplicationConstants.Headers.TOKEN, await GetAccessToken());

        string? response = await _httpClient.SendAsyncData(httpRequest, _logger);

        BonusEngineCancelBonusResponse? approvedBonus =
            JsonSerializer.Deserialize<BonusEngineCancelBonusResponse>(response);

        return approvedBonus;
    }

    /// <inheritdoc />
    public async Task<BetResponse?> Bet(BetRequest request)
    {
        string? requestUrl = $"{_bonusEngineOptions.Value.Url}{_bonusEngineOptions.Value.BetUrl}";

        HttpRequestMessage? httpRequest =
            new(HttpMethod.Post, requestUrl)
            {
                Content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json"
                )
            };

        httpRequest.Headers.Add(
            ApplicationConstants.Headers.SIGNATURE,
            SignRequest(request, _bonusEngineOptions.Value.PrivateKey)
        );
        httpRequest.Headers.Add(ApplicationConstants.Headers.TOKEN, await GetAccessToken());

        string? response = await _httpClient.SendAsyncData(httpRequest, _logger);

        BetResponse? bet = JsonSerializer.Deserialize<BetResponse>(response);

        return bet;
    }

    /// <inheritdoc />
    public async Task<UpdateBetResponse?> UpdateBet(UpdateBetRequest request)
    {
        string? requestUrl =
            $"{_bonusEngineOptions.Value.Url}{_bonusEngineOptions.Value.UpdateBetUrl}";

        HttpRequestMessage? httpRequest =
            new(HttpMethod.Post, requestUrl)
            {
                Content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json"
                )
            };

        httpRequest.Headers.Add(
            ApplicationConstants.Headers.SIGNATURE,
            SignRequest(request, _bonusEngineOptions.Value.PrivateKey)
        );
        httpRequest.Headers.Add(ApplicationConstants.Headers.TOKEN, await GetAccessToken());

        string? response = await _httpClient.SendAsyncData(httpRequest, _logger);

        UpdateBetResponse? updatedBet = JsonSerializer.Deserialize<UpdateBetResponse>(response);

        return updatedBet;
    }

    /// <inheritdoc />
    public async Task<ApplyBonusCodeResponse?> ApplyBonusCode(ApplyBonusCodeRequest request)
    {
        string? requestUrl =
            $"{_bonusEngineOptions.Value.Url}{_bonusEngineOptions.Value.ApplyCodeUrl}";
        HttpRequestMessage? httpRequest =
            new(HttpMethod.Post, requestUrl)
            {
                Content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json"
                )
            };

        httpRequest.Headers.Add(
            ApplicationConstants.Headers.SIGNATURE,
            SignRequest(request, _bonusEngineOptions.Value.PrivateKey)
        );

        httpRequest.Headers.Add(ApplicationConstants.Headers.TOKEN, await GetAccessToken());

        string? response = await _httpClient.SendAsyncData(httpRequest, _logger);

        // First deserialize to the actual API response structure
        var apiResponse = JsonConvert.DeserializeObject<BonusEngineApiResponse>(response);

        // Map the API response to our application model
        var applyCodeResponse = new ApplyBonusCodeResponse
        {
            StatusCode = apiResponse.Status,
            StatusMessage = apiResponse.Message
        };

        // Handle the response data based on status code
        if (apiResponse.Status == 200)
        {
            // Successful response with campaign data
            var successData = JsonConvert.DeserializeObject<BonusEngineSuccessData>(
                apiResponse.Data?.ToString() ?? "{}"
            );

            applyCodeResponse.Data = new ApplyBonusCodeData
            {
                Success = true,
                BonusId = !string.IsNullOrEmpty(successData?.CampaignId)
                    ? Guid.Parse(successData.CampaignId)
                    : null
            };
        }
        else
        {
            // Error response
            applyCodeResponse.Data = new ApplyBonusCodeData
            {
                Success = false,
                ErrorCode = apiResponse.Status,
                ErrorMessage = apiResponse.Message
            };
        }

        return applyCodeResponse;
    }

    /// <inheritdoc />
    public async Task<BonusEngineDirectBonusAllocationResponse?> DirectBonusAllocation(
        BonusEngineDirectBonusAllocationRequest request
    )
    {
        string? requestUrl =
            $"{_bonusEngineOptions.Value.Url}{_bonusEngineOptions.Value.DirectBonusAllocationUrl}";
        HttpRequestMessage? httpRequest =
            new(HttpMethod.Post, requestUrl)
            {
                Content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json"
                )
            };

        httpRequest.Headers.Add(
            ApplicationConstants.Headers.SIGNATURE,
            SignRequest(request, _bonusEngineOptions.Value.PrivateKey)
        );

        httpRequest.Headers.Add(ApplicationConstants.Headers.TOKEN, await GetAccessToken());

        string? response = await _httpClient.SendAsyncData(httpRequest, _logger);

        BonusEngineDirectBonusAllocationResponse? apiResponse =
            JsonConvert.DeserializeObject<BonusEngineDirectBonusAllocationResponse>(response);

        return apiResponse;
    }

    /// <summary>
    /// Signs the request body using the provided private key.
    /// </summary>
    /// <param name="requestBody">The request body to be signed.</param>
    /// <param name="privateKey">The private key used for signing.</param>
    /// <returns>The base64 encoded signature.</returns>
    private static string SignRequest(Object requestBody, string privateKey)
    {
        // Convert the request body to a JSON string
        string jsonData = Newtonsoft.Json.JsonConvert.SerializeObject(requestBody);

        // Create a SHA256 hash of the JSON string
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(jsonData));

        using RSA rsa = RSA.Create();
        rsa.ImportFromPem(privateKey);

        // Sign the hash
        byte[]? signatureBytes = rsa.SignHash(
            hash,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1
        );

        // Convert the signature to a base64 string
        return Convert.ToBase64String(signatureBytes);
    }
}
