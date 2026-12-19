
import { Employee } from "./models/Employee";
import Department from "./models/Department";
import { Manager } from "./models/Manager";
import { EmployeeService } from "./services/EmployeeService";

// Union type
type EmployeeId = number | string;

// Function with parameter and return types
function calculateBonus(salary: number): number {
    return salary * 0.10;
}

console.log("===== EMPLOYEE MANAGEMENT SYSTEM =====");

// Create employee objects
const employee1 = new Employee(
    "101",
    "Rahul",
    "rahul@gmail.com",
    25,
    ["Java", "TypeScript", "SQL"]
);

const employee2 = new Employee(
    "102",
    "Priya",
    "priya@gmail.com",
    23,
    ["HTML", "CSS", "JavaScript"]
);

// Create manager object
const manager = new Manager(
    "103",
    "Arun",
    "arun@gmail.com",
    32,
    ["Leadership", "Management"],
    5
);

// Employee service
const service = new EmployeeService();

// Add employees
console.log("\n===== ADD EMPLOYEES =====");

service.addEmployee(employee1);
service.addEmployee(employee2);
service.addEmployee(manager);

// Display employees
console.log("\n===== DISPLAY EMPLOYEES =====");

service.displayEmployees();

// Update salary
console.log("\n===== UPDATE SALARY =====");

service.updateSalary("101", 50000);

// Delete employee
console.log("\n===== DELETE EMPLOYEE =====");

service.deleteEmployee("102");

// Display employees after deletion
service.displayEmployees();

// Department management
console.log("\n===== DEPARTMENT MANAGEMENT =====");

const department = new Department(
    1,
    "Information Technology"
);

department.addEmployee("Rahul");
department.addEmployee("Priya");

department.displayDepartment();

// Manager details
manager.displayManagerDetails();

// Type alias and union type
console.log("\n===== TYPESCRIPT TYPES =====");

const employeeId: EmployeeId = 101;

console.log("Employee ID:", employeeId);

// Bonus calculation
const bonus = calculateBonus(50000);

console.log("Employee Bonus:", bonus);

// Interface and object
const employeeDetails = employee1.getEmployeeDetails();

console.log("\nEmployee Interface Details:");
console.log(employeeDetails);

// Optional property demonstration
const optionalEmployee = {
    id: 104,
    name: "Kiran",
    email: "kiran@gmail.com",
    department: "HR"
};

console.log("Optional Employee:", optionalEmployee);

// Property decorator validation
console.log("\n===== PROPERTY VALIDATION =====");

const testEmployee = new Employee(
    "",
    "",
    "",
    22,
    ["Python"]
);

console.log("Employee ID:", testEmployee.employeeId);
console.log("Employee Name:", testEmployee.employeeName);
console.log("Employee Email:", testEmployee.email);

console.log("\n===== APPLICATION COMPLETED =====");