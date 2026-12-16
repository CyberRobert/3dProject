# Nightmare Station
## Developers: Steven To, Christian Cate, Kristine Alba, Robert Pickell
CS583 - 3D Project (Group Project)

"Nightmare Station"

Robert Pickell - art / storyline / asset design
Steven To - level design / map design / asset management / music  
Christian Cate - UI / asset design
Kristine Alba - art / map design / storyline / asset design

### Description
Horror/Suspense based game, where anomalies are involved, in a subway train station. The gameplay will be you arriving at a train station, exploring the train station for anomalies and deciding if there are any or not; if you decide a certain number of times correctly, you will pass the game. If you are wrong, you are stuck in an infinite loop.

### Main Concept
You spawn in the last car of a train. The goal is to get back to your station to go home. But you need to have a keen eye to navigate the strange (or not) stations.\
At every stop, you leave the car and check the train station for any anomalies. Afterwards, you head back into the train, and a system window pops up asking if you found any anomalies. The window asks “What was the anomaly?” if answered yes then you are taken to a panel that asks how many you saw.
If you answer correctly, the screen fades to green, then onto the next station.\
If you answer incorrectly, the screen fades to red, then onto the next station.

### Storyline
You fall asleep on a train and wake up completely abandoned. The front windshield displays words telling you the train has automated stops, and you need to memorize these stations on your way back home. But something is strange about the stations, and you notice a timer. You find yourself stuck in an infinite loop of these stations until you find the pattern.

### Scene Management
4 scenes (blackout between scenes)\
  1 Main Menu (used to start the game)
    -Add an intro tint for players to select start or volume options
    -Add elevator music for intro; stop once game starts
  1 Scene to study the regular station
    -There's still a timer
    -Only normal objects
  1 Scene for the strange station
    -Will or will not have an anomaly
  1 scene for “You Escaped”, otherwise known as the win condition
    -In this scene, walk to a well-lit station and finally go up the stairs to indicate the player made it home

### Bonus
- Alternate win condition: Find the phone
- Alternate win condition: Find the true number or anomalies
