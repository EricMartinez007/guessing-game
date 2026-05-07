<!-- Last updated: 2026-05-06 -->
<!-- Last change: Initial roadmap creation -->

# Guessing Game - Implementation Roadmap

Generated from: dev-docs/PRD.md

## Steps

- [x] **Step 1: Console I/O Foundation**
  Display a prompt asking the user to guess a number, read their input with `Console.ReadLine()`, and echo it back to the screen. No comparison logic yet. This establishes the basic input/output pattern that every later phase builds on.

  **User Stories:**
  - As a player, I want to type a guess and see it reflected back so I know the program received my input.

- [x] **Step 2: Comparison Logic**
  Introduce a hard-coded `secretNumber = 42`. Parse the user's input from `string` to `int` using `int.Parse()`. Replace the echo with an `if/else` that prints a success message if the guess matches, or a failure message if it doesn't.

  **User Stories:**
  - As a player, I want to know whether my guess was correct so I can tell if I won.

- [x] **Step 3: Multiple Attempts**
  Wrap the prompt and comparison logic in a loop that allows exactly 4 attempts. The pass/fail feedback from Step 2 stays the same; only the loop is new.

  **User Stories:**
  - As a player, I want multiple chances to guess so the game is actually winnable.

- [x] **Step 4: Attempt Counter and Early Exit**
  Track `guessCount` and display the current attempt number in the prompt (e.g., `Your guess (2)>`). Use `break` to exit the loop immediately when the player guesses correctly, rather than forcing them to sit through unused attempts.

  **User Stories:**
  - As a player, I want to see which attempt I'm on so I know how many I've used.
  - As a player, I want the game to end the moment I win so I'm not stuck in a loop that keeps asking.

- [x] **Step 5: Random Number and Remaining Guess Display**
  Replace the hard-coded 42 with a randomly generated number using `Random.Next(1, 101)`. Update the prompt to show remaining guesses instead of (or in addition to) the current attempt number.

  **User Stories:**
  - As a player, I want a different target each game so the game stays interesting.
  - As a player, I want to see how many guesses I have left so I can plan my strategy.

- [x] **Step 6: Directional Hints**
  Extend the comparison logic with an `else if` branch: if the guess is wrong, tell the player whether their guess was too high or too low. This replaces the generic failure message.

  **User Stories:**
  - As a player, I want to know if my guess is too high or too low so I can narrow down the answer.

- [x] **Step 7: Difficulty Selection**
  Before the game starts, display a menu that lets the player choose Easy (8 guesses), Medium (6 guesses), or Hard (4 guesses). Use their selection to set `maxGuesses`. The game loop uses `maxGuesses` to control how many attempts are allowed.

  **User Stories:**
  - As a player, I want to choose a difficulty level so I can control how challenging the game is.

- [x] **Step 8: Cheater Mode**
  Add a fourth difficulty option ("Cheater") that sets `maxGuesses = int.MaxValue`, giving the player effectively unlimited attempts. The loop condition does not need to change; see the architecture doc for the rationale.

  **User Stories:**
  - As a player, I want an unlimited-guesses mode so I can play casually without the pressure of running out of attempts.
