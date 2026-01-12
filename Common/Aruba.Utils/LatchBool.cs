namespace Aruba
{
    /// <summary>
    /// Once set to true, it always remains true
    /// </summary>
    public sealed class LatchBool
    {
        private bool _state;

        public LatchBool()
        {
            _state = false;
        }
        
        public void Set(bool newState)
        {
            _state |= newState;
        }

        public bool IsSet()
        {
            return _state;
        }
    }
}
