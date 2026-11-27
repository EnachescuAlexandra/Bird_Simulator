using System;
using BirdLife.Gameplay;
using C = BirdLife.Gameplay.FoodSpawnSelection.Candidate;

static class Program
{
    static void Check(bool condition, string description)
    { if (!condition) throw new Exception(description); Console.WriteLine("PASS " + description); }
    static string Set(int[] values) { var copy = (int[])values.Clone(); Array.Sort(copy); return string.Join(",", copy); }
    static void Main()
    {
        var points = new[] { new C(0, 0, 0), new C(1, 10, 0), new C(2, 0, 10), new C(3, 10, 10) };
        Check(FoodSpawnSelection.TrySelect(points, 2, 17, null, out var first), "three valid points selected");
        Check(FoodSpawnSelection.TrySelect(points, 2, 17, null, out var repeat) && Set(first) == Set(repeat), "seed is reproducible");
        Check(FoodSpawnSelection.TrySelect(points, 2, 17, first, out var next) && Set(first) != Set(next), "restart avoids previous unordered combination");
        var onlyThree = new[] { points[0], points[1], points[2] };
        Check(FoodSpawnSelection.TrySelect(onlyThree, 2, 1, new[] { 2, 0, 1 }, out var sole) && Set(sole) == "0,1,2", "only valid combination remains available");
        Check(!FoodSpawnSelection.TrySelect(new[] { points[0], points[1] }, 2, 1, null, out var failed) && failed == null, "fewer than three fails atomically");
        Check(!FoodSpawnSelection.TrySelect(new[] { new C(1, 0, 0), new C(1, 10, 0), new C(2, 0, 10) }, 2, 1, null, out _), "duplicate identifiers rejected");
        Check(!FoodSpawnSelection.TrySelect(new[] { new C(1, 0, 0), new C(2, 1, 0), new C(3, 10, 0) }, 2, 1, null, out _), "insufficient separation rejected");
        Check(!FoodSpawnSelection.TrySelect(new[] { new C(1, float.NaN, 0), points[1], points[2] }, 2, 1, null, out _), "non-finite position rejected");
        Check(!FoodSpawnSelection.TrySelect(new[] { new C(1, 0, 0), new C(2, 0, 0), new C(3, 10, 0) }, 0, 1, null, out _), "coincident locations rejected even with zero minimum");
        var many = new C[20]; for (int i = 0; i < many.Length; i++) many[i] = new C(i, i * 5, 0);
        for (int count = 5; count <= 7; count++)
        {
            Check(FoodSpawnSelection.TrySelectCount(many, count, 3, 71, null, out var selection) && selection.Length == count, "requested availability " + count);
            Check(FoodSpawnSelection.TrySelectCount(many, count, 3, 71, selection, out var changed) && Set(changed) != Set(selection), "restart changes " + count + "-portion selection");
            Check(FoodSpawnSelection.TrySelectCount(many, count, 3, 71, null, out var seeded) && Set(selection) == Set(seeded), "seed reproducible for " + count);
        }
        Check(!FoodSpawnSelection.TrySelectCount(onlyThree, 5, 2, 0, null, out _), "not enough candidates fails");
    }
}
