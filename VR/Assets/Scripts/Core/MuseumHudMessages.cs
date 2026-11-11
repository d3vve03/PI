namespace MuseumGame
{
    /// <summary>Single source for player-facing dialogue, objectives, and HUD messages.</summary>
    public static class MuseumHudMessages
    {
        // 1. Game start and arrival at the lobby.
        public const string IntroObjective = "Encontra D. Pedro e fala com ele.";

        // 2. D. Pedro's introduction, shown line by line.
        public const string DomPedro = "D. Pedro";
        public static readonly string[] DomPedroIntroduction =
        {
            "Bem-vindo ao Museu Soares dos Reis.",
            "O museu perdeu quatro placas da sua coleção.",
            "Recupera-as ao resolver os desafios de cada sala.",
            "Começa pela Sala da Reconstrução."
        };
        public static readonly string[] DomPedroThanksDialogue =
        {
            "Obrigado por recuperares as placas perdidas.",
            "Graças à tua ajuda, a coleção do Museu Soares dos Reis está completa."
        };

        // 3. After the introduction and while entering the Reconstruction Room.
        public const string AfterIntroObjective = "Recupera a primeira placa na Sala da Reconstrução.";
        public const string Room2Objective = "Resolve o puzzle e coloca as cartas no sítio para recuperar a placa desaparecida.";
        public const string Room2CardsHint = "Aponta para uma carta e mantém Grip premido para a pegar. Larga-a no espaço correspondente.";
        public const string PaintingPuzzleEnterPrompt = "Prime B/Y ou Menu para abrir o puzzle.";
        public const string PaintingPuzzleExitPrompt = "Prime B/Y ou Menu para fechar o puzzle.";
        public const string PaintingPuzzleDragHint = "Mantém o gatilho premido para arrastar as peças.";
        public const string PaintingRestored = "Quadro restaurado!";

        // 4. Completion of the Reconstruction Room and opening the Route of Echoes.
        public const string Room2CompletedObjective = "Avança para a Rota dos Ecos e recupera a próxima placa.";

        // 5. Entering the Route of Echoes and solving its statue and painting challenge.
        public const string EchoesObjective = "Segue as pistas para recuperar a placa da Rota dos Ecos.";
        public const string StatueEntrance = "Aponta para Camões e prime Grip para ouvir a pista.";
        public const string MinigameStart = "Aponta para os quadros e prime Grip pela ordem indicada.";
        public const string CorrectPaintingFormat = "Correto: {0} de {1} quadros.";
        public const string WrongOrder = "Essa não é a ordem certa. Tenta novamente desde o início.";
        public const string EchoesSequenceCompleteObjective = "Sequência concluída. Volta a Camões e prime Grip.";
        public const string EchoesCompleteObjective = "Desafio concluído. Avança para a sala seguinte.";

        // 6. Entering the next room, solving its puzzle, and restoring the painting.
        public const string Room4MuseumObjective = "Encontra o quadro e recupera a peça escondida.";
        public const string Room4MuseumEntryStatus = "A peça está escondida no interior do quadro.";
        public const string Room4EntryPrompt = "Mantém o olhar no quadro para entrar e recuperar a peça escondida.";
        public const string Room4Objective = "Explora o interior do quadro e recupera a peça escondida.";
        public const string Room4EntryStatus = "Olha para a peça e prime o gatilho do comando para a recuperar.";
        public const string Room4CompleteObjective = "A peça foi recuperada. Avança para a última sala.";

        // 7. Final room: receive the last plaque from the Desterrado statue.
        public const string Desterrado = "O Desterrado";
        public static readonly string[] DesterradoRewardDialogue =
        {
            "Obrigada por ajudares a encontrar as peças perdidas.",
            "Como recompensa, aqui tens a última peça!"
        };
        public const string LastRoomObjective = "Interage com o Desterrado usando Grip para receber a última peça.";

        // 8. Final return to the lobby after all challenges.
        public const string FinalObjective = "Fala com D. Pedro para receber o agradecimento final.";
        public const string CollectionComplete = "As quatro peças foram recuperadas. Fala com D. Pedro.";
        public const string Finished = "Coleção restaurada. Obrigado pela tua ajuda!";

        // General fallback and interaction prompts.
        public const string GenericRoomObjective = "Conclui o desafio desta sala para recuperar a placa perdida.";
        public const string LockedPortalGeneric = "Ainda há uma sala por concluir antes de avançares.";
        public const string DialogueContinue = "Prime Grip para continuar.";
        public const string DialogueInteract = "Aponta para D. Pedro e prime Grip para interagir.";
    }
}
