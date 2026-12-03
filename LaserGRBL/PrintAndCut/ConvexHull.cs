// This program is free software; you can redistribute it and/or modify  it under the terms of the GPLv3 General Public License as published by  the Free Software Foundation; either version 3 of the License, or (at  your option) any later version.
// This program is distributed in the hope that it will be useful, but  WITHOUT ANY WARRANTY; without even the implied warranty of  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GPLv3  General Public License for more details.
// You should have received a copy of the GPLv3 General Public License  along with this program; if not, write to the Free Software  Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA 02111-1307,  USA.

using System;
using System.Collections.Generic;

namespace LaserGRBL.PrintAndCut
{
	/// <summary>Smallest convex polygon enclosing a set of points: the outline traced by "Frame design outline".</summary>
	public static class ConvexHull
	{
		/// <summary>
		/// Hull vertices in counter-clockwise order, without repeating the first one. Fewer than 3 points
		/// (or all collinear) give the 1 or 2 distinct extreme points.
		/// </summary>
		public static List<Vec2> Compute(IEnumerable<Vec2> points)
		{
			List<Vec2> p = new List<Vec2>(points);
			p.Sort((a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Y.CompareTo(b.Y));

			List<Vec2> unique = new List<Vec2>();
			foreach (Vec2 v in p)
				if (unique.Count == 0 || unique[unique.Count - 1].X != v.X || unique[unique.Count - 1].Y != v.Y)
					unique.Add(v);

			if (unique.Count < 3)
				return unique;

			List<Vec2> hull = new List<Vec2>();
			for (int i = 0; i < unique.Count; i++) // lower hull
			{
				while (hull.Count >= 2 && Cross(hull[hull.Count - 2], hull[hull.Count - 1], unique[i]) <= 0)
					hull.RemoveAt(hull.Count - 1);
				hull.Add(unique[i]);
			}

			int lower = hull.Count + 1;
			for (int i = unique.Count - 2; i >= 0; i--) // upper hull
			{
				while (hull.Count >= lower && Cross(hull[hull.Count - 2], hull[hull.Count - 1], unique[i]) <= 0)
					hull.RemoveAt(hull.Count - 1);
				hull.Add(unique[i]);
			}

			hull.RemoveAt(hull.Count - 1); // the last point is the first one again
			return hull;
		}

		private static double Cross(Vec2 o, Vec2 a, Vec2 b)
		{ return (a.X - o.X) * (b.Y - o.Y) - (a.Y - o.Y) * (b.X - o.X); }
	}
}
