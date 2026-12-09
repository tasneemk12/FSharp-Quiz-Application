module AnswerManager

// Answers are stored as: Question ID -> user's answer
type Answers = Map<int, string>

// A quiz with no answers yet
let emptyAnswers : Answers = Map.empty

// Save a new answer, or replace the existing one for that question.
// Returns a NEW map; the original is never changed.
let saveAnswer (questionId: int) (answer: string) (answers: Answers) : Answers =
    Map.add questionId answer answers

// Safe retrieval: Some answer if it exists, None if unanswered
let getAnswer (questionId: int) (answers: Answers) : string option =
    Map.tryFind questionId answers

// true if the question has an answer, false otherwise
let isAnswered (questionId: int) (answers: Answers) : bool =
    match getAnswer questionId answers with
    | Some _ -> true
    | None   -> false

// The answer, or "" when the question is unanswered
let getAnswerOrDefault (questionId: int) (answers: Answers) : string =
    match getAnswer questionId answers with
    | Some answer -> answer
    | None        -> ""