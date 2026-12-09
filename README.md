# Brick Breaker: Data Persistence

Unity Junior Programmer submission for **Manage Scene Flow and Data**. It's the starter brick-breaker game with a menu, a player name, and a best score that saves between sessions.

## Features

- Menu scene with name entry, Start, and Quit
- Player name carries into the game through a `DataManager` singleton
- Best score and the name that set it, shown in-game as `Best Score : Name : Score`
- Best score saved to JSON, so it's still there next launch

## How to play

Start from the **Menu** scene, enter a name, and hit Start. Press **Space** to launch the ball and use the **arrow keys** to move the paddle.
