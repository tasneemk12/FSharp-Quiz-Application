# F# Quiz Application

A desktop quiz application written in **F#** with **Windows Forms** on **.NET 8**.
The user answers 8 questions about F#, can move back and forth between them,
and gets a results screen with their score, percentage, feedback and a review
of every wrong answer.

## Features

- **Two question types:** multiple choice (radio buttons) and written (text box).
- **Navigation:** *Previous* / *Next* buttons; answers are kept when you move between questions.
  Press **Enter** to go to the next question.
- **Submit warning:** if any question is left blank, the app asks for confirmation before submitting.
- **Forgiving written answers:** letter case and spaces at the start/end are ignored
  (`"  Pattern Matching "` is accepted for `pattern matching`).
- **Results screen:** score (e.g. `14 / 19`), percentage, progress bar, colour-coded feedback,
  and a list of wrong answers showing your answer next to the correct one.
- **Retry:** starts a fresh attempt with all answers cleared.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Windows** to run the application (it uses Windows Forms).
  The logic tests run on Windows, macOS or Linux.

## Getting started

```powershell
git clone https://github.com/tasneemk12/FSharp-Quiz-Application.git
cd FSharp-Quiz-Application
dotnet run --project Quiz-App-Project.fsproj
```

To build only:

```powershell
dotnet build Quiz-App-Project.fsproj
```

## Running the tests

The scoring and answer logic is tested without any UI and without extra NuGet packages.

**Full test suite (34 checks)** — run from the repository root:

```powershell
dotnet run --project QuizTests
```

Each check prints `[PASS]` or `[FAIL]`, followed by a summary such as `34 / 34 tests passed`.
The program exits with code `1` if any check fails.

**Quick script (13 tests):**

```powershell
dotnet fsi QuizLogicTests.fsx
```

The script stops at the first failing test.

## Project structure

Files are compiled in this order (F# requires a file to come after the files it uses):

| File | Purpose |
|---|---|
| `QuizData.fs` | Question types (`QuestionType`, `Question`) and the list of quiz questions. |
| `AnswerManager.fs` | Stores the user's answers in an immutable `Map<int, string>` (question ID → answer). |
| `QuizLogic.fs` | Answer checking, normalization, per-question scores, total, maximum and percentage. |
| `QuizView.fs` | Builds the quiz window and draws each question with the right controls. |
| `QuizForm.fs` | Quiz behaviour: navigation, saving answers, unanswered warning, submitting. |
| `ResultsForm.fs` | Results window: score, percentage, feedback, review of mistakes, Retry / Close. |
| `Program.fs` | Entry point; runs the quiz and restarts it when the user presses Retry. |
| `QuizTests/` | Console test project (34 checks) for `QuizData`, `AnswerManager` and `QuizLogic`. |
| `QuizLogicTests.fsx` | Smaller F# script version of the logic tests. |
| `Quiz_App_Member_6_7_Testing_Report.md` | Manual and automated testing report. |

The first three files contain pure logic with no UI code, which is why they can be
tested on their own.

## Scoring

| Question type | Questions | Marks each | Total |
|---|---|---|---|
| Multiple choice | 5 | 2 | 10 |
| Written | 3 | 3 | 9 |
| **Maximum** | **8** | | **19** |

- A correct answer gets full marks; a wrong or blank answer gets 0 (no partial marks).
- Multiple-choice answers must match the option exactly.
- Written answers are compared after trimming outer spaces and converting to lower case.

Feedback on the results screen:

| Percentage | Feedback |
|---|---|
| 90% and above | Excellent! |
| 75% – 89% | Great job! |
| 50% – 74% | Good effort |
| Below 50% | Keep practising |

## Adding or changing questions

Edit the `questions` list in `QuizData.fs`. Each question needs a unique `Id`:

```fsharp
{ Id = 9
  Text = "Which function applies a function to every element of a list?"
  Type = MultipleChoice [ "List.map"; "List.filter"; "List.sum"; "List.head" ]
  CorrectAnswer = "List.map"
  Marks = 2 }
```

For a written question use `Type = Written`. For multiple choice, `CorrectAnswer` must be
exactly one of the options. The maximum score and the question count update automatically.

After changing questions, update the expected values in the tests (for example the
maximum score of `19` and the question count of `8` in `QuizLogicTests.fsx`) and run them again.

## Built with

- F# and .NET 8
- Windows Forms
- Functional style: immutable records, discriminated unions, `Map`, `Option`,
  pattern matching and the `|>` pipe operator
