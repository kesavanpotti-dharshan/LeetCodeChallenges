# LeetCodeChallenges

C# solutions with xUnit tests, kept as an interview practice log.

## Run

```bash
dotnet test
```

## Layout

- `src/Solutions/<Pattern>/` one file per problem. Header comment: link, pattern, approach, time/space, edge cases.
- `tests/Solutions.Tests/` xUnit tests per pattern. Every solution gets happy path, edge cases, and a failure case.
- `practice-log.md` the problem list and progress.

## Routine for every problem

1. Restate the problem and clarify inputs, limits, empty cases.
2. Brute force first, then the optimized approach. Say complexity out loud.
3. Code in a plain editor, no AI and no autocomplete help.
4. Dry-run by hand, list edge cases, write the tests.
5. Fill in the header comment (approach, complexity, edge cases).
