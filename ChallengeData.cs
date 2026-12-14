// ============================================================================
// File Name: ChallengeData.cs
// Author: Jaden Plummer
// Date: December 13, 2026
// Description: Holds challenge information and statistics for data persistence.
// ============================================================================


using System;
using System.Collections.Generic;
using System.Text;


namespace PhasmoChallengeGenerator
{
    internal class ChallengeData
    {
        // Stores the currently active challenges.
        public List<Rules> ActiveRules { get; set; } = new List<Rules>();

        // Stores the investigation statistics.
        public ChallengeStatistics Statistics { get; set; } = new ChallengeStatistics();
    }
}
