using System.Collections.Generic;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Entities
{
    public sealed class CreateScriptsResult
    {
        private readonly List<string> _warnings;
        private readonly List<string> _errors;
        private readonly List<string> _infos;

        public IEnumerable<string> Warnings => _warnings.AsReadOnly();

        public IEnumerable<string> Errors => _errors.AsReadOnly();

        public IEnumerable<string> Infos => _infos.AsReadOnly();

        public string GeneratedScript { get; private set; }

        public bool Success { get; private set; }

        public CreateScriptsResult()
        {
            _warnings = new List<string>();
            _errors = new List<string>();
            _infos = new List<string>();
        }

        internal void AddWarning(string w) => _warnings.Add(w);

        internal void AddError(string e) => _errors.Add(e);

        internal void AddInfo(string i) => _infos.Add(i);

        internal void SetResult(bool success)
        {
            SetResult(success, (string)null);
        }

        internal void SetResult(bool success, string generatedScript)
        {
            GeneratedScript = generatedScript;
            Success = success;
        }
    }
}
