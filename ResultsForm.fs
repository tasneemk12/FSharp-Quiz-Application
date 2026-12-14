module ResultsForm

open System.Drawing
open System.Windows.Forms

/// Performance feedback: message + colour, chosen by pattern matching on the percentage.
let getFeedback (percentage: float) : string * Color =
    match percentage with
    | p when p >= 90.0 -> "Excellent! You really know your F#.", Color.SeaGreen
    | p when p >= 75.0 -> "Great job! Just a few things to review.", Color.ForestGreen
    | p when p >= 50.0 -> "Good effort. Review the missed topics and try again.", Color.DarkOrange
    | _ -> "Keep practising. Try again, you will improve!", Color.Firebrick

/// Text for the review box: each wrong question with the user's answer and the correct one.
/// mistakes = (question text, user answer, correct answer)
let getReviewText (mistakes: (string * string * string) list) : string =
    match mistakes with
    | [] -> "All answers are correct!"
    | _ ->
        mistakes
        |> List.mapi (fun i (questionText, userAnswer, correctAnswer) ->
            let shownAnswer =
                if System.String.IsNullOrWhiteSpace userAnswer then "(no answer)" else userAnswer

            sprintf "%d) %s\r\n    Your answer: %s\r\n    Correct answer: %s" (i + 1) questionText shownAnswer correctAnswer)
        |> String.concat "\r\n\r\n"

/// Builds the results window. Retry sets DialogResult.Retry, Close sets DialogResult.Cancel.
let createResultsForm (totalScore: int) (maximumScore: int) (percentage: float) (mistakes: (string * string * string) list) : Form =
    let feedbackText, feedbackColor = getFeedback percentage

    let form = new Form()
    form.Text <- "Quiz Results"
    form.StartPosition <- FormStartPosition.CenterScreen
    form.ClientSize <- Size(520, 600)
    form.FormBorderStyle <- FormBorderStyle.FixedDialog
    form.MaximizeBox <- false
    form.MinimizeBox <- false
    form.Font <- new Font("Segoe UI", 10.0f)

    let titleLabel = new Label()
    titleLabel.Text <- "Quiz Complete!"
    titleLabel.Font <- new Font("Segoe UI", 18.0f, FontStyle.Bold)
    titleLabel.AutoSize <- false
    titleLabel.TextAlign <- ContentAlignment.MiddleCenter
    titleLabel.Size <- Size(480, 45)
    titleLabel.Location <- Point(20, 20)

    let scoreLabel = new Label()
    scoreLabel.Text <- sprintf "Score: %d / %d" totalScore maximumScore
    scoreLabel.Font <- new Font("Segoe UI", 16.0f, FontStyle.Bold)
    scoreLabel.AutoSize <- false
    scoreLabel.TextAlign <- ContentAlignment.MiddleCenter
    scoreLabel.Size <- Size(480, 40)
    scoreLabel.Location <- Point(20, 85)

    let percentLabel = new Label()
    percentLabel.Text <- sprintf "Percentage: %.1f%%" percentage
    percentLabel.Font <- new Font("Segoe UI", 12.0f)
    percentLabel.AutoSize <- false
    percentLabel.TextAlign <- ContentAlignment.MiddleCenter
    percentLabel.Size <- Size(480, 30)
    percentLabel.Location <- Point(20, 130)

    let progressBar = new ProgressBar()
    progressBar.Minimum <- 0
    progressBar.Maximum <- 100
    progressBar.Value <- max 0 (min 100 (int (System.Math.Round percentage)))
    progressBar.Size <- Size(440, 24)
    progressBar.Location <- Point(40, 175)

    let feedbackLabel = new Label()
    feedbackLabel.Text <- feedbackText
    feedbackLabel.ForeColor <- feedbackColor
    feedbackLabel.Font <- new Font("Segoe UI", 12.0f, FontStyle.Bold)
    feedbackLabel.AutoSize <- false
    feedbackLabel.TextAlign <- ContentAlignment.MiddleCenter
    feedbackLabel.Size <- Size(480, 60)
    feedbackLabel.Location <- Point(20, 220)

    let reviewTitle = new Label()
    reviewTitle.Text <- sprintf "Review (%d wrong):" mistakes.Length
    reviewTitle.Font <- new Font("Segoe UI", 10.0f, FontStyle.Bold)
    reviewTitle.AutoSize <- true
    reviewTitle.Location <- Point(20, 290)

    let reviewBox = new TextBox()
    reviewBox.Multiline <- true
    reviewBox.ReadOnly <- true
    reviewBox.ScrollBars <- ScrollBars.Vertical
    reviewBox.Size <- Size(480, 200)
    reviewBox.Location <- Point(20, 315)
    reviewBox.Text <- getReviewText mistakes

    let retryButton = new Button()
    retryButton.Text <- "Retry"
    retryButton.Size <- Size(130, 40)
    retryButton.Location <- Point(120, 535)
    retryButton.DialogResult <- DialogResult.Retry

    let closeButton = new Button()
    closeButton.Text <- "Close"
    closeButton.Size <- Size(130, 40)
    closeButton.Location <- Point(270, 535)
    closeButton.DialogResult <- DialogResult.Cancel

    form.AcceptButton <- retryButton
    form.CancelButton <- closeButton

    form.Controls.AddRange
        [| titleLabel :> Control
           scoreLabel :> Control
           percentLabel :> Control
           progressBar :> Control
           feedbackLabel :> Control
           reviewTitle :> Control
           reviewBox :> Control
           retryButton :> Control
           closeButton :> Control |]

    form

/// Shows the results modally. Returns true if the user pressed Retry.
let showResults (totalScore: int) (maximumScore: int) (percentage: float) (mistakes: (string * string * string) list) : bool =
    use form = createResultsForm totalScore maximumScore percentage mistakes
    form.ShowDialog() = DialogResult.Retry
