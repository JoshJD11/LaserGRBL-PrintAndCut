using System.Collections.Generic;
using LaserGRBL.PrintAndCut;
using Xunit;

namespace LaserGRBL.Tests.PrintAndCut
{
	public class ConvexHullTests
	{
		[Fact]
		public void Compute_DropsInteriorAndCollinearPoints()
		{
			var points = new List<Vec2> { new Vec2(0, 0), new Vec2(10, 0), new Vec2(10, 10), new Vec2(0, 10), new Vec2(5, 5), new Vec2(5, 0) };

			var hull = ConvexHull.Compute(points);

			Assert.Equal(4, hull.Count);
		}

		[Fact]
		public void Compute_RotatedSquare_HugsTheShapeNotTheBoundingBox()
		{
			var points = new List<Vec2> { new Vec2(5, 0), new Vec2(10, 5), new Vec2(5, 10), new Vec2(0, 5) };

			var hull = ConvexHull.Compute(points);

			Assert.Equal(4, hull.Count);
			Assert.DoesNotContain(hull, p => p.X == 0 && p.Y == 0);
		}

		[Fact]
		public void Compute_FewPoints_ReturnsDistinctPoints()
		{
			Assert.Single(ConvexHull.Compute(new List<Vec2> { new Vec2(1, 1), new Vec2(1, 1) }));
			Assert.Equal(2, ConvexHull.Compute(new List<Vec2> { new Vec2(0, 0), new Vec2(3, 3), new Vec2(1, 1) }).Count);
		}
	}
}
