namespace MuseumGame
{
    /// <summary>Localized player-facing dialogue, objectives, and HUD messages.</summary>
    public static class MuseumHudMessages
    {
        private static bool English => MuseumLanguagePreference.Current == MuseumLanguage.English;
        private static string Text(string portuguese, string english) => English ? english : portuguese;

        public static string IntroObjective => Text("Encontra D. Pedro e fala com ele.", "Find D. Pedro and speak to him.");
        public static string DomPedro => "D. Pedro";
        public static string[] DomPedroIntroduction => English
            ? new[]
            {
                "Welcome to the Soares dos Reis National Museum.",
                "The museum has lost four plaques from its collection.",
                "Recover them by completing the challenges in each room.",
                "Start in the Reconstruction Room."
            }
            : new[]
            {
                "Bem-vindo ao Museu Soares dos Reis.",
                "O museu perdeu quatro placas da sua coleção.",
                "Recupera-as ao resolver os desafios de cada sala.",
                "Começa pela Sala da Reconstrução."
            };

        public static string[] DomPedroThanksDialogue => English
            ? new[]
            {
                "Thank you for recovering the lost plaques.",
                "Thanks to your help, the Soares dos Reis National Museum collection is complete."
            }
            : new[]
            {
                "Obrigado por recuperares as placas perdidas.",
                "Graças à tua ajuda, a coleção do Museu Soares dos Reis está completa."
            };

        public static string AfterIntroObjective => Text("Recupera a primeira placa na Sala da Reconstrução.", "Recover the first plaque in the Reconstruction Room.");
        public static string Room2Objective => Text("Resolve o puzzle e coloca as cartas no sítio para recuperar a placa desaparecida.", "Solve the puzzle and place the cards in their slots to recover the missing plaque.");
        public static string Room2CardsHint => Text("Aponta para uma carta e mantém Grip premido para a pegar. Larga-a no espaço correspondente.", "Point at a card and hold Grip to pick it up. Drop it in the matching slot.");
        public static string PaintingPuzzleEnterPrompt => Text("Prime B/Y ou Menu para abrir o puzzle.", "Press B/Y or Menu to open the puzzle.");
        public static string PaintingPuzzleExitPrompt => Text("Prime B/Y ou Menu para fechar o puzzle.", "Press B/Y or Menu to close the puzzle.");
        public static string PaintingPuzzleDragHint => Text("Mantém o gatilho premido para arrastar as peças.", "Hold the trigger to drag the pieces.");
        public static string PaintingRestored => Text("Quadro restaurado!", "Painting restored!");

        public static string Room2CompletedObjective => Text("Avança para a Rota dos Ecos e recupera a próxima placa.", "Continue to the Route of Echoes and recover the next plaque.");
        public static string EchoesObjective => Text("Segue as pistas para recuperar a placa da Rota dos Ecos.", "Follow the clues to recover the Route of Echoes plaque.");
        public static string StatueEntrance => Text("Aponta para Camões e prime Grip para ouvir a pista.", "Point at Camões and press Grip to hear the clue.");
        public static string MinigameStart => Text("Aponta para os quadros e prime Grip pela ordem indicada.", "Point at the paintings and press Grip in the indicated order.");
        public static string CorrectPaintingFormat => Text("Correto: {0} de {1} quadros.", "Correct: {0} of {1} paintings.");
        public static string WrongOrder => Text("Essa não é a ordem certa. Tenta novamente desde o início.", "That is not the right order. Try again from the beginning.");
        public static string EchoesSequenceCompleteObjective => Text("Sequência concluída. Volta a Camões e prime Grip.", "Sequence complete. Return to Camões and press Grip.");
        public static string EchoesCompleteObjective => Text("Desafio concluído. Avança para a sala seguinte.", "Challenge complete. Continue to the next room.");

        public static string Room4MuseumObjective => Text("Encontra o quadro e recupera a peça escondida.", "Find the painting and recover the hidden piece.");
        public static string Room4MuseumEntryStatus => Text("A peça está escondida no interior do quadro.", "The piece is hidden inside the painting.");
        public static string Room4EntryPrompt => Text("Mantém o olhar no quadro para entrar e recuperar a peça escondida.", "Keep looking at the painting to enter and recover the hidden piece.");
        public static string Room4Objective => Text("Explora o interior do quadro e recupera a peça escondida.", "Explore the inside of the painting and recover the hidden piece.");
        public static string Room4EntryStatus => Text("Olha para a peça e prime o gatilho do comando para a recuperar.", "Look at the piece and press the controller trigger to recover it.");
        public static string Room4CompleteObjective => Text("A peça foi recuperada. Avança para a última sala.", "Piece recovered. Continue to the final room.");

        public static string Desterrado => Text("O Desterrado", "The Exile");
        public static string[] DesterradoRewardDialogue => English
            ? new[]
            {
                "Thank you for helping find the missing pieces.",
                "As a reward, here is the last plaque!"
            }
            : new[]
            {
                "Obrigada por ajudares a encontrar as peças perdidas.",
                "Como recompensa, aqui tens a última peça!"
            };
        public static string LastRoomObjective => Text("Interage com o Desterrado usando Grip para receber a última peça.", "Press Grip to speak to the Exile and receive the last plaque.");

        public static string FinalObjective => Text("Fala com D. Pedro para receber o agradecimento final.", "Speak to D. Pedro to hear his final thanks.");
        public static string CollectionComplete => Text("As quatro peças foram recuperadas. Fala com D. Pedro.", "All four pieces have been recovered. Speak to D. Pedro.");
        public static string Finished => Text("Coleção restaurada. Obrigado pela tua ajuda!", "Collection restored. Thank you for your help!");

        public static string GenericRoomObjective => Text("Conclui o desafio desta sala para recuperar a placa perdida.", "Complete this room's challenge to recover the missing plaque.");
        public static string LockedPortalGeneric => Text("Ainda há uma sala por concluir antes de avançares.", "There is still a room to complete before you can continue.");
        public static string DialogueContinue => Text("Prime Grip para continuar.", "Press Grip to continue.");
        public static string DialogueInteract => Text("Aponta para D. Pedro e prime Grip para interagir.", "Point at D. Pedro and press Grip to interact.");
    }
}
