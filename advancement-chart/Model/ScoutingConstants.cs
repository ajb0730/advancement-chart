namespace advancementchart.Model
{
    /// <summary>
    /// Time-based Scouts BSA rules, plus a report threshold, that were previously scattered as bare numbers.
    /// </summary>
    public static class ScoutingConstants
    {
        /// <summary>Star requirement 1: months active since earning First Class.</summary>
        public const int StarActiveMonths = 4;

        /// <summary>Life requirement 1: months active since earning Star.</summary>
        public const int LifeActiveMonths = 6;

        /// <summary>Eagle requirement 1: months active since earning Life.</summary>
        public const int EagleActiveMonths = 6;

        /// <summary>
        /// Ceiling on Palm pins: the BSA sets no limit and, since 2024, no waiting period between palms, so the cap is
        /// the supply of merit badges. Each palm takes 5 beyond the 21 Eagle requires, counted from <see cref="MeritBadge.BsaMeritBadgeIds"/>.
        /// </summary>
        public static int MaxPalms => (MeritBadge.BsaMeritBadgeIds.Count - EagleMeritBadges) / MeritBadgesPerPalm;

        private const int EagleMeritBadges = 21;
        private const int MeritBadgesPerPalm = 5;

        /// <summary>Personal Fitness requires a 12-week (84-day) fitness program.</summary>
        public const int PersonalFitnessDays = 12 * 7;

        /// <summary>Personal Management requires a 13-week (91-day) budget and record-keeping period.</summary>
        public const int PersonalManagementDays = 13 * 7;

        /// <summary>Family Life requires 90 days of carrying out family projects.</summary>
        public const int FamilyLifeDays = 90;

        /// <summary>
        /// Report heuristic, not a BSA rule: days after Tenderfoot 6a (physical-fitness test) is signed off by which 6c (retest) is
        /// expected; the Advancement Report flags scouts who are past this.
        /// </summary>
        public const int Tenderfoot6cWarningDays = 45;
    }
}
