const express = require('express');
const http = require('http');
const socketio = require('socket.io');
const mongoose = require('mongoose');
require('dotenv').config();

const app = express();
const server = http.createServer(app);
const io = socketio(server, {
    cors: {
        origin: "*",
        methods: ["GET", "POST"]
    }
});

const PORT = process.env.PORT || 3000;
const MONGODB_URI = process.env.MONGODB_URI || 'mongodb://localhost:27017/vice-city-rp';

// Middleware
app.use(express.json());
app.use(express.static('public'));

// Connect to MongoDB
mongoose.connect(MONGODB_URI, {
    useNewUrlParser: true,
    useUnifiedTopology: true
}).then(() => {
    console.log('[Server] Connected to MongoDB');
}).catch(err => {
    console.error('[Server] MongoDB connection error:', err);
});

// Routes
app.get('/', (req, res) => {
    res.json({ message: 'Vice City RP Mobile Server Running' });
});

app.get('/api/health', (req, res) => {
    res.json({ status: 'OK', timestamp: new Date() });
});

// Socket.io events
io.on('connection', (socket) => {
    console.log(`[Server] New client connected: ${socket.id}`);

    socket.on('player_joined', (playerData) => {
        console.log(`[Server] Player joined: ${playerData.characterName}`);
        socket.broadcast.emit('player_joined', playerData);
    });

    socket.on('player_position_update', (positionData) => {
        socket.broadcast.emit('player_position_update', positionData);
    });

    socket.on('chat_message', (messageData) => {
        console.log(`[Server] Chat message from ${messageData.playerName}: ${messageData.message}`);
        io.emit('chat_message', messageData);
    });

    socket.on('disconnect', () => {
        console.log(`[Server] Client disconnected: ${socket.id}`);
        socket.broadcast.emit('player_left', { playerId: socket.id });
    });
});

// Start server
server.listen(PORT, () => {
    console.log(`[Server] Vice City RP Server running on port ${PORT}`);
    console.log(`[Server] Database: ${MONGODB_URI}`);
});
