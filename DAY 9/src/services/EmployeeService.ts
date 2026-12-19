
import { Employee } from "../models/Employee";
import { LogMethod } from "../decorators/LogMethod";

export class EmployeeService {

    private employees: Employee[] = [];

    @LogMethod
    addEmployee(employee: Employee): void {
        this.employees.push(employee);
        console.log("Employee added successfully!");
    }

    @LogMethod
    updateSalary(
        employeeId: string,
        newSalary: number
    ): void {
        const employee = this.employees.find(
            item => item.employeeId === employeeId
        );

        if (employee && newSalary > 0) {
            console.log(
                `Salary updated for ${employee.employeeName}: ₹${newSalary}`
            );
        } else {
            console.log("Employee not found or invalid salary.");
        }
    }

    @LogMethod
    displayEmployees(): void {
        console.log("\nAll Employees:");

        if (this.employees.length === 0) {
            console.log("No employees available.");
            return;
        }

        this.employees.forEach(employee => {
            employee.displayDetails();
        });
    }

    @LogMethod
    deleteEmployee(employeeId: string): void {
        const index = this.employees.findIndex(
            employee => employee.employeeId === employeeId
        );

        if (index !== -1) {
            this.employees.splice(index, 1);
            console.log("Employee deleted successfully!");
        } else {
            console.log("Employee not found.");
        }
    }
}