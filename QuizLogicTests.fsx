
#load "QuizData.fs"
#load "AnswerManager.fs"
#load "QuizLogic.fs"

open QuizData
open AnswerManager
open QuizLogic

let test name condition =
    if condition then
        printfn "PASS: %s" name
    else
        failwithf "FAIL: %s" name

// Test 1: Normalize written answers
test "Normalize answer"
    (normalizeAnswer "  PATTERN MATCHING  " = "pattern matching")

// Test 2: Written answer comparison
let writtenQuestion = questions.[5]

test "Written answer ignores case and spaces"
    (isCorrectAnswer writtenQuestion "  PATTERN MATCHING  ")

// Test 3: Multiple choice comparison
let mcqQuestion = questions.[0]

test "Correct MCQ answer"
    (isCorrectAnswer mcqQuestion "let")

test "Wrong MCQ answer"
    (not (isCorrectAnswer mcqQuestion "var"))

// Test 4: Score for one question
test "Correct answer gets full marks"
    (calculateQuestionScore mcqQuestion (Map.ofList [(1, "let")]) = 2)

test "Wrong answer gets zero"
    (calculateQuestionScore mcqQuestion (Map.ofList [(1, "var")]) = 0)

test "Unanswered question gets zero"
    (calculateQuestionScore mcqQuestion emptyAnswers = 0)

// Test 5: Maximum score
test "Maximum score is 19"
    (calculateMaximumScore questions = 19)

// Test 6: Percentage
test "Percentage calculation"
    (calculatePercentage 10 20 = 50.0)

test "Zero maximum score"
    (calculatePercentage 10 0 = 0.0)

// Test 7: Complete quiz result
let allCorrectAnswers =
    questions
    |> List.map (fun q -> q.Id, q.CorrectAnswer)
    |> Map.ofList

let scores, total, maximum, percentage =
    calculateQuizResult questions allCorrectAnswers

test "All question scores calculated"
    (Map.count scores = 8)

test "Total score is 19"
    (total = 19)

test "Maximum score is 19"
    (maximum = 19)

test "Percentage is 100"
    (percentage = 100.0)

printfn "\nAll tests completed successfully!"
