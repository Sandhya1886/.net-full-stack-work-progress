
import { LogClass } from "../decorators/LogClass";
import { Required } from "../decorators/Required";

// Type alias
export type EmployeeStatus = "Active" | "Inactive";

// Interface
export interface EmployeeDetails {
    id: number;
    name: string;
    email: string;
    department: string;
    status?: EmployeeStatus;
}

@LogClass
export class Employee {

    @Required
    public employeeId: string = "";

    @Required
    public employeeName: string = "";

    @Required
    public email: string = "";

    public age: number;
    public isActive: boolean;
    public skills: string[];

    public status: EmployeeStatus;

    constructor(
        employeeId: string,
        employeeName: string,
        email: string,
        age: number,
        skills: string[],
        status: EmployeeStatus = "Active"
    ) {
        this.employeeId = employeeId;
        this.employeeName = employeeName;
        this.email = email;
        this.age = age;
        this.skills = skills;
        this.isActive = true;
        this.status = status;
    }

    displayDetails(): void {
        console.log("\nEmployee Details");
        console.log("ID:", this.employeeId);
        console.log("Name:", this.employeeName);
        console.log("Email:", this.email);
        console.log("Age:", this.age);
        console.log("Skills:", this.skills.join(", "));
        console.log("Status:", this.status);
    }

    getEmployeeDetails(): EmployeeDetails {
        return {
            id: Number(this.employeeId),
            name: this.employeeName,
            email: this.email,
            department: "Not Assigned",
            status: this.status
        };
    }
}