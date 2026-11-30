namespace WebFitness.Core;
public sealed record SetEntry(int Reps, decimal Weight);
public sealed record ExerciseEntry(string Name, List<SetEntry> Sets);
public sealed record Workout(Guid Id, string Name, DateOnly Day, List<ExerciseEntry> Exercises)
{
    public int SetCount => Exercises.Sum(e => e.Sets.Count);
    public decimal Volume => Exercises.Sum(e => e.Sets.Sum(s => s.Reps * s.Weight));
}
public static class WorkoutJournal
{
    public static List<Workout> Examples(DateOnly today)
    {
        Workout Sample(string name, int ago, params ExerciseEntry[] exercises) =>
            new(Guid.NewGuid(), name, today.AddDays(-ago), [.. exercises]);
        ExerciseEntry Exercise(string name, decimal weight, params int[] reps) =>
            new(name, reps.Select(rep => new SetEntry(rep, weight)).ToList());
        return [
            Sample("Lower body", 1, Exercise("Back squat", 125, 8, 8, 6), Exercise("Romanian deadlift", 95, 10, 10, 8)),
            Sample("Upper body", 3, Exercise("Bench press", 100, 8, 8, 6), Exercise("Dumbbell row", 40, 12, 10)),
            Sample("Full body", 5, Exercise("Bench press", 95, 8, 8), Exercise("Back squat", 115, 8, 8, 8)),
            Sample("Upper body", 8, Exercise("Bench press", 85, 8, 8), Exercise("Dumbbell row", 35, 12, 10)),
            Sample("Full body", 12, Exercise("Bench press", 80, 8), Exercise("Back squat", 105, 8, 8))
        ];
    }
    public static List<ProgressPoint> Progress(IEnumerable<Workout> workouts, string exercise) => workouts
        .SelectMany(w => w.Exercises.Where(e => StringComparer.OrdinalIgnoreCase.Equals(e.Name, exercise))
            .SelectMany(e => e.Sets.Select(s => new ProgressPoint(w.Day, s.Weight))))
        .GroupBy(p => p.Day).Select(g => new ProgressPoint(g.Key, g.Max(p => p.Weight)))
        .OrderBy(p => p.Day).TakeLast(7).ToList();
}
public sealed record ProgressPoint(DateOnly Day, decimal Weight);
