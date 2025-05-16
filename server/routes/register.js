const express = require("express");
const bcrypt = require("bcrypt");  // voor wachtwoord hashing
const MySqlDatabase = require("../framework/utils/mysqlDatabase");

const router = express.Router();
const db = new MySqlDatabase();

router.post("/register", async (req, res) => {
	const { username, password } = req.body;

	if (!username || !password) {
		return res.status(400).json({ message: "Missing username or password" });
	}

	try {
		// controleer of gebruiker al bestaat
		const result = await db.executePreparedQuery(
			"SELECT * FROM users WHERE username = ?",
			[username]
		);
		if (result.rows.length > 0) {
			return res.status(409).json({ message: "Username already exists" });
		}

		// hash het wachtwoord
		const hashedPassword = await bcrypt.hash(password, 10);

		// voeg toe aan database
		await db.executePreparedQuery(
			"INSERT INTO users (username, password_hash) VALUES (?, ?)",
			[username, hashedPassword]
		);

		res.status(201).json({ message: "Account created" });
	} catch (err) {
		console.error(err);
		res.status(500).json({ message: "Internal server error" });
	}
});

module.exports = router;
