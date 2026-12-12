using System;
using System.Linq;
using Xunit;
using advancementchart.Model;
using advancementchart.Model.Ranks;

namespace advancement_chart.tests.Model.Ranks
{
    public class PalmTest
    {
        [Theory]
        [InlineData("Eagle Palm Pin #1 (Bronze)", Palm.PalmType.Bronze, 1)]
        [InlineData("Eagle Palm Pin #6 (Silver)", Palm.PalmType.Silver, 2)]
        [InlineData("Eagle Palm Pin #7 (Bronze)", Palm.PalmType.Bronze, 3)]
        public void TryParsePin_Valid(string name, Palm.PalmType type, int ordinal)
        {
            Assert.True(Palm.TryParsePin(name, out var t, out var o));
            Assert.Equal(type, t);
            Assert.Equal(ordinal, o);
        }

        [Theory]
        [InlineData("Eagle Palm Pin #4 (Gold)")]
        [InlineData("Eagle Palm Pin #0 (Silver)")]
        [InlineData("Eagle Palm Pin #x (Bronze)")]
        [InlineData("Eagle Scout")]
        [InlineData(null)]
        public void TryParsePin_Invalid(string name)
        {
            Assert.False(Palm.TryParsePin(name, out _, out _));
        }

        [Fact]
        public void TryParsePin_AcceptsUpToMaxPalms_AndRejectsBeyond()
        {
            string Pin(int n) => $"Eagle Palm Pin #{n} ({(Palm.PalmType)((n - 1) % 3 + 1)})";
            Assert.True(Palm.TryParsePin(Pin(ScoutingConstants.MaxPalms), out _, out _));
            Assert.False(Palm.TryParsePin(Pin(ScoutingConstants.MaxPalms + 1), out _, out _));
        }

        [Fact]
        public void PinNumber_RejectsNoneAndNonPositiveOrdinal()
        {
            Assert.Equal(4, Palm.PinNumber(Palm.PalmType.Bronze, 2));
            Assert.Throws<ArgumentException>(() => Palm.PinNumber(Palm.PalmType.None, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => Palm.PinNumber(Palm.PalmType.Gold, 0));
        }

        [Fact]
        public void BronzePalm_Name()
        {
            var palm = new Palm(Palm.PalmType.Bronze);
            Assert.Equal("Bronze Palm", palm.Name);
        }

        [Fact]
        public void GoldPalm_Name()
        {
            var palm = new Palm(Palm.PalmType.Gold);
            Assert.Equal("Gold Palm", palm.Name);
        }

        [Fact]
        public void SilverPalm_Name()
        {
            var palm = new Palm(Palm.PalmType.Silver);
            Assert.Equal("Silver Palm", palm.Name);
        }

        [Fact]
        public void PalmType_None_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Palm(Palm.PalmType.None));
        }

        [Fact]
        public void Requirements_Has3Items()
        {
            var palm = new Palm(Palm.PalmType.Bronze);
            Assert.Equal(3, palm.Requirements.Count);
        }

        [Fact]
        public void MbReq_IsNotNull()
        {
            var palm = new Palm(Palm.PalmType.Bronze);
            Assert.NotNull(palm.MbReq);
        }

        [Fact]
        public void MbReq_Has5Total_0Required()
        {
            var palm = new Palm(Palm.PalmType.Bronze);
            Assert.Equal(5, palm.MbReq.Total);
            Assert.Equal(0, palm.MbReq.Required);
            Assert.Equal(5, palm.MbReq.Elective);
        }

        [Fact]
        public void Type_SetCorrectly()
        {
            var palm = new Palm(Palm.PalmType.Gold);
            Assert.Equal(Palm.PalmType.Gold, palm.Type);
        }

        [Fact]
        public void Earned_WhenDateSet()
        {
            var palm = new Palm(Palm.PalmType.Bronze, new DateTime(2023, 1, 1));
            Assert.True(palm.Earned);
        }

        [Fact]
        public void NotEarned_ByDefault()
        {
            var palm = new Palm(Palm.PalmType.Bronze);
            Assert.False(palm.Earned);
        }

        [Fact]
        public void Requirements_HaveNoTimeRequirement()
        {
            var palm = new Palm(Palm.PalmType.Bronze);
            Assert.Equal(3, palm.Requirements.Count);
            Assert.All(palm.Requirements, r => Assert.Null(r.TimeRequirementMonths));
            Assert.IsType<MeritBadgeRequirement>(palm.Requirements.Single(r => r.Name == "3"));
        }
    }
}
