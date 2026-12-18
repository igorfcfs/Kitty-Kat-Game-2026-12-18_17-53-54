# Kitty Kat e o Novelo Arco-Íris
### Documento de roteiro, lore e design do jogo

> Versão 1.0 · 18/12/2026
> Gênero: plataforma 2D de ação, público de 6 a 10 anos
> Duração-alvo: 10 a 15 minutos (primeira jogada)
> Motor: Unity 6 (URP 2D)

---

## Sumário

1. [Visão geral](#1-visão-geral)
2. [Lore de Catland](#2-lore-de-catland)
3. [Personagens](#3-personagens)
4. [Estrutura do jogo e tempo de cada fase](#4-estrutura-do-jogo-e-tempo-de-cada-fase)
5. [Roteiro completo com diálogos](#5-roteiro-completo-com-diálogos)
6. [Cenários e fases em detalhe](#6-cenários-e-fases-em-detalhe)
7. [Inimigos](#7-inimigos)
8. [Mecânicas](#8-mecânicas)
9. [Animações](#9-animações)
10. [UI/UX infantil](#10-uiux-infantil)
11. [Áudio: música-tema e efeitos sonoros](#11-áudio)
12. [Arte que ainda falta](#12-arte-que-ainda-falta)
13. [Riscos e próximos passos](#13-riscos-e-próximos-passos)

---

## 1. Visão geral

**Premissa em uma frase:** Kat, uma gatinha de laço rosa que luta com patinhas mágicas, precisa recuperar o Novelo Arco-Íris roubado pelo Barão Gravatão, um gato de terno que quer transformar Catland num escritório cinza onde ninguém pode brincar nem tirar soneca.

**Tema:** brincar, descansar e ter carinho também são coisas importantes. O vilão não é "mau por ser mau": ele acha que só trabalho tem valor. No final, Kat não destrói o Barão, ela o lembra de como era brincar.

**Pilares de design**

| Pilar | O que significa na prática |
|---|---|
| Fofo e expressivo | Toda ação de Kat tem reação visual exagerada (corações, estrelinhas, squash & stretch). |
| Fácil de aprender | 4 botões no total: andar, pular, soco, chute. Nada de combos obrigatórios. |
| Nunca punitivo | 3 corações de vida, checkpoints frequentes, vidas infinitas. Errar é "soneca", não "morte". |
| Curto e completo | 5 fases + chefe, cada uma ensina uma ideia nova e termina antes de cansar. |

### Nome do vilão

O nome provisório "Suited Bad Cat" foi trocado. Escolha principal e alternativas:

| Opção | Por que funciona |
|---|---|
| **Barão Gravatão** (escolhido) | Fácil de falar para criança, engraçado, a gravata é a marca visual dele. Em inglês: *Baron Von Necktie*. |
| Duque Bigodúcio | Bom para um vilão mais "elegante". Menos ligado ao terno. |
| Sr. Gatêncio Cinzento | Combina com o tema "mundo cinza", mas é longo. |

O resto deste documento usa **Barão Gravatão**.

---

## 2. Lore de Catland

### O mundo

Catland é uma ilha flutuante em forma de pata, cercada por nuvens de algodão-doce. As cores de Catland vêm do **Novelo Arco-Íris**, um novelo mágico guardado no topo da **Árvore do Ronrom**, no centro da ilha. Cada vez que um gato ronrona feliz, um fiozinho de cor volta para o novelo, e o novelo devolve cor para o mundo. Ronronar e cor são a mesma energia: os gatos chamam isso de **Ronrom**.

### As cinco regiões

| Região | Descrição | Cor dominante |
|---|---|---|
| Campos do Ronrom | Prados com flores gigantes e arranhadores-árvore. Onde Kat mora. | Verde-menta e rosa |
| Bosque dos Novelos | Floresta onde as árvores dão novelos em vez de frutas. | Lilás e laranja |
| Nuvens de Algodão-Doce | Céu cheio de plataformas de nuvem e marshmallow. | Azul-bebê e rosa |
| Telhados de Nanquim | Vila de telhados à noite, território dos gatos ninja. | Azul-noite e amarelo-lua |
| Torre Gravatão S.A. | Arranha-céu cinza construído sobre a Árvore do Ronrom. | Cinza, com pontos de vermelho-gravata |

### O que aconteceu antes do jogo

O Barão Gravatão já foi um gatinho chamado **Tito**, que adorava brincar. Ao crescer, ouviu tantas vezes que "brincar é perda de tempo" que vestiu um terno e nunca mais tirou. Ele fundou a **Gravatão S.A.**, uma empresa que quer deixar Catland "produtiva". Para isso precisa acabar com as sonecas e as brincadeiras, e a fonte delas é o Novelo Arco-Íris.

Numa noite de lua cheia, ele contratou o **Clã Nanquim**, gatos pretos ninjas que se movem pelas sombras, para roubar o Novelo. Sem o Novelo, Catland começa a ficar cinza de fora para dentro: primeiro as bordas da ilha, depois o centro. Quando o último fio de cor sumir, ninguém mais vai conseguir ronronar.

### Regra mágica do jogo (justifica as mecânicas)

- **Estrelas** são pedacinhos de Ronrom espalhados. Coletar estrelas devolve cor ao cenário ao redor (efeito visual).
- **Corações** são carinho guardado: recuperam vida.
- **Laços Dourados** são os laços perdidos dos gatinhos de Catland (3 por fase, opcionais).
- O laço rosa de Kat foi feito com um fio do Novelo Arco-Íris. Por isso as patinhas dela brilham rosa quando ela soca ou chuta: é Ronrom puro.

### Sobre os gatos pretos

Para não reforçar a ideia de "gato preto = azar/mal", o Clã Nanquim é apresentado como **mercenários confusos**, não como maus por natureza. Uma ninja jovem, **Sombrinha**, muda de lado no meio do jogo, e no final o clã inteiro ajuda a reconstruir Catland.

---

## 3. Personagens

### 3.1 Kat (protagonista)

- **Espécie:** gatinha branca com manchas creme-alaranjadas, olhos lilás grandes, laço rosa-choque na cabeça.
- **Personalidade:** doce, corajosa, um pouco impulsiva. Fala pouco e com exclamação. Faz carinho antes de bater, se puder.
- **Frase de efeito:** "Patinha mágica, ativar!"
- **Habilidades:** pular, pular em cima de inimigos, soco (Seis Golpes), chute voador.
- **Arte existente:** ver seção 9.1.

### 3.2 Barão Gravatão (vilão)

- **Espécie:** gato cinza-chumbo, grande e rechonchudo, bigode enrolado, monóculo, terno preto risca-de-giz, **gravata vermelha enorme** que se mexe sozinha (é a "arma" dele).
- **Personalidade:** formal, dramático, fala como chefe de escritório ("Isso é inaceitável!", "Reunião encerrada!"). Engraçado, nunca assustador demais.
- **Arco:** no final, quando o Novelo é recuperado, um fiozinho de cor bate nele, ele espirra, a gravata afrouxa e ele ronrona pela primeira vez em anos. Vira o Tito de novo.

### 3.3 Vovó Bigodinha (mentora)

- Gata idosa de pelo cinza-claro, óculos redondos, xale de crochê. Guardiã da Árvore do Ronrom.
- Explica a história, dá dicas no tutorial, aparece nos checkpoints em forma de "foto" mágica.

### 3.4 Sombrinha (aliada que muda de lado)

- Gatinha preta ninja, a mais nova do Clã Nanquim. Faixa amarela na testa, olhos amarelos enormes, cachecol curto.
- Entrou no clã porque queria ser respeitada. Gosta secretamente de sonecas.
- Aparece como inimiga na fase 4, muda de lado depois de ser salva por Kat e ajuda na fase 5.

### 3.5 Mestra Nanquim (chefe intermediária)

- Líder do Clã Nanquim. Gata preta alta, máscara de pano, duas faixas cinza. Calma e séria.
- Luta com Kat no fim dos Telhados. Quando perde, revela que o Barão prometeu "casa quentinha" para o clã e nunca pagou. Sai de cena dizendo que o clã vai pensar.

### 3.6 Figurantes

- **Gatinhos de Catland:** NPCs coloridos que viram cinza (estátuas) e voltam a ter cor quando Kat passa pela bandeira de checkpoint perto deles.
- **Pipoca:** filhote laranja que perdeu o laço na fase 1 (motiva a coleta de Laços Dourados).

---

## 4. Estrutura do jogo e tempo de cada fase

Tempos estimados para uma criança jogando pela primeira vez sem pular cenas. São metas de design, não medições: precisam ser conferidos em teste com jogadores reais (ver seção 13).

| # | Nome | Ensina | Tempo-alvo |
|---|---|---|---|
| 0 | Prólogo (cena) | História | 1:00 |
| 1 | Campos do Ronrom | Andar, pular, pisar em inimigos, coletar | 2:00 |
| 2 | Bosque dos Novelos | Soco, chute, quebrar novelos-bloco | 2:00 |
| 3 | Nuvens de Algodão-Doce | Plataformas voadoras, que caem e que quicam | 2:30 |
| 4 | Telhados de Nanquim + chefe Mestra Nanquim | Ninjas, tempo de reação | 3:00 |
| 5 | Torre Gravatão S.A. | Tudo junto, esteiras e elevadores | 2:00 |
| 6 | Chefe final: Barão Gravatão | Padrão de ataques em 3 fases | 2:00 |
| 7 | Epílogo (cena) + créditos | Fechamento | 1:00 |
| | **Total** | | **≈ 15:30 com cenas; ≈ 13:30 jogando** |

Se o teste mostrar que passou de 15 minutos, a primeira coisa a cortar é a segunda metade da fase 3 (ver 6.3).

### Fluxo de telas

```
Tela-título → Prólogo → Mapa de Catland → Fase 1 → Mapa → Fase 2 → ... → Chefe final → Epílogo → Créditos → Mapa (com fases liberadas para rejogar)
```

---

## 5. Roteiro completo com diálogos

Convenções:
- **[CENA]** = descrição do que aparece na tela.
- Balões com no máximo **12 palavras** para crianças que estão aprendendo a ler. Cada fala avança com o botão de pulo.
- Personagens não têm voz gravada; cada um tem um som de "fala" (ver seção 11).
- Entre parênteses, a expressão do retrato no balão.

### 5.0 Prólogo: "A noite em que a cor sumiu"

**[CENA 1]** Céu estrelado. A câmera desce pela ilha de Catland até a Árvore do Ronrom, onde o Novelo Arco-Íris gira e brilha.

> **Narradora (Vovó Bigodinha):** Em Catland, toda cor nasce de um ronrom feliz.
> **Narradora:** E todo ronrom mora no Novelo Arco-Íris.

**[CENA 2]** Sombras pretas pulam de galho em galho. Olhos amarelos piscam. Um puxão: o Novelo some.

> **Narradora:** Mas numa noite de lua cheia...

**[CENA 3]** No alto de uma torre cinza, o Barão Gravatão segura o Novelo dentro de uma caixa de vidro com etiqueta "ARQUIVO MORTO".

> **Barão Gravatão (sorrindo):** Excelente trabalho. Chega de sonecas improdutivas!
> **Barão Gravatão (dramático):** A partir de hoje, Catland é um escritório!

**[CENA 4]** Manhã. A casinha de Kat. Kat acorda espreguiçando, mas a janela mostra o horizonte ficando cinza.

> **Kat (assustada):** Miau?! Cadê a cor do céu?

**[CENA 5]** Vovó Bigodinha entra correndo (o mais rápido que uma vovó gata consegue).

> **Vovó Bigodinha (preocupada):** Kat! Roubaram o Novelo Arco-Íris!
> **Vovó Bigodinha:** Sem ele, ninguém mais vai conseguir ronronar.
> **Kat (determinada):** Então eu vou buscar de volta!
> **Vovó Bigodinha (sorrindo):** Seu laço tem um fio do Novelo. Ele vai te proteger.
> **Kat (pose de luta):** Patinha mágica, ativar!

**[CENA 6]** Logo do jogo aparece com corações explodindo. Transição para o mapa.

---

### 5.1 Fase 1: Campos do Ronrom

**Início da fase** (balão da Vovó no canto da tela, sem pausar o jogo):

> **Vovó Bigodinha:** Use ◀ ▶ para andar, minha querida.

**Primeiro buraco:**

> **Vovó Bigodinha:** Aperte PULAR! Segure para pular mais alto.

**Primeiro Grudinho (slime):**

> **Vovó Bigodinha:** Pule em cima dele! Grudinhos odeiam cócegas na cabeça.

**Quando Kat pisa no primeiro inimigo** (balão curto da Kat):

> **Kat (feliz):** Boing!

**Encontra Pipoca chorando perto de uma flor gigante:**

> **Pipoca (chorando):** Meu laço sumiu! Tá tudo ficando cinza!
> **Kat (carinhosa):** Calma, Pipoca. Eu acho seu laço!
> **Pipoca (esperançoso):** Vi uns laços dourados voando pra floresta...
> **Dica na tela:** Cada fase tem 3 Laços Dourados escondidos.

**Checkpoint (bandeira-arranhador):** a estátua cinza de um gatinho volta a ter cor.

> **Gatinho do checkpoint (feliz):** Prrr... Obrigado, Kat!

**Fim da fase**, Kat chega à entrada do bosque. Uma sombra passa rápido.

> **Kat (desconfiada):** Quem tá aí?
> **Voz misteriosa (fora da tela):** ...Nada. Só o vento. Vush.

---

### 5.2 Fase 2: Bosque dos Novelos

**Início:**

> **Vovó Bigodinha:** Novelos-bloco fecham o caminho. Use o SOCO!
> **Kat (pose):** Seis golpes de patinha!

**Primeiro Ratobô (rato de corda com armadura):**

> **Vovó Bigodinha:** Esse tem capacete! Pisar não basta. Chute ele!

**Meio da fase**, árvore-casa com um gatinho lenhador ficando cinza:

> **Gato lenhador (cansado):** Um gato de terno passou aqui...
> **Gato lenhador:** Disse que agora árvore de novelo só dá papel.
> **Kat (brava):** Papel?! Que sem graça!

**Fim da fase.** Kat encontra uma placa nova, cinza, presa num tronco.

> **Placa:** "AVISO: brincadeiras proibidas. Ass.: Gerência Gravatão S.A."
> **Kat (franzindo):** Gerência? Hmpf. Vou ter uma reunião com esse Gravatão.

---

### 5.3 Fase 3: Nuvens de Algodão-Doce

**Introdução (cena curta, 10 s):** um pé de feijão de lã sobe até as nuvens. Kat escala.

> **Vovó Bigodinha:** As nuvens daqui de cima são macias, mas cuidado!
> **Vovó Bigodinha:** As cinzentas desmancham. As rosadas fazem *boing*.

**Primeira plataforma que cai:**

> **Kat (surpresa):** Ei, volta aqui, nuvem!

**Encontro com o Barão (holograma num balão dirigível da Gravatão S.A.):**

> **Barão Gravatão (irritado):** Senhorita Kat. Você não tem hora marcada.
> **Kat (desafiadora):** Devolve o Novelo, Barão!
> **Barão Gravatão (ajeitando a gravata):** Impossível. Está arquivado.
> **Barão Gravatão:** Clã Nanquim! Cuidem da visitante.
> **Kat (pensativa):** Clã... Nanquim?

---

### 5.4 Fase 4: Telhados de Nanquim

**Início (noite, lua grande):**

> **Vovó Bigodinha (sussurrando):** Ninjas Nanquim são rápidos. Observe antes de pular.
> **Vovó Bigodinha:** Quando o olho amarelo piscar, eles vão atacar!

**Primeiro Ninja Shuriken:**

> **Ninja (sério):** Ninguém passa pelos telhados. Ordens do chefe.
> **Kat (fofa):** Nem se eu pedir por favorzinho?
> **Ninja (confuso):** ...Não. Hã. Não!

**Meio da fase: Sombrinha presa.** Uma telha solta deixou Sombrinha pendurada na beira de um telhado, pelo cachecol. Kat precisa chegar até ela (trecho de plataforma). Ao chegar:

> **Sombrinha (assustada):** Não me ajuda! Eu sou sua inimiga!
> **Kat (estendendo a pata):** Você tá pendurada. Inimiga depois, tá?
> **[Kat puxa Sombrinha para cima]**
> **Sombrinha (envergonhada):** ...Obrigada.
> **Sombrinha:** O Barão prometeu uma casa quentinha pro clã.
> **Sombrinha (triste):** Mas até agora só deu formulário.
> **Kat (sorrindo):** Lá em casa tem almofada sobrando.
> **Sombrinha (olhos brilhando):** ...Almofada? De verdade?
> **Sombrinha (decidida):** A Mestra Nanquim tá no telhado mais alto. Vai lá!

**Chefe: Mestra Nanquim (telhado do sino)**

Antes da luta:

> **Mestra Nanquim (calma):** Você chegou longe, gatinha de laço.
> **Kat:** Por que você ajuda o Barão?
> **Mestra Nanquim:** Um ninja cumpre o contrato. Prepare-se.

Durante a luta (balões curtos, sem pausar):

> **Mestra Nanquim (ao sumir):** Você me vê... e agora não vê!
> **Kat (ao acertar):** Achei você!

Depois da luta:

> **Mestra Nanquim (ajoelhada, ofegante):** Sua pata é leve, mas seu coração é forte.
> **Sombrinha (entrando):** Mestra, o Barão nunca vai pagar a gente!
> **Mestra Nanquim (pensativa):** ...Então o contrato está cancelado.
> **Mestra Nanquim:** A torre do Barão fica onde era a Árvore do Ronrom.
> **Mestra Nanquim:** Vá. O clã vai pensar no que fazer.

---

### 5.5 Fase 5: Torre Gravatão S.A.

**Entrada (recepção cinza, uma recepcionista-robô):**

> **Recepção-Robô:** Bem-vinda à Gravatão S.A. Seu crachá, por favor.
> **Kat (mostrando a pata):** Meu crachá é essa patinha aqui.
> **Recepção-Robô:** Crachá... inválido. Segurança!

**Meio da fase (elevador):** Sombrinha aparece descendo por uma corda.

> **Sombrinha (piscando):** Desliguei as câmeras. De nada!
> **Sombrinha:** O Barão tá no último andar. Sala da Presidência.
> **Kat (feliz):** Valeu, Sombrinha!
> **Sombrinha:** Eu seguro os guardas. Vai!

**Porta da Presidência:** placa "NÃO PERTURBE: REUNIÃO ETERNA".

> **Kat (respirando fundo):** Patinha mágica... ativar!

---

### 5.6 Chefe final: Barão Gravatão

**Abertura:** escritório gigante, janelões mostrando Catland quase toda cinza. O Novelo Arco-Íris está na caixa de vidro atrás da mesa.

> **Barão Gravatão (de costas, na cadeira giratória):** Você está atrasada para a reunião.
> **[Ele gira a cadeira]**
> **Barão Gravatão:** Pauta de hoje: o fim das sonecas.
> **Kat:** O Novelo não é seu! Ele é de todo mundo!
> **Barão Gravatão (bravo):** Brincar não paga as contas, mocinha!
> **Kat:** Mas faz a gente feliz!
> **Barão Gravatão (gravata se mexendo sozinha):** Reunião... INICIADA!

**Entre fase 1 e 2 da luta** (gravata se rasga um pouco):

> **Barão Gravatão (ajeitando o monóculo):** Isso é... altamente irregular!

**Entre fase 2 e 3 da luta** (ele chama pombos-carimbo):

> **Barão Gravatão (desesperado):** Departamento de Carimbos, AGORA!

**Derrota do Barão:** o vidro trinca, o Novelo escapa, um fio de cor encosta no nariz dele.

> **Barão Gravatão (nariz coçando):** Que... que cócega é essa...
> **Barão Gravatão:** Atchim!
> **[A gravata afrouxa e cai. Ele olha para as próprias patas.]**
> **Barão Gravatão (baixinho):** ...Prrr. Prrrrr.
> **Barão Gravatão (emocionado):** Eu... ronronei. Faz tanto tempo.
> **Kat (sentando do lado dele):** Quer brincar com a gente?
> **Barão Gravatão (tímido):** Meu nome é Tito. Eu... acho que quero.

---

### 5.7 Epílogo: "Catland colorida de novo"

**[CENA 1]** Kat devolve o Novelo à Árvore do Ronrom. Onda de cor se espalha pela ilha a partir da árvore (efeito de "pintura" que percorre o mapa).

> **Vovó Bigodinha (orgulhosa):** Você trouxe o ronrom de volta, Kat.

**[CENA 2]** Montagem rápida (3 imagens):
1. Clã Nanquim dormindo em almofadas na casa de Kat. Sombrinha abraçada a uma.
2. Tito (sem terno, de pijama) transformando a torre num parquinho com escorregador.
3. Pipoca com o laço de volta.

> **Sombrinha (sonolenta):** Melhor contrato... da vida...
> **Tito:** Nova regra da empresa: soneca obrigatória às três horas!
> **Pipoca:** Meu laço! Valeu, Kat!

**[CENA 3]** Kat no topo da árvore, pose dos corações (Cartela de Amor, frame de corações).

> **Kat (piscando para a câmera):** Até a próxima aventura! Miau!

**Créditos** rolando sobre a Kat dormindo (animação Queda, últimos frames, em loop calmo).

**Cena pós-créditos (opcional, 5 s):** se o jogador pegou todos os 15 Laços Dourados, aparece Kat com um laço dourado e o texto "Kat Dourada desbloqueada!" (troca de paleta do laço).

---

## 6. Cenários e fases em detalhe

Medidas em "telas" (1 tela = largura visível da câmera). Velocidade de referência de Kat: cerca de 1 tela a cada 2,5 s andando.

### 6.1 Fase 1: Campos do Ronrom (≈ 2:00)

- **Visual:** céu azul-claro com nuvens fofas, morros verde-menta, flores gigantes (girassóis com rostinhos de gato), arranhadores em forma de árvore. Bordas da tela já começam a ficar cinza (vinheta dessaturada).
- **Parallax (4 camadas):** céu → montanhas distantes → morros com flores → chão. As camadas de fundo andam mais devagar.
- **Comprimento:** ~12 telas, 1 checkpoint no meio.
- **Plataformas:** chão sólido, blocos de grama, 2 plataformas flutuantes paradas (flores-plataforma).
- **Inimigos:** Grudinhos (6), 1 Ratobô no final como prévia.
- **Segredos:** 1 laço atrás de uma flor que a câmera não mostra (só pulando para cima); 1 laço em cima de uma plataforma alta; 1 laço com Pipoca no final (automático).
- **Estrelas:** ~40, em trilhas que "ensinam" o arco do pulo.

### 6.2 Fase 2: Bosque dos Novelos (≈ 2:00)

- **Visual:** árvores lilás com novelos coloridos pendurados, cogumelos-almofada, luz filtrada. Partes cinzas onde a Gravatão S.A. pregou placas.
- **Comprimento:** ~13 telas, 1 checkpoint.
- **Novidades:** **novelos-bloco** (quebram com soco ou chute, às vezes soltam estrela ou coração), **cogumelo-mola** (pulo alto), galhos que são plataformas de mão única (passa por baixo, pisa por cima).
- **Inimigos:** Grudinhos, Ratobôs (4), 1 Corvo-Clipe.
- **Segredos:** parede de novelo falsa que esconde um laço; laço no topo de uma sequência de cogumelos-mola; laço após quebrar 5 novelos seguidos sem tocar no chão (desafio leve).

### 6.3 Fase 3: Nuvens de Algodão-Doce (≈ 2:30)

- **Visual:** céu pastel, sol de bolinha, nuvens de algodão-doce rosa e azul, arco-íris quebrados (cinza pela metade). Dirigíveis da Gravatão S.A. ao fundo.
- **Comprimento:** ~15 telas, 2 checkpoints. Não há chão: cair é perder 1 coração e voltar à última plataforma segura (não volta ao checkpoint).
- **Plataformas voadoras (o coração desta fase):**

| Tipo | Visual | Comportamento |
|---|---|---|
| Nuvem fixa | Nuvem branca | Parada. |
| Nuvem viajante | Nuvem azul com setinhas | Anda num trilho (horizontal ou vertical), velocidade lenta. Kat anda junto. |
| Nuvem cinza | Nuvem cinza que treme | 0,6 s depois de Kat pisar, treme; em 1,2 s desmancha. Volta após 3 s. |
| Marshmallow-mola | Marshmallow rosa | Quica Kat automaticamente a 1,5x a altura do pulo. |
| Nuvem de mão única | Nuvem fina | Passa por baixo, pisa por cima. Segurar ▼ + pular desce. |
| Balão-carona | Balão de festa com fita | Kat segura a fita e sobe devagar por 3 s; solta sozinho. |

- **Inimigos:** Pombos-Carimbo (voam em onda), Grudinhos em cima das nuvens.
- **Evento:** aparição do Barão em holograma (diálogo 5.3) no segundo checkpoint.
- **Ponto de corte se o jogo ficar longo:** remover as telas 9 a 12 (trecho dos balões-carona).

### 6.4 Fase 4: Telhados de Nanquim (≈ 3:00 com chefe)

- **Visual:** noite, lua cheia enorme amarela, telhados de telha azul, varais com roupas, lanternas de papel, chaminés. Silhueta dos ninjas contra a lua.
- **Comprimento:** ~12 telas + arena do chefe. 2 checkpoints (um antes da arena).
- **Novidades:** **varais** (plataforma que balança levemente), **telhas soltas** (caem como a nuvem cinza), **lanternas** que iluminam: em áreas escuras, inimigos só aparecem como olhos amarelos até Kat chegar perto.
- **Inimigos:** Ninjas Shuriken, Ninjas Kunai, 1 Ninja Sombra, Corvos-Clipe.
- **Evento:** resgate da Sombrinha (5.4).
- **Arena do chefe:** telhado plano com um sino no meio e duas chaminés-plataforma.

### 6.5 Fase 5: Torre Gravatão S.A. (≈ 2:00)

- **Visual:** cinza e bege, luz fluorescente, bebedouros, pilhas de papel, quadros "FOCO", "META", "SEM SONECA". A cada estrela coletada uma parte da parede ganha um rabisco colorido (reforça a lore).
- **Comprimento:** ~10 telas, vertical (sobe a torre). 1 checkpoint.
- **Novidades:** **esteiras de papel** (movem Kat), **elevadores** (plataforma vertical que sobe ao pisar), **impressoras** que cospem folhas (plataformas temporárias que voam na horizontal), **pilhas de pastas** (quebram com chute).
- **Inimigos:** Cães-Gravata (seguranças), Pombos-Carimbo, Grudinhos de cola, Ratobôs.
- **Evento:** Sombrinha desliga as câmeras (5.5).

### 6.6 Chefe final: Sala da Presidência (≈ 2:00)

Ver seção 7.3.

### 6.7 Mapa de Catland

Ilha em forma de pata vista de cima. Cada "dedinho" é uma fase; a "palma" é a Torre. Kat anda pelo caminho tracejado entre os pontos. Fases completas ficam coloridas; as próximas, cinza. Mostra os laços coletados por fase (0/3).

---

## 7. Inimigos

Regra geral para crianças: **todo inimigo avisa antes de atacar** (piscar, tremer ou som) por pelo menos 0,4 s.

Legenda de como derrotar: 🦶 pisar · 👊 soco · 🦵 chute.

### 7.1 Inimigos comuns

| Inimigo | Onde | Visual | Comportamento | Derrota | Vida |
|---|---|---|---|---|---|
| **Grudinho** | 1, 2, 3, 5 | Gota de gelatina cinza com olhinhos (base: `Inimigo.png` atual). Na torre é "Grudinho de cola", branco. | Anda de um lado para o outro e vira ao bater numa parede ou beira. | 🦶 👊 🦵 | 1 |
| **Ratobô** | 2, 5 | Rato de corda com chave nas costas e capacete de lata. | Anda e acelera quando vê Kat. | 👊 🦵. Pisar só derruba o capacete na 1ª vez (2ª pisada derrota). | 2 |
| **Corvo-Clipe** | 2, 4 | Corvo com asas de clipe de papel. | Fica no galho; quando Kat passa embaixo, mergulha em diagonal e volta. | 🦶 🦵 | 1 |
| **Pombo-Carimbo** | 3, 5 | Pombo gordinho segurando um carimbo "NEGADO". | Voa em onda senoidal e derruba carimbos (projétil lento que cai reto). | 🦶 🦵 | 1 |
| **Cão-Gravata** | 5 | Bulldog de terno e óculos escuros, segurança. | Patrulha. Ao ver Kat, para 0,5 s ("Ei!") e corre em linha reta. | Pisar o deixa tonto 2 s; depois 👊 ou 🦵. Pisar sozinho não derrota. | 2 |

### 7.2 Clã Nanquim (gatos pretos ninjas)

Todos têm pelagem preta, olhos amarelos grandes e faixa colorida na testa. A cor da faixa diz o tipo, para a criança reconhecer rápido.

| Ninja | Faixa | Comportamento | Aviso | Derrota | Vida |
|---|---|---|---|---|---|
| **Ninja Shuriken** | Vermelha | Fica em cima de chaminés; lança 1 shuriken em forma de estrela (lenta, reta). Recarrega 2 s. | Olhos piscam amarelo + "tsc!" | 🦶 👊 🦵 | 1 |
| **Ninja Kunai** | Azul | Some numa fumacinha e reaparece atrás de Kat, depois dá uma investida curta. | Fumacinha + olhos aparecem 0,6 s antes. | 🦶 👊 🦵 | 2 |
| **Ninja Sombra** | Roxa | Só aparece no escuro como 2 olhos. Quando Kat chega perto da lanterna, aparece e pula para outro telhado. Lança 3 shurikens em leque. | Os 3 shurikens são mostrados como "fantasmas" antes de serem lançados. | 🦵 (chute voador no ar) ou 🦶 | 3 |
| **Sombrinha** (só cena) | Amarela | Não luta; aparece em cena. | | | |

Ao ser derrotado, ninja **não some de forma violenta**: solta uma fumacinha, aparece sentado com uma "gota de vergonha" e foge pulando.

### 7.3 Chefes

#### Mestra Nanquim (fim da fase 4)

Arena: telhado com sino no centro e 2 chaminés.

| Fase da luta | Vida | Ataques | Como acertar |
|---|---|---|---|
| 1 | 3 acertos | **Corte em linha:** corre de um lado ao outro da arena (pular por cima). **Chuva de shuriken:** 5 shurikens caindo em posições marcadas no chão por sombras. | Depois de cada corrida, ela para ofegante por 1,5 s: soco, chute ou pisar. |
| 2 | 3 acertos | **Clones:** cria 2 cópias. Só a verdadeira tem o laço de faixa balançando. Os clones somem com 1 golpe. | Acertar a verdadeira. |

Ao terminar: cena 5.4 (pós-luta).

#### Barão Gravatão (chefe final)

Arena: escritório com mesa gigante no centro (plataforma), 2 arquivos de aço (plataformas) e a caixa do Novelo ao fundo.

| Fase da luta | Vida | Ataques | Janela de dano |
|---|---|---|---|
| **1. "Reunião"** | 3 | **Gravata-chicote:** a gravata estica e bate no chão em linha (sombra vermelha avisa onde). **Cadeira giratória:** ele gira e corre de lado; pular por cima. | Depois da cadeira, fica tonto em cima da mesa: pisar na cabeça. |
| **2. "Hora extra"** | 3 | **Chuva de papelada:** folhas caem do teto em ziguezague. **Grampeador gigante:** fecha em uma das duas metades da arena (a metade brilha vermelho 1 s antes). | A gravata fica presa no grampeador por 2 s: soco/chute na gravata. |
| **3. "Departamento de Carimbos"** | 3 | Tudo das fases 1 e 2 mais 2 Pombos-Carimbo. Os pombos, quando pisados, derrubam o carimbo, que vira item: **pegar e jogar** no Barão (pressionar soco perto do carimbo). | Carimbo acertado deixa o Barão tonto: pisar. |

Ao terminar: cena 5.6 (derrota).

---

## 8. Mecânicas

### 8.1 Controles

| Ação | Teclado | Controle (gamepad) |
|---|---|---|
| Andar | A / D ou ◀ ▶ | Analógico esquerdo / D-pad |
| Pular | Espaço / W / ▲ | Botão Sul (A no Xbox, X no PS) |
| Descer de plataforma de mão única | ▼ + Pular | ▼ + Botão Sul |
| Soco (Seis Golpes) | J / Z | Botão Oeste (X no Xbox, □ no PS) |
| Chute voador | K / X | Botão Leste (B no Xbox, ○ no PS) |
| Pausa | Esc / P | Start |

> **Atenção (conflito no código atual):** `KatController.cs` hoje usa o Botão Sul do gamepad para chute. O padrão em jogos de plataforma é Botão Sul = pular. Recomendo mover o chute para o Botão Leste quando o pulo for implementado.

### 8.2 Movimento

- **Velocidade de andar:** constante, com aceleração curta (0,08 s até a velocidade máxima) para responder rápido.
- **Viragem:** espelhar o sprite (`flipX`) instantaneamente.
- **Andar na beira:** sem escorregar; Kat para na hora ao soltar o direcional.

### 8.3 Pulo

Valores de partida para ajustar em teste:

| Parâmetro | Valor inicial | Por quê |
|---|---|---|
| Altura máxima (segurando) | 3,5 unidades (≈ 2,2× a altura de Kat) | Dá para subir em plataformas de 3 blocos. |
| Altura mínima (toque rápido) | 1,4 unidades | Pulo curto para desviar de projéteis. |
| Gravidade ao cair | 1,8× a gravidade de subida | Pulo menos "flutuante", mais controle. |
| Tempo de coyote | 0,10 s | Pode pular logo depois de sair da beira. Perdoa erro de criança. |
| Buffer de pulo | 0,12 s | Se apertar pular um pouco antes de tocar o chão, o pulo acontece. |
| Controle no ar | 100% | Criança pode corrigir o pulo no ar. |

### 8.4 Pisar em inimigos (stomp)

- **Condição:** Kat está **caindo** (velocidade vertical < 0) e o pé dela está acima do centro do inimigo.
- **Resultado:** inimigo derrotado (ou atordoado, ver tabela 7.1), Kat quica a 60% da altura máxima do pulo. Se o jogador **segurar pular** no momento do contato, o quique vai para 100%.
- **Combo de pisadas:** pisar em vários inimigos sem tocar no chão dá estrelas extras: 1, 2, 3, 5, 8 (e "Super Fofa!" na tela a partir de 3).
- **Feedback:** congelamento de 0,05 s (hit-stop), inimigo achatado (escala Y 0,3) por 0,2 s, estrelinhas saindo, som de "boing".
- Caso o contato seja de lado ou por baixo, Kat leva dano.

### 8.5 Soco: Seis Golpes

- Sequência de golpes rápidos à frente. Cada aperto toca o próximo golpe; se o jogador parar de apertar, volta à guarda.
- **Último golpe** (pata de energia rosa, frame da patinha brilhante) tem alcance maior e quebra novelos-bloco e pastas.
- Pode socar no chão; no ar, o soco faz Kat "parar" o pulo por 0,1 s (ajuda a mirar).
- Dano: 1 por golpe; o último causa 2.

### 8.6 Chute voador

- No chão: Kat dá um pequeno avanço para a frente (≈ 1 unidade) com o chute.
- No ar: chute diagonal para baixo-frente; se acertar um inimigo, Kat quica como num stomp.
- Recarga: 0,4 s (evita apertar sem parar).
- Dano: 2. Quebra capacete do Ratobô e pilhas de pastas.

### 8.7 Vida, dano e "soneca"

- **3 corações.** Coração extra pode ser achado (máximo 5).
- **Ao levar dano:** animação Impacto, empurrão para trás, 1,5 s de invencibilidade (Kat pisca).
- **Ao perder todos os corações:** animação Queda ("Kat tirou uma soneca"), tela "Soneca!" e volta ao último checkpoint com 3 corações. **Vidas infinitas.** Estrelas coletadas desde o checkpoint são mantidas (não pune a criança).
- **Cair num buraco:** perde 1 coração e volta para a última plataforma segura.

### 8.8 Coletáveis

| Item | Efeito |
|---|---|
| Estrela | +1 na contagem. A cada 100, ganha um coração extra (até 5). Pinta de cor o cenário num raio pequeno. |
| Coração | Recupera 1 coração. |
| Laço Dourado | 3 por fase. Contador no mapa. Todos os 15 liberam a Kat Dourada. |
| Fita do Novelo (fim de fase) | Item grande no fim de cada fase. Encosta e termina a fase com dancinha (Cartela de Amor). |

### 8.9 Checkpoints

Arranhador com bandeira de laço. Ao tocar: a bandeira sobe, o gatinho-estátua perto dele volta a ter cor, a Vovó aparece rapidinho num quadro mágico dizendo uma frase curta ("Muito bem, Kat!", "Falta pouco!"). Salva automaticamente o progresso.

### 8.10 Câmera

- Segue Kat com uma pequena folga (dead zone) e olha um pouco à frente na direção em que ela está andando.
- Em fases verticais (torre), a câmera sobe junto e nunca desce além do último andar alcançado.
- Pequeno tremor de tela (0,1 s) no último golpe dos Seis Golpes e quando um chefe é atingido.

---

## 9. Animações

### 9.1 Kat: o que já existe em `Assets/Sprites`

Todas as cartelas têm 1536×1024 px, grade 3×2 (6 quadros), exceto a caminhada (4×2, 8 quadros). Os cortes e pivôs (pé no chão) já estão feitos.

| Estado | Arquivo | Quadros | FPS sugerido | Loop | Descrição do movimento |
|---|---|---|---|---|---|
| **Idle (parada)** | Cartela de Animação da Gatinha Fofa | 6 | 6 | Sim | Kat sentadinha em pé, piscando (olhos fechados, semiabertos, abertos), respirando. Calma. |
| **Andar** | Sprite sheet de gatinha kawaii caminhando | 8 | 12 | Sim | Passos curtos alternando as patas de trás, rabinho balançando, cabeça levemente inclinada. |
| **Soco (Seis Golpes)** | Gatinha Mágica em Seis Golpes | 6 | 14 | Não | Guarda de luta, jab rápido com rastro rosa, golpe com a patinha de energia rosa brilhante, volta à guarda. |
| **Chute voador** | Sprite sheet de chute voadora felina | 6 | 14 | Não | Guarda, recolhe o joelho, chute alto com arco rosa, explosão rosa no impacto, volta à guarda. |
| **Dano (Impacto)** | Kitty Kat_ Impacto e Recuperação | 1–5 (já em uso) | 12 | Não | Clarão de impacto, olho fechado de dor, estrelinhas girando, olhos em espiral (tonta), recuperação com cara emburrada. |
| **Soneca / derrota (Queda)** | Sequência de Queda da Gatinha Fofa | 6 | 8 | Não (para no último) | Cambaleia, cai de lado, deita, fecha os olhos e dorme. |
| **Pulo** | Cartela de Amor do Gatinho Fofo | ver 9.2 | variável | Não | Ver mapeamento abaixo. |
| **Comemoração / fim de fase** | Cartela de Amor do Gatinho Fofo | 6 | 8 | Sim | Acena com corações, junta as patinhas no peito com corações em volta, fica corada. |

### 9.2 Pulo usando a Cartela de Amor (como pedido)

A Cartela de Amor mostra Kat **no chão** (acenando, com corações), não no ar. Para ela parecer um pulo, cada quadro é usado em um momento do pulo e somado a deformação feita por código (squash & stretch) e partículas de coração. Mapeamento:

| Momento do pulo | Quadro da Cartela de Amor | Duração | Efeito extra por código |
|---|---|---|---|
| **1. Preparação** (antes de sair do chão) | Quadro em pé neutro, patas juntas | 0,05 s | Achatar: escala (1,15, 0,85). |
| **2. Subida** | Quadro acenando com a patinha erguida e corações saindo | enquanto sobe | Esticar: escala (0,9, 1,1). Soltar 2–3 corações pequenos do pé. |
| **3. Topo do pulo** | Quadro das patinhas juntas no peito com corações girando em volta | ~0,15 s perto da velocidade vertical 0 | Escala normal. Leve rotação de ±5°. |
| **4. Queda** | Quadro corada com patinhas no peito, sem corações | enquanto cai | Esticar leve: (0,95, 1,05). |
| **5. Aterrissagem** | Quadro em pé neutro | 0,08 s | Achatar: (1,2, 0,8) voltando a (1,1) em 0,1 s. Nuvenzinha de poeira nos pés. |

O quadro certo é escolhido pela **velocidade vertical** (não por tempo): subindo rápido = quadro 2, perto de zero = quadro 3, caindo = quadro 4. Assim funciona em pulos curtos e longos.

**Limitação honesta:** como os quadros mostram Kat com as patas no chão, o pulo vai parecer um "pulinho fofo de alegria", não um salto atlético. Se o resultado não agradar em teste, a solução é encomendar uma cartela de pulo dedicada (ver seção 12).

### 9.3 Kat: animações por código (não precisam de arte nova)

| Animação | Como fazer |
|---|---|
| Piscar de invencibilidade | Alternar a transparência do sprite (1 ↔ 0,3) a cada 0,08 s por 1,5 s. |
| Squash & stretch | Escala do transform, como na tabela 9.2. |
| Quique no stomp | Mesmo efeito da aterrissagem, mas de cabeça para baixo (esticar para cima). |
| Brilho rosa nas patas no soco | Sistema de partículas rosa no ponto do golpe. |
| Corações ao pegar item | Partícula de coração subindo e sumindo. |
| Kat Dourada | Trocar a cor do laço por shader (troca de matiz só na área rosa). |

### 9.4 Kat: animações que ainda precisam de arte

| Animação | Prioridade | Uso |
|---|---|---|
| Pulo dedicado (agachar, subir, topo, cair, pousar) | Média | Melhora o pulo, se o mapeamento 9.2 não ficar bom. |
| Chute no ar (pose diagonal para baixo) | Média | Hoje o chute é de pé; no ar pode usar o mesmo, mas fica estranho. |
| Segurar fita do balão | Baixa | Fase 3 (balão-carona). Dá para cortar a mecânica. |
| Pegar e jogar carimbo | Baixa | Chefe final, fase 3. Dá para reaproveitar o quadro do soco. |
| Retratos para diálogo (5 expressões: feliz, brava, assustada, carinhosa, determinada) | **Alta** | Caixas de diálogo. Podem ser recortes ampliados das cartelas existentes. |

### 9.5 Outros personagens (toda a arte é nova)

Formato sugerido para combinar com Kat: cartela 1536×1024, grade 3×2, mesmo estilo fofo e pelúcia, fundo de cor sólida para recorte.

| Personagem | Animações | Quadros sugeridos |
|---|---|---|
| **Grudinho** | Andar (gelatina balançando), achatado (stomp), derreter (derrota) | 4 + 2 + 4 |
| **Ratobô** | Andar, correr, perder capacete, derrota (mola sai voando) | 4 + 4 + 3 + 4 |
| **Corvo-Clipe** | Parado no galho, mergulho, voltar voando, derrota | 2 + 2 + 4 + 3 |
| **Pombo-Carimbo** | Voar, soltar carimbo, derrota | 4 + 3 + 3 |
| **Cão-Gravata** | Andar, "Ei!" (alerta), correr, tonto, derrota | 4 + 2 + 4 + 3 + 3 |
| **Ninja Shuriken** | Parado, lançar, fumaça/fuga | 2 + 4 + 4 |
| **Ninja Kunai** | Sumir (fumaça), aparecer, investida, fuga | 3 + 3 + 3 + 4 |
| **Ninja Sombra** | Olhos no escuro, aparecer, pular, lançar leque, fuga | 2 + 3 + 3 + 4 + 4 |
| **Sombrinha** | Pendurada, parada, falando, dormindo | 2 + 2 + 2 + 2 |
| **Mestra Nanquim** | Parada, corrida-corte, ofegante, criar clones, lançar, derrotada | 2 + 4 + 2 + 4 + 4 + 3 |
| **Barão Gravatão** | Parado (gravata balançando), gravata-chicote, cadeira girando, tonto, bravo, espirro, ronronando (final) | 4 + 4 + 4 + 3 + 2 + 3 + 3 |
| **Vovó Bigodinha** | Parada, falando, apontando (dica) | 2 + 2 + 2 |
| **Pipoca** | Chorando, feliz | 2 + 2 |
| **NPCs gatinhos** | Estátua cinza → colorido (pode ser por shader), feliz | 1 + 2 |

---

## 10. UI/UX infantil

### 10.1 Princípios

1. **Ícones antes de texto.** Toda informação do HUD tem um ícone; texto é sempre curto.
2. **Botões grandes.** Mínimo de 64×64 px em 1080p; em toque, mínimo de 48×48 dp, que é o mínimo recomendado nas diretrizes do Material Design do Google.
3. **Tudo reage.** Botão em foco cresce 10% e balança; ao apertar, achata e solta corações.
4. **Contraste alto.** Texto sempre com contorno escuro grosso (3–4 px) sobre qualquer fundo. Meta de contraste 4,5:1 (critério AA da WCAG para texto normal).
5. **Nunca assustar.** Não há tela vermelha nem caveira. Derrota = "Soneca!" com Kat dormindo.
6. **Navegável só com o controle.** Nenhuma tela exige mouse.

### 10.2 Paleta

| Uso | Cor | Hex |
|---|---|---|
| Principal (laço da Kat) | Rosa-choque | `#FF4FA3` |
| Secundária | Lilás (olhos da Kat) | `#9B6BFF` |
| Destaque / estrelas | Amarelo-gema | `#FFD23F` |
| Positivo | Verde-menta | `#4ED6A6` |
| Fundo de painéis | Creme | `#FFF5E6` |
| Contorno e texto | Ameixa escuro | `#3B1F4A` |
| Vilão / Gravatão S.A. | Vermelho-gravata | `#E0383E` |
| Mundo "roubado" | Cinza-escritório | `#9A9AA5` |

### 10.3 Tipografia

- **Títulos:** fonte arredondada e grossa, por exemplo **Fredoka** ou **Baloo 2** (ambas gratuitas no Google Fonts, licença Open Font License, podem ser usadas em jogos comerciais).
- **Diálogos:** a mesma família, peso regular, tamanho mínimo de 32 px em 1080p.
- Todas as letras com contorno ameixa `#3B1F4A`.

### 10.4 Telas

#### Tela-título
- Fundo: Catland colorida com nuvens passando (parallax lento).
- Logo "Kitty Kat" com letras gordinhas rosa, o "i" de Kitty com um laço no lugar do ponto, e um novelo arco-íris girando no "a" de Kat.
- Kat no centro em Idle; a cada 5 s ela faz o quadro do aceno da Cartela de Amor.
- Botões em formato de **almofada**: **JOGAR**, **OPÇÕES**, **SAIR**. Em foco, o botão ganha orelhinhas de gato.

#### Mapa de Catland
- Ilha em formato de pata. Ícone da Kat andando pelo caminho tracejado.
- Cada fase é um "dedinho" com uma bolha: nome, laços 0/3, uma estrelinha se terminada.
- Botão de pulo entra na fase.

#### HUD durante a fase

```
┌───────────────────────────────────────────────────────────┐
│ ♥ ♥ ♥                   ⭐ x 042                🎀🎀▫   ⏸  │
│                                                           │
│                                                           │
│                       (jogo)                              │
│                                                           │
│                                    [Vovó: dica curta]     │
└───────────────────────────────────────────────────────────┘
```

- **Corações** no canto superior esquerdo, grandes, batem (pulsar) quando Kat está com 1 coração.
- **Estrelas** no centro do topo; o número "pula" a cada coleta.
- **Laços Dourados** no canto superior direito: 3 espaços, preenchem com brilho.
- **Dicas da Vovó** no canto inferior direito, em balão, somem sozinhas em 4 s. Não pausam o jogo.
- O HUD atual (`HudKat.cs`) já mostra vida e estrelas: os laços e o balão de dica são acréscimos.

#### Caixa de diálogo
- Painel creme com borda ondulada (parece almofada costurada), canto inferior da tela.
- Retrato do personagem à esquerda, com a expressão da fala; o retrato dá um pulinho ao trocar de fala.
- Texto aparece letra por letra (30 letras/s) com som de "fala" do personagem; apertar pulo mostra tudo, apertar de novo avança.
- Indicador de "continuar": patinha rosa piscando no canto.

#### Pausa
- Tela escurece 50%, Kat aparece enrolada dormindo.
- Botões: **CONTINUAR**, **OPÇÕES**, **VOLTAR AO MAPA**.

#### "Soneca!" (derrota)
- Fundo azul-noite com estrelas. Kat dormindo (último quadro da Queda) com "Zzz" subindo.
- Texto grande: **"Soneca!"** e, embaixo, "Kat já descansou. Vamos de novo?"
- Volta automática em 2 s ou ao apertar pulo. Nenhuma escolha difícil.

#### Fim de fase
- Kat faz a dancinha da Cartela de Amor, confete de corações.
- Contadores sobem com som: estrelas, laços, e um carimbo **"FOFURA APROVADA!"** (paródia dos carimbos do vilão).

#### Opções
- Volume de música e efeitos (sliders em forma de rabo de gato).
- **Modo Ajudinha** (acessibilidade): 5 corações em vez de 3, buracos não tiram coração. Recomendado para crianças de 4–6 anos.
- Tremor de tela ligado/desligado.
- Idioma.

### 10.5 Feedback de jogo ("juice")

| Evento | Visual | Som |
|---|---|---|
| Coletar estrela | Estrela gira, voa até o contador do HUD | "plim" subindo de tom em sequência |
| Pisar inimigo | Hit-stop 0,05 s, estrelinhas, inimigo achata | "boing" |
| Soco final | Tremor 0,1 s, pata rosa gigante | "pá!" fofo |
| Tomar dano | Kat pisca, faísca amarela | "miau!" curtinho |
| Checkpoint | Bandeira sobe, onda de cor | sininho |
| Cor voltando | Onda saindo da Kat, dessaturação diminui | acorde de harpa |

---

## 11. Áudio

### 11.1 Música-tema: "Laço de Luz"

Música original e épica sobre Kat como **a guardiã que devolve a cor a Catland**. Ela toca na tela-título (em versão instrumental), na cena final e nos créditos (completa), e trechos dela marcam os momentos de vitória. A letra é feita para ser gerada no **Suno**. Por isso usa as marcações de seção que o Suno lê (`[Verse]`, `[Chorus]` etc.), e os vocais de apoio ficam entre parênteses.

#### Conceito

- **Arco emocional:** a música vai do cinza à cor. Começa em tom menor, contida, falando do mundo que perdeu a cor. No último refrão muda para tom maior, que é o momento em que Kat devolve o Novelo.
- **Imagem central:** o laço rosa de Kat é um fio do Novelo Arco-Íris. Ela carrega a última cor de Catland na cabeça, e a música chama isso de "laço de luz".
- **Grito de guerra:** "Kat! Kat! Kitty Kat!" aparece como coro de batalha, com peso de hino, não de cantiga infantil.
- **Referência de gênero (só como gênero, sem copiar nenhuma obra):** abertura de anime de ação com orquestra e rock sinfônico.

#### Ficha musical

| Item | Valor |
|---|---|
| Andamento | 156 BPM. Na ponte cai para metade do andamento, depois volta com tudo |
| Compasso | 4/4 |
| Tom | Ré menor nas estrofes e no 1º refrão; Ré maior no refrão final |
| Gênero | Rock sinfônico / orquestral épico com energia de abertura de anime |
| Instrumentos | Orquestra completa (cordas em ostinato, metais heroicos, trompas), coro épico, guitarras distorcidas, bateria com bumbo duplo nos refrões, taikos na ponte, sinos tubulares, sintetizador brilhante no clímax |
| Voz principal | Feminina, jovem, potente e clara, cantando em português do Brasil |
| Duração | ≈ 3:00 |
| Estrutura | Intro → Estrofe 1 → Pré-refrão → Refrão → Estrofe 2 → Pré-refrão → Refrão → Ponte → Solo/Coro → Refrão final (tom maior) → Outro |

#### Prompt de estilo para o Suno

Cole no campo de estilo (*Style of Music*). Algumas versões do Suno aceitam pouco texto nesse campo: se o texto for cortado, use a versão curta.

**Versão completa:**
```
epic symphonic rock, anime opening, heroic orchestral, 156 bpm, D minor to D major key change, powerful young female vocals, Brazilian Portuguese, epic choir, soaring brass, driving strings ostinato, distorted guitars, double kick drums, taiko drums bridge, tubular bells, cinematic, triumphant, uplifting
```

**Versão curta:**
```
epic symphonic rock, anime opening, powerful female vocals, Brazilian Portuguese, epic choir, orchestral, triumphant
```

**Título no Suno:** `Laço de Luz`

#### Letra (pronta para colar no Suno)

```
[Intro: orchestral swell, tubular bells, choir]
(Ahhh... ahhh...)
(Kat... Kitty Kat...)

[Verse 1]
A lua viu as sombras levarem o arco-íris
E o céu de Catland desbotou no amanhecer
Sem ronrom nas ruas, sem cor nos jardins
Um mundo inteiro esqueceu de viver

[Pre-Chorus]
Mas no alto da colina, contra o vento cinzento
Um laço cor-de-rosa ainda brilha no escuro
É o último fio, é o último alento
E ele chama o seu nome no futuro

[Chorus]
(Kat! Kat! Kitty Kat!)
Guardiã de Catland, ergue a pata e vai!
Rasga o céu de chumbo, faz a cor voltar!
(Kat! Kat! Kitty Kat!)
Carrega no laço a luz que não se apaga
Nenhuma sombra vai te fazer parar!

[Verse 2]
Telhados de nanquim, mil olhos na noite
Uma torre de cinza tocando o céu
Ela cai, levanta, e vai mais adiante
Cada estrela no caminho vira um troféu

[Pre-Chorus]
E se o mundo diz que sonhar é bobagem
Que brincar não vale, que a cor não tem lugar
Ela responde com a pata e a coragem:
Quem tem coração não deixa de lutar!

[Chorus]
(Kat! Kat! Kitty Kat!)
Guardiã de Catland, ergue a pata e vai!
Rasga o céu de chumbo, faz a cor voltar!
(Kat! Kat! Kitty Kat!)
Carrega no laço a luz que não se apaga
Nenhuma sombra vai te fazer parar!

[Bridge: half-time, taiko drums, whispered then building]
(Patinha mágica...)
Quando tudo for silêncio
Quando o cinza for o chão
Ouve o ronrom bem lá dentro
Ele é a sua canção
(Patinha mágica... ATIVAR!)

[Instrumental Break: epic choir and guitar solo]

[Final Chorus: key change up, triumphant, full choir]
(Kat! Kat! Kitty Kat!)
Guardiã de Catland, o céu voltou a arder!
Cada cor que nasce é um nome a agradecer!
(Kat! Kat! Kitty Kat!)
O laço virou aurora, a noite chegou ao fim
Catland canta forte: ela venceu por mim!

[Outro: choir fading, tubular bells]
(Kat... Kitty Kat...)
(Laço de luz...)
[End]
```

#### Dicas de geração no Suno

- Gere várias versões e escolha a que **muda de tom no refrão final**: ela é a que mais combina com o arco da história.
- Se a voz sair muito infantil, adicione `mature` ou `rock vocals` ao estilo.
- Se a pronúncia do português sair estranha, escreva em sílabas o que ficar errado. Por exemplo, "Kitty" pode sair melhor como "Kíti".
- Para a versão instrumental da tela-título, gere de novo com o mesmo estilo marcando **Instrumental**.
- Antes de publicar no portfólio, confira os termos de uso do plano do Suno: eles definem se você pode usar a música comercialmente e se precisa citar a ferramenta.

#### Trechos da música dentro do jogo

| Momento | Trecho | Por quê |
|---|---|---|
| Tela-título | Intro + refrão, instrumental | Apresenta o tema heroico. |
| Fim de fase | 4 compassos do refrão (instrumental) + coro "Kat! Kat! Kitty Kat!" | Recompensa: o jogador associa o grito de guerra a "consegui!". |
| Voltar de uma "Soneca" | Sinos da intro + "(Kitty Kat...)" sussurrado | Encoraja a tentar de novo sem soar como derrota. |
| Pegar 100 estrelas | Acorde de metais + "(Kat!)" do coro | Celebração curta. |
| Chefe final, 3ª fase da luta | O tema do Barão é engolido pelo refrão da Kat | Indica que a vitória está perto. |
| Epílogo (onda de cor) | Refrão final em tom maior | Clímax da história e da música juntos. |
| Créditos | Música completa com a letra na tela | Fechamento para o portfólio. |

### 11.2 Música das fases

Cada tema usa as notas do refrão "Kit-ty Kat" como motivo de 3 notas em algum instrumento.

| Fase | Andamento | Instrumentos | Clima |
|---|---|---|---|
| Campos do Ronrom | 120 BPM | Ukulele, xilofone, palmas | Alegre, de passeio. |
| Bosque dos Novelos | 110 BPM | Flauta doce, marimba, pizzicato de cordas | Curioso, saltitante. |
| Nuvens de Algodão-Doce | 96 BPM, compasso 3/4 (valsinha) | Celesta, sinos, harpa | Flutuante, sonhador. |
| Telhados de Nanquim | 126 BPM | Koto, flauta de bambu, taiko leve | Ninja brincalhão, nada sombrio. |
| Torre Gravatão S.A. | 104 BPM | Começa como bossa de elevador (piano elétrico, cinza); cada checkpoint adiciona um instrumento colorido (xilofone, palmas, sinos) | O mundo "acordando". |
| Chefes | 140 BPM | Tuba, cravo, bateria (Barão); taiko e flauta (Mestra) | Dramático e engraçado. |
| "Soneca!" | 70 BPM | Caixinha de música | Canção de ninar curtinha, 4 s. |

### 11.3 Efeitos sonoros

Todos curtos (menos de 1 s, salvo indicação), agudos e "redondos": nada de sons de dor real, estalos de osso ou gritos. Cada som tem 2 ou 3 variações com altura levemente diferente (±5%) para não cansar quando repete.

#### Kat

| Ação | Som | Descrição |
|---|---|---|
| Passos | *tip-tip* | Batidinhas macias de almofada, alternando duas alturas. Volume baixo. |
| Pulo | *fuíp!* + "mi!" | Assobio subindo, e um miado curtinho e alegre. |
| Topo do pulo (corações) | *tlin* | Sininho suave quando os corações aparecem. |
| Aterrissagem | *puf* | Almofada sendo amassada. |
| Soco (golpes 1 a 5) | *tchá, tchá* | Swoosh curto com brilho mágico. |
| Soco final (pata de energia) | *PÁÁ-tiiin!* | Impacto grave e fofo seguido de brilho de varinha mágica. |
| Chute voador | *vuuush-PÓ!* | Vento girando e estouro de bexiga. |
| Pisar em inimigo | *BOING!* | Mola, subindo de tom a cada pisada seguida (dó, ré, mi, fá, sol...). |
| Tomar dano | "miau!" + *plic* | Miado assustado curto e um estalinho de bolha. |
| Coração crítico (1 de vida) | *tum-tum* | Batimento leve a cada 1 s, bem discreto. |
| Soneca (perdeu todos os corações) | "miaaau..." + *bocejo* + *zzz* | Miado caindo de tom, bocejo, e roncar fofinho. |
| Ronronar (idle por 5 s) | *prrrr* | Ronronado baixinho em loop curto. |
| Comemoração | "miau-miau!" + *confete* | Miado alegre e papel picado. |

#### Inimigos

| Inimigo | Som ao se mexer / atacar | Som ao ser derrotado |
|---|---|---|
| Grudinho | *blob-blob* (gelatina balançando) | *SPLORT!* + *plin-plin*: gelatina achatando e virando estrelinhas. |
| Ratobô | *trrrrr* de corda + *clanc* do capacete | *boinnng-crec-crec*: mola saltando e engrenagem desmontando. |
| Corvo-Clipe | *cráá!* ao mergulhar | *tlec!* de clipe se abrindo e penas *fuf-fuf*. |
| Pombo-Carimbo | *ru-ru* + *TUM* do carimbo caindo | *prrú?!* surpreso e *pof* de penas. |
| Cão-Gravata | "Ei!" (voz grossa engraçada) e patas *tum-tum-tum* correndo | *auuu...* desanimado e *tum* sentando. |
| Ninjas (todos) | *tsc!* antes de atacar; *shiing* do shuriken; *puf* da fumaça | *puf* de fumaça + "ai, que vergonha..." em sussurro + *tip-tip-tip* fugindo. |
| Mestra Nanquim | *shhhk* da corrida-corte; *tin* do sino | Gongo suave *bonnnng* e um suspiro. |
| Barão Gravatão | *chlep!* da gravata-chicote; *nhéc-nhéc* da cadeira girando; *KA-CHUNK* do grampeador | Espirro *ATCHIM!*, depois um *prrrr* desajeitado. |

#### Itens e cenário

| Evento | Som |
|---|---|
| Estrela | *plim*, subindo de tom a cada estrela seguida (escala de dó maior), volta ao início após 1 s sem pegar. |
| Coração | *tlin-tlin* + "mi!" feliz. |
| Laço Dourado | Arpejo de harpa subindo + "Uau!" do coro infantil. |
| 100 estrelas | Acorde de metais + "(Kat!)" do coro da música-tema. |
| Novelo-bloco quebrando | *pof-fuf*: lã estufando. |
| Pilha de pastas quebrando | *frrrlap*: papéis voando. |
| Nuvem cinza tremendo / desmanchando | *brrr* / *fsssh* |
| Marshmallow-mola | *BOIÓIN* (mais grave que o do stomp). |
| Balão-carona | *fiiiu* de ar saindo devagar. |
| Checkpoint | Sininho + bandeira *flap-flap* + miado do gatinho voltando a ter cor. |
| Fita do Novelo (fim de fase) | Acorde brilhante e o trecho do refrão de "Laço de Luz". |
| Elevador / esteira / impressora | *plim* de elevador; *rrrrr* de esteira; *trrr-trrr-ZIP* de impressora. |

#### Interface

| Evento | Som |
|---|---|
| Mover entre botões | *tip* (almofadinha). |
| Confirmar | *miau!* curto + *plin*. |
| Voltar | *puf* mais grave. |
| Pausar | Caixinha de música tocando 2 notas descendo. |
| Texto do diálogo | Sílaba do personagem: Kat "mi", Vovó "mrr", Barão "hm", Sombrinha "nya", Mestra "sh", Pipoca "pi". |
| Contadores do fim de fase | *tic-tic-tic* rápido + *TCHAN!* no final. |
| Carimbo "FOFURA APROVADA!" | *TUM!* + aplausos de crianças. |

### 11.4 Mixagem e cuidados

- Prioridade de volume: diálogo/UI > sons da Kat > inimigos > música. A música baixa cerca de 30% durante diálogos.
- Sons gravados ou de bancos gratuitos: verificar a licença de cada arquivo antes de usar.
- A letra da música é original deste documento. A gravação será gerada no Suno: confira os termos de uso do seu plano antes de publicar.

---

## 12. Arte que ainda falta

Resumo do que precisa ser criado, por prioridade para ter o jogo jogável do começo ao fim.

### Prioridade alta (sem isso não dá para jogar a história)
- [ ] Cenários das 5 regiões (4 camadas de parallax cada) + tileset de chão e plataformas de cada região.
- [ ] Plataformas voadoras da fase 3 (nuvem fixa, viajante, cinza, marshmallow, mão única).
- [ ] Inimigos: Grudinho final (substituir o placeholder `Inimigo.png`), Ratobô, Pombo-Carimbo, Ninja Shuriken, Ninja Kunai, Cão-Gravata.
- [ ] Chefes: Mestra Nanquim e Barão Gravatão.
- [ ] Retratos de diálogo: Kat (5), Vovó, Barão, Sombrinha, Mestra, Pipoca.
- [ ] HUD e telas (título, mapa, caixa de diálogo, pausa, soneca, fim de fase).
- [ ] Laço Dourado, Fita do Novelo, checkpoint (arranhador com bandeira).

### Prioridade média
- [ ] Cartela de pulo dedicada para Kat (se o mapeamento da Cartela de Amor não ficar bom).
- [ ] Chute no ar da Kat.
- [ ] Ninja Sombra, Corvo-Clipe.
- [ ] Ilustrações do prólogo e do epílogo (6 + 3 quadros estáticos bastam).

### Prioridade baixa
- [ ] Balão-carona e pose da Kat segurando a fita.
- [ ] Pose de pegar/jogar carimbo.
- [ ] Kat Dourada (pode ser só shader).

### Já existe e será reaproveitado
- [x] Kat: Idle, Andar, Soco, Chute, Dano, Soneca/Queda, Amor (pulo + comemoração).
- [x] `Coracao.png`, `Estrela.png` (placeholders funcionais), `Fundo.png` (placeholder).
- [x] Scripts: `KatController`, `InimigoSlime` (vira o Grudinho), `Coletavel`, `HudKat`.

---

## 13. Riscos e próximos passos

### Riscos

| Risco | Impacto | Como reduzir |
|---|---|---|
| Duração estimada não bate | Jogo curto ou longo demais | Medir 3 a 5 crianças jogando o primeiro protótipo; cortar ou estender a fase 3. |
| Pulo com a Cartela de Amor não convence | Movimento principal fica estranho | Testar cedo (é a mecânica mais usada); ter plano B de arte dedicada. |
| Volume de arte nova é grande | Atraso | Fazer primeiro a fase 1 completa (vertical slice) e só depois as outras. |
| Estilo dos novos sprites não combina com Kat | Jogo parece "colado" | Usar a mesma ferramenta, mesmo prompt de estilo e mesma resolução das cartelas existentes. |
| Detecção por distância (sem colisores) | Stomp e plataformas precisam de física real | Trocar para Rigidbody2D + Collider2D antes de implementar pulo e plataformas. |

### Próximos passos sugeridos

1. Implementar pulo + stomp + plataformas com colisores reais e testar com a Cartela de Amor.
2. Montar a fase 1 completa (vertical slice) com HUD e diálogos da Vovó.
3. Testar com crianças e medir: tempo da fase 1, quantas "sonecas", onde elas travam.
4. Ajustar valores da seção 8.3 e só então produzir arte das outras fases.
