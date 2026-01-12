using System;
using System.Diagnostics;
using System.Text;

namespace Aruba.Workflow.Office365.Provisioning
{
    public class SingleOperationMemoryTraceScope : IDisposable
    {
        private readonly SingleOperationMemoryTrace operation;

        public SingleOperationMemoryTraceScope()
        {
            operation = new SingleOperationMemoryTrace();
            Trace.CorrelationManager.StartLogicalOperation(operation);
        }

        private void StopScope()
        {
            Trace.CorrelationManager.StopLogicalOperation();
        }

        public override string ToString()
        {
            return this.operation.Cache.ToString();
        }
        
        private bool _disposedValue = false; // To detect redundant calls
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    StopScope();
                    _disposedValue = true;
                }
            }
        }

        public void Dispose()
        {
            Dispose(true);
        }
    }

    public class SingleOperationMemoryTrace : IEquatable<SingleOperationMemoryTrace>
    {
        public object OperationId;
        public StringBuilder Cache { get; set; }

        public SingleOperationMemoryTrace()
        {
            OperationId = Guid.NewGuid();
            Cache = new StringBuilder();
        }

        public bool Equals(SingleOperationMemoryTrace other)
        {
            return OperationId == other.OperationId;
        }
    }

    public class SingleOperationMemoryTraceListener
       : TraceListener
    {
        public SingleOperationMemoryTraceListener()
            : base()
        {
        }

        public SingleOperationMemoryTraceListener(string name)
            : base(name)
        {
        }

        public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message)
        {
            TraceEvent(eventCache, source, eventType, id, "{0}", message);
        }

        public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string format, params object[] args)
        {
            string message = format;
            if (args != null)
            {
                message = string.Format(format, args);
            }

            if (eventCache.LogicalOperationStack.Count != 0)
            {
                var topLogicalOperation = eventCache.LogicalOperationStack.Peek() as SingleOperationMemoryTrace;
                if (topLogicalOperation != null)
                {
                    topLogicalOperation.Cache.AppendLine(message);
                }
                else
                {
                    // Writes message on the first element of type SingleOperationMemoryTrace  in the stack
                    // This is an O(n) operation, where n is Count.
                    var stackArray = eventCache.LogicalOperationStack.ToArray();
                    for (int i = 1; i < stackArray.Length; i++)
                    {
                        var stackItem = stackArray[i] as SingleOperationMemoryTrace;
                        if (stackItem != null)
                        {
                            stackItem.Cache.AppendLine(message);
                        }
                    }
                }
            }
        }

        public override void Write(string message)
        {
            // 
        }

        public override void WriteLine(string message)
        {
            //
        }
    }
}
