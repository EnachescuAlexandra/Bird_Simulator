using System;
using System.Collections.Generic;

namespace BirdLife.Gameplay
{
    // Pure selection only: callers must supply locations already validated for the scene.
    public static class FoodSpawnSelection
    {
        public readonly struct Candidate
        {
            public readonly int Id;
            public readonly float X, Z;
            public Candidate(int id, float x, float z) { Id = id; X = x; Z = z; }
        }

        // A complete set is returned atomically. Same eligible set/order and seed reproduce it.
        // Previous is an unordered set of IDs, not the order food happens to be assigned.
        public static bool TrySelect(IReadOnlyList<Candidate> candidates, float minimumSeparation,
            int seed, IReadOnlyList<int> previous, out int[] selected)
        {
            selected = null;
            if (candidates == null || candidates.Count < 3 || float.IsNaN(minimumSeparation)
                || float.IsInfinity(minimumSeparation) || minimumSeparation < 0f) return false;
            var random = new Random(seed);
            int alternatives = 0;
            int[] fallback = null;
            double minimumSquared = (double)minimumSeparation * minimumSeparation;
            for (int i = 0; i < candidates.Count - 2; i++)
            for (int j = i + 1; j < candidates.Count - 1; j++)
            for (int k = j + 1; k < candidates.Count; k++)
            {
                var a = candidates[i]; var b = candidates[j]; var c = candidates[k];
                if (!Valid(a) || !Valid(b) || !Valid(c) || a.Id == b.Id || a.Id == c.Id || b.Id == c.Id
                    || !FarEnough(a, b, minimumSquared) || !FarEnough(a, c, minimumSquared)
                    || !FarEnough(b, c, minimumSquared)) continue;
                if (SameSet(a.Id, b.Id, c.Id, previous))
                { fallback = new[] { a.Id, b.Id, c.Id }; continue; }
                // Reservoir sampling gives each viable alternative equal probability.
                alternatives++;
                if (random.Next(alternatives) == 0) selected = new[] { a.Id, b.Id, c.Id };
            }
            if (selected == null) selected = fallback;
            return selected != null;
        }
        // Select any requested count from already validated sites, without changing the three-site API.
        public static bool TrySelectCount(IReadOnlyList<Candidate> candidates, int count, float minimumSeparation,
            int seed, IReadOnlyList<int> previous, out int[] selected)
        {
            selected = null;
            if (candidates == null || count < 1 || candidates.Count < count || float.IsNaN(minimumSeparation)
                || float.IsInfinity(minimumSeparation) || minimumSeparation < 0f) return false;
            var order = new List<Candidate>();
            foreach (var candidate in candidates) if (Valid(candidate)) order.Add(candidate);
            var random = new Random(seed);
            for (int i = order.Count - 1; i > 0; i--) { int j = random.Next(i + 1); var t = order[i]; order[i] = order[j]; order[j] = t; }
            var chosen = new List<Candidate>();
            if (!Search(order, 0, count, (double)minimumSeparation * minimumSeparation, previous, true, chosen)
                && !Search(order, 0, count, (double)minimumSeparation * minimumSeparation, previous, false, chosen)) return false;
            selected = new int[chosen.Count];
            for (int i = 0; i < chosen.Count; i++) selected[i] = chosen[i].Id;
            return true;
        }
        private static bool Search(List<Candidate> order, int start, int count, double separation,
            IReadOnlyList<int> previous, bool excludePrevious, List<Candidate> chosen)
        {
            if (chosen.Count == count)
            {
                if (!excludePrevious || previous == null || previous.Count != count) return true;
                foreach (var item in chosen) { bool found = false; foreach (var id in previous) if (id == item.Id) { found = true; break; } if (!found) return true; }
                return false;
            }
            for (int i = start; i <= order.Count - (count - chosen.Count); i++)
            {
                var candidate = order[i]; bool valid = true;
                foreach (var item in chosen) if (item.Id == candidate.Id || !FarEnough(item, candidate, separation)) { valid = false; break; }
                if (!valid) continue;
                chosen.Add(candidate);
                if (Search(order, i + 1, count, separation, previous, excludePrevious, chosen)) return true;
                chosen.RemoveAt(chosen.Count - 1);
            }
            return false;
        }
        private static bool Valid(Candidate c) => !float.IsNaN(c.X) && !float.IsInfinity(c.X)
            && !float.IsNaN(c.Z) && !float.IsInfinity(c.Z);
        private static bool FarEnough(Candidate a, Candidate b, double minimumSquared)
        {
            double x = (double)a.X - b.X, z = (double)a.Z - b.Z;
            double distanceSquared = x * x + z * z;
            return distanceSquared > 0d && distanceSquared >= minimumSquared;
        }
        private static bool SameSet(int a, int b, int c, IReadOnlyList<int> previous)
        {
            if (previous == null || previous.Count != 3) return false;
            bool hasA = false, hasB = false, hasC = false;
            for (int i = 0; i < previous.Count; i++)
            { hasA |= previous[i] == a; hasB |= previous[i] == b; hasC |= previous[i] == c; }
            return hasA && hasB && hasC;
        }
    }
}
