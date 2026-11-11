namespace MuseumGame
{
    /// <summary>Single source for player-facing dialogue, objectives, and HUD messages.</summary>
    public static class MuseumHudMessages
    {
        // 1. Game start and arrival at the lobby.
        public const string InitialObjective = "Ajuda a recuperar as quatro placas desaparecidas do museu.";
        public const string IntroObjective = "Encontra Dom Pedro no lobby.";
        public const string LockedPortal = "A passagem está bloqueada. Fala primeiro com Dom Pedro.";

        // 2. Dom Pedro's introduction, shown line by line.
        public const string DomPedro = "Dom Pedro";
        public static readonly string[] DomPedroIntroduction =
        {
            "Bem-vindo ao Museu Soares dos Reis.",
            "O museu perdeu quatro placas da sua coleção.",
            "Recupera-as ao resolver os desafios de cada sala.",
            "Começa pela Sala da Reconstrução."
        };

        // 3. After the introduction and while entering the Reconstruction Room.
        public const string AfterIntroObjective = "Recupera a primeira placa na Sala da Reconstrução.";
        public const string ReadyPortal = "A passagem para a Sala da Reconstrução está aberta.";
        public const string Room2Objective = "Resolve o puzzle e coloca as cartas no sítio para recuperar a placa desaparecida.";
        public const string PaintingPuzzleEnterPrompt = "Prime B/Y ou Menu para abrir o puzzle.";
        public const string PaintingPuzzleExitPrompt = "Prime B/Y ou Menu para voltar.";
        public const string PaintingRestored = "Painting Restored!";

        // 4. Completion of the Reconstruction Room and opening the Route of Echoes.
        public const string Room2CompletedObjective = "Avança para a Rota dos Ecos e recupera a próxima placa.";
        public const string Room3Unlocked = "A passagem para a Rota dos Ecos está aberta.";

        // 5. Entering the Route of Echoes and solving its statue and painting challenge.
        public const string EchoesObjective = "Segue as pistas de Camões para recuperar a placa da Rota dos Ecos.";
        public const string StatueEntrance = "Bem-vindo à Rota dos Ecos. Prime o botão Grip para interagir com Camões e ouvir a pista.";
        public const string StatueMinigame = "Ouve a pista com atenção.";
        public const string MinigameStart = "Aponta para os quadros e prime o botão Grip pela ordem indicada.";
        public const string CorrectPaintingFormat = "Correto: {0} de {1} quadros.";
        public const string WrongOrder = "Essa não é a ordem certa. Tenta novamente desde o início.";
        public const string ReturnToStatue = "Volta a Camões e prime o botão Grip para terminar o desafio.";
        public const string MinigameComplete = "Desafio concluído. Podes avançar.";

        // 6. Entering the next room, solving its puzzle, and restoring the painting.
        public const string Room4MuseumObjective = "Encontra o quadro e recupera a peça escondida.";
        public const string Room4MuseumEntryStatus = "A peça está escondida no interior do quadro.";
        public const string Room4EntryPrompt = "Mantém o olhar no quadro para entrar e recuperar a peça escondida.";
        public const string Room4Objective = "Explora o interior do quadro e recupera a peça escondida.";
        public const string Room4EntryStatus = "Olha para a peça e prime o gatilho do comando para a recuperar.";
        public const string Room4CompleteObjective = "A peça foi recuperada. Regressa à sala do museu.";
        public const string Room4CompleteStatus = "Peça recuperada! Regressa ao museu.";

        // 7. Final return to the lobby after all challenges.
        public const string FinalObjective = "Regressa ao lobby e coloca as placas na coleção principal.";
        public const string Finished = "Coleção restaurada. Obrigado pela tua ajuda!";

        // General fallback and interaction prompts.
        public const string GenericRoomObjective = "Conclui o desafio desta sala para recuperar a placa perdida.";
        public const string LockedPortalGeneric = "Ainda há uma sala por concluir antes de avançares.";
        public const string DialogueContinue = "Prime o botão Grip (agarrar) do comando para continuar.";
        public const string DialogueInteract = "Aponta para a personagem e prime o botão Grip (agarrar) do comando para interagir.";
    }
}
