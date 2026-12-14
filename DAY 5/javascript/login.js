
// DOM Selectors
const form = document.getElementById("loginForm");
const username = document.getElementById("username");
const password = document.getElementById("password");
const message = document.getElementById("message");

// Property way - Click event
form.querySelector("button").onclick = function() {
    console.log("Login button clicked");
};

// Event Listener - Keyboard event
password.addEventListener("keyup", function() {
    console.log("Password entered");
});

// Form submit event
form.addEventListener("submit", function(event) {

    event.preventDefault();

    // Read input values
    let enteredUsername = username.value.trim();
    let enteredPassword = password.value;

    // Validate empty fields
    if (enteredUsername === "" || enteredPassword === "") {
        showMessage("Please enter all details!", "red");
        return;
    }

    // Retrieve user details from Local Storage
    let storedUser = localStorage.getItem("registeredUser");

    if (storedUser === null) {
        showMessage("Please register first!", "red");
        return;
    }

    let user = JSON.parse(storedUser);

    // Check username and password
    if (
        enteredUsername === user.username &&
        enteredPassword === user.password
    ) {

        // Store login session
        sessionStorage.setItem("loginSession", JSON.stringify({
            username: user.username,
            loggedIn: true
        }));

        showMessage("Login successful!", "green");

        // Navigate to home page
        setTimeout(function() {
            window.location.href = "home.html";
        }, 1000);

    } else {
        showMessage("Invalid username or password!", "red");
    }

});

// Display message
function showMessage(text, color) {
    message.textContent = text;
    message.style.color = color;
    message.style.fontWeight = "bold";
}
