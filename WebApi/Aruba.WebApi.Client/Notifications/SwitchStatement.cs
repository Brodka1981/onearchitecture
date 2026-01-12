using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.WebApi.Client.Notifications
{
    public interface ISwitchConfiguration<T>
    {
        CaseStatement<T> CaseWhen(params T[] cases);
        ISwitchConfiguration<T> CaseDefault(Action action);
    }

    interface IInternalCaseStatement<T>
    {
        bool Matches(T target);
        void ExecuteAction();
    }

    public sealed class SwitchStatement<T> : ISwitchConfiguration<T>
    {
        readonly List<IInternalCaseStatement<T>> _cases;
        readonly T _switchOn;
        Action _defaultAction;

        public SwitchStatement(T switchOn)
        {
            _cases = new List<IInternalCaseStatement<T>>();
            _switchOn = switchOn;
        }

        public CaseStatement<T> CaseWhen(params T[] cases)
        {
            var caseStatement = new CaseStatement<T>(this, cases);
            _cases.Add(caseStatement);
            return caseStatement;
        }

        public ISwitchConfiguration<T> CaseDefault(Action action)
        {
            _defaultAction = action;
            return this;
        }

        public void Evaluate()
        {
            var caseStatement =
                _cases.FirstOrDefault(cs => cs.Matches(_switchOn));

            if (caseStatement != null)
            {
                caseStatement.ExecuteAction();
            }
            else
            {
                _defaultAction?.Invoke();
            }
        }
    }

    public sealed class CaseStatement<T> : IInternalCaseStatement<T>
    {
        readonly SwitchStatement<T> _parentSwitchStatement;
        readonly IEnumerable<T> _matches;
        Action _action;

        public CaseStatement(SwitchStatement<T> parentSwitchStatement,
            params T[] matches)
        {
            _parentSwitchStatement = parentSwitchStatement;
            _matches = matches;
        }

        public ISwitchConfiguration<T> Do(Action action)
        {
            _action = action;
            return _parentSwitchStatement;
        }

        bool IInternalCaseStatement<T>.Matches(T target)
        {
            return _matches.Contains(target);
        }

        void IInternalCaseStatement<T>.ExecuteAction()
        {
            _action();
        }
    }
}
