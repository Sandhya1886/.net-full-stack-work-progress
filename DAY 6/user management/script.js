
const API_URL = "https://dummyjson.com/users";

const userContainer = document.getElementById("userContainer");
const loading = document.getElementById("loading");
const errorMessage = document.getElementById("errorMessage");

const searchInput = document.getElementById("searchInput");
const genderFilter = document.getElementById("genderFilter");
const ageFilter = document.getElementById("ageFilter");
const departmentFilter = document.getElementById("departmentFilter");
const sortSelect = document.getElementById("sortSelect");

const prevBtn = document.getElementById("prevBtn");
const nextBtn = document.getElementById("nextBtn");
const pageInfo = document.getElementById("pageInfo");

const refreshBtn = document.getElementById("refreshBtn");

const userModal = document.getElementById("userModal");
const modalBody = document.getElementById("modalBody");
const closeModal = document.getElementById("closeModal");

let users = [];
let currentPage = 1;
const limit = 10;
let totalUsers = 0;

// Fetch users from API
async function fetchUsers() {
    loading.style.display = "block";
    loading.textContent = "Loading users...";
    errorMessage.textContent = "";
    userContainer.innerHTML = "";

    try {
        const response = await fetch(
            `${API_URL}?limit=${limit}&skip=0`
        );

        if (!response.ok) {
            throw new Error("Unable to fetch users from API.");
        }

        const data = await response.json();

        users = data.users;
        totalUsers = data.total;

        updateStatistics();
        populateDepartmentFilter();

        currentPage = 1;
        applyFilters();

    } catch (error) {
        userContainer.innerHTML = "";
        errorMessage.textContent =
            "Error: API is unavailable. Please try again.";
        console.error(error);

    } finally {
        loading.style.display = "none";
    }
}

// Update dashboard statistics
function updateStatistics() {
    document.getElementById("totalUsers").textContent = totalUsers;

    const maleCount = users.filter(
        user => user.gender.toLowerCase() === "male"
    ).length;

    const femaleCount = users.filter(
        user => user.gender.toLowerCase() === "female"
    ).length;

    document.getElementById("maleUsers").textContent = maleCount;
    document.getElementById("femaleUsers").textContent = femaleCount;

    const departments = {};

    users.forEach(user => {
        const department = user.company.department;
        departments[department] = (departments[department] || 0) + 1;
    });

    document.getElementById("totalDepartments").textContent =
        Object.keys(departments).length;

    const departmentStats = document.getElementById("departmentStats");
    departmentStats.innerHTML = "";

    Object.entries(departments).forEach(([name, count]) => {
        const item = document.createElement("div");
        item.className = "department-item";
        item.textContent = `${name}: ${count} users`;
        departmentStats.appendChild(item);
    });
}

// Populate department dropdown
function populateDepartmentFilter() {
    const departments = [
        ...new Set(users.map(user => user.company.department))
    ];

    departmentFilter.innerHTML =
        '<option value="">All Departments</option>';

    departments.forEach(department => {
        const option = document.createElement("option");
        option.value = department;
        option.textContent = department;
        departmentFilter.appendChild(option);
    });
}

// Apply search, filters and sorting
function applyFilters() {
    let filteredUsers = [...users];

    const searchText = searchInput.value.trim().toLowerCase();

    // Search by first name or last name
    if (searchText) {
        filteredUsers = filteredUsers.filter(user =>
            user.firstName.toLowerCase().includes(searchText) ||
            user.lastName.toLowerCase().includes(searchText)
        );
    }

    // Gender filter
    if (genderFilter.value) {
        filteredUsers = filteredUsers.filter(user =>
            user.gender.toLowerCase() === genderFilter.value
        );
    }

    // Age filter
    if (ageFilter.value === "above") {
        filteredUsers = filteredUsers.filter(user => user.age > 30);
    } else if (ageFilter.value === "below") {
        filteredUsers = filteredUsers.filter(user => user.age < 30);
    }

    // Department filter
    if (departmentFilter.value) {
        filteredUsers = filteredUsers.filter(user =>
            user.company.department === departmentFilter.value
        );
    }

    // Sorting
    switch (sortSelect.value) {
        case "first-asc":
            filteredUsers.sort((a, b) =>
                a.firstName.localeCompare(b.firstName)
            );
            break;

        case "first-desc":
            filteredUsers.sort((a, b) =>
                b.firstName.localeCompare(a.firstName)
            );
            break;

        case "age-asc":
            filteredUsers.sort((a, b) => a.age - b.age);
            break;

        case "age-desc":
            filteredUsers.sort((a, b) => b.age - a.age);
            break;
    }

    currentPage = 1;
    displayUsers(filteredUsers);
}

// Display users with pagination
function displayUsers(filteredUsers) {
    userContainer.innerHTML = "";

    const totalPages = Math.max(
        1,
        Math.ceil(filteredUsers.length / limit)
    );

    if (currentPage > totalPages) {
        currentPage = totalPages;
    }

    const startIndex = (currentPage - 1) * limit;
    const pageUsers = filteredUsers.slice(
        startIndex,
        startIndex + limit
    );

    document.getElementById("resultCount").textContent =
        `${filteredUsers.length} users`;

    pageInfo.textContent = `Page ${currentPage} of ${totalPages}`;

    prevBtn.disabled = currentPage === 1;
    nextBtn.disabled = currentPage === totalPages;

    if (pageUsers.length === 0) {
        const message = document.createElement("div");
        message.className = "no-results";
        message.textContent = "No users found.";
        userContainer.appendChild(message);
        return;
    }

    pageUsers.forEach(user => {
        const card = document.createElement("div");
        card.className = "user-card";

        const image = document.createElement("img");
        image.src = user.image;
        image.alt = `${user.firstName} ${user.lastName}`;

        const name = document.createElement("h3");
        name.textContent = `${user.firstName} ${user.lastName}`;

        const email = document.createElement("p");
        email.textContent = user.email;

        const age = document.createElement("p");
        age.textContent = `Age: ${user.age}`;

        const gender = document.createElement("span");
        gender.className = "gender";
        gender.textContent = user.gender;

        const department = document.createElement("p");
        department.textContent = user.company.department;

        const detailsBtn = document.createElement("button");
        detailsBtn.className = "details-btn";
        detailsBtn.textContent = "View Details";

        detailsBtn.addEventListener("click", () => {
            showUserDetails(user);
        });

        card.append(
            image,
            name,
            email,
            age,
            gender,
            department,
            detailsBtn
        );

        userContainer.appendChild(card);
    });
}

// Display complete user details in modal
function showUserDetails(user) {
    modalBody.innerHTML = "";

    const image = document.createElement("img");
    image.src = user.image;
    image.alt = `${user.firstName} ${user.lastName}`;

    const heading = document.createElement("h2");
    heading.textContent = `${user.firstName} ${user.lastName}`;

    const details = [
        ["User ID", user.id],
        ["First Name", user.firstName],
        ["Last Name", user.lastName],
        ["Age", user.age],
        ["Gender", user.gender],
        ["Email", user.email],
        ["Phone", user.phone],
        ["Address", `${user.address.address}, ${user.address.city}, ${user.address.state}, ${user.address.country}`],
        ["Company", user.company.name],
        ["Department", user.company.department],
        ["Job Title", user.company.title]
    ];

    modalBody.append(image, heading);

    details.forEach(([label, value]) => {
        const paragraph = document.createElement("p");
        paragraph.textContent = `${label}: ${value}`;
        modalBody.appendChild(paragraph);
    });

    userModal.style.display = "flex";
}

// Search and filter events
searchInput.addEventListener("input", applyFilters);
genderFilter.addEventListener("change", applyFilters);
ageFilter.addEventListener("change", applyFilters);
departmentFilter.addEventListener("change", applyFilters);
sortSelect.addEventListener("change", applyFilters);

// Pagination events
prevBtn.addEventListener("click", () => {
    if (currentPage > 1) {
        currentPage--;
        displayUsers(getFilteredUsers());
    }
});

nextBtn.addEventListener("click", () => {
    const filteredUsers = getFilteredUsers();
    const totalPages = Math.ceil(filteredUsers.length / limit);

    if (currentPage < totalPages) {
        currentPage++;
        displayUsers(filteredUsers);
    }
});

// Get filtered and sorted users for pagination
function getFilteredUsers() {
    let filteredUsers = [...users];

    const searchText = searchInput.value.trim().toLowerCase();

    if (searchText) {
        filteredUsers = filteredUsers.filter(user =>
            user.firstName.toLowerCase().includes(searchText) ||
            user.lastName.toLowerCase().includes(searchText)
        );
    }

    if (genderFilter.value) {
        filteredUsers = filteredUsers.filter(user =>
            user.gender.toLowerCase() === genderFilter.value
        );
    }

    if (ageFilter.value === "above") {
        filteredUsers = filteredUsers.filter(user => user.age > 30);
    } else if (ageFilter.value === "below") {
        filteredUsers = filteredUsers.filter(user => user.age < 30);
    }

    if (departmentFilter.value) {
        filteredUsers = filteredUsers.filter(user =>
            user.company.department === departmentFilter.value
        );
    }

    switch (sortSelect.value) {
        case "first-asc":
            filteredUsers.sort((a, b) =>
                a.firstName.localeCompare(b.firstName)
            );
            break;
        case "first-desc":
            filteredUsers.sort((a, b) =>
                b.firstName.localeCompare(a.firstName)
            );
            break;
        case "age-asc":
            filteredUsers.sort((a, b) => a.age - b.age);
            break;
        case "age-desc":
            filteredUsers.sort((a, b) => b.age - a.age);
            break;
    }

    return filteredUsers;
}

// Close modal
closeModal.addEventListener("click", () => {
    userModal.style.display = "none";
});

userModal.addEventListener("click", event => {
    if (event.target === userModal) {
        userModal.style.display = "none";
    }
});

// Refresh button
refreshBtn.addEventListener("click", fetchUsers);

// Initial API call
fetchUsers();
