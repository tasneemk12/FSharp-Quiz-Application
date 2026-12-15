module QuizData

/// The kind of question: multiple choice (with its options) or written (free text).
type QuestionType =
    | MultipleChoice of options: string list
    | Written

/// One quiz question. Records are immutable by default.
type Question =
    { Id: int
      Text: string
      Type: QuestionType
      CorrectAnswer: string
      Marks: int }

/// The quiz dataset, stored in an F# List.
let questions: Question list =
    [ { Id = 1
        Text = "Which keyword is used to define an immutable value in F#?"
        Type = MultipleChoice [ "var"; "let"; "mutable"; "const" ]
        CorrectAnswer = "let"
        Marks = 2 }

      { Id = 2
        Text = "Which operator is the forward pipe operator in F#?"
        Type = MultipleChoice [ ">>"; "<|"; "|>"; "->" ]
        CorrectAnswer = "|>"
        Marks = 2 }

      { Id = 3
        Text = "Which collection type stores key-value pairs immutably in F#?"
        Type = MultipleChoice [ "List"; "Array"; "Seq"; "Map" ]
        CorrectAnswer = "Map"
        Marks = 2 }

      { Id = 4
        Text = "What does List.sumBy do?"
        Type =
          MultipleChoice
              [ "Sorts a list"
                "Sums the results of applying a function to each element"
                "Removes duplicates from a list"
                "Reverses a list" ]
        CorrectAnswer = "Sums the results of applying a function to each element"
        Marks = 2 }

      { Id = 5
        Text = "Which .NET UI framework is used in this project?"
        Type = MultipleChoice [ "WPF"; "Windows Forms"; "MAUI"; "Blazor" ]
        CorrectAnswer = "Windows Forms"
        Marks = 2 }

      { Id = 6
        Text = "What F# feature is used to check a value against several cases? (two words)"
        Type = Written
        CorrectAnswer = "pattern matching"
        Marks = 3 }

      { Id = 7
        Text = "What is the name of the F# type that groups named fields together?"
        Type = Written
        CorrectAnswer = "record"
        Marks = 3 }

      { Id = 8
        Text = "Which programming paradigm does F# primarily follow?"
        Type = Written
        CorrectAnswer = "functional"
        Marks = 3 } ]

/// Helper: find a question by its ID.
let tryGetQuestion (id: int) : Question option =
    questions |> List.tryFind (fun q -> q.Id = id)

/// Helper: the maximum possible score for the quiz.
let maxScore: int = questions |> List.sumBy (fun q -> q.Marks)
