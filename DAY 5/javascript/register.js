
// DOM Selectors
const form = document.getElementById("registerForm");

const fullname = document.getElementById("fullname");
const username = document.getElementById("username");
const email = document.getElementById("email");
const password = document.getElementById("password");
const confirmPassword = document.getElementById("confirmPassword");
const message = document.getElementById("message");

// Property way - Mouse event
document.querySelector("h2").onmouseover = function() {
    this.style.color = "blue";
};

// Event Listener - Keyboard event
username.addEventListener("keyup", function() {
    console.log("Username:", username.value);
});

// Form event
form.addEventListener("submit", function(event) {

    event.preventDefault();

    // Read input values
    let nameValue = fullname.value.trim();
    let userValue = username.value.trim();
    let emailValue = email.value.trim();
    let passValue = password.value;
    let confirmValue = confirmPassword.value;

    // Validate empty fields
    if (
        nameValue === "" ||
        userValue === "" ||
        emailValue === "" ||
        passValue === "" ||
        confirmValue === ""
    ) {
        showMessage("Please fill all fields!", "red");
        return;
    }

    // Email validation
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(emailValue)) {
        showMessage("Enter a valid email!", "red");
        return;
    }

    // Password validation
    if (passValue.length < 6) {
        showMessage("Password must contain 6 characters!", "red");
        return;
    }

    // Confirm password validation
    if (passValue !== confirmValue) {
        showMessage("Passwords do not match!", "red");
        return;
    }

    // Create user object
    let user = {
        fullname: nameValue,
        username: userValue,
        email: emailValue,
        password: passValue
    };

    // Store details in Local Storage
    localStorage.setItem("registeredUser", JSON.stringify(user));

    // Remove old login session if any
    sessionStorage.removeItem("loginSession");

    showMessage("Registration successful!", "green");

    // Create DOM element
    let success = document.createElement("p");
    success.textContent = "Redirecting to Login Page...";
    document.querySelector(".container").appendChild(success);

    // Remove created element on click
    success.addEventListener("click", function() {
        success.remove();
    });

    // Navigate to login page
    setTimeout(function() {
        window.location.href = "login.html";
    }, 1500);

});

// Display message and change CSS dynamically
function showMessage(text, color) {
    message.textContent = text;
    message.style.color = color;
    message.style.fontWeight = "bold";
}

// Attribute way event handling
function changeTitle(element) {
    element.style.color = "green";
}
