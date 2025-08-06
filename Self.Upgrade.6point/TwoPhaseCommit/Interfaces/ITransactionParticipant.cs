namespace Self.Upgrade._6point.TwoPhaseCommit.Interfaces
{
    public interface ITransactionParticipant
    {
        Task<bool> PrepareAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
