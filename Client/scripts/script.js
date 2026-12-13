const API_BASE_URL =
  "https://hollowmind-api.delightfulpond-a963789f.eastus.azurecontainerapps.io/api/game";

const inputState = {
  left: false,
  right: false,
  jump: false,
  attack: false,
};
const movementSpeed = 250;
const gravity = 1000;
const jumpPower = 550;

const playerRange = 130;
const gAttackRange = 90;
const gAttackVerticalRange = 80;
const sAttackRange = 120;
const sAttackVerticalRange = 80;

const animationFrameDuration = 0.1;
const idleRow = 0;
const attackRow = 1;
const jumpRow = 2;
const enemyAttackRow = 1;
const enemyJumpRow = 2;
const goblinPatrolDistance = 140;
const goblinPatrolSpeed = 80;
const knightDrawWidth = 120;
const knightDrawHeight = 120;
const knightDrawOffsetX = -20;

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
  facing: -1,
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
let levelData = { platforms: [], enemies: [] };

let enemyVisuals = [];

let gameState = null;

let previousTimestamp = 0;

document.addEventListener("DOMContentLoaded", () => {
  document
    .querySelector("#start-game-button")
    .addEventListener("click", startGame);
  document.querySelector("#attack").addEventListener("click", (e) => {
    startPlayerAttack();
  });
  document.querySelector("#restart").addEventListener("click", resetGame);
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
  initializeEnemyVisuals();
  updatePlayerStatus();
  updateGameStatus();
  console.log(`Game State: ${gameState}`);
  drawFrame();
  requestAnimationFrame(gameLoop);
}

function initializeEnemyVisuals() {
  enemyVisuals = [];
  levelData.enemies.forEach((enemy, index) => {
    const isGoblin = index < 2;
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
      patrolMinX: enemy.xPosition - goblinPatrolDistance,
      patrolMaxX: enemy.xPosition + goblinPatrolDistance,
      patrolDirection: 1,
      patrolSpeed: goblinPatrolSpeed,
      facing: isGoblin ? 1 : -1,
    });
  });
}

function updatePlayerStatus() {
  let status = document.querySelector("#player-status");
  let playerStatus = `${gameState.player.name} health: ${gameState.player.health}/ ${gameState.player.maxHealth} | Lives: ${gameState.player.lives}`;
  status.textContent = playerStatus;
}

async function sendAction(action) {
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
    updateGameStatus();
    console.log(gameResult.message);
  } catch (error) {
    console.log("There is an error in the sendAction catch block.");
  }
}

async function resetGame() {
  const response = await fetch(API_BASE_URL + "/reset", {
    method: "POST",
  });
  gameState = await response.json();
  levelData.platforms = gameState.platforms;
  levelData.enemies = gameState.enemies;
  initializeEnemyVisuals();
  playerVisual.x = 80;
  playerVisual.y = 330;
  playerVisual.velocityX = 0;
  playerVisual.velocityY = 0;
  playerVisual.isGrounded = false;
  playerVisual.animationRow = idleRow;
  playerVisual.animationFrame = 0;
  playerVisual.animationTimer = 0;
  playerVisual.isAttacking = false;
  playerVisual.facing = -1;
  camera.x = 0;
  previousTimestamp = 0;
  updatePlayerStatus();
  updateGameStatus();
  drawFrame();
}

function updateGameStatus() {
  const status = document.querySelector("#game-status");
  if (!status || !gameState) return;

  if (gameState.gameWon) {
    status.textContent = "You defeated all three enemies!";
  } else if (gameState.gameOver) {
    status.textContent = "Game over. Press Restart to try again.";
  } else {
    status.textContent = "Defeat the Goblins and Skeleton.";
  }
}

function updateInput(event, isPressed) {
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
  if (playerVisual.isAttacking || !gameState) return;

  const targetIndex = levelData.enemies.findIndex((enemy) => enemy.alive);
  const targetVisual = enemyVisuals[targetIndex];

  if (!targetVisual) return;

  const playerCenter = playerVisual.x + 80 / 2;
  const enemyCenter = targetVisual.x + 70 / 2;
  const distanceToTarget = Math.abs(enemyCenter - playerCenter);

  playerVisual.isAttacking = true;
  playerVisual.animationRow = attackRow;
  playerVisual.animationFrame = 0;
  playerVisual.animationTimer = 0;

  if (distanceToTarget <= playerRange) {
    sendAction("attack");
  } else {
    console.log("The enemy is out of sword range.");
  }
}

function updatePlayer(deltaTime) {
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
    inputState.jump = false;
    playerVisual.animationRow = jumpRow;
    playerVisual.animationFrame = 0;
    playerVisual.animationTimer = 0;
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
  if (playerVisual.velocityX < 0) {
    playerVisual.facing = -1;
  } else if (playerVisual.velocityX > 0) {
    playerVisual.facing = 1;
  }

  if (!playerVisual.isAttacking) {
    if (!playerVisual.isGrounded) {
      playerVisual.animationRow = jumpRow;
      playerVisual.animationTimer += deltaTime;
      if (
        playerVisual.animationTimer >= animationFrameDuration &&
        playerVisual.animationFrame < 5
      ) {
        playerVisual.animationTimer = 0;
        playerVisual.animationFrame += 1;
      }
    } else if (playerVisual.velocityX !== 0) {
      playerVisual.animationRow = idleRow;
      playerVisual.animationTimer += deltaTime;
      if (playerVisual.animationTimer >= animationFrameDuration) {
        playerVisual.animationTimer = 0;
        playerVisual.animationFrame = (playerVisual.animationFrame + 1) % 6;
      }
    } else {
      playerVisual.animationRow = idleRow;
      playerVisual.animationFrame = 0;
      playerVisual.animationTimer = 0;
    }
  }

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
  let playerWidth = 80;
  let playerHeight = 120;
  let enemyWidth = 70;
  let enemyCollisionHeight = 40;
  levelData.enemies.forEach((enemy, index) => {
    let visualEnemy = enemyVisuals[index];
    if (enemy.alive) {
      if (index < 2 && !visualEnemy.isAttacking) {
        visualEnemy.x +=
          visualEnemy.patrolDirection * visualEnemy.patrolSpeed * deltaTime;

        if (visualEnemy.x >= visualEnemy.patrolMaxX) {
          visualEnemy.x = visualEnemy.patrolMaxX;
          visualEnemy.patrolDirection = -1;
        } else if (visualEnemy.x <= visualEnemy.patrolMinX) {
          visualEnemy.x = visualEnemy.patrolMinX;
          visualEnemy.patrolDirection = 1;
        }

        visualEnemy.facing = visualEnemy.patrolDirection === 1 ? 1 : -1;
      }

      if (visualEnemy.isAttacking) {
        visualEnemy.animationRow = enemyAttackRow;
        visualEnemy.animationTimer += deltaTime;
        if (visualEnemy.animationTimer >= animationFrameDuration) {
          visualEnemy.animationTimer = 0;
          visualEnemy.animationFrame += 1;
        }
        if (visualEnemy.animationFrame > 5) {
          visualEnemy.isAttacking = false;
          visualEnemy.animationRow = idleRow;
          visualEnemy.animationFrame = 0;
        }
      } else if (visualEnemy.isJumping) {
        visualEnemy.animationRow = enemyJumpRow;
        visualEnemy.animationTimer += deltaTime;
        if (visualEnemy.animationTimer >= animationFrameDuration) {
          visualEnemy.animationTimer = 0;
          visualEnemy.animationFrame = Math.min(
            visualEnemy.animationFrame + 1,
            5,
          );
        }
      } else {
        visualEnemy.animationRow = idleRow;
        visualEnemy.animationTimer += deltaTime;
        if (visualEnemy.animationTimer >= animationFrameDuration) {
          visualEnemy.animationTimer = 0;
          visualEnemy.animationFrame =
            (visualEnemy.animationFrame + 1) % 6;
        }
      }
      if (visualEnemy.attackCooldown > 0) {
        visualEnemy.attackCooldown -= deltaTime;
      } else if (visualEnemy.attackCooldown < 0) {
        visualEnemy.attackCooldown = 0;
      }
      let playerCenter = playerVisual.x + playerWidth / 2;
      let playerCenterY = playerVisual.y + playerHeight / 2;
      let enemyCenter = visualEnemy.x + enemyWidth / 2;
      let enemyCenterY = visualEnemy.y + enemyCollisionHeight / 2;
      let enemyDistance = Math.abs(enemyCenter - playerCenter);
      let enemyVerticalDistance = Math.abs(enemyCenterY - playerCenterY);

      if (index == 2) {
        if (
          enemyDistance <= sAttackRange &&
          enemyVerticalDistance <= sAttackVerticalRange &&
          visualEnemy.attackCooldown <= 0
        ) {
          sendAction("skeleton-attack");
          visualEnemy.isAttacking = true;
          visualEnemy.animationRow = enemyAttackRow;
          visualEnemy.animationFrame = 0;
          visualEnemy.animationTimer = 0;
          visualEnemy.attackCooldown = 1;
        }
      } else if (
        enemyDistance <= gAttackRange &&
        enemyVerticalDistance <= gAttackVerticalRange &&
        visualEnemy.attackCooldown <= 0
      ) {
        sendAction("goblin-attack");
        visualEnemy.isAttacking = true;
        visualEnemy.animationRow = enemyAttackRow;
        visualEnemy.animationFrame = 0;
        visualEnemy.animationTimer = 0;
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
      skeletonVisual.isAttacking = false;
      skeletonVisual.animationRow = enemyJumpRow;
      skeletonVisual.animationFrame = 0;
      skeletonVisual.animationTimer = 0;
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
            skeletonVisual.animationRow = idleRow;
            skeletonVisual.animationFrame = 0;
            skeletonVisual.animationTimer = 0;
          }
        }
      });
    }
  }
}

function drawFrame() {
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
    let knightScreenX =
      playerVisual.x - camera.x + knightDrawOffsetX;
    let knightScreenY = playerVisual.y - camera.y;
    let sourceX = playerVisual.animationFrame * 256;
    let sourceY = playerVisual.animationRow * 256;
    context.save();
    if (playerVisual.facing === 1) {
      context.translate(knightScreenX + knightDrawWidth, knightScreenY);
      context.scale(-1, 1);
      context.drawImage(
        knight.image,
        sourceX,
        sourceY,
        256,
        256,
        0,
        0,
        knightDrawWidth,
        knightDrawHeight,
      );
    } else {
      context.drawImage(
        knight.image,
        sourceX,
        sourceY,
        256,
        256,
        knightScreenX,
        knightScreenY,
        knightDrawWidth,
        knightDrawHeight,
      );
    }
    context.restore();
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

    context.save();
    if (visualEnemy.facing === 1) {
      context.translate(enemyScreenX + enemyWidth, enemyScreenY);
      context.scale(-1, 1);
      context.drawImage(
        enemyImage,
        visualEnemy.animationFrame * 256,
        visualEnemy.animationRow * 256,
        256,
        256,
        0,
        0,
        enemyWidth,
        enemyHeight,
      );
    } else {
      context.drawImage(
        enemyImage,
        visualEnemy.animationFrame * 256,
        visualEnemy.animationRow * 256,
        256,
        256,
        enemyScreenX,
        enemyScreenY,
        enemyWidth,
        enemyHeight,
      );
    }
    context.restore();
  });
}

function gameLoop(timestamp) {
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
