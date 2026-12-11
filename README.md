# Guess the Hand Game

A two-player Persian Gol Ya Pooch guessing game with randomized hands and score tracking.

## Overview

A desktop adaptation of the Persian Gol Ya Pooch hand-guessing game.

## Features

- Two player names
- configurable winning score
- randomized hidden object
- alternating turns
- +1 for correct and -1 for incorrect guesses
- illustrated hand states and status messages.

## Requirements

- Windows 10 or 11
- Visual Studio 2022 with the **.NET desktop development** workload
- .NET Framework 4.7.2 targeting pack (Developer Pack)

## Getting started

1. Clone or download this repository and extract it if needed.
2. Open `GuessTheHandGame.sln` in Visual Studio.
3. Build the solution (`Ctrl+Shift+B`), then press `F5` to run.

## How to use

Enter two player names and a positive target score. Start the game, choose a closed hand and use Continue to begin the next round and check the winner.

## Notes and limitations

The original debug label displaying the hidden hand remains; the original scoring and round flow have not been changed.

## Technology

C#, Windows Forms, .NET Framework 4.7.2, Visual Studio.

## Project structure

- `GuessTheHandGame.sln` — Visual Studio solution
- `GuessTheHandGame/` — application source, forms, configuration and any required resources
- `.gitignore` — excludes generated build and IDE files

## License and assets

No license has been assigned in this package. The original source and any included graphics are retained. Before public redistribution, confirm rights to any third-party images and choose a license for code you own.
