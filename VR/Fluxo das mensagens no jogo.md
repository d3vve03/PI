## Fluxo das mensagens no jogo

O objetivo fica sempre visível no canto superior esquerdo. As mensagens breves aparecem numa segunda caixa durante 5 segundos; a instrução para entrar no quadro permanece enquanto o jogador olha para ele. As instruções do diálogo, do puzzle e a mensagem de conclusão do puzzle aparecem nos respetivos painéis.

| Momento                                   | Tipo                    | Texto                                                                               |
| ----------------------------------------- | ----------------------- | ----------------------------------------------------------------------------------- |
| No arranque e no lobby                    | Objetivo persistente    | “Encontra Dom Pedro e fala com ele.”                                                |
| Ao interagir com Dom Pedro                | Nome no painel          | Dom Pedro                                                                           |
| Durante a conversa, linha 1               | Diálogo                 | “Bem-vindo ao Museu Soares dos Reis.”                                               |
| Durante a conversa, linha 2               | Diálogo                 | “O museu perdeu quatro placas da sua coleção.”                                      |
| Durante a conversa, linha 3               | Diálogo                 | “Recupera-as ao resolver os desafios de cada sala.”                                 |
| Durante a conversa, linha 4               | Diálogo                 | “Começa pela Sala da Reconstrução.”                                                 |
| Enquanto o diálogo está aberto            | Instrução no painel     | “Prime Grip para continuar.”                                                        |
| Ao apontar para Dom Pedro                 | Instrução de interação  | “Aponta para D. Pedro e prime Grip para interagir.”                                 |
| Depois da conversa                        | Objetivo persistente    | “Recupera a primeira placa na Sala da Reconstrução.”                                |
| Ao entrar na Sala 2                       | Objetivo persistente    | “Resolve o puzzle e coloca as cartas no sítio para recuperar a placa desaparecida.” |
| Perto do puzzle, antes de o concluir      | Instrução de interação  | “Prime B/Y ou Menu para abrir o puzzle.”                                            |
| Com o puzzle aberto                       | Instrução de interação  | “Prime B/Y ou Menu para fechar o puzzle.”                                           |
| Ao completar o puzzle da Sala 2           | Painel de conclusão     | “Quadro restaurado!”                                                                |
| Ao concluir a Sala 2                      | Objetivo persistente    | “Avança para a Rota dos Ecos e recupera a próxima placa.”                           |
| Ao entrar na Rota dos Ecos                | Objetivo persistente    | “Segue as pistas para recuperar a placa da Rota dos Ecos.”                          |
| Ao entrar na Rota dos Ecos                | Instrução temporária    | “Aponta para Camões e prime Grip para ouvir a pista.”                               |
| Quando começa a sequência dos quadros     | Instrução temporária    | “Aponta para os quadros e prime Grip pela ordem indicada.”                          |
| A cada quadro correto                     | Feedback temporário     | “Correto: {número atual} de {total} quadros.”                                       |
| Se selecionar um quadro pela ordem errada | Feedback temporário     | “Essa não é a ordem certa. Tenta novamente desde o início.”                         |
| Ao completar a sequência dos quadros      | Objetivo persistente    | “Sequência concluída. Volta a Camões e prime Grip.”                                 |
| Depois da interação final com Camões      | Objetivo persistente    | “Desafio concluído. Avança para a sala seguinte.”                                   |
| Ao entrar na Sala 4                       | Objetivo persistente    | “Encontra o quadro e recupera a peça escondida.”                                    |
| Ao entrar na Sala 4                       | Pista temporária        | “A peça está escondida no interior de um quadro.”                                   |
| Ao olhar para o quadro de entrada         | Instrução enquanto olha | “Mantém o olhar no quadro para entrar e recuperar a peça escondida.”                |
| Dentro do quadro                          | Objetivo persistente    | “Explora o interior do quadro e recupera a peça escondida.”                         |
| Dentro do quadro                          | Instrução temporária    | “Olha para a peça e prime o gatilho do comando para a recuperar.”                   |
| Ao regressar ao museu com a peça          | Objetivo persistente    | “A peça foi recuperada. Regressa à sala inicial do museu.”                          |
| Ao recolher a quarta placa                | Objetivo persistente    | “Regressa ao lobby e coloca as placas na coleção principal.”                        |
| Quando a coleção fica completa            | Feedback temporário     | “Coleção restaurada. Obrigado pela tua ajuda!”                                      |

O objetivo genérico — “Conclui o desafio desta sala para recuperar a placa perdida.” — só aparece numa sala sem objetivo próprio. Se o jogador tentar usar um portal antes de concluir a sala necessária, aparece “Ainda há uma sala por concluir antes de avançares.”

Controlos VR: **Grip** interage com Dom Pedro, Camões e os quadros; **gatilho** ativa a peça; **B/Y** ou **Menu** abre e fecha o puzzle. Mantém o olhar no quadro para entrar.
