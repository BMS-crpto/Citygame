'use strict';

// Validate and constrain client movement before it becomes shared world state.
// The server remains authoritative over the accepted position.
const WORLD_LIMIT = 2500;
const WALK_SPEED = 9.5;       // metres/second; generous for sprinting
const VEHICLE_SPEED = 75;     // metres/second; accommodates fast in-game vehicles
const MIN_STEP_SECONDS = 0.05;
const MAX_STEP_SECONDS = 0.5;
const POSITION_TOLERANCE = 1.25;

function applyPlayerMovement(player, message, now) {
  const x = Number(message && message.x);
  const z = Number(message && message.z);
  const yaw = Number(message && message.ry);

  if (!Number.isFinite(x) || !Number.isFinite(z) || !Number.isFinite(yaw)) return false;
  if (Math.abs(x) > WORLD_LIMIT || Math.abs(z) > WORLD_LIMIT) return false;

  const currentX = Number.isFinite(player.x) ? player.x : 0;
  const currentZ = Number.isFinite(player.z) ? player.z : 0;
  const previousAt = Number.isFinite(player.lastMoveAt) ? player.lastMoveAt : now - 100;
  const elapsed = Math.max(MIN_STEP_SECONDS, Math.min(MAX_STEP_SECONDS, (now - previousAt) / 1000));
  const speedLimit = Number.isInteger(player.car) && player.car >= 0 ? VEHICLE_SPEED : WALK_SPEED;
  const maxDistance = speedLimit * elapsed + POSITION_TOLERANCE;
  const dx = x - currentX;
  const dz = z - currentZ;
  const distance = Math.hypot(dx, dz);

  let acceptedX = x;
  let acceptedZ = z;
  if (distance > maxDistance && distance > 0) {
    const scale = maxDistance / distance;
    acceptedX = currentX + dx * scale;
    acceptedZ = currentZ + dz * scale;
  }

  player.x = acceptedX;
  player.z = acceptedZ;
  player.ry = Math.atan2(Math.sin(yaw), Math.cos(yaw));
  player.moving = !!message.moving && Math.hypot(acceptedX - currentX, acceptedZ - currentZ) > 0.04;
  player.lastMoveAt = now;
  return true;
}

module.exports = { applyPlayerMovement };
