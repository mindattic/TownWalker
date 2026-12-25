using Lab.Core;
using NUnit.Framework;

namespace Lab.Tests
{
    /// <summary>Edge cases of the core loop, on hand-built worlds so every distance is exact.</summary>
    [TestFixture]
    public class LabSessionTests
    {
        private static LabSession Session(params Site[] sites)
        {
            var w = new World { Width = 120f, Height = 120f };
            w.Sites.AddRange(sites);
            return new LabSession(w);
        }

        /// <summary>A site due east of the town's start at the given distance.</summary>
        private static Site SiteAt(float distance) => new Site { Pos = new V2(60f + distance, 60f), Fuel = 40, Ore = 7, Scrap = 9 };

        [Test]
        public void A_scan_the_town_cannot_afford_finds_nothing_and_spends_nothing()
        {
            var site = SiteAt(25f); // inside radar range, outside what you see for free
            var l = Session(site);
            l.Town.Fuel = l.Town.ScanCost - 0.1f;
            float fuel = l.Town.Fuel;
            Assert.That(l.Scan(), Is.EqualTo(0));
            Assert.That(l.Town.Fuel, Is.EqualTo(fuel));
            Assert.That(l.Scans, Is.EqualTo(0));
            Assert.That(site.Revealed, Is.False);
        }

        [Test]
        public void A_stranded_town_ignores_walk_orders()
        {
            var l = Session();
            l.Town.Fuel = 0f;
            l.WalkTo(l.Town.Pos + new V2(10f, 0f));
            Assert.That(l.Phase, Is.EqualTo(LoopPhase.Exploring));
            Assert.That(l.Destination, Is.Null);
        }

        [Test]
        public void Tick_reports_arrival_on_the_arriving_frame_without_overshooting()
        {
            var l = Session();
            var target = l.Town.Pos + new V2(6f, 0f);
            float fuel = l.Town.Fuel;
            l.WalkTo(target);
            Assert.That(l.Tick(1f), Is.False); // 4.5 of the 6 units
            Assert.That(l.Tick(1f), Is.True);
            Assert.That(l.Town.Pos.X, Is.EqualTo(target.X).Within(0.001f));
            Assert.That(l.Town.Pos.Y, Is.EqualTo(target.Y).Within(0.001f));
            Assert.That(l.Town.Fuel, Is.EqualTo(fuel - 6f * l.Town.FuelPerUnit).Within(0.001f));
            Assert.That(l.Phase, Is.EqualTo(LoopPhase.Exploring));
            Assert.That(l.Destination, Is.Null);
            Assert.That(l.Tick(1f), Is.False);
        }

        [Test]
        public void Send_refuses_a_missing_cleared_or_out_of_range_site()
        {
            var cleared = SiteAt(5f);
            cleared.Cleared = true;
            var far = SiteAt(28.5f);
            var l = Session(cleared, far);
            Assert.That(l.Send(null), Is.Null);
            Assert.That(l.Send(cleared), Is.Null);
            Assert.That(l.Send(far), Is.Null);
            Assert.That(l.Current, Is.Null);
            Assert.That(l.Phase, Is.EqualTo(LoopPhase.Exploring));
        }

        [TestCase(5f, 0)]
        [TestCase(11f, 1)]
        [TestCase(21f, 1)]
        [TestCase(22f, 2)]
        [TestCase(40f, 2)]
        public void Send_scales_road_fights_and_ride_time_with_distance(float distance, int roadFights)
        {
            var site = SiteAt(distance);
            var l = Session(site);
            l.Town.BikeRange = 50f; // far enough for the two-fight cap to matter
            var ex = l.Send(site);
            Assert.That(ex, Is.Not.Null);
            Assert.That(ex.Site, Is.SameAs(site));
            Assert.That(ex.RoadFights, Is.EqualTo(roadFights));
            Assert.That(ex.RideSeconds, Is.EqualTo(0.6f + distance / 22f).Within(0.001f));
            Assert.That(l.Current, Is.SameAs(ex));
            Assert.That(l.Phase, Is.EqualTo(LoopPhase.Riding));
        }

        [Test]
        public void A_lost_battle_gives_no_loot_but_still_restarts_the_phase_and_metrics()
        {
            var site = SiteAt(5f);
            var l = Session(site);
            float fuel = l.Town.Fuel;
            l.Tap(); l.Tap();
            l.Tick(10f);
            l.Send(site);
            l.BeginBattle();
            l.Tick(2f);
            l.EndBattle(false);

            Assert.That(site.Cleared, Is.False);
            Assert.That(l.Town.Fuel, Is.EqualTo(fuel));
            Assert.That(l.Town.Ore, Is.EqualTo(0));
            Assert.That(l.Town.Scrap, Is.EqualTo(0));
            Assert.That(l.BattlesWon, Is.EqualTo(0));
            Assert.That(l.Phase, Is.EqualTo(LoopPhase.Exploring));
            Assert.That(l.Current, Is.Null);
            Assert.That(l.LastBattleEndedAt, Is.EqualTo(l.Clock));

            // The next battle is measured from the loss, not from the start of the session.
            l.Tap();
            l.Tick(3f);
            l.Send(site);
            l.BeginBattle();
            Assert.That(l.TimeToBattle[1], Is.EqualTo(3f).Within(0.001f));
            Assert.That(l.TapsToBattle[1], Is.EqualTo(1));
        }

        [Test]
        public void Fuel_won_in_battle_is_capped_by_the_tanks()
        {
            var site = SiteAt(5f);
            var l = Session(site);
            l.Town.Fuel = l.Town.FuelMax - 1f;
            l.Send(site);
            l.BeginBattle();
            l.EndBattle(true);
            Assert.That(l.Town.Fuel, Is.EqualTo(l.Town.FuelMax));
        }

        [Test]
        public void Battle_averages_are_zero_before_any_battle()
        {
            var l = Session();
            Assert.That(l.AverageTimeToBattle, Is.EqualTo(0f));
            Assert.That(l.AverageTapsToBattle, Is.EqualTo(0f));
        }
    }
}
