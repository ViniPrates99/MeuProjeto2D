# 🦊 Foxy e as Cerejas Perdidas

Jogo de plataforma 2D desenvolvido na **Unity 6** com **C#** para a disciplina de **Game Development**.

> *Uma tempestade espalhou as cerejas mágicas que mantêm as Ilhas Ensolaradas vivas. Foxy, uma pequena raposa, parte ao amanhecer e precisa recuperá-las antes do anoitecer, enfrentando gambás e águias pelo caminho até o topo da torre.*

![Menu inicial](Docs/Screenshots/menu.png)

---

## 🎮 Controles

| Ação | Tecla |
|---|---|
| Andar | **A / D** ou **← / →** |
| Correr | **Shift esquerdo** (segurar) |
| Pular | **Espaço** |
| Subir / descer escada | **W / S** ou **↑ / ↓** |
| Pular para fora da escada | **Espaço** |

---

## ▶️ Como executar

### Jogo exportado (Windows)
1. Baixe `FoxyCerejasPerdidas.zip` na [página de Releases](https://github.com/ViniPrates99/MeuProjeto2D/releases/latest).
2. Extraia todo o conteúdo para uma pasta.
3. Execute o arquivo **`FoxyCerejasPerdidas.exe`**.

> Mantenha o `.exe` na mesma pasta dos demais arquivos extraídos (`_Data`, `UnityPlayer.dll` etc.), senão o jogo não abre.

### Abrindo o projeto na Unity
1. Clone o repositório: `git clone https://github.com/ViniPrates99/MeuProjeto2D.git`
2. Abra o **Unity Hub** → *Add project from disk* → selecione a pasta clonada.
3. Use a versão **Unity 6 (6000.6.10f1)** ou compatível.
4. Abra a cena `Assets/Scenes/Menu.unity` e aperte **Play**.

> O projeto usa **Git LFS** para imagens e sons. Instale o Git LFS antes de clonar.

---

## ⚙️ Mecânicas

**Movimento**
- Andar, correr, pular e escalar, com animações para cada ação (idle, run, jump, fall, climb, hurt).
- Física com `Rigidbody2D`: leitura de input no `Update` e movimento no `FixedUpdate`.
- Detecção de chão por `Physics2D.OverlapCircle` e de escadas por triggers.

**Interatividade e feedback**
- **Cerejas** coletáveis com efeito visual de brilho e som.
- **HUD** com cerejas, pontuação e vidas, atualizada por eventos (padrão Observer).
- **Dano** com knockback, animação de dor, piscar e invencibilidade temporária.
- **3 vidas**; ao perdê-las, tela de **Game Over** com opção de tentar de novo a mesma fase.

**Obstáculos e inimigos**
- **Espinhos** e **buracos** que tiram vida.
- **Gambá**: patrulha no chão. Pular em cima derrota o inimigo (+50 pontos); encostar de lado causa dano.
- **Águia**: patrulha no ar, exigindo timing para pular ou subir escadas.

**Apresentação**
- Fundo com **parallax** em duas camadas (céu e ilhas).
- **Iluminação 2D (URP)** variando o clima entre as fases: dia, entardecer e noite.
- Trilha sonora contínua entre as fases e efeitos sonoros para pulo, coleta, dano e derrota de inimigos.

---

## 🗺️ Fases

| Fase | Tema | O que exige do jogador |
|---|---|---|
| **1 – Tutorial** (dia) | Apresenta as mecânicas | Andar, pular, subir escada, desviar de um espinho e derrotar um gambá |
| **2 – Buracos e corrida** (dia) | Vãos que só se atravessam correndo | Combinar corrida e pulo; usar o pisão como recompensa |
| **3 – Altura** (entardecer) | Verticalidade | Subir escadas no momento certo, desviando das águias |
| **4 – Desafio final** (noite) | Todas as mecânicas combinadas | Pulos precisos, timing e inimigos até o topo da torre |

A progressão segue a ideia de **apresentar → testar → variar → dominar** cada mecânica. As cerejas são posicionadas em arco para indicar visualmente onde e como pular.

### Screenshots

| | |
|---|---|
| ![Fase 1 – Tutorial](Docs/Screenshots/fase1.png) | ![Fase 2 – Buracos e corrida](Docs/Screenshots/fase2.png) |
| ![Fase 3 – Entardecer](Docs/Screenshots/fase3.png) | ![Fase 4 – Noite](Docs/Screenshots/fase4.png) |
| ![Menu](Docs/Screenshots/menu.png) | ![Vitória](Docs/Screenshots/vitoria.png) |
| ![Game Over](Docs/Screenshots/gameover.png) | |

### Mapa das fases

**Fase 1 – Tutorial**
![Mapa da Fase 1](Docs/Screenshots/mapa_fase1.png)

**Fase 2 – Buracos e corrida**
![Mapa da Fase 2](Docs/Screenshots/mapa_fase2.png)

**Fase 3 – Altura**
![Mapa da Fase 3](Docs/Screenshots/mapa_fase3.png)

**Fase 4 – Desafio final**
![Mapa da Fase 4](Docs/Screenshots/mapa_fase4.png)

---

## 🧱 Estrutura do código

Todos os scripts ficam em `Assets/Scripts/`:

| Script | Responsabilidade |
|---|---|
| `PlayerMovement` | Input, movimento, pulo, corrida, escalada e parâmetros do Animator |
| `PlayerHealth` | Dano, knockback, invencibilidade, queda em buracos e respawn |
| `GameManager` | Singleton persistente: pontos, cerejas, vidas e game over |
| `AudioManager` | Singleton persistente: música e efeitos sonoros |
| `HUD` | Exibe os dados do GameManager (escuta o evento `OnStatsChanged`) |
| `Collectible` | Cereja: soma pontos, gera efeito visual e sonoro |
| `Hazard` | Espinhos: causam dano ao jogador |
| `EnemyPatrol` | Patrulha de inimigos, pisão e dano lateral |
| `CameraFollow` | Câmera suave (`SmoothDamp`) com limites por fase |
| `Parallax` | Movimento das camadas de fundo em velocidades diferentes |
| `LevelExit` | Porta de saída: carrega a próxima fase |
| `MenuController` | Botões do menu, vitória e game over |
| `AutoDestroy` | Remove efeitos visuais após a animação |

**Padrões utilizados:** Singleton (`GameManager`, `AudioManager`), Observer (evento da HUD), Prefabs para reaproveitar inimigos, coletáveis e obstáculos, e Tilemap para a construção das fases.

---

## 🎨 Créditos

| Recurso | Autor | Licença |
|---|---|---|
| Sprites, tileset, fundos, personagens e efeitos – *Sunny Land* | [ansimuz (Luis Zuno)](https://ansimuz.itch.io/sunny-land-pixel-game-art) | CC0 |
| Trilha sonora – *Sunny Land Music* | Pascal Belisle | Uso livre com atribuição |
| Efeitos sonoros | Criados pelo autor com [sfxr.me](https://sfxr.me) | Próprios |
| Fonte da interface – *Liberation Sans* (TextMesh Pro) | Red Hat | SIL Open Font License |
| Engine | Unity Technologies – Unity 6 | – |

---

## 👤 Autor

**Vinicius Quadros Prates** – [@ViniPrates99](https://github.com/ViniPrates99)
