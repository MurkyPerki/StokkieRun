const MessageHandler = require('./messageHandler.js');
class GameMessageHandler extends MessageHandler {

	constructor(io, databaseConnector, rooms) {
		super(io, databaseConnector, rooms);
	}

	handleIncomingMessages(socket) {
		this.#handleIncomingStartGameMessages(socket);
		this.#handleIncomingTestMessages(socket);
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

	#handleIncomingTestMessages(socket)
	{
		socket.on("test data", (data) => 
		{
			const TestText = data.testText;
			this._io.to(socket.roomId).emit("test data", {testText: TestText});
		});
	}

	#handleIncoming(socket)
	{
		socket.on("test data", (data) => 
		{
			const TestText = data.testText;
			this._io.to(socket.roomId).emit("test data", {testText: TestText});
		});
	}
}

module.exports = GameMessageHandler;