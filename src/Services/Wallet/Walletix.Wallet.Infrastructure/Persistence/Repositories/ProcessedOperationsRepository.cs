namespace Walletix.Wallet.Infrastructure.Persistence.Repositories;

public class ProcessedOperationsRepository(WalletDbContext dbContext) : BaseRepository<Guid, ProcessedOperation>(dbContext), IProcessedOperationsRepository
{

}
