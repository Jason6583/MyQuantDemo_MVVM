using System.Diagnostics;

namespace MyQuantDemo.Controls.MouseWheel.Diagnostics
{
    public class TimeBase
    {
        public static readonly TimeBase Current = new TimeBase();
        private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
        public TimeSpan Elapsed
        {
            get { return _stopwatch.Elapsed; }
        }
        public void Start() { }
    }
}