

const MySqlDatabase = require("../framework/utils/mysqlDatabase"); // for mysql database connection
const db = new MySqlDatabase(); // create instance of mysql database

async function getLeaderboard() {
    // Query for top 10 players by rating
    const result = await db.executePreparedQuery(
        "SELECT user_id, rating, games_played, wins, losses FROM leaderboard ORDER BY rating DESC LIMIT 10",
        []
    );
    return result.rows;
}
async function updatePlayerStats(user_id, rating, games_played, wins, losses) {
    await db.executePreparedQuery(
        `UPDATE leaderboard 
         SET rating = ?, games_played = ?, wins = ?, losses = ?
         WHERE user_id = ?`,
        [rating, games_played, wins, losses, user_id]
    );
}
module.exports = { getLeaderboard, updatePlayerStats };


