module QuizView

open System.Drawing
open System.Windows.Forms

type QuizView =
    { Window: Form
      ProgressLabel: Label
      MarksLabel: Label
      QuestionLabel: Label
      AnswerPanel: Panel
      WrittenTextBox: TextBox
      OptionFont: Font
      PreviousButton: Button
      NextButton: Button }

// Main quiz window
let createView () : QuizView =
    let form = new Form()
    form.Text <- "Quiz Application"
    form.StartPosition <- FormStartPosition.CenterScreen
    form.ClientSize <- Size(760, 520)
    form.MinimumSize <- Size(650, 460)
    form.Font <- new Font("Segoe UI", 10.0f)

    let titleLabel = new Label()
    titleLabel.Text <- "F# Quiz"
    titleLabel.Font <- new Font("Segoe UI", 18.0f, FontStyle.Bold)
    titleLabel.AutoSize <- true
    titleLabel.Location <- Point(25, 20)

    let progressLabel = new Label()
    progressLabel.AutoSize <- true
    progressLabel.Location <- Point(28, 75)

    let marksLabel = new Label()
    marksLabel.AutoSize <- true
    marksLabel.Location <- Point(620, 75)
    marksLabel.Anchor <- AnchorStyles.Top ||| AnchorStyles.Right

    let questionLabel = new Label()
    questionLabel.Location <- Point(28, 115)
    questionLabel.Size <- Size(700, 65)
    questionLabel.Font <- new Font("Segoe UI", 12.0f, FontStyle.Bold)
    questionLabel.Anchor <- AnchorStyles.Top ||| AnchorStyles.Left ||| AnchorStyles.Right

    let answerPanel = new Panel()
    answerPanel.Location <- Point(28, 195)
    answerPanel.Size <- Size(700, 210)
    answerPanel.BorderStyle <- BorderStyle.FixedSingle
    answerPanel.AutoScroll <- true
    answerPanel.Anchor <-
        AnchorStyles.Top ||| AnchorStyles.Bottom ||| AnchorStyles.Left ||| AnchorStyles.Right

    let writtenTextBox = new TextBox()
    writtenTextBox.Location <- Point(18, 20)
    writtenTextBox.Size <- Size(650, 32)
    writtenTextBox.Font <- new Font("Segoe UI", 11.0f)
    writtenTextBox.Anchor <- AnchorStyles.Top ||| AnchorStyles.Left ||| AnchorStyles.Right

    let optionFont = new Font("Segoe UI", 10.5f)

    let previousButton = new Button()
    previousButton.Text <- "Previous"
    previousButton.Size <- Size(110, 38)
    previousButton.Location <- Point(28, 445)
    previousButton.Anchor <- AnchorStyles.Bottom ||| AnchorStyles.Left

    let nextButton = new Button()
    nextButton.Text <- "Next"
    nextButton.Size <- Size(110, 38)
    nextButton.Location <- Point(618, 445)
    nextButton.Anchor <- AnchorStyles.Bottom ||| AnchorStyles.Right

    form.AcceptButton <- nextButton

    form.Controls.AddRange
        [| titleLabel :> Control
           progressLabel :> Control
           marksLabel :> Control
           questionLabel :> Control
           answerPanel :> Control
           previousButton :> Control
           nextButton :> Control |]

    form.FormClosed.Add(fun _ -> optionFont.Dispose())

    { Window = form
      ProgressLabel = progressLabel
      MarksLabel = marksLabel
      QuestionLabel = questionLabel
      AnswerPanel = answerPanel
      WrittenTextBox = writtenTextBox
      OptionFont = optionFont
      PreviousButton = previousButton
      NextButton = nextButton }

// Show a question with the right controls for its type
let showQuestion (view: QuizView) (index: int) (total: int) (question: QuizData.Question) (savedAnswer: string) : unit =
    view.ProgressLabel.Text <- sprintf "Question %d of %d" (index + 1) total
    view.MarksLabel.Text <- sprintf "%d marks" question.Marks
    view.QuestionLabel.Text <- question.Text

    let oldRadios =
        view.AnswerPanel.Controls
        |> Seq.cast<Control>
        |> Seq.filter (fun c -> c :? RadioButton)
        |> List.ofSeq

    view.AnswerPanel.Controls.Clear()
    oldRadios |> List.iter (fun c -> c.Dispose())
    view.WrittenTextBox.Clear()
    view.WrittenTextBox.Visible <- false

    // RadioButtons for MCQ, TextBox for written questions
    match question.Type with
    | QuizData.MultipleChoice options ->
        options
        |> List.iteri (fun i optionText ->
            let radio = new RadioButton()
            radio.Text <- optionText
            radio.AutoSize <- true
            radio.Location <- Point(18, 18 + i * 42)
            radio.Font <- view.OptionFont
            radio.Checked <- (optionText = savedAnswer)
            view.AnswerPanel.Controls.Add(radio))

    | QuizData.Written ->
        view.WrittenTextBox.Visible <- true
        view.WrittenTextBox.Text <- savedAnswer
        view.AnswerPanel.Controls.Add(view.WrittenTextBox)
        view.WrittenTextBox.Focus() |> ignore

    view.PreviousButton.Enabled <- (index > 0)
    view.NextButton.Text <- if index = total - 1 then "Submit" else "Next"

// Get the answer the user entered
let readAnswer (view: QuizView) (question: QuizData.Question) : string =
    match question.Type with
    | QuizData.MultipleChoice _ ->
        view.AnswerPanel.Controls
        |> Seq.cast<Control>
        |> Seq.tryPick (fun control ->
            match control with
            | :? RadioButton as radio when radio.Checked -> Some radio.Text
            | _ -> None)
        |> Option.defaultValue ""
    | QuizData.Written -> view.WrittenTextBox.Text
