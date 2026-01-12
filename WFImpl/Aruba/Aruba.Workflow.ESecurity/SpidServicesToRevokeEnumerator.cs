using Aruba.Interfaces.Esecurity.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Aruba.Workflow.ESecurity
{
    public class SpidServicesToRevokeEnumerator : IEnumerable<int>, IEnumerator<int>
    {
        private readonly ISpidBusinessLayer _spidBusinessLayer;
        private readonly DateTime _startingDateTime;
        private readonly int _unpayedOrderGraceDays;
        private readonly int _dayFromNoteToSkip;
        private int _maxServicesToRevoke;
        private int offset;
        int _currentValue;

        public int Current { get { return _currentValue; } }
        public int LeftOver { get { return _maxServicesToRevoke; } }

        object IEnumerator.Current { get { return _currentValue; } }

        public void Dispose() { _currentValue = 0; }

        public IEnumerator<int> GetEnumerator() { return this; }

        public void SetOffSet(int val) { offset = val; }

        public void Reset() { _currentValue = 0; }

        IEnumerator IEnumerable.GetEnumerator() { return this; }

        public SpidServicesToRevokeEnumerator(ISpidBusinessLayer spidBusinessLayer, DateTime startingDateTime, int unpayedOrderGraceDays, int setMaxServicesToRevoke, int setDayFromNoteToSkip)
        {
            if (spidBusinessLayer == null)
                throw new ArgumentNullException("spidBusinessLayer");

            _spidBusinessLayer = spidBusinessLayer;
            _startingDateTime = startingDateTime;
            _unpayedOrderGraceDays = unpayedOrderGraceDays;
            _maxServicesToRevoke = setMaxServicesToRevoke;
            _dayFromNoteToSkip = setDayFromNoteToSkip;
            offset = 0;
        }

        public bool MoveNext()
        {
            if (_maxServicesToRevoke.Equals(default(int)))
                return false;

            int? serviceToRevoke = _spidBusinessLayer.GetSpidServicesToRevoke(_startingDateTime, _unpayedOrderGraceDays, _dayFromNoteToSkip, offset);
            
            if (serviceToRevoke.HasValue)
            {
                _currentValue = serviceToRevoke.Value;
                _maxServicesToRevoke--;
            }
            else
                Reset();

            return serviceToRevoke.HasValue;
        }


    }
}
