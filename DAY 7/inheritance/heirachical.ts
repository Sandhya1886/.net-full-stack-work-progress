
class Vehicle {
    brand: string;

    constructor(brand: string) {
        this.brand = brand;
    }

    start(): void {
        console.log(this.brand + " vehicle is starting");
    }
}

class Car extends Vehicle {
    drive(): void {
        console.log(this.brand + " car is driving");
    }
}

class Bike extends Vehicle {
    ride(): void {
        console.log(this.brand + " bike is riding");
    }
}

const car = new Car("Toyota");
const bike = new Bike("Honda");

car.start();
car.drive();

bike.start();
bike.ride();