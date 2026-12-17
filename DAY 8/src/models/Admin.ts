
import { User } from "./User";
import { Product } from "./Product";
import { ProductOperations } from "../interfaces/ProductOperations";

export class Admin extends User implements ProductOperations {

    private products: Product[] = [];

    constructor(userId: number, name: string, email: string) {
        super(userId, name, email);
    }

    displayRole(): void {
        console.log(`${this.name} is an Admin.`);
    }

    addProduct(product: Product): void {
        this.products.push(product);
        console.log("Product added successfully!");
    }

    updateProduct(productId: number, newPrice: number): void {
        const product = this.products.find(
            item => item.getProductId() === productId
        );

        if (product) {
            product.setPrice(newPrice);
            console.log("Product updated successfully!");
        } else {
            console.log("Product not found!");
        }
    }

    deleteProduct(productId: number): void {
        const index = this.products.findIndex(
            item => item.getProductId() === productId
        );

        if (index !== -1) {
            this.products.splice(index, 1);
            console.log("Product deleted successfully!");
        } else {
            console.log("Product not found!");
        }
    }

    viewProducts(): void {
        console.log("\nAvailable Products:");

        if (this.products.length === 0) {
            console.log("No products available.");
            return;
        }

        this.products.forEach(product => {
            product.displayProduct();
            console.log("------------------");
        });
    }

    getProducts(): Product[] {
        return [...this.products];
    }
}