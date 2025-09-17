namespace BonusEngineMS.Application.BonusEngine.Contract;

public interface IBonusEngineOrchestrator
{
    public Task OrchestratesBonusEngineNotification(string message, string type);
}
