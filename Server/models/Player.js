const mongoose = require('mongoose');

const playerSchema = new mongoose.Schema({
    playerId: { type: String, required: true, unique: true },
    characterName: { type: String, required: true },
    email: { type: String, required: true, unique: true },
    password: { type: String, required: true },
    level: { type: Number, default: 1 },
    experience: { type: Number, default: 0 },
    money: { type: Number, default: 5000 },
    health: { type: Number, default: 100 },
    armor: { type: Number, default: 0 },
    hunger: { type: Number, default: 100 },
    thirst: { type: Number, default: 100 },
    position: {
        x: { type: Number, default: 0 },
        y: { type: Number, default: 0 },
        z: { type: Number, default: 0 }
    },
    properties: [{ type: String }],
    vehicles: [{ type: String }],
    weapons: [{ type: String }],
    jobs: [{ type: String }],
    createdAt: { type: Date, default: Date.now },
    updatedAt: { type: Date, default: Date.now }
});

module.exports = mongoose.model('Player', playerSchema);
