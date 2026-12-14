module Program

open System
open System.Windows.Forms

/// Runs the quiz; if the user presses Retry on the results screen, starts again with a fresh state.
let rec runQuiz () : unit =
    let result : (int * int * float * (string * string * string) list) option ref = ref None

    let quizForm =
        QuizForm.createQuizForm (fun score maxScore percentage mistakes ->
            result.Value <- Some(score, maxScore, percentage, mistakes))

    Application.Run quizForm

    match result.Value with
    | Some(score, maxScore, percentage, mistakes) ->
        if ResultsForm.showResults score maxScore percentage mistakes then
            runQuiz ()
    | None -> () // quiz window closed without submitting

[<EntryPoint>]
[<STAThread>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault false
    runQuiz ()
    0
