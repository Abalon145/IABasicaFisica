# Cambios al proyecto

## Objeto "Torre"

Objeto compuesto por un cilindro que actúa como base de la torreta y por un cañon, copiado de uno de los tanques.

Para darle la funcionalidad de un tanque estático que no se puede mover de su posición pero sí rotar se ha creado el script "TorretaController".

Se ha utilizado gran parte del código del tanque enemigo ("TanksNPCController") para el funcionamiento de la torreta. Se ha modificado la distancia horizontal utilizada para calcular el ángulo de disparo para tener en cuenta la diferencia en altura de la torreta (El cañon se encuentra a mayor altura).

## TanksPlayerController

No se si esto es parte de la entrega, pero he decidido citar este cambio por si acaso.

Al probar las distintas balas tanto en el jugador como en los NPCs, he visto que al utilizar la bala "ShellSimpleRigidBody" en el tanque jugador, estas no tienen velocidad alguna, caen directamente al suelo.
Para intentar arreglarlo he modificado el script "TanksPlayerController" y he modificado como se crean las balas que dispara el jugador creando una función que se llama cada vez que el jugador pulse el botón de disparo (shootBullet)