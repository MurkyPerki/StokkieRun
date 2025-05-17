const express = require("express");
const bcrypt = require("bcrypt");
const jwt = require("jsonwebtoken");
const MySqlDatabase = require("../framework/utils/mysqlDatabase");

const router = express.Router();
const db = new MySqlDatabase();

router.post("/login", async (req, res) => {
	const { username, password } = req.body;

	if (!username || !password) {
		return res.status(400).json({ message: "Missing username or password" });
	}

	try {
		const result = await db.executePreparedQuery(
			"SELECT * FROM users WHERE username = ?",
			[username]
		);

		if (result.rows.length === 0) {
			return res.status(401).json({ message: "Invalid credentials" });
		}

		const user = result.rows[0];
		const passwordMatch = await bcrypt.compare(password, user.password_hash);

		if (!passwordMatch) {
			return res.status(401).json({ message: "Invalid credentials" });
		}

		const token = jwt.sign(
			{ userId: user.id, username: user.username },
			"secrettestkeyjwt",
			{ expiresIn: "2h" } // token stop na 2 uur
		)

		// Login gelukt!
		res.status(200).json({ message: "Login successful", token: token });
	} catch (err) {
		console.error(err);
		res.status(500).json({ message: "Internal server error" });
	}
});

module.exports = router;
