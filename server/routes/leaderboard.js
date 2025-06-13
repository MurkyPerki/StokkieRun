
const express = require('express');
const router = express.Router();
const leaderboardService = require('../services/leaderboardService');

// GET leaderboard
router.get('/', async (req, res) => {
    const leaderboard = await leaderboardService.getLeaderboard();
    res.json(leaderboard);
});

// Optional: POST to update player stats
router.post('/update', async (req, res) => {
    const { user_id, rating, games_played, wins, losses } = req.body;
    await leaderboardService.updatePlayerStats(user_id, rating, games_played, wins, losses);
    res.json({ success: true });
});

module.exports = router;
