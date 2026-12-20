namespace HookHarbor.Services
{
    public class ReceivedRequest
    {
        public DateTime ReceivedAt { get; set; }
        public string Signature { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }

    public class TestReceiverState
    {
        private readonly object _lock = new();

        public bool IsOn { get; set; } = true;
        public int DelaySeconds { get; set; } = 0;

        public string? SigningSecret { get; set; }


        private readonly List<ReceivedRequest> _recent = new();

        public void AddRequest(ReceivedRequest request)
        {
            lock (_lock)
            {
                _recent.Insert(0, request);
                if (_recent.Count > 10)
                {
                    _recent.RemoveAt(_recent.Count - 1);
                }
            }
        }

        public List<ReceivedRequest> GetRecent()
        {
            lock (_lock)
            {
                return _recent.ToList();
            }
        }
    }
}
