
module QuizLogic

// Normalize written answers.
let normalizeAnswer (answer: string) : string =
    if System.String.IsNullOrWhiteSpace answer then
        ""
    else
        answer.Trim().ToLowerInvariant()


// Check whether an answer is correct.
let isCorrectAnswer
    (question: QuizData.Question)
    (userAnswer: string) : bool =

    match question.Type with
    | QuizData.MultipleChoice _ ->
        userAnswer = question.CorrectAnswer

    | QuizData.Written ->
        (normalizeAnswer userAnswer) = (normalizeAnswer question.CorrectAnswer)


// Calculate the score for one question.
let calculateQuestionScore
    (question: QuizData.Question)
    (answers: AnswerManager.Answers) : int =

    match Map.tryFind question.Id answers with
    | Some userAnswer ->
        if isCorrectAnswer question userAnswer then
            question.Marks
        else
            0

    | None ->
        0


// Calculate the score of every question.
let calculateQuestionScores
    (questions: QuizData.Question list)
    (answers: AnswerManager.Answers) : Map<int, int> =

    questions
    |> List.map (fun question ->
        question.Id, calculateQuestionScore question answers)
    |> Map.ofList


// Calculate the total score.
let calculateTotalScore (questionScores: Map<int, int>) : int =
    questionScores
    |> Map.toList
    |> List.sumBy snd


// Calculate the maximum possible score.
let calculateMaximumScore (questions: QuizData.Question list) : int =
    questions
    |> List.sumBy (fun question -> question.Marks)


// Calculate the percentage.
let calculatePercentage (totalScore: int) (maximumScore: int) : float =
    if maximumScore <= 0 then
        0.0
    else
        float totalScore / float maximumScore * 100.0


// Calculate the complete quiz result.
let calculateQuizResult
    (questions: QuizData.Question list)
    (answers: AnswerManager.Answers) =

    let questionScores = calculateQuestionScores questions answers
    let totalScore = calculateTotalScore questionScores
    let maximumScore = calculateMaximumScore questions
    let percentage = calculatePercentage totalScore maximumScore

    (questionScores, totalScore, maximumScore, percentage)
