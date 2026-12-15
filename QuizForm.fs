module QuizForm

open System
open System.Windows.Forms

let createQuizForm (onQuizFinished: int -> int -> float -> (string * string * string) list -> unit) : Form =
    let view = QuizView.createView ()
    let form = view.Window
    let totalQuestions = QuizData.questions.Length

    // ref instead of mutable because they are used inside event handlers
    let currentIndex = ref 0
    let answers: AnswerManager.Answers ref = ref AnswerManager.emptyAnswers

    let currentQuestion () = QuizData.questions.[currentIndex.Value]

    // Save the current answer in the Map
    let saveCurrentAnswer () =
        let question = currentQuestion ()
        let currentAnswer = QuizView.readAnswer view question
        answers.Value <- AnswerManager.saveAnswer question.Id currentAnswer answers.Value

    let showCurrentQuestion () =
        let question = currentQuestion ()
        let savedAnswer = AnswerManager.getAnswerOrDefault question.Id answers.Value
        QuizView.showQuestion view currentIndex.Value totalQuestions question savedAnswer

    let unansweredCount () =
        QuizData.questions
        |> List.filter (fun q ->
            AnswerManager.getAnswerOrDefault q.Id answers.Value |> String.IsNullOrWhiteSpace)
        |> List.length

    // Ask before submitting if some questions are empty
    let finishQuiz () =
        let confirmed =
            match unansweredCount () with
            | 0 -> true
            | missing ->
                let reply =
                    MessageBox.Show(
                        form,
                        sprintf "You have %d unanswered question(s). Unanswered questions score 0.\n\nSubmit anyway?" missing,
                        "Submit quiz",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning)

                reply = DialogResult.Yes

        if confirmed then
            let (questionScores, totalScore, maximumScore, percentage) =
                QuizLogic.calculateQuizResult QuizData.questions answers.Value

            // Questions that got 0 marks: (question, user answer, correct answer)
            let mistakes =
                QuizData.questions
                |> List.filter (fun q -> Map.tryFind q.Id questionScores = Some 0)
                |> List.map (fun q ->
                    q.Text, AnswerManager.getAnswerOrDefault q.Id answers.Value, q.CorrectAnswer)

            onQuizFinished totalScore maximumScore percentage mistakes
            form.Close()

    view.PreviousButton.Click.Add(fun _ ->
        saveCurrentAnswer ()
        if currentIndex.Value > 0 then
            currentIndex.Value <- currentIndex.Value - 1
            showCurrentQuestion ())

    view.NextButton.Click.Add(fun _ ->
        saveCurrentAnswer ()
        if currentIndex.Value < totalQuestions - 1 then
            currentIndex.Value <- currentIndex.Value + 1
            showCurrentQuestion ()
        else
            finishQuiz ())

    showCurrentQuestion ()
    form
