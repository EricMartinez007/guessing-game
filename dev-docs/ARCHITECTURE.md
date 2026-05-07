<!-- Last updated: 2026-05-06 -->
<!-- Last change: Initial architecture document -->

# Guessing Game - Technical Architecture

## System Overview

A single-file C# console application. The user launches it, picks a difficulty, and the program enters a guess loop until the player wins or runs out of attempts. There are no external services, no database, and no network calls.

```mermaid
flowchart TD
    A([dotnet run]) --> B[Display difficulty menu]
    B --> C[Read difficulty input]
    C --> D{Valid choice?}
    D -- No --> B
    D -- Yes --> E[Set maxGuesses]
    E --> F[Generate secretNumber via Random]
    F --> G[guessCount = 0]
    G --> H{guessCount < maxGuesses?}
    H -- No --> I[Display lose message + reveal number]
    I --> Z([Program ends])
    H -- Yes --> J[Display prompt with attempt info]
    J --> K[Console.ReadLine]
    K --> L[int.Parse to userGuess]
    L --> M{userGuess == secretNumber?}
    M -- Yes --> N[Display win message]
    N --> Z
    M -- No, too low --> O[Display 'Too low']
    M -- No, too high --> P[Display 'Too high']
    O --> Q[guessCount++]
    P --> Q
    Q --> H
```

## Component Breakdown

All code lives in `Program.cs` as top-level statements. There are no separate classes, files, or methods. The file is organized into four logical blocks that execute in order:

**1. Difficulty Selection**
Displays a numbered menu, reads the player's choice, and maps it to a `maxGuesses` value. Loops until a valid option is entered. Sets `maxGuesses = int.MaxValue` for Cheater mode (see Key Technical Decisions).

**2. Game Initialization**
Creates a `Random` instance and generates `secretNumber` in the range 1-100 using `Random.Next(1, 101)`. Initializes `guessCount` to zero.

**3. Game Loop**
A `while` loop that runs as long as `guessCount < maxGuesses`. Each iteration:
- Displays the attempt prompt (current attempt number and/or remaining guesses)
- Reads input with `Console.ReadLine()`
- Parses it to `int` with `int.Parse()`
- Compares `userGuess` to `secretNumber` with an `if/else if/else` chain
- Breaks out of the loop immediately on a correct guess
- Increments `guessCount` on an incorrect guess

**4. Result Display**
After the loop exits, displays either a win message (if the last guess was correct) or a lose message that reveals the secret number.

## Data Model

No database or file storage. The program state lives entirely in local variables:

| Variable | Type | Purpose |
|----------|------|---------|
| `maxGuesses` | `int` | Number of allowed attempts; `int.MaxValue` for Cheater mode |
| `secretNumber` | `int` | The randomly generated target (1-100) |
| `guessCount` | `int` | How many guesses have been taken so far |
| `userInput` | `string` | Raw string returned by `Console.ReadLine()` |
| `userGuess` | `int` | Parsed integer value of `userInput` |
| `won` | `bool` | Set to `true` when the correct number is guessed; used after the loop to decide which result message to show |

## Key Technical Decisions

**Top-level statements in `Program.cs`**
.NET 6+ supports writing code directly in a file without a `class Program` wrapper or `static void Main`. Book 1 uses this pattern throughout, so the guessing game follows it. All logic is sequential statements, not organized into methods.

**`int.MaxValue` as the sentinel for infinite mode**
Rather than adding a separate `bool isInfiniteMode` variable and a more complex loop condition, Cheater difficulty simply sets `maxGuesses = int.MaxValue` (2,147,483,647). The loop condition `guessCount < maxGuesses` then works identically for all difficulty levels. A player cannot guess that many times in practice.

**`bool won` flag for result display**
The loop can exit two ways: the player guessed correctly (`break`), or the player ran out of guesses (condition became false). After the loop, `won` tells the program which case it is, so it can display the right message. This avoids checking the last guess value again.

**`Random.Next(1, 101)` for range 1-100**
`Random.Next(min, max)` is exclusive on the upper bound, so `Next(1, 101)` produces numbers from 1 through 100 inclusive. This is a common off-by-one trap worth knowing.

## Project Conventions

### Code Style
- Use explicit types (`int`, `string`, `bool`) rather than `var`. During the learning phase, seeing the type at the declaration site reinforces the type system.
- Variable names use camelCase (e.g. `guessCount`, `secretNumber`).
- String interpolation (`$"Your guess ({guessCount})"`) is preferred over concatenation for readability.

### Development Approach
- Implement and test one phase at a time. Do not move to the next phase until the current one compiles and behaves correctly. This is the core learning pattern the assignment is designed around.
- Keep all code in `Program.cs`. Do not extract methods or create helper classes; the assignment is about control flow, not code organization.

### No Error Handling (for now)
`int.Parse()` will throw a `FormatException` if the user types a non-number. Graceful handling of bad input is out of scope for this project. If you want to explore it as an extra, look ahead to Chapter 10 (Exceptions) in the Book 1 curriculum.
