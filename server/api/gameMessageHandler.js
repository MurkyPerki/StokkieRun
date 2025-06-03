const MessageHandler = require('./messageHandler.js');
class GameMessageHandler extends MessageHandler {

	constructor(io, databaseConnector, rooms) {
		super(io, databaseConnector, rooms);
	}

	handleIncomingMessages(socket) {
		this.#handleIncomingStartGameMessages(socket);
		this.#handleWallDataPackets(socket);
		this.#handlePlayerMovePackets(socket);
	}

	#handleIncomingStartGameMessages(socket) {
		socket.on('start game', (data) => {
			this._rooms[data.roomId].started = true;

			//send a message to all players that the game has started.
			//the client in the specific room can then start the game.
			//other clients can remove the game from the list of active games.
			this._io.emit('start game', { roomId: data.roomId });
		});
	}

	#handleWallDataPackets(socket) {
		socket.on('wall data', (data) => {
			const X = data.x;
			const Y = data.y;
			const WallRotation = data.wallRotation;
			const UserId = data.userId;
			const roomId = socket.roomId;

			//this._io.emit('wall data', { x: X, y: Y, wallRotation: WallRotation, userId: UserId});
			this._io.to(roomId).emit('wall data', { x: X, y: Y, wallRotation: WallRotation, userId: UserId});
		});
	}

	#handlePlayerMovePackets(socket) {
	socket.on('move data', (data) => {
		const x = data.x;
		const y = data.y;
		const userId = socket.userId;
		const roomId = socket.roomId;

	

		this._io.to(roomId).emit('move data', {
			x: x,
			y: y,
			userId: userId
		});
	});
}
	 
	

	
}

module.exports = GameMessageHandler;