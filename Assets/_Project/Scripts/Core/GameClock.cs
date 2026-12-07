using System;
using System.Diagnostics;

namespace FermGame.Core
{
    public interface IGameClock
    {
        long NowMs { get; }
    }

    /// <summary>
    /// Offline clock. Uses wall clock but never lets a backwards jump rewind the farm.
    /// A forward jump can finish timers early; offline games cannot prevent that.
    /// </summary>
    public sealed class LocalGameClock : IGameClock
    {
        private readonly Stopwatch _stopwatch;
        private readonly long _lastSeenMs;

        public LocalGameClock(long lastSeenMs)
        {
            _lastSeenMs = Math.Max(0, lastSeenMs);
            _stopwatch = Stopwatch.StartNew();
        }

        public long NowMs
        {
            get
            {
                long wall = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                long monotonic = _lastSeenMs + _stopwatch.ElapsedMilliseconds;
                return Math.Max(wall, monotonic);
            }
        }
    }

    public sealed class FixedGameClock : IGameClock
    {
        public long NowMs { get; set; }

        public FixedGameClock(long nowMs)
        {
            NowMs = nowMs;
        }
    }
}
