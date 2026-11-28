'use strict';

const ARRIVAL_MS = Object.freeze({ police: 7000, ambulance: 9000 });
const COOLDOWN_MS = Object.freeze({ police: 45000, ambulance: 90000 });

function createEmergencyDispatch() {
  const active = new Map();
  const cooldowns = new Map();
  let nextId = 1;

  function request({ room, type, subjectId, x, z, now = Date.now(), reason = 'incident' }) {
    if (!room || !subjectId || !Object.prototype.hasOwnProperty.call(ARRIVAL_MS, type)) return null;
    const key = [room, type, subjectId].join(':');
    const previous = cooldowns.get(key) || 0;
    if (previous > now) return null;
    cooldowns.set(key, now + COOLDOWN_MS[type]);
    const event = {
      id: nextId++, room, type, subjectId: String(subjectId),
      x: Number.isFinite(+x) ? +x : 0,
      z: Number.isFinite(+z) ? +z : 0,
      reason: String(reason).slice(0, 40),
      status: 'dispatched',
      createdAt: now,
      arrivalAt: now + ARRIVAL_MS[type]
    };
    active.set(event.id, event);
    return { ...event };
  }

  function process(now = Date.now(), onArrival = () => {}) {
    const arrived = [];
    for (const [id, event] of active) {
      if (event.arrivalAt > now) continue;
      active.delete(id);
      const completed = { ...event, status: 'arrived', arrivedAt: now };
      arrived.push(completed);
      onArrival(completed);
    }
    for (const [key, until] of cooldowns) if (until <= now) cooldowns.delete(key);
    return arrived;
  }

  function snapshot(room) {
    return [...active.values()].filter(event => event.room === room).map(event => ({ ...event }));
  }

  return { request, process, snapshot };
}

module.exports = { createEmergencyDispatch, ARRIVAL_MS, COOLDOWN_MS };
