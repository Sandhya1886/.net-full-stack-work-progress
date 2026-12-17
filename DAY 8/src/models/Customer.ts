
import { User } from "./User";

export class Customer extends User {

    constructor(userId: number, name: string, email: string) {
        super(userId, name, email);
    }

    displayRole(): void {
        console.log(`${this.name} is a Customer.`);
        this.showAccountStatus();
    }

    // Method Overloading
    placeOrder(productName: string): void;

    placeOrder(productName: string, quantity: number): void;

    placeOrder(
        productName: string,
        quantity: number,
        couponCode: string
    ): void;

    // Method Implementation
    placeOrder(
        productName: string,
        quantity: number = 1,
        couponCode?: string
    ): void {

        console.log("\nOrder Details");
        console.log("Product:", productName);
        console.log("Quantity:", quantity);

        if (couponCode) {
            console.log("Coupon Code:", couponCode);
        }

        console.log("Order placed successfully!");
    }
}