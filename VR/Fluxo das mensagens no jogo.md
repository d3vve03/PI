## Fluxo das mensagens no jogo

| Momento                                          | Onde aparece            | Texto                                                                               |
| ------------------------------------------------ | ----------------------- | ----------------------------------------------------------------------------------- |
| Arranque                                         | Objetivo inicial do HUD | “Ajuda a recuperar as quatro placas desaparecidas do museu.”                        |
| No lobby                                         | Objetivo do HUD         | “Encontra Dom Pedro no lobby.”                                                      |
| Enquanto a passagem está bloqueada               | Estado do HUD           | “A passagem está bloqueada. Fala primeiro com Dom Pedro.”                           |
| Ao iniciar a conversa                            | Nome no painel          | Dom Pedro                                                                           |
| Durante a conversa, linha 1                      | Painel de diálogo       | “Bem-vindo ao Museu Soares dos Reis.”                                               |
| Durante a conversa, linha 2                      | Painel de diálogo       | “O museu perdeu quatro placas da sua coleção.”                                      |
| Durante a conversa, linha 3                      | Painel de diálogo       | “Recupera-as ao resolver os desafios de cada sala.”                                 |
| Durante a conversa, linha 4                      | Painel de diálogo       | “Começa pela Sala da Reconstrução.”                                                 |
| Enquanto o diálogo está aberto                   | Instrução no painel     | “Usa o gatilho do comando para continuar.”                                          |
| Quando a interação com Dom Pedro está disponível | Instrução de interação  | “Aponta o comando e usa o gatilho para interagir.”                                  |
| Depois da conversa                               | Objetivo do HUD         | “Recupera a primeira placa na Sala da Reconstrução.”                                |
| Depois da conversa                               | Estado do HUD           | “A passagem para a Sala da Reconstrução está aberta.”                               |
| Ao entrar na Sala 2                              | Objetivo do HUD         | “Resolve o puzzle e coloca as cartas no sítio para recuperar a placa desaparecida.” |
| Ao aproximar-se do puzzle na Sala 2              | Instrução de interação  | “Aponta para o quadro e usa o gatilho para ver melhor.”                             |
| Ao completar o puzzle da Sala 2                  | Painel de conclusão     | “Painting Restored!”                                                                |
| Ao concluir a Sala 2                             | Objetivo do HUD         | “Avança para a Rota dos Ecos e recupera a próxima placa.”                           |
| Ao concluir a Sala 2                             | Estado do HUD           | “A passagem para a Rota dos Ecos está aberta.”                                      |
| Ao entrar na Rota dos Ecos                       | Objetivo do HUD         | “Segue as pistas de Camões para recuperar a placa da Rota dos Ecos.”                |
| Ao entrar na Rota dos Ecos                       | Estado do HUD           | “Bem-vindo à Rota dos Ecos. Interage com Camões para ouvir a pista.”                |
| Ao interagir com Camões                          | Estado do HUD           | “Ouve a pista com atenção.”                                                         |
| Quando começa a sequência dos quadros            | Estado do HUD           | “Seleciona os quadros pela ordem indicada.”                                         |
| A cada quadro correto                            | Estado do HUD           | “Correto: {número atual} de {total} quadros.”                                       |
| Se selecionar um quadro pela ordem errada        | Estado do HUD           | “Essa não é a ordem certa. Tenta novamente desde o início.”                         |
| Depois de acertar a sequência                    | Estado do HUD           | “Volta à estátua para terminar o desafio.”                                          |
| Depois de interagir novamente com a estátua      | Estado do HUD           | “Desafio concluído. Podes avançar.”                                                 |
| Ao entrar na sala seguinte (Sala 4)              | Objetivo do HUD         | “Encontra o quadro e recupera a peça escondida.”                                    |
| Ao entrar na sala seguinte (Sala 4)              | Estado do HUD           | “A peça está escondida no interior de um quadro.”                                   |
| Ao apontar para o quadro que leva à Sala 4       | Estado do HUD           | “Olha para o quadro para entrar e recuperar a peça escondida.”                      |
| Ao entrar no quadro                              | Objetivo do HUD         | “Explora o interior do quadro e recupera a peça escondida.”                         |
| Dentro do quadro                                 | Estado do HUD           | “Olha para a peça com atenção e tenta agarrá-la.”                                   |
| Ao resolver o puzzle e regressar ao museu        | Objetivo do HUD         | “A peça foi recuperada. Regressa à sala do museu.”                                  |
| Ao regressar ao museu                            | Estado do HUD           | “Peça recuperada! Regressa ao museu.”                                               |
| Ao recolher a quarta placa                       | Objetivo do HUD         | “Regressa ao lobby e coloca as placas na coleção principal.”                        |
| Quando o jogo termina                            | Estado do HUD           | “Coleção restaurada. Obrigado pela tua ajuda!”                                      |

A mensagem genérica de objetivo — “Conclui o desafio desta sala para recuperar a placa perdida.” — só aparece numa sala que não tenha um objetivo próprio configurado. A mensagem de portal bloqueado — “Ainda há uma sala por concluir antes de avançares.” — aparece quando se tenta usar um portal cuja sala necessária ainda não foi concluída.

Nota: o objetivo inicial do arranque é substituído pelo objetivo do lobby quando o jogo inicia a introdução.
