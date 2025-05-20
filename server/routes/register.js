const express = require("express"); // for handling http requests
const bcrypt = require("bcrypt");  // for password hashing
const MySqlDatabase = require("../framework/utils/mysqlDatabase"); // for mysql database connection

const router = express.Router(); // create express router
const db = new MySqlDatabase(); // create instance of mysql database

// route POST /register
router.post("/register", async (req, res) => {
	const { username, password } = req.body; // get username and password from client

	// check if username and password are provided
	if (!username || !password) {
		return res.status(400).json({ message: "Missing username or password" }); 
	}

	try {
		// check if username already exists
		const result = await db.executePreparedQuery(
			"SELECT * FROM users WHERE username = ?",
			[username]
		);

		// if username already exists, error
		if (result.rows.length > 0) {
			return res.status(409).json({ message: "Username already exists" });
		}

		// hash the password befre saving to db, 10 = salt rounds
		const hashedPassword = await bcrypt.hash(password, 10);

		// save user to bd
		await db.executePreparedQuery(
			"INSERT INTO users (username, password_hash) VALUES (?, ?)",
			[username, hashedPassword]
		);

		// send account created successfully
		res.status(201).json({ message: "Account created" });
	} catch (err) {
		console.error(err);
		res.status(500).json({ message: "Internal server error" });
	}
});

// export route so it can be used in app.js
module.exports = router;
