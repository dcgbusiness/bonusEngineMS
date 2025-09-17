namespace BonusEngineMS.Configuration;

public class BonusEngineOptions
{
    public const string Key = "BonusEngine";

    public string Url { get; set; } = null!;

    public string AccessTokenUrl { get; set; } = null!;

    public string LoginUrl { get; set; } = null!;

    public string DepositUrl { get; set; } = null!;

    public string PublicKey { get; set; } = null!;

    public string PrivateKey { get; set; } = null!;

    public string ExternalPublicKey { get; set; } = null!;

    public string ClientId { get; set; } = null!;

    public string ProjectId { get; set; } = null!;

    public string SecretCode { get; set; } = null!;

    public string PaymentProviderId { get; set; } = null!;

    public string WithdrawUrl { get; set; } = null!;

    public string GetAllPlayerBonuses { get; set; } = null!;

    public string ApplyCodeUrl { get; set; } = null!;

    public string WithdrawRequestUrl { get; set; } = null!;

    public string WithdrawStatusUrl { get; set; } = null!;

    public string TransactionHistoryUrl { get; set; } = null!;

    public string ActivateBonusUrl { get; set; } = null!;

    public string GetAvailableBonusesUrl { get; set; } = null!;

    public string GetPlayersAvailableBonusesUrl { get; set; } = null!;

    public string CancelBonusUrl { get; set; } = null!;

    public string BetUrl { get; set; } = null!;

    public string UpdateBetUrl { get; set; } = null!;

    public string GetAvailableAccumulatorsUrl { get; set; } = null!;

    public string GetAvailableBetBuildersUrl { get; set; } = null!;

    public string AuthenticationHeaderValue { get; set; } = null!;

    public string DirectBonusAllocationUrl { get; set; } = null!;
}
