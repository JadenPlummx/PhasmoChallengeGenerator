using System;
using System.Collections.Generic;
using System.Text;

namespace PhasmoChallengeGenerator
{
    internal class ChallengeStatistics
    {
        // Tracks completed challenges in each game mode.
        public int TotalCompletedStandardChallenges { get; set; } = 0;
        public int TotalCompletedSeverityChallenges { get; set; } = 0;

        // Tracks the number of manually rerolled challenges.
        public int TotalRerolledChallenges { get; set; } = 0;

        // Tracks the total time spent running challenge timers, in seconds.
        public int TotalInvestigationTime { get; set; } = 0;
    }
}
