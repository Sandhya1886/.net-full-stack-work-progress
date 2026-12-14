
// Retrieve login session
let sessionData = sessionStorage.getItem("loginSession");

// Check whether user is logged in
if (sessionData === null) {

    window.location.replace("login.html");

} else {

    let session = JSON.parse(sessionData);

    // Check login status
    if (session.loggedIn !== true) {

        sessionStorage.removeItem("loginSession");
        window.location.replace("login.html");

    } else {

        // Retrieve registered details
        let storedUser = localStorage.getItem("registeredUser");

        if (storedUser === null) {

            sessionStorage.removeItem("loginSession");
            window.location.replace("login.html");

        } else {

            let user = JSON.parse(storedUser);

            // Verify session belongs to registered user
            if (session.username !== user.username) {
                sessionStorage.removeItem("loginSession");
                window.location.replace("login.html");
            } else {

                // Display welcome message using textContent
                document.getElementById("welcome").textContent =
                    "Welcome, " + user.fullname + "!";

                // Display details using innerHTML
                // Escape user input before inserting HTML
                function escapeHTML(value) {
                    return String(value).replace(/[&<>"']/g, function(char) {
                        return {
                            "&": "&amp;",
                            "<": "&lt;",
                            ">": "&gt;",
                            '"': "&quot;",
                            "'": "&#39;"
                        }[char];
                    });
                }

                document.getElementById("userDetails").innerHTML = `
                    <p><b>Full Name:</b> ${escapeHTML(user.fullname)}</p>
                    <p><b>Username:</b> ${escapeHTML(user.username)}</p>
                    <p><b>Email:</b> ${escapeHTML(user.email)}</p>
                `;
            }
        }
    }
}

// Logout button - Event Listener
document.getElementById("logoutBtn").addEventListener("click", function() {

    // Remove login session
    sessionStorage.removeItem("loginSession");

    // Clear session storage
    sessionStorage.clear();

    alert("Successfully logged out!");

    // Redirect to login page
    window.location.replace("login.html");
});

// Mouse event
document.getElementById("welcome").addEventListener("mouseover", function() {
    this.style.color = "blue";
});
