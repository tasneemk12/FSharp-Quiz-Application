# Quiz Application -- Member 6 & 7 Report

## Project Information

-   **Project:** F# Quiz Application
-   **Framework:** .NET 8 / Windows Forms
-   **Responsibilities:** Member 6 -- Results UI/UX; Member 7 -- Testing
    & QA
-   **Main project build:** `dotnet build`
-   **Build result:** Build succeeded -- 0 warnings, 0 errors

## 1. Member 6 -- Results UI/UX

The Results screen was implemented and checked. It displays:

-   Final score.
-   Maximum possible score.
-   Score percentage.
-   Performance feedback.
-   Retry button.
-   Close button.

The Retry and Close buttons were confirmed to be present and working.
Retry starts a new quiz attempt and clears the previous answers.

## 2. Member 7 -- Manual Testing

The following test cases were manually executed in the integrated
application.

  ---------------------------------------------------------------------------------------------------------------
  Test ID              Test case         Test input / action      Expected      Actual result         Status
                                                                  result                              
  -------------------- ----------------- ------------------------ ------------- --------------------- -----------
  MCQ-CORRECT-01       Correct           Select `let` for         Question 1    The answer was marked PASS
                       multiple-choice   Question 1               receives 2    correct and the marks 
                       answer                                     out of 2      were awarded          
                                                                  marks                               

  MCQ-WRONG-01         Incorrect         Select `var` for         Question 1    The answer was marked PASS
                       multiple-choice   Question 1               receives 0    incorrect and no      
                       answer                                     out of 2      marks were awarded    
                                                                  marks                               

  WRITTEN-CORRECT-01   Correct written   Enter `Pattern Matching` Question 6    The answer was marked PASS
                       answer            for Question 6           receives 3    correct               
                                                                  out of 3                            
                                                                  marks                               

  WRITTEN-WRONG-01     Incorrect written Enter                    Question 6    The answer was marked PASS
                       answer            `function composition`   receives 0    incorrect             
                                         for Question 6           out of 3                            
                                                                  marks                               

  WRITTEN-SPACE-01     Written answer    Enter                    The answer is The answer was        PASS
                       with extra spaces `Pattern   Matching` for accepted      accepted and the      
                                         Question 6               despite extra marks were awarded    
                                                                  whitespace                          

  QUIZ-UNANSWERED-01   Submit with an    Leave a question         The           An                    PASS
                       unanswered        unanswered and submit    unanswered    unanswered-question   
                       question                                   question      warning was           
                                                                  receives no   displayed; the        
                                                                  marks and is  unanswered question   
                                                                  handled by    did not receive marks 
                                                                  the                                 
                                                                  application                         

  QUIZ-RETRY-01        Retry and clear   Finish an attempt and    The quiz      The quiz returned to  PASS
                       previous answers  select Retry             returns to    Question 1 and the    
                                                                  the first     answers were blank    
                                                                  question with                       
                                                                  previous                            
                                                                  answers                             
                                                                  cleared                             

  RESULTS-CLOSE-01     Close Results     Select Close on the      The Results   Close button was      PASS
                       screen            Results screen           screen closes confirmed working     
  ---------------------------------------------------------------------------------------------------------------

## 3. Member 7 -- Automated Testing

A separate, dependency-free F# test module named `QuizLogicTests.fs` was
created to test `AnswerManager` and `QuizLogic` without requiring
additional NuGet packages.

The test module uses a small check/reporting helper to print each test
result as `[PASS]` or `[FAIL]`, count the successful tests, and return a
non-zero exit code if any test fails.

### Automated test coverage

The test suite contains **34 checks** covering:

-   Correct and incorrect MCQ answers.
-   Correct and incorrect written answers.
-   Unanswered questions, empty answers, and whitespace-only answers.
-   Written-answer whitespace and letter-case handling.
-   Maximum score, total score, percentage, and per-question score
    mapping.
-   Zero maximum score handling to avoid division by zero.
-   `AnswerManager` behavior, including immutable updates, retrieving
    answers, and checking whether a question was answered.
-   `QuizData` checks, including question lookup, unique question IDs,
    and validating that each MCQ correct answer exists in its options.

### How to run the automated tests

The automated tests are intended to run in a separate F# console
project, not in the main Windows Forms project.

Create the test project:

``` powershell
dotnet new console -lang F# -o QuizTests
```

Add or copy these files into the test project in this order:

1.  `QuizData.fs`
2.  `AnswerManager.fs`
3.  `QuizLogic.fs`
4.  `QuizLogicTests.fs`

Then run:

``` powershell
dotnet run --project QuizTests
```

The test program prints each check result and a final summary in the
format:

``` text
34 / 34 tests passed
```

The expected final summary above applies when all checks pass.

## 4. Build Verification

The main application project was built using:

``` powershell
dotnet build
```

Build output:

``` text
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

The application was launched using:

``` powershell
dotnet run
```

## 5. Final Summary

-   Member 6's Results UI requirements were implemented and manually
    checked.
-   Member 7's manual test cases were executed and passed.
-   A separate automated F# test module was created to cover 34 checks
    across `AnswerManager`, `QuizLogic`, and `QuizData`.
-   The main application builds successfully with no warnings or errors.

**Overall result:** Manual tests passed; automated test suite created
with 34 checks. Record the automated run as passed once its console
output confirms all checks passed.
