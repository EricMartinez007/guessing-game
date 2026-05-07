<!-- Last updated: 2026-05-06 -->
<!-- Last change: Initial PRD creation -->

# Guessing Game - Product Requirements Document

## Problem Statement

This is a Nashville Software School Book 1 assignment. The goal is to build a number-guessing console game incrementally across 8 phases, where each phase introduces a new C# concept from the Book 1 curriculum. The project reinforces fundamentals by adding complexity one layer at a time rather than building everything at once.

## Core Requirements

The application is a console-based number guessing game with the following behavior, built phase by phase:

| Phase | What it adds |
|-------|-------------|
| 1 | Prompt the user for a guess and echo it back |
| 2 | Hard-code secret number 42; compare guess and display pass/fail |
| 3 | Allow exactly 4 attempts with pass/fail feedback each round |
| 4 | Show current attempt number in the prompt; exit the loop immediately on a correct guess |
| 5 | Replace hard-coded number with a random number (1-100); show remaining guesses in prompt |
| 6 | Add directional hints: tell the user if their guess was too high or too low |
| 7 | Add a difficulty selection at startup: Easy = 8 guesses, Medium = 6, Hard = 4 |
| 8 | Add a "Cheater" difficulty that allows unlimited guesses |

## Technical Stack

### Stack Decisions

- **Language: C#** — required by the assignment and the NSS curriculum.
- **Platform: .NET Console Application** — matches the Book 1 project structure already in place (`guessing-game.csproj`).
- **No external packages** — everything needed is in the .NET standard library (`System`, `System.Random`).
- **Procedural style** — no custom classes for this project. Book 1 introduces classes in Chapter 6, but the assignment is scoped to control flow, loops, and basic I/O. Keeping the code in `Program.cs` using top-level statements matches the patterns the course has introduced so far.

## Scope

### In Scope (v1)

- All 8 phases of the assignment, implemented incrementally
- Console input/output using `Console.ReadLine()` and `Console.WriteLine()`
- Integer type conversion from string input (`int.Parse()` or `Convert.ToInt32()`)
- `while` or `for` loop for the guess cycle
- `if/else if/else` conditionals for all branching logic
- `Random` class for generating the secret number in Phase 5+
- Difficulty selection via a menu before gameplay begins (Phase 7+)

### Out of Scope

- Unit tests
- File persistence (saving scores or history)
- GUI or web interface
- Custom exception handling beyond basic input validation
- Object-oriented refactoring (classes, methods extracted to separate files)

## Success Criteria

- Each phase compiles and runs correctly before moving to the next
- The game correctly tells the user if their guess is too high, too low, or correct
- The loop exits immediately when the user guesses correctly
- Difficulty selection correctly controls the number of allowed guesses
- The "Cheater" difficulty allows play to continue indefinitely until the correct answer is given
- Code uses patterns consistent with what Book 1 has introduced (no constructs from future chapters)

## Learning Goals

- Practice reading from and writing to the console in C#
- Understand how `while` and `for` loops control iteration, and how `break` exits a loop early
- Use `if/else if/else` chains to implement branching logic
- Convert string input to integers and handle the difference between the two types
- Use the `Random` class to generate a number within a range
- Build confidence with incremental, phase-by-phase development: get each phase working before adding the next layer
