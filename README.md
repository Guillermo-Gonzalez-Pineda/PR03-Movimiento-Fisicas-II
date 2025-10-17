# PR03-Movimiento-Fisicas-II

### Situación 1
Plano y esfera solo con Collider; cubo con Rigidbody.
El cubo cae y colisiona con el plano, la esfera permanece quieta.

![demo](Gifs/Situacion1.gif)



### Situación 2
Plano estático (solo Collider). Cubo y esfera con Rigidbody (dinámicos).  
Ambos caen por gravedad y colisionan con el plano.

![demo](Gifs/S2.gif)



### Situación 3
Plano estático (solo Collider). Cubo dinámico (Rigidbody). Esfera cinemática (Rigidbody con Is Kinematic).
El cubo cae y colisiona; la esfera no responde a la gravedad ni a fuerzas.

![demo](Gifs/S3.gif)



### Situación 4
Plano, cubo y esfera con **Rigidbody**. El plano está bloqueado (no cae), y cubo/esfera caen por gravedad y colisionan con él.

![demo](Gifs/S4.gif)



### Situación 5
Plano, cubo y esfera físicos (como S4), pero la esfera tiene **masa 10×** el cubo.
Se observa mayor inercia en la esfera y el cubo sale más desplazado al colisionar.

![demo](Gifs/S5.gif)




### Situación 6
Plano, cubo y esfera con Rigidbody.  
La esfera tiene **masa 100×** la del cubo; al caer apenas se altera mientras el cubo es expulsado con fuerza.

![demo](Gifs/S6.gif)




### Situación 7
Plano, cubo y esfera con Rigidbody. A la **esfera** se le aplica un **Physic Material** con fricción alta.
Se observa menor deslizamiento tras el impacto (agarre elevado).

![demo](Gifs/S7.gif)




### Situación 8
Plano y cubo físicos (con Rigidbody). **Esfera sin Rigidbody y con Is Trigger** en su Collider.
La esfera **atraviesa** objetos: no hay colisión física (solo detección tipo trigger si hubiera script).

![demo](Gifs/S8.gif)


### Situación 9
**Qué ocurre:** La esfera **está simulada por la física** (le afecta la gravedad y tiene velocidad), **pero no colisiona físicamente** con el resto: **atraviesa** el cubo y el plano **sin detenerse**.  
En lugar de choque, se producirían **eventos de trigger** (`OnTriggerEnter/Stay/Exit`) al cruzar otros colliders (si hubiera script). El cubo sí colisiona con el plano como en los casos anteriores. 




## Ejercicio 1 — Movimiento del jugador con físicas

Implementación de un **movimiento controlado por físicas** usando `Rigidbody` y `FixedUpdate`.  
El jugador responde a las teclas **WASD** aplicando fuerzas, respetando el motor físico.  
Se han bloqueado las rotaciones en X/Z para evitar vuelcos y se limita la velocidad máxima.

![Ver GIF — Ejercicio 1](Gifs/Ejercicio_1.gif)

---

## Ejercicio 2 — Colisiones y cambio de color del jugador

El **Player** detecta colisiones reales mediante `OnCollisionEnter` y `OnCollisionExit`.  
Mientras haya contacto con objetos de la capa **Enemy**, el color del jugador cambia.  
Cuando deja de colisionar, recupera su color original.

![Ver GIF — Ejercicio 2](Gifs/Ejercicio_2.gif)

---

## Ejercicio 3 — Zonas trigger: efectos y daño

Se crean dos zonas con colliders en modo **Is Trigger**:  
- Una cambia el color del jugador al entrar y salir (efecto visual).  
- Otra inflige **daño** sumando puntos a una variable de salud.  
Los eventos se gestionan con `OnTriggerEnter` y `OnTriggerExit`.

![Ver GIF — Ejercicio 3](Gifs/Ejercicio_3.gif)

---

## Ejercicio 4 — Capas y matriz de colisiones

Se definen tres capas personalizadas en **Tags and Layers**:  
- `Player`  
- `Enemy`  
- `Collectible`  

En **Edit → Project Settings → Physics**, se configura la **Layer Collision Matrix** para:  
- `Enemy` colisiona solo con `Player` y el entorno (*Default*).  
- `Collectible` no colisiona físicamente con nada, pero detecta al `Player` vía `OnTriggerEnter`.

Esto optimiza el rendimiento y evita choques no deseados entre objetos que no deben interactuar.

![Ver GIF — Ejercicio 4](Gifs/Ejercicio_4.gif)

---

## Ejercicio 5 — Materiales físicos y lanzamiento de proyectiles

Se crean tres **Physic Materials** distintos:
- `PM_Slippery`: fricción casi nula → la bola se desliza.  
- `PM_Rough`: fricción alta → la bola se detiene rápido.  
- `PM_Bouncy`: alto rebote → la bola rebota al impactar.

Un **lanzador (Launcher)** instancia una esfera con `Rigidbody` y aplica un **impulso físico (`AddForce`)** al presionar **X**.  
Cada superficie responde según su material físico, mostrando diferencias de fricción y restitución.

![Ver GIF — Ejercicio 5](Gifs/Ejercicio_5v2.gif)

---