
// ===================================
// 1. JAVASCRIPT TOKENS
// ===================================

console.log("===== JAVASCRIPT TOKENS =====");

// Identifiers, keywords and literals
let studentName = "Sandhya";
const college = "ABC Engineering College";
let marks = 90;

// Operators
let total = marks + 10;

// Separators: (), {}, [], ; , .
let student = {
    name: studentName,
    marks: marks
};

// Single-line comment
/* Multi-line comment */

console.log("Name:", studentName);
console.log("College:", college);
console.log("Marks:", marks);
console.log("Total:", total);
console.log("Student:", student);


// ===================================
// 2. VARIABLES
// ===================================

// var: redeclaration and reassignment
var rollNumber = 101;
var rollNumber = 102;
rollNumber = 103;

console.log("Var:", rollNumber);

// let: reassignment allowed
let branch = "CSE";
branch = "CSE AI&ML";

console.log("Let:", branch);

// const: reassignment not allowed
const semester = "4-1";

console.log("Const:", semester);


// ===================================
// 3. HOISTING
// ===================================

// var hoisting
console.log("Var before declaration:", result);
var result = 85;
console.log("Var after declaration:", result);

// let hoisting
try {
    console.log(attendance);
} catch(error) {
    console.log("Let Error:", error.name);
}

let attendance = 90;

// const hoisting
try {
    console.log(section);
} catch(error) {
    console.log("Const Error:", error.name);
}

const section = "A";


// ===================================
// 4. DATA TYPES
// ===================================

console.log("===== DATA TYPES =====");

let number = 100;
let string = "JavaScript";
let boolean = true;
let undefinedValue;
let nullValue = null;
let bigNumber = 12345678901234567890n;
let symbolValue = Symbol("ID");

let objectValue = {
    name: "Sandhya",
    age: 20
};

console.log(number, typeof number);
console.log(string, typeof string);
console.log(boolean, typeof boolean);
console.log(undefinedValue, typeof undefinedValue);
console.log(nullValue, typeof nullValue);
console.log(bigNumber, typeof bigNumber);
console.log(symbolValue, typeof symbolValue);
console.log(objectValue, typeof objectValue);


// ===================================
// 5. ARRAY BUILT-IN FUNCTIONS
// ===================================

console.log("===== ARRAY METHODS =====");

// Array with 10 student names
let students = [
    "Sandhya", "Ravi", "Priya", "Kiran",
    "Anjali", "Rahul", "Divya", "Arjun",
    "Sneha", "Vijay"
];

console.log("Original Array:", students);

// 1. push()
students.push("Manoj");
console.log("Push:", students);

// 2. pop()
students.pop();
console.log("Pop:", students);

// 3. shift()
students.shift();
console.log("Shift:", students);

// 4. unshift()
students.unshift("Suresh");
console.log("Unshift:", students);

// 5. slice()
console.log("Slice:", students.slice(1, 4));

// 6. splice()
let removed = students.splice(2, 2);
console.log("Splice Removed:", removed);
console.log("After Splice:", students);

// 7. indexOf()
console.log("Index of Rahul:", students.indexOf("Rahul"));

// 8. includes()
console.log("Includes Anjali:", students.includes("Anjali"));

// 9. join()
console.log("Join:", students.join(", "));

// 10. concat()
let extraStudents = ["Pooja", "Ramesh"];
console.log("Concat:", students.concat(extraStudents));

// 11. reverse()
console.log("Reverse:", [...students].reverse());

// 12. sort()
console.log("Sort:", [...students].sort());

// 13. forEach()
students.forEach(function(name) {
    console.log("Student:", name);
});

// 14. map()
let greetings = students.map(function(name) {
    return "Welcome " + name;
});
console.log("Map:", greetings);

// 15. filter()
let filtered = students.filter(function(name) {
    return name.length > 5;
});
console.log("Filter:", filtered);

// 16. find()
let found = students.find(function(name) {
    return name.startsWith("S");
});
console.log("Find:", found);


// ===================================
// 6. DISPLAY STUDENT INFORMATION
// ===================================

document.getElementById("name").textContent = studentName;
document.getElementById("roll").textContent = rollNumber;
document.getElementById("branch").textContent = branch;
document.getElementById("college").textContent = college;
document.getElementById("skills").textContent =
    "Java, Python, HTML, CSS, JavaScript, SQL";


// DOM event
function showMessage() {
    document.getElementById("message").textContent =
        "Welcome to Student Information Management!";
}

console.log("Application Completed");
