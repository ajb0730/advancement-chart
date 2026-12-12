using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace advancementchart.Model.Ranks
{
    /// <summary>
    /// An Eagle Palm: a Bronze, Gold, or Silver pin earned for 5 more merit badges after Eagle (or the previous
    /// Palm), plus Scout spirit and continued responsibility or leadership. The 3-month wait and the Scoutmaster
    /// conference no longer apply (Scouting America dropped them effective 2024-01-01).
    /// </summary>
    public class Palm : Rank
    {
        protected Palm()
            : base()
        { }

        /// <summary>
        /// The Palm pin type. Palms cycle Bronze, Gold, Silver, Bronze, ...; <c>None</c> means "no Palm yet" and is not a valid Palm.
        /// </summary>
        public enum PalmType { None, Bronze, Gold, Silver }

        /// <summary>
        /// Creates a Palm of the given type.
        /// </summary>
        /// <exception cref="ArgumentException"><paramref name="type"/> is <see cref="PalmType.None"/>.</exception>
        public Palm(PalmType type, DateTime? earned = null)
            : base(name: $"{Enum.GetName(typeof(PalmType), type)} Palm", description: "", earned: earned)
        {
            if (type == PalmType.None)
            {
                throw new ArgumentException(message: "PalmType.None is not permitted");
            }
            Type = type;

            Requirements.Add(new RankRequirement(name: "1", description: "Demonstrate Scout spirit since earning Eagle Scout or previous Eagle Palm", rank: this, handbookPages: "11-16, 23, 415"));
            Requirements.Add(new RankRequirement(name: "2", description: "Set a satisfactory example of accepting responsibility or demonstrating leadership", rank: this, handbookPages: "32-44"));
            Requirements.Add(new MeritBadgeRequirement(name: "3", description: "Earn 5 more merit badges", total: 5, required: 0, rank: this, handbookPages: "28, 46-49"));
        }

        private static readonly Regex PinPattern = new Regex(@"^Eagle Palm Pin #(\d+) \((Bronze|Gold|Silver)\)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        /// <summary>
        /// Parses a Scoutbook palm pin name such as "Eagle Palm Pin #4 (Bronze)". Pins are numbered
        /// consecutively across the Bronze, Gold, Silver cycle, so the type is implied by the number
        /// and must agree with the name's parenthesized color.
        /// </summary>
        /// <param name="name">The pin name.</param>
        /// <param name="type">The palm type.</param>
        /// <param name="ordinal">Which palm of that type this is (1 for the first Bronze, 2 for the second, ...).</param>
        /// <returns>True if the name is a well-formed pin in 1..<see cref="ScoutingConstants.MaxPalms"/> whose color matches its number.</returns>
        public static bool TryParsePin(string name, out PalmType type, out int ordinal)
        {
            type = PalmType.None;
            ordinal = 0;
            if (name is null) { return false; }
            var m = PinPattern.Match(name.Trim());
            if (!m.Success || !int.TryParse(m.Groups[1].Value, out int pin) || pin < 1 || pin > ScoutingConstants.MaxPalms)
            {
                return false;
            }
            var byNumber = (PalmType)((pin - 1) % 3 + 1);
            if (!string.Equals(byNumber.ToString(), m.Groups[2].Value, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            type = byNumber;
            ordinal = (pin - 1) / 3 + 1;
            return true;
        }

        /// <summary>
        /// Which Palm pin this is.
        /// </summary>
        public PalmType Type { get; protected set; }

        /// <summary>
        /// The pin's 1-based position in the Bronze, Gold, Silver cycle (pin #4 is the second Bronze), or 0 if unknown.
        /// </summary>
        public int Pin { get; set; }

        /// <summary>The pin number for a palm of <paramref name="type"/> that is the <paramref name="ordinal"/>th of its type.</summary>
        /// <exception cref="ArgumentException"><paramref name="type"/> is <see cref="PalmType.None"/>.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="ordinal"/> is not positive.</exception>
        public static int PinNumber(PalmType type, int ordinal)
        {
            if (type == PalmType.None)
                throw new ArgumentException("PalmType.None is not permitted", nameof(type));
            if (ordinal <= 0)
                throw new ArgumentOutOfRangeException(nameof(ordinal), "Ordinal must be positive.");
            return (ordinal - 1) * 3 + (int)type;
        }

        public MeritBadgeRequirement MbReq => Requirements.First(req => req is MeritBadgeRequirement) as MeritBadgeRequirement;
    }
}
