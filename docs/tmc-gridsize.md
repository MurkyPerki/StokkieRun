### Think
Ons spel draait dus om wie het eerst aan de overkant is. Hierbij kan de speler elke beurt kiezen tussen het plaatsen van een muur of orthogonaal een stap zetten. Orgineel moest de grid 8x8 zijn en waren onze muurtjes ook 1 tile breed in plaats van 2. Aangezien we de keuze hadden gemaakt om de muurtjes 2 tiles breed te maken, kwamen we tot de conclusie dat de grid ook een oneven getal moest zijn. Dit komt omdat als een grid een even getal is, dan zou je een speler te makkelijk kunnen insluiten want bij 8x8 kunnen er exact 4 muurtjes naast elkaar verticaal en horizontaal.

Ons grid is nu dus 9x9, maar we zijn er ontevreden over. Dit komt omdat naar onze mening een potje veel te lang duurt om je aandacht te blijven houden. Oorspronkelijk waren we van plan om nog dingen toe te voegen als power-ups en tiles waar je niet op zou kunnen bewegen of een muurtje plaatsen (in de vorm van een berg of meer bijvoorbeeld). Door tijdsnood hebben we de lat wat lager gelegd door te besluiten om dit niet te doen. Wij vinden nu wel dat een potje dus te lang duurt, omdat er geen unieke features meer zijn. We weten niet of onze doelgroep hetzelfde denkt, dus wil ik in deze tmc-cyclus testen of de grid inderdaad te groot is, en hoe groot de grid moet zijn zodat een potje niet te lang duurt.

### Make
Onze make gaat over de manier hoe we dit willen testen. Hiervoor hebben we de volgende dingen nodig:

- Een werkend en speelbaar prototype (voor 2 spelers).

- Een laptop met het project zodat het daadwerkelijk gespeeld kan worden.

Dit hebben we in ieder geval al.

Ik moet testen hoelang een potje gemiddeld duurt in ons huidige 9x9 grid. Daarna moet ik kijken of mensen dit ook echt te lang vinden duren. Zo ja, dan moet ik onderzoeken hoe klein de grid moet zijn zodat een potje ook korter duurt. 

Om de duur van een potje te verkleinen zou de grid kleiner gemaakt moeten worden. Voor een oneven aantal tiles (horizontaal en verticaal) zijn de enige opties 7x7, 5x5 en 3x3. We weten zeker dat 3x3 te klein is, dus de enige realistische opties zijn 7x7 en 5x5. 

Om de gemiddelde duur van een potje op een grid van 9x9 te vinden, voer ik een steekproef uit waarin ik 10 potjes speel tegen vrienden, klasgenoten of familie en houd ik de tijd bij. De totale tijd deel ik door 10 en dan heb ik de gemiddelde duur van 10 potjes. Om het kort te houden houd ik het bij 10 potjes. Na elk potje vraag ik aan de persoon of ze het te lang vonden duren.

Wij willen er zelf voor zorgen dat een potje maximaal vijf minuten duurt.

### Check
Om alles te kunnen testen moeten we natuurlijk ons spel af hebben. De online multiplayer hoeft er nog niet te zijn aangezien de duur van een potje lokaal gemeten kan worden.


