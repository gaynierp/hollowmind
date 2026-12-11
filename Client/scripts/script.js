// STEPS:
// 1. Keep the API address in one constant.
// 2. Use `${API_BASE_URL}/start`, `/state`, `/action`, and `/reset` below.
// 3. Change this one value when the backend is deployed to another address.
const API_BASE_URL = "http://localhost:5275/api/game";

// STEPS:
// 1. Set a property to true on keydown and false on keyup.
// 2. Read these values inside updatePlayer every animation frame.
// 3. Keep movement local so the game does not wait for an API response every frame.
const inputState = {
  left: false,
  right: false,
  jump: false,
  attack: false,
};
const movementSpeed = 250;
const gravity = 1000;
const jumpPower = 550;

const gAttackRange = 90;
const sAttackRange = 120;

const animationFrameDuration = 0.1;
const idleRow = 0;
const attackRow = 1;

// STEPS:
// 1. Use x and y for the Knight's canvas position.
// 2. Use velocityX for left/right movement.
// 3. Use velocityY for gravity and jumping.
// 4. Set isGrounded to true only when the Knight is standing on a platform.
const playerVisual = {
  x: 80,
  y: 330,
  velocityX: 0,
  velocityY: 0,
  isGrounded: false,
  animationRow: 0,
  animationFrame: 0,
  animationTimer: 0,
  isAttacking: false,
};

const camera = {
  x: 0,
  y: 0,
  width: 960,
  height: 540,
};

const knight = {
  image: new Image(),
};
knight.image.src = "images/knight-spritesheet.png";

// Enemies
const greenGoblin = {
  image: new Image(),
};
greenGoblin.image.src = "images/enemies/goblin-green-spritesheet.png";
const redGoblin = {
  image: new Image(),
};
redGoblin.image.src = "images/enemies/goblin-crimson-spritesheet.png";
const skeleton = {
  image: new Image(),
};
skeleton.image.src = "images/enemies/skeleton-spritesheet.png";

// Image objects, Background and platforms
const backgroundImg = {
  image: new Image(),
};
backgroundImg.image.src = "images/hollowmind-background.png";

const groundImg = {
  image: new Image(),
};
groundImg.image.src = "images/platforms/platform-ground.png";
const mediumImg = {
  image: new Image(),
};
mediumImg.image.src = "images/platforms/platform-medium.png";
const smallImg = {
  image: new Image(),
};
smallImg.image.src = "images/platforms/platform-small.png";
// STEPS:
// 1. Copy platform data from the C# game-state response into levelData.
// 2. Copy the three enemy records into levelData.enemies.
// 3. Keep visual x/y positions in JavaScript because movement is real-time.
let levelData = { platforms: [], enemies: [] };

let enemyVisuals = [];

let gameState = null;

let previousTimestamp = 0;

document.addEventListener("DOMContentLoaded", () => {
  // STEPS:
  // 1. Find #start-game-button, #game-screen, #game-canvas, and the status elements.
  // 2. Add keydown and keyup listeners that call updateInput(event, true/false).
  // 3. Add a click listener to the one Knight start button that calls startGame().
  // 4. Add a sword-slash and restart button listener here.
  // 5. Start the loop with window.requestAnimationFrame(gameLoop).
  document
    .querySelector("#start-game-button")
    .addEventListener("click", startGame);
  drawPlaceholder();
  document.querySelector("#attack").addEventListener("click", (e) => {
    startPlayerAttack();
  });
  document.addEventListener("keydown", (e) => {
    if (e.code == "Space") {
      if (e.repeat == false) {
        e.preventDefault();
        startPlayerAttack();
      }
    }
  });
  document.addEventListener("keydown", (e) => {
    updateInput(e, true);
  });
  document.addEventListener("keyup", (e) => {
    updateInput(e, false);
  });
});

async function startGame() {
  // STEPS:
  // 1. Call fetch(`${API_BASE_URL}/start`, { method: "POST" }).
  // 2. Await response.json() and save it in gameState.
  // 3. Show #game-screen and hide #character-selection.
  // 4. Draw the returned level and update the status elements.
  const start = await fetch(API_BASE_URL + "/start", {
    method: "POST",
  });
  if (!start.ok) {
    console.log("There was an error starting");
  }
  gameState = await start.json();
  document.querySelector("#character-selection").hidden = true;
  document.querySelector("#game-screen").hidden = false;
  levelData.platforms = gameState.platforms;
  levelData.enemies = gameState.enemies;
  enemyVisuals = [];
  levelData.enemies.forEach((enemy) => {
    enemyVisuals.push({
      x: enemy.xPosition,
      y: enemy.yPosition,
      velocityY: 0,
      isJumping: false,
      attackCooldown: 0,
      animationRow: 0,
      animationFrame: 0,
      animationTimer: 0,
      isAttacking: false,
    });
  });
  updatePlayerStatus();
  console.log(`Game State: ${gameState}`);
  drawFrame();
  requestAnimationFrame(gameLoop);
}

function updatePlayerStatus() {
  let status = document.querySelector("#player-status");
  let playerStatus = `${gameState.player.name} health: ${gameState.player.health}/ ${gameState.player.maxHealth} | Lives: ${gameState.player.lives}`;
  status.textContent = playerStatus;
}

async function sendAction(action) {
  // STEPS:
  // 1. Create a request body with JSON.stringify({ action: action }).
  // 2. Call fetch(`${API_BASE_URL}/action`, { method: "POST", headers, body }).
  // 3. Await the JSON response and replace gameState with it.
  // 4. Send "attack" for the Knight's sword slash, but never send movement every frame.
  //   I had AI help me with this
  try {
    const response = await fetch(API_BASE_URL + "/action", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        action: action,
      }),
    });
    if (!response.ok) {
      console.log("This is an error in the senAction method.");
    }

    const gameResult = await response.json();
    gameState = gameResult.state;
    levelData.enemies = gameState.enemies;
    updatePlayerStatus();
    console.log(gameResult.message);
  } catch (error) {
    console.log("There is an error in the sendAction catch block.");
  }
}

async function resetGame() {
  // STEPS:
  // 1. Call fetch(`${API_BASE_URL}/reset`, { method: "POST" }).
  // 2. Save the returned JSON as gameState.
  // 3. Put playerVisual back at the starting x and y values.
  // 4. Clear any win or lose message and redraw the level.
}

function updateInput(event, isPressed) {
  // STEPS:
  // 1. Map ArrowLeft or KeyA to inputState.left.
  // 2. Map ArrowRight or KeyD to inputState.right.
  // 3. Map Space or ArrowUp to inputState.jump.
  // 4. Map KeyF or another key to inputState.attack.
  // 5. Call event.preventDefault() for keys that would scroll the page.
  let direction = event.code;
  if (direction == "ArrowLeft" || direction == "KeyA") {
    event.preventDefault();
    inputState.left = isPressed;
  } else if (direction == "ArrowRight" || direction == "KeyD") {
    event.preventDefault();
    inputState.right = isPressed;
  }
  if (direction == "ArrowUp" || direction == "KeyW") {
    event.preventDefault();
    inputState.jump = isPressed;
  }
}

function startPlayerAttack() {
  if (!playerVisual.isAttacking) {
    playerVisual.isAttacking = true;
    playerVisual.animationRow = attackRow;
    playerVisual.animationFrame = 0;
    playerVisual.animationTimer = 0;
    sendAction("attack");
  }
}

function updatePlayer(deltaTime) {
  // STEPS:
  // 1. Change velocityX based on left and right input.
  // 2. Change x using velocityX multiplied by deltaTime.
  // 3. Add gravity to velocityY and change y using velocityY multiplied by deltaTime.
  // 4. If jump is pressed while grounded, give velocityY a negative jump value.
  // 5. Check the Knight rectangle against every platform rectangle.
  // 6. Stop downward movement and set isGrounded when landing on a platform.
  // 7. If the Knight touches an enemy, use the sword-slash input or send an enemy attack.
  if (playerVisual.isAttacking) {
    playerVisual.animationTimer += deltaTime;
    if (playerVisual.animationTimer >= animationFrameDuration) {
      playerVisual.animationTimer = 0;
      playerVisual.animationFrame += 1;
    }
    if (playerVisual.animationFrame > 5) {
      playerVisual.animationRow = idleRow;
      playerVisual.animationFrame = 0;
      playerVisual.animationTimer = 0;
      playerVisual.isAttacking = false;
    }
  }

  const playerWidth = 80;
  const playerHeight = 120;
  let previousBottom = playerVisual.y + playerHeight;
  let wasGrounded = playerVisual.isGrounded;
  playerVisual.isGrounded = false;
  if (inputState.jump && wasGrounded == true) {
    playerVisual.velocityY = -jumpPower;
  }

  playerVisual.velocityY += gravity * deltaTime;
  playerVisual.y += playerVisual.velocityY * deltaTime;
  let currentBottom = playerVisual.y + playerHeight;
  levelData.platforms.forEach((platform) => {
    if (
      playerVisual.x < platform.xPosition + platform.width &&
      platform.xPosition < playerVisual.x + playerWidth
    ) {
      if (
        playerVisual.velocityY >= 0 &&
        previousBottom <= platform.yPosition &&
        currentBottom >= platform.yPosition
      ) {
        playerVisual.velocityY = 0;
        playerVisual.isGrounded = true;
        playerVisual.y = platform.yPosition - playerHeight;
      }
    }
  });
  if (inputState.left && !inputState.right) {
    playerVisual.velocityX = -movementSpeed;
  } else if (inputState.right && !inputState.left) {
    playerVisual.velocityX = movementSpeed;
  } else {
    playerVisual.velocityX = 0;
  }
  playerVisual.x += playerVisual.velocityX * deltaTime;
  if (playerVisual.x < 0) {
    playerVisual.x = 0;
  }
  if (playerVisual.x > 2320) {
    playerVisual.x = 2320;
  }
  camera.x = playerVisual.x + playerWidth / 2 - camera.width / 2;
  if (camera.x < 0) {
    camera.x = 0;
  } else if (camera.x > 2400 - camera.width) {
    camera.x = 1440;
  }
}

function updateEnemies(deltaTime) {
  // STEPS:
  // 1. Loop through the three enemies in levelData.enemies.
  // 2. Move or animate each enemy locally on the canvas.
  // 3. Check whether an enemy touches the Knight.
  // 4. Call sendAction("enemy-attack") only when the collision rule says it should attack.

  let playerWidth = 80;
  let enemyWidth = 70;
  let enemyCollisionHeight = 40;
  levelData.enemies.forEach((enemy, index) => {
    let visualEnemy = enemyVisuals[index];
    if (enemy.alive) {
      visualEnemy.animationTimer += deltaTime;
      if (visualEnemy.animationTimer >= animationFrameDuration) {
        visualEnemy.animationTimer = 0;
        visualEnemy.animationFrame += 1;
      }
      if (visualEnemy.animationFrame > 5) {
        visualEnemy.animationRow = idleRow;
        visualEnemy.animationFrame = 0;
        visualEnemy.animationTimer = 0;
      }
      if (visualEnemy.attackCooldown > 0) {
        visualEnemy.attackCooldown -= deltaTime;
      } else if (visualEnemy.attackCooldown < 0) {
        visualEnemy.attackCooldown = 0;
      }
      let playerCenter = playerVisual.x + playerWidth / 2;
      let enemyCenter = visualEnemy.x + enemyWidth / 2;
      let enemyDistance = Math.abs(enemyCenter - playerCenter);

      if (index == 2) {
        if (enemyDistance <= sAttackRange && visualEnemy.attackCooldown <= 0) {
          sendAction("skeleton-attack");
          visualEnemy.attackCooldown = 1;
        }
      } else if (
        enemyDistance <= gAttackRange &&
        visualEnemy.attackCooldown <= 0
      ) {
        sendAction("goblin-attack");
        visualEnemy.attackCooldown = 1;
      }
    }
  });

  let skeletonData = levelData.enemies[2];
  let skeletonVisual = enemyVisuals[2];
  if (skeletonData.alive) {
    let distance = Math.abs(playerVisual.x - skeletonVisual.x);
    let skeletonTriggerDistance = 250;
    if (distance <= skeletonTriggerDistance && !skeletonVisual.isJumping) {
      skeletonVisual.isJumping = true;
      let enemyJumpPower = 450;
      skeletonVisual.velocityY = -enemyJumpPower;
    }
    if (skeletonVisual.isJumping) {
      let worldPosition = skeletonVisual.x - playerVisual.x;
      let jumpSpeed = 180;
      if (worldPosition > 0) {
        skeletonVisual.x -= jumpSpeed * deltaTime;
      } else if (worldPosition < 0) {
        skeletonVisual.x += jumpSpeed * deltaTime;
      }

      let previousBottom = skeletonVisual.y + enemyCollisionHeight;
      skeletonVisual.velocityY += gravity * deltaTime;
      skeletonVisual.y += skeletonVisual.velocityY * deltaTime;
      let currentBottom = skeletonVisual.y + enemyCollisionHeight;
      levelData.platforms.forEach((platform) => {
        if (
          skeletonVisual.x < platform.xPosition + platform.width &&
          skeletonVisual.x + enemyWidth > platform.xPosition
        ) {
          if (
            skeletonVisual.velocityY >= 0 &&
            previousBottom <= platform.yPosition &&
            currentBottom >= platform.yPosition
          ) {
            skeletonVisual.y = platform.yPosition - enemyCollisionHeight;
            skeletonVisual.velocityY = 0;
            skeletonVisual.isJumping = false;
          }
        }
      });
    }
  }
}

function drawFrame() {
  // STEPS:
  // 1. Call clearRect to remove the previous frame.
  // 2. Draw the dark-fantasy background.
  // 3. Loop through the platforms and choose the correct platform image.
  // 4. Convert each platform's world position into screen coordinates.
  // 5. Draw visible platform images, or use rectangles while images load.
  // 6. Draw the Knight at playerVisual.x and playerVisual.y.
  // 7. Draw each living enemy at its local visual position.
  // 8. Draw a win or lose overlay when gameState.gameWon or gameState.gameOver is true.
  let canvas = document.querySelector("#game-canvas");
  let context = canvas.getContext("2d");
  context.clearRect(0, 0, canvas.width, canvas.height);
  if (
    backgroundImg.image.complete == true &&
    backgroundImg.image.naturalWidth > 0
  ) {
    context.drawImage(backgroundImg.image, 0, 0, 960, 540);
  } else {
    context.fillStyle = "#1b1825";
    context.fillRect(0, 0, canvas.width, canvas.height);
  }
  levelData.platforms.forEach((platform, index) => {
    let platformImage;

    if (index === 0) {
      platformImage = groundImg.image;
    } else if (index === 1) {
      platformImage = mediumImg.image;
    } else if (index === 2) {
      platformImage = smallImg.image;
    }

    if (!platformImage) return;

    const screenX = platform.xPosition - camera.x;
    const screenY = platform.yPosition - camera.y;
    const isVisible =
      screenX + platform.width >= 0 &&
      screenX <= canvas.width &&
      screenY + platform.height >= 0 &&
      screenY <= canvas.height;

    if (!isVisible) return;

    if (platformImage.complete && platformImage.naturalWidth > 0) {
      context.drawImage(
        platformImage,
        screenX,
        screenY,
        platform.width,
        platform.height,
      );
    } else {
      context.fillStyle = "#59424f";
      context.fillRect(screenX, screenY, platform.width, platform.height);
    }
  });
  if (knight.image.complete == true && knight.image.naturalWidth > 0) {
    let knightScreenX = playerVisual.x - camera.x;
    let knightScreenY = playerVisual.y - camera.y;
    let sourceX = playerVisual.animationFrame * 256;
    let sourceY = playerVisual.animationRow * 256;
    context.drawImage(
      knight.image,
      sourceX,
      sourceY,
      256,
      256,
      knightScreenX,
      knightScreenY,
      80,
      120,
    );
  }
  levelData.enemies.forEach((enemy, index) => {
    if (!enemy.alive) return;
    const visualEnemy = enemyVisuals[index];

    let enemyImage;
    if (index === 0) {
      enemyImage = greenGoblin.image;
    } else if (index === 1) {
      enemyImage = redGoblin.image;
    } else if (index === 2) {
      enemyImage = skeleton.image;
    }

    if (!enemyImage || !enemyImage.complete || enemyImage.naturalWidth === 0) {
      return;
    }

    const enemyWidth = 70;
    const enemyHeight = 100;
    const enemyCollisionHeight = 40;
    const enemyScreenX = visualEnemy.x - camera.x;
    const enemyScreenY =
      visualEnemy.y + enemyCollisionHeight - enemyHeight - camera.y;

    context.drawImage(
      enemyImage,
      visualEnemy.animationFrame * 256,
      0,
      256,
      256,
      enemyScreenX,
      enemyScreenY,
      enemyWidth,
      enemyHeight,
    );
  });
}

function gameLoop(timestamp) {
  // STEPS:
  // 1. Store the previous timestamp outside this function.
  // 2. Calculate deltaTime as the seconds between timestamps.
  // 3. Call updatePlayer(deltaTime).
  // 4. Call updateEnemies(deltaTime).
  // 5. Call drawFrame().
  // 6. Request the next frame with window.requestAnimationFrame(gameLoop).
  let deltaTime;
  if (previousTimestamp == 0) {
    previousTimestamp = timestamp;
    deltaTime = 0;
  } else {
    deltaTime = (timestamp - previousTimestamp) / 1000;
  }
  previousTimestamp = timestamp;
  updatePlayer(deltaTime);
  updateEnemies(deltaTime);
  drawFrame();
  window.requestAnimationFrame(gameLoop);
}

function drawPlaceholder() {
  // STEPS:
  // 1. Keep this temporary drawing code while building the game loop.
  // 2. Replace it with the real background, platform, Knight, and enemy drawing.
  // 3. Remove this function after drawFrame is working.
  const canvas = document.querySelector("#game-canvas");
  const context = canvas?.getContext("2d");
  if (!context) return;

  context.fillStyle = "#1b1825";
  context.fillRect(0, 0, canvas.width, canvas.height);
  context.fillStyle = "#f1e8d5";
  context.font = "24px sans-serif";
  context.fillText("Next step: draw the Hollowmind level", 30, 50);
}
