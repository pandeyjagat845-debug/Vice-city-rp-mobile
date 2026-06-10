# Vice City RP Mobile - API Documentation

## Base URL
```
http://localhost:3000/api
```

## Authentication
All requests require a JWT token in the header:
```
Authorization: Bearer <token>
```

## Endpoints

### Players

#### Create Player
```
POST /players
Content-Type: application/json

{
  "characterName": "John Doe",
  "email": "john@example.com",
  "password": "password123"
}

Response: 201 Created
{
  "playerId": "uuid",
  "characterName": "John Doe",
  "level": 1,
  "money": 5000
}
```

#### Get Player
```
GET /players/:playerId

Response: 200 OK
{
  "playerId": "uuid",
  "characterName": "John Doe",
  "level": 10,
  "money": 25000,
  "properties": [...],
  "vehicles": [...]
}
```

#### Update Player
```
PUT /players/:playerId
Content-Type: application/json

{
  "money": 30000,
  "level": 11
}

Response: 200 OK
```

### Vehicles

#### Get Player Vehicles
```
GET /players/:playerId/vehicles

Response: 200 OK
[
  {
    "vehicleId": "uuid",
    "modelName": "Infernus",
    "color": "#FF0000",
    "health": 100
  }
]
```

#### Purchase Vehicle
```
POST /players/:playerId/vehicles

{
  "modelName": "Banshee"
}

Response: 201 Created
```

### Properties

#### Get Available Properties
```
GET /properties

Response: 200 OK
[
  {
    "propertyId": "uuid",
    "propertyName": "Beach House",
    "location": { "x": 50, "y": 0, "z": 50 },
    "price": 100000
  }
]
```

#### Purchase Property
```
POST /players/:playerId/properties

{
  "propertyId": "uuid"
}

Response: 201 Created
```

### Jobs

#### Get Available Jobs
```
GET /jobs

Response: 200 OK
[
  {
    "jobId": "uuid",
    "jobName": "Taxi Driver",
    "salary": 50
  }
]
```

#### Accept Job
```
POST /players/:playerId/jobs/:jobId

Response: 201 Created
```

#### Complete Job
```
POST /players/:playerId/jobs/:jobId/complete

Response: 200 OK
{
  "reward": 50,
  "experience": 25
}
```

## WebSocket Events

### Player Joined
```javascript
socket.on('player_joined', (playerData) => {
  // Player data: { characterName, level, playerId }
});
```

### Position Update
```javascript
socket.emit('player_position_update', {
  playerId: 'uuid',
  position: { x: 100, y: 0, z: 100 },
  timestamp: Date.now()
});
```

### Chat Message
```javascript
socket.emit('chat_message', {
  playerName: 'John',
  message: 'Hello',
  timestamp: Date.now()
});
```

## Error Responses

```json
{
  "error": "error_code",
  "message": "Detailed error message",
  "status": 400
}
```

### Common Errors
- `401 Unauthorized`: Invalid token
- `404 Not Found`: Resource not found
- `400 Bad Request`: Invalid request format
- `500 Internal Server Error`: Server error
