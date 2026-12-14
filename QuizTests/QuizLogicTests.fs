module QuizLogicTests

// Tests for AnswerManager and QuizLogic (no NuGet packages needed).
// Run from the main folder:  dotnet run --project QuizTests

open System
open QuizData
open AnswerManager
open QuizLogic

let private results = ResizeArray<string * bool>()

let private check (name: string) (condition: bool) = results.Add((name, condition))

let private almostEqual (a: float) (b: float) = abs (a - b) < 1e-9

let private question (id: int) : Question = (tryGetQuestion id).Value

let private answersOf (pairs: (int * string) list) : Answers =
    pairs |> List.fold (fun acc (id, text) -> saveAnswer id text acc) emptyAnswers

let private scoreOf (id: int) (answers: Answers) : int =
    calculateQuestionScore (question id) answers

[<EntryPoint>]
let main _ =
    // ---- Checklist: Correct / incorrect MCQ ----
    check "Correct MCQ answer gives full marks (2)" (scoreOf 1 (answersOf [ 1, "let" ]) = 2)
    check "Incorrect MCQ answer gives zero" (scoreOf 1 (answersOf [ 1, "var" ]) = 0)

    // ---- Checklist: Correct / incorrect written ----
    check "Correct written answer gives full marks (3)" (scoreOf 6 (answersOf [ 6, "pattern matching" ]) = 3)
    check "Incorrect written answer gives zero" (scoreOf 6 (answersOf [ 6, "loops" ]) = 0)

    // ---- Checklist: Unanswered ----
    check "Unanswered question gives zero" (scoreOf 1 emptyAnswers = 0)
    check "Empty-string answer gives zero" (scoreOf 7 (answersOf [ 7, "" ]) = 0)
    check "Whitespace-only written answer gives zero" (scoreOf 7 (answersOf [ 7, "   " ]) = 0)

    // ---- Checklist: Normalization (extra spaces / case) ----
    check "Written answer with extra spaces is accepted" (scoreOf 7 (answersOf [ 7, "   record   " ]) = 3)
    check "Written answer ignores letter case" (scoreOf 6 (answersOf [ 6, "Pattern Matching" ]) = 3)
    check "Spaces + mixed case together" (scoreOf 8 (answersOf [ 8, "  FuNcTiOnAl " ]) = 3)
    check "normalizeAnswer trims and lowercases" (normalizeAnswer "  HeLLo  " = "hello")
    check "normalizeAnswer of null/blank is empty" (normalizeAnswer null = "" && normalizeAnswer "   " = "")

    // ---- Totals and percentage ----
    let perfect = questions |> List.map (fun q -> q.Id, q.CorrectAnswer) |> answersOf
    let (_, perfectScore, maxScore, perfectPct) = calculateQuizResult questions perfect
    check "Maximum score is 19 (5x2 + 3x3)" (maxScore = 19)
    check "QuizData.maxScore matches calculateMaximumScore" (QuizData.maxScore = calculateMaximumScore questions)
    check "All correct gives total = maximum" (perfectScore = maxScore)
    check "All correct gives 100%" (almostEqual perfectPct 100.0)

    let (_, noneScore, _, nonePct) = calculateQuizResult questions emptyAnswers
    check "No answers gives total 0" (noneScore = 0)
    check "No answers gives 0%" (almostEqual nonePct 0.0)

    let mixed = answersOf [ 1, "let"; 2, "wrong"; 6, " Pattern matching " ]
    let (scores, mixedScore, _, mixedPct) = calculateQuizResult questions mixed
    check "Mixed answers total = 2 + 0 + 3 = 5" (mixedScore = 5)
    check "Per-question score map has one entry per question" (scores.Count = questions.Length)
    check "Mixed percentage = 5/19" (almostEqual mixedPct (5.0 / 19.0 * 100.0))
    check "calculateTotalScore sums the map" (calculateTotalScore scores = mixedScore)
    check "calculatePercentage with max 0 returns 0.0 (no divide by zero)" (almostEqual (calculatePercentage 5 0) 0.0)

    // ---- AnswerManager (immutability, Map.tryFind behaviour) ----
    let original = answersOf [ 1, "let" ]
    let updated = saveAnswer 1 "var" original
    check "saveAnswer does not mutate the original map" (getAnswer 1 original = Some "let")
    check "saveAnswer replaces the existing answer in the new map" (getAnswer 1 updated = Some "var")
    check "saveAnswer adds a new question without losing others" ((saveAnswer 2 "|>" original).Count = 2)
    check "getAnswer returns None when unanswered" (getAnswer 99 original = None)
    check "isAnswered true / false" (isAnswered 1 original && not (isAnswered 2 original))
    check "getAnswerOrDefault returns \"\" when unanswered" (getAnswerOrDefault 99 original = "")
    check "getAnswerOrDefault returns the saved answer" (getAnswerOrDefault 1 original = "let")

    // ---- QuizData sanity ----
    check "tryGetQuestion finds an existing ID" ((tryGetQuestion 3).IsSome)
    check "tryGetQuestion returns None for an unknown ID" ((tryGetQuestion 999).IsNone)
    check "Question IDs are unique" ((questions |> List.map (fun q -> q.Id) |> List.distinct |> List.length) = questions.Length)
    check "Every MCQ correct answer is one of its options"
        (questions
         |> List.forall (fun q ->
             match q.Type with
             | MultipleChoice options -> List.contains q.CorrectAnswer options
             | Written -> true))

    // ---- Report ----
    let mutable failed = 0
    for (name, ok) in results do
        if not ok then failed <- failed + 1
        printfn "[%s] %s" (if ok then "PASS" else "FAIL") name
    printfn ""
    printfn "%d / %d tests passed" (results.Count - failed) results.Count
    if failed = 0 then 0 else 1
