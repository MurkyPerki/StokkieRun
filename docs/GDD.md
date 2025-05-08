# Game Design Document – Stokrun

**Project**: Getblocked  
**Team**: Team Stokkie  
**Status**: WIP | **Versie**: 0.1 | **Laatste update**: 20/04/2025

---

## 1. Game Summary

Stokrun is een strategisch tweespelerbordspel dat geïnspireerd is op het bordspel Quoridor, en zich afspeelt op een grid van 9x9. In dit spel is het 1v1 waarbei het allebei spelers zijn, en het doel is om als eerste de overkant van het speelveld te bereiken.

Spelers kunnen per beurt kiezen om een stap vooruit te zetten of een muur te plaatsen om de tegenstander te vertragen. Wat Stokrun onderscheidt van het orginelen bordspel, is de toevoeging van extra mechanics, unieke abilities en visuele verschillen wat er voor zorgt dat het als een geheel eigen game aanvoelt.

De game introduceert karakters met speciale vaardigheden, meerdere speelborden met obstakels, en variaties in aesthetic, die zorgen voor  herspeelbaarheid en mogelijkheden voor strategy. hierdoor hopen we echt een game te krijgen met een eigen ziel. 

---

## **Key Features**

- **PVP strategy**  
  het is een echte 1v1 strategy game waar iedere zet er toe doet, denk na over je volgende zet
  en uit manoeuvreer je tegenstander.

- **Interactive boards**  
  niet alleen muren, maar ook lava tiles, bergen, water etc.

- **Unique character abilities**  
  kies characters met unique abilities, e.g; skip wall, teleport, make fire tile etc.

- **Action Point system**  
  players spenderen AP(action points) aan het plaatsen van muren bewegen etc, maak bewusten keuzens.
  
- **Dynamic game elements**  
  verwacht dingen zoals, item drops, fog of war, rotating tiles/walls

- **Optional multi-character teams**  
  misschien een mode waar je meerderen characters tegelijker tijd bestuurd

- **Take the Crown**
  Een mode waar je een kroon draagt en die naar de overkant moet brengen, de tegenstander kan hem afwerpen en dan moet je hem weer oppakken.


---

## 3. Core Gameplay Loop

1. Speler A en B wisselen beurten af.
2. Per beurt mag een speler:
   - Een stap zetten
   - Een muur plaatsen
   - Een vaardigheid gebruiken (nog niet helemaal uitgewerkt hoe dat werkt met AP)
3. De eerste speler die de overzijde van het bord bereikt, wint.

---

## 4. Characters

| Naam         | Mogelijke Ability                            |
|--------------|----------------------------------------------|
| trump        | Mag 2 muren plaatsen, maar slaat beurt over  |
| Big Brute    | Kan bestaande muren verwijderen              |
| Wizard harry     | Kan 1 keer per spel door een muur heen lopen |
| De blind man      | Heeft tijdelijk geen fog of war              |

(nog een werk in progress)

---

## 5. World / Themes

De visuele stijl en sfeer van Stokrun staat nog niet vast, en Momenteel wordt nog onderzocht welk thema het beste aansluit bij de spelervaring. Mogelijkheden zijn:

- **wizard duel** – Een wereld waarin spelers magie gebruiken om muren te creëren, portalen  openen of obstakels manipuleren.
- **Western** – Een stoffige, woestijnachtige setting met dynamietmuren, houten muren en mijnkarretjes.
- **Spy vs Spy** – Een moderne spionagewereld waarin spelers gebruikmaken van gadgets, rookgordijnen, en cloaking abilities.
- **King vs King** - een  middeleeuwse wereld waar je allebei speelt als een koning met een kroon
stenen muren en kasteel torens, je hebt allebei een kroon die afgepakt kan worden.
- **Sprookjes, Wolf en Biggetjes** - Een schattige wereld waar gevaar op de loer ligt. De biggen of schaapjes moeten zich beschermen tegen de wolf door middel van het bouwen van muren. De niet alle muren zijn even sterk, sommige zijn gebouwd van hooi en de andere van boomstammen.

Het thema zal invloed hebben op de visuele assets, animaties, geluidseffecten en mogelijk zelfs op gameplaymechanieken zoals abilities of tile types. 

- Zie hieronder het moodboard voor het wizard thema en voor het sprookjes thema:
![Main Thema](moodboard.png)

![SprookjesThema](altmoodboard.png)

---

## 6. Level Design

- **Standaard Bord**: Symmetrisch grid, met vaste hoeveelheid muren en zonder obstakels.
- **Speciaal Bord**: Borden met natuurlijke of spelergemaakte obstakels zoals meren, lava of beweegbare elementen.
- **Variabele Elementen**: Spelcondities zoals AP kosten per tile, objecten die spawnen of verdwijnen, deuren die openen/sluiten op basis van een timer of speleractie.

---

## 7. Rules

- Je hebt gewonnen wanneer je eerste als aan de andere kant van het het speelveld bent gekomen.
- Je kunt niet diagonaal bewegen, dus alleen naar voor, achter, links of rechts. Ook verplaatst je maar 1 stap op de grid.
- Spelers mogen het pad naar de overzijde niet volledig blokkeren, een doorgang moet altijd mogelijk blijven.
- Obstakels zijn standaard niet te slopen of omzeilen, tenzij een vaardigheid dit tijdelijk opheft.
- Spelers mogen over hun tegenstander heen springen als ze naast elkaar staan.
- Speciale tegels kunnen de beweging beinvloeden door hogere AP kosten of extra effecten.

---

## 8. User Interface

- Grid met duidelijke aanduiding van muren, spelers en obstakels.
- Beurtvolgorde en AP meter per speler.
- Knoppen voor vaardigheden en acties, en timers en cooldowns etc, en ook uitleg.
- HUD die het gekozen thema past.

---

## 9. Technical Specification

| Aspect       | Specificatie                                   |
|--------------|-------------------------------------------------|
| Engine       | Monogame                                        |
| Platform     | PC                                          |
| Input        | Muis en toetsenbord                             |
| Versiebeheer | GitLab Repo                               |

---

## 10. Development Roadmap


---

## 11. Team Overview

| Naam     | Verantwoordelijkheid         |
|----------|------------------------------|
| Jacob    |       |
| Asia     | Start en Eindscherm
| Jelle    | UI, Scrum Master
| Tristan  | Grid
| Max      | Concept art, visuele stijl   |

---

## 12. Sketches and Paper Prototype

- Paper Protype: Op het veld is de grid te zien met daarop 2 spelers, muren die geplaatst kunnen worden en een meer in het midden van het veld. Het meer is een van de geplande variaties voor het speelveld.
![Paper Prototype](paper prototype b4.jpeg)

- Concept Art: Dit is een impressie van de sfeer van de game. Het thema is duidelijk vormgegeven en verschillende ideeën komen terug in de concept art, zoals het plaatsen van de muren en de verschillende natuurlijke obstakels.
![wizardgame.png](wizardgame.png)





---

## 13. Design Pillars

- Strategy
Als speler maak je keuzes die zowel jouw eigen als de komende beurten van de tegenstander zullen beinvloeden. Hierdoor blijft de game altijd spannend en is elke game net anders. Door dat er wel bepaalde regels zijn geeft het spelers ook de ruimte om beter te worden of nieuwe strategien te ontdekken.
- Toegankelijkheid
De game is op verschillende manieren toegankelijk. We kiezen ervoor om alles met de muis, waardoor je geen extra controller nodig hebt of moet weten wat welke knop op het toetsenbord doet. Hierdoor is het makkelijk speelbaar, ook voor casual gamers. Ook geeft de UI duidelijk aan welke opties je hebt voor je volgende actie. De basisregels van de game zijn erg makkelijk om te begrijpen, maar bieden wel genoeg ruimte voor experimentatie en nieuwe strategieen. Ten slotte zijn de games niet erg lang en zit je niet voor een langere periode vast aan het spel.
- Fantasie
Onze game moet tot de verbeelding spreken. Ongeacht wat het thema is moet het tot de verbeelding spreken en de spelers mee nemen in de game omgeving. 


## 14. References & Inspiration

- *Quoridor* (bordspel) – basismechaniek
- *Wesnoth*, *Fire Emblem* – strategische karakterinteractie
- *Schaken* – voor beweging/logica
- Online Quoridor – competitief rangsysteem
- [GTA GDD](https://www.gamedevs.org/uploads/grand-theft-auto.pdf)
- [Bioshock Pitch Document](https://videogamecreation.fr/wp-content/uploads/2020/02/Irrational_Games_Bioshock_Pitch.pdf)
- [Diablo Pitch Document](http://www.graybeardgames.com/download/diablo_pitch.pdf)

---
