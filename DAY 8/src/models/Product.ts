
export class Product {
    private productId: number;
    private productName: string;
    private price: number;

    constructor(productId: number, productName: string, price: number) {
        this.productId = productId;
        this.productName = productName;
        this.price = price;
    }

    getProductId(): number {
        return this.productId;
    }

    getProductName(): string {
        return this.productName;
    }

    getPrice(): number {
        return this.price;
    }

    setProductName(name: string): void {
        this.productName = name;
    }

    setPrice(price: number): void {
        if (price < 0) {
            console.log("Price cannot be negative!");
        } else {
            this.price = price;
            console.log("Price updated successfully.");
        }
    }

    displayProduct(): void {
        console.log("Product ID:", this.productId);
        console.log("Product Name:", this.productName);
        console.log("Price:", this.price);
    }
}