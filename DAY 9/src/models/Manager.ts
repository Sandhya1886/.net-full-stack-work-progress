
import { Employee } from "./Employee";

export class Manager extends Employee {

    public teamSize: number;

    constructor(
        employeeId: string,
        employeeName: string,
        email: string,
        age: number,
        skills: string[],
        teamSize: number
    ) {
        super(
            employeeId,
            employeeName,
            email,
            age,
            skills
        );

        this.teamSize = teamSize;
    }

    displayManagerDetails(): void {
        console.log("\nManager Details");
        console.log("Manager Name:", this.employeeName);
        console.log("Team Size:", this.teamSize);
    }
}