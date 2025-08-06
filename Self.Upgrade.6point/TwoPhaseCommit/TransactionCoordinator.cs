using Self.Upgrade._6point.TwoPhaseCommit.Interfaces;

namespace Self.Upgrade._6point.TwoPhaseCommit
{
    public class TransactionCoordinator
    {
        private readonly List<ITransactionParticipant> _participants;

        public TransactionCoordinator(List<ITransactionParticipant> participants)
        {
            _participants = participants;
        }

        public async Task<bool> ExecuteAsync()
        {
            // Фаза 1: Подготовка
            Console.WriteLine("Фаза подготовки начата");
            foreach (var participant in _participants)
            {
                bool isPrepared = await participant.PrepareAsync();
                if (!isPrepared)
                {
                    Console.WriteLine("Фаза подготовки не удалась, выполняется откат");
                    await RollbackAsync();
                    return false;
                }
            }
            Console.WriteLine("Фаза подготовки успешно завершена");

            // Фаза 2: Фиксация
            Console.WriteLine("Фаза фиксации начата");
            foreach (var participant in _participants)
            {
                await participant.CommitAsync();
            }
            Console.WriteLine("Транзакция успешно зафиксирована");
            return true;
        }

        private async Task RollbackAsync()
        {
            Console.WriteLine("Фаза отката начата");
            foreach (var participant in _participants)
            {
                await participant.RollbackAsync();
            }
            Console.WriteLine("Транзакция откатана");
        }
    }
}
