# Vice City RP Mobile - Installation Guide

## Prerequisites
- Unity 2021 LTS or later
- Node.js 14+
- MongoDB 5.0+
- Git

## Backend Setup

### 1. Install Dependencies
```bash
cd Server
npm install
```

### 2. Configure Environment
Create a `.env` file in the Server directory:
```
PORT=3000
MONGODB_URI=mongodb://localhost:27017/vice-city-rp
JWT_SECRET=your_secret_key
```

### 3. Start MongoDB
```bash
mongod
```

### 4. Start Backend Server
```bash
npm start
```

Server should be running on `http://localhost:3000`

## Game Setup (Unity)

### 1. Open Unity Project
- Open Unity and navigate to the project root
- Wait for Unity to import all assets

### 2. Configure Server Connection
- In `Assets/Scripts/Network/NetworkManager.cs`, update the server address:
```csharp
private string serverAddress = "localhost:3000";
```

### 3. Build and Run
- For Android: `File > Build Settings > Android > Build and Run`
- For iOS: `File > Build Settings > iOS > Build`
- For PC: `File > Build Settings > PC, Mac & Linux Standalone > Build`

## Troubleshooting

### MongoDB Connection Error
- Ensure MongoDB is running: `mongod`
- Check connection string in `.env`

### Server Not Responding
- Check if port 3000 is available: `netstat -an | grep 3000`
- Restart server with `npm start`

### Game Won't Connect to Server
- Verify server address in NetworkManager.cs
- Check firewall settings
- Ensure server is running
