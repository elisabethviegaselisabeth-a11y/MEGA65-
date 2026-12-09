namespace MEGA65;

public class GamePage : ContentPage
{
    readonly Entry[] names = new Entry[4];
    readonly Label questionLabel = new() { FontSize = 22, FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center };
    readonly Label turnLabel = new() { FontSize = 16, HorizontalTextAlignment = TextAlignment.Center };
    readonly Label scoreLabel = new() { FontSize = 16, HorizontalTextAlignment = TextAlignment.Center };
    readonly Editor answerBox = new() { Placeholder = "Escreve a tua resposta aqui...", AutoSize = EditorAutoSizeOption.TextChanges, HeightRequest = 110 };
    readonly Button nextButton = new() { Text = "Próxima pergunta", IsEnabled = false };
    readonly List<string> players = new();
    readonly int[] scores = new int[4];
    readonly string[] questions =
    {
        "O que mais valorizas numa relação de confiança?",
        "Que atitude te faz sentir respeitado(a)?",
        "Qual é um sentimento que tens dificuldade em expressar?",
        "O que significa, para ti, ter intimidade emocional?",
        "Como explicarias a alguém os teus limites pessoais?",
        "Porque é importante pedir consentimento antes de qualquer contacto físico?",
        "O que farias se alguém insistisse depois de ouvires um «não»?",
        "Que qualidade procuras numa pessoa de quem gostas?",
        "Como demonstras que confias em alguém?",
        "Porque é importante conversar honestamente sobre saúde sexual e prevenção?",
        "O que te ajuda a sentir segurança numa relação?",
        "Como reagirias se um(a) parceiro(a) não estivesse confortável com uma situação?"
    };
    int currentPlayer, questionIndex;
    readonly Random random = new();

    public GamePage()
    {
        Title = "MEGA65";
        BackgroundColor = Color.FromArgb("#10101A");

        var title = new Label { Text = "MEGA65", FontSize = 34, FontAttributes = FontAttributes.Bold, TextColor = Colors.White, HorizontalTextAlignment = TextAlignment.Center };
        var subtitle = new Label { Text = "Perguntas, confiança e respeito", FontSize = 15, TextColor = Color.FromArgb("#C7B8FF"), HorizontalTextAlignment = TextAlignment.Center };
        var startButton = new Button { Text = "Começar jogo" };
        startButton.Clicked += StartGame;
        nextButton.Clicked += NextQuestion;

        for (int i = 0; i < 4; i++)
            names[i] = new Entry { Placeholder = $"Nome do participante {i + 1}", TextColor = Colors.White, PlaceholderColor = Colors.Gray, BackgroundColor = Color.FromArgb("#242438") };

        answerBox.TextColor = Colors.White;
        answerBox.PlaceholderColor = Colors.Gray;
        answerBox.BackgroundColor = Color.FromArgb("#242438");

        var rules = new Label
        {
            Text = "Jogo para 4 participantes. Responde apenas ao que te sentires confortável em partilhar. Podes passar qualquer pergunta. Não partilhes informações privadas.",
            FontSize = 13, TextColor = Color.FromArgb("#D7D7E2")
        };

        var content = new VerticalStackLayout
        {
            Padding = 20, Spacing = 14,
            Children = { title, subtitle, rules }
        };
        foreach (var entry in names) content.Children.Add(entry);
        content.Children.Add(startButton);
        content.Children.Add(new BoxView { HeightRequest = 1, Color = Color.FromArgb("#55556A"), Margin = new Thickness(0, 8) });
        content.Children.Add(turnLabel);
        content.Children.Add(questionLabel);
        content.Children.Add(answerBox);
        content.Children.Add(nextButton);
        content.Children.Add(scoreLabel);

        Content = new ScrollView { Content = content };
        HideGame();
    }

    void HideGame()
    {
        turnLabel.IsVisible = questionLabel.IsVisible = answerBox.IsVisible = nextButton.IsVisible = scoreLabel.IsVisible = false;
    }

    async void StartGame(object? sender, EventArgs e)
    {
        players.Clear();
        foreach (var entry in names)
        {
            var name = entry.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                await DisplayAlert("Falta um nome", "Preenche os nomes dos quatro participantes.", "OK");
                return;
            }
            players.Add(name);
        }
        Array.Clear(scores);
        currentPlayer = 0;
        questionIndex = random.Next(questions.Length);
        foreach (var entry in names) entry.IsVisible = false;
        turnLabel.IsVisible = questionLabel.IsVisible = answerBox.IsVisible = nextButton.IsVisible = scoreLabel.IsVisible = true;
        ShowQuestion();
    }

    void ShowQuestion()
    {
        turnLabel.Text = $"Vez de {players[currentPlayer]}";
        questionLabel.Text = questions[questionIndex];
        answerBox.Text = "";
        nextButton.Text = "Guardar resposta e continuar";
        scoreLabel.Text = "Pontuação: " + string.Join("  |  ", players.Select((p, i) => $"{p}: {scores[i]}"));
    }

    async void NextQuestion(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(answerBox.Text))
        {
            bool pass = await DisplayAlert("Sem resposta", "Queres passar esta pergunta?", "Sim", "Voltar");
            if (!pass) return;
        }
        else
        {
            scores[currentPlayer]++;
        }

        currentPlayer++;
        if (currentPlayer >= 4)
        {
            currentPlayer = 0;
            questionIndex = (questionIndex + 1) % questions.Length;
        }

        if (scores.Sum() >= 12)
        {
            var result = string.Join("\n", players.Select((p, i) => $"{p}: {scores[i]} resposta(s)"));
            await DisplayAlert("Resultado da ronda", result, "Continuar");
            bool restart = await DisplayAlert("MEGA65", "Queres começar uma nova ronda?", "Sim", "Terminar");
            if (!restart)
            {
                await DisplayAlert("Obrigado por jogar!", "Lembra-te: respeito, confiança e consentimento são essenciais.", "OK");
                foreach (var entry in names) { entry.IsVisible = true; entry.Text = ""; }
                HideGame();
                return;
            }
            Array.Clear(scores);
        }
        ShowQuestion();
    }
}
