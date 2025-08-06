namespace Self.Upgrade._6point.SAGA
{
    public class SagaStep
    {
        public Func<Task<bool>> Execute { get; set; }
        public Func<Task<bool>> Compensate { get; set; }
    }
}
