namespace KidsTraining.App.Domain.Learning;

// Each level has an easier and a harder half, so practice can move by half a
// level. Questions are easier unless they are listed here. A listed level needs
// both halves. Levels that are not listed are not split.
internal static partial class CurriculumPolicy
{
    // Not a character that a prompt or a skill uses.
    private const char LateSeparator = '¦';

    private static void MarkLateHalves(List<CurriculumUnit> units)
    {
        var byId = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var index = 0; index < units.Count; index++)
        {
            byId.Add(units[index].Id, index);
        }

        foreach (var (unitId, late) in ReadLateTable(ElementaryLatePrompts + "\n" + MiddleLatePrompts + "\n" + HighLatePrompts))
        {
            var index = byId[unitId];
            var questions = units[index].Questions.ToArray();
            foreach (var (stage, excerpts) in late)
            {
                foreach (var excerpt in excerpts)
                {
                    var matches = Enumerable.Range(0, questions.Length)
                        .Where(i => questions[i].Stage == stage && questions[i].Prompt.Contains(excerpt, StringComparison.Ordinal))
                        .ToArray();
                    if (matches.Length != 1 || questions[matches[0]].Late)
                    {
                        throw new InvalidOperationException(
                            $"Late half of {unitId} level {stage}: \"{excerpt}\" must name one question once, found {matches.Length}.");
                    }

                    questions[matches[0]] = questions[matches[0]] with { Late = true };
                }

                if (questions.Where(question => question.Stage == stage).All(static question => question.Late))
                {
                    throw new InvalidOperationException($"{unitId} level {stage} has no easier half.");
                }
            }

            units[index] = units[index] with { Questions = questions };
        }

        foreach (var (unitId, late) in ReadLateTable(GeneratedLateSkills))
        {
            var index = byId[unitId];
            if (units[index].Questions.Count > 0)
            {
                throw new InvalidOperationException($"{unitId} has authored questions, so list their prompts instead.");
            }

            units[index] = units[index] with { LateSkills = late };
        }
    }

    // A unit id on its own line, then "level ¦ entry ¦ entry" for each split level.
    private static Dictionary<string, Dictionary<int, string[]>> ReadLateTable(string table)
    {
        var units = new Dictionary<string, Dictionary<int, string[]>>(StringComparer.Ordinal);
        Dictionary<int, string[]>? current = null;
        foreach (var line in table.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var fields = line.Split(LateSeparator, StringSplitOptions.TrimEntries);
            if (fields.Length == 1)
            {
                units.Add(line, current = []);
                continue;
            }

            if (current is null || fields.Any(static field => field.Length == 0))
            {
                throw new InvalidOperationException($"Unreadable late half entry: {line}");
            }

            current.Add(int.Parse(fields[0], System.Globalization.CultureInfo.InvariantCulture), fields[1..]);
        }

        return units;
    }
}
