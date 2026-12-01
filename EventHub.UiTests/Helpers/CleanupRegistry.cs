namespace EventHub.UiTests.Helpers
{
    public sealed class CleanupRegistry
    {
        private readonly List<Func<Task>> _actions = [];

        public void Add(Func<Task> cleanup) => _actions.Add(cleanup);

        public async Task<IReadOnlyList<Exception>> RunAsync()
        {
            var failures = new List<Exception>();
            for(var i = _actions.Count -1; i >= 0; i--)
            {
                try
                {
                    await _actions[i]();
                }catch(Exception ex)
                {
                    failures.Add(ex);
                }
            }
            _actions.Clear();
            return failures;
        }
    }
}