# Game Design Document (GDD) – Protocolo Fuga

**Versão do Documento:** v0.1 (Concepção Inicial)  
**Engine / Linguagem:** Unity 2022.3 LTS / C#  

---

## 1. Informações Gerais
* **Nome Provisório:** Protocolo Fuga
* **Gênero:** Ação / Furtividade 2D (Top-Down)
* **Público-Alvo:** Jogadores casuais e estudantes interessados em jogos rápidos de reflexo e estratégia espacial.
* **Plataforma-Alvo:** PC (Windows), com controles via teclado.

## 2. Equipe e Papéis (Projeto Individual)
| Integrante | Papéis e Responsabilidades |
| :--- | :--- |
| Izak Vasconcelos Pinheiro | **Game Designer + Producer:** conceito, mecânicas, core loop, balanceamento, GDD, escopo e versionamento.<br>**Level Designer + Sound Designer:** planejamento e construção das fases, progressão de desafios, trilha e efeitos sonoros.<br>**Programador + QA:** programação em C#, integração na Unity, prefabs, testes e correção de bugs.<br>**Artista 2D + Animador:** concept art, model sheet, sprites próprios, cenários, UI e animações. |

## 3. High Concept
Um agente preso em um laboratório de alta segurança precisa coletar todos os cartões de acesso de cada setor, utilizando seu impulso rápido (*Dash*) para atravessar rotas de drones em patrulha e destrancar a porta de saída antes de perder toda a sua integridade.

## 4. Objetivo do Jogador
Explorar cada setor do laboratório, coletar todos os cartões de acesso espalhados pela sala sem ser interceptado pelos drones de segurança e atravessar a porta de saída destravada até concluir todas as 3 fases.

## 5. Mecânicas
* **Mecânica Principal:** Movimentação livre em 8 direções (WASD / Setas) combinada com um **Dash** (tecla Espaço) com breve tempo de recarga, permitindo atravessar rotas perigosas com rapidez e invulnerabilidade momentânea.
* **Mecânicas Secundárias:**
  * Coleta de cartões de acesso que atualizam o progresso na interface e destravam automaticamente a porta de saída da fase.
  * Sistema de vidas (3 pontos de vida) com breve invulnerabilidade após sofrer dano de um drone.

## 6. Core Loop
1. Observar o padrão de patrulha dos drones no setor.
2. Movimentar-se pelos corredores e usar o *Dash* no momento certo.
3. Coletar todos os cartões de acesso da fase.
4. Destrancar e alcançar a porta de saída para avançar ao próximo setor.

## 7. Condições de Vitória e Derrota
* **Vitória:** Coletar todos os cartões e atravessar a porta de saída nas 3 fases consecutivas.
* **Derrota:** Perder todas as 3 vidas ao colidir com os drones de patrulha, exibindo a tela de Game Over com opção de reiniciar a fase ou voltar ao menu.

## 8. Referências
* **Hotline Miami:** leitura rápida de cenários em visão top-down e ritmo ágil de movimentação.
* **Pac-Man:** dinâmica clássica de coletar itens em corredores desviando de rotas de inimigos.

## 9. Escopo Inicial Fechado
* **Incluído:** 3 fases com progressão de dificuldade, 1 personagem jogável animado, 1 tipo de inimigo com patrulha configurável, coletáveis (cartões), porta de saída interativa, menu principal, HUD, telas de vitória/derrota e áudio completo.
* **Fora de escopo:** sistema de combate/armas, inventário complexo, diálogos, multiplayer ou múltiplos tipos de chefes.

---

## Histórico de Versões
* **v0.1:** Concepção do jogo, definição de escopo, criação do repositório e GDD inicial.
* **v.02:** Direcao visual, sprites proprios, model sheet, concept art e mapas das fases.
* **v0.3:** Protótipo jogável com movimentação, dash, patrulha de drone, coleta de cartões, colisões em Tilemap e prefabs.
* **v0.4:** Animações 2D (agente e drone), HUD completo (vidas, cartões, Game Over e Vitória), efeitos sonoros e Menu Principal.
* **v0.5:** Beta / Feature Lock
* **v1.0:** Implementação das Fases 2 e 3, progressão completa de cenas, ajuste de patrulha com colisão nas paredes e geração da build executável para Windows.
