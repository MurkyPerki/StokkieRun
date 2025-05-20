const express = require("express"); // for handling http requests
const bcrypt = require("bcrypt"); // for password hashing
const jwt = require("jsonwebtoken"); // for authnetication tkoens
const MySqlDatabase = require("../framework/utils/mysqlDatabase");

const router = express.Router();
const db = new MySqlDatabase();

// route POST /login
router.post("/login", async (req, res) => {
	const { username, password } = req.body; // get username and password from cleint

	// check if username and password are provided
	if (!username || !password) {
		return res.status(400).json({ message: "Missing username or password" });
	}

	try { // check if user exists in db
		const result = await db.executePreparedQuery(
			"SELECT * FROM users WHERE username = ?",
			[username]
		);

		// if no user, error
		if (result.rows.length === 0) {
			return res.status(401).json({ message: "Invalid credentials" });
		}

		// get user row from result
		const user = result.rows[0];

		// compare password with hashed password in db
		const passwordMatch = await bcrypt.compare(password, user.password_hash);

		// if password does not match, error
		if (!passwordMatch) {
			return res.status(401).json({ message: "Invalid credentials" });
		}

		// create jwt token, 2 hours valid
		const token = jwt.sign(
			{ userId: user.id, username: user.username },
			"secrettestkeyjwt",
			{ expiresIn: "2h" } // token stop na 2 uur
		)

		// send login successful with token
		res.status(200).json({ message: "Login successful", token: token });

	} catch (err) {
		// log error and send internal server error
		console.error(err);
		res.status(500).json({ message: "Internal server error" });
	}
});

// export route so it can be used in app.js
module.exports = router;
