// TODO: Store the backend base URL in one place so it is easy to change later.
const API_BASE_URL = "http://localhost:5275/api/game";

// TODO: Store keyboard state and all smooth visual movement on the client.
const inputState = {
  left: false,
  right: false,
  jump: false,
  attack: false,
};

// TODO: Store the player position, velocity, and animation state locally.
const playerVisual = {
  x: 80,
  y: 400,
  velocityX: 0,
  velocityY: 0,
  isGrounded: false,
};

// TODO: Store platforms and visual enemy positions received from the backend.
let levelData = { platforms: [], enemies: [] };
let gameState = null;

document.addEventListener("DOMContentLoaded", () => {
  // TODO: Cache DOM elements and create character-selection buttons.
  // TODO: Add keyboard listeners for left, right, jump, attack, and stomp.
  // TODO: Add click/touch listeners for the character and game controls.
  // TODO: Start the requestAnimationFrame game loop.
  drawPlaceholder();
});

async function startGame(characterType) {
  // TODO: Send POST /start with JSON such as { characterType: "Knight" }.
  // TODO: Save the returned game state and switch to the game screen.
  console.log(`TODO: start game as ${characterType}`);
}

async function sendAction(action) {
  // TODO: Send only important actions such as attack and stomp to C#.
  // TODO: Do not send left/right/jump every frame; those stay local for smooth movement.
  console.log(`TODO: send action ${action}`);
}

async function resetGame() {
  // TODO: Send POST /reset and restore the local visual state.
}

function updateInput(event, isPressed) {
  // TODO: Map event.code values to inputState properties.
  // TODO: Prevent the browser from scrolling when gameplay keys are pressed.
}

function updatePlayer(deltaTime) {
  // TODO: Apply horizontal input and speed limits.
  // TODO: Apply gravity and jump velocity.
  // TODO: Check the player rectangle against each platform rectangle.
  // TODO: Detect an enemy touch and decide whether it is a stomp or a side collision.
}

function updateEnemies(deltaTime) {
  // TODO: Animate enemy visuals locally using the enemy data from C#.
  // TODO: Send an enemy attack action only when the local collision rule says it is needed.
}

function drawFrame() {
  // TODO: Clear the canvas.
  // TODO: Draw the background and level platforms.
  // TODO: Draw the player sprite or placeholder shape.
  // TODO: Draw active enemies.
  // TODO: Draw health, lives, and win/lose overlays.
}

function gameLoop(timestamp) {
  // TODO: Calculate deltaTime from the previous animation frame.
  // TODO: Call updatePlayer, updateEnemies, and drawFrame.
  window.requestAnimationFrame(gameLoop);
}

function drawPlaceholder() {
  // TODO: Remove this placeholder after the real drawing code is written.
  const canvas = document.querySelector("#game-canvas");
  const context = canvas?.getContext("2d");
  if (!context) return;

  context.fillStyle = "#1b1825";
  context.fillRect(0, 0, canvas.width, canvas.height);
  context.fillStyle = "#f1e8d5";
  context.font = "24px sans-serif";
  context.fillText("TODO: draw the Hollowmind level", 30, 50);
}

