
import { User } from "./User.js";

export class Customer extends User {

    displayRole(): void {
        console.log(`I am Customer: ${this.name}`);
    }
    placeOrder(productName: string): void;

    placeOrder(productName: string, quantity: number): void;

    placeOrder(productName: string, quantity: number, couponCode: string): void;

    placeOrder(
        productName: string,
        quantity?: number,
        couponCode?: string
    ): void {

        console.log("Order Details");

        console.log(`Customer Name: ${this.name}`);
        console.log(`Product Name: ${productName}`);

        if (quantity !== undefined) {
            console.log(`Quantity: ${quantity}`);
        }

        if (couponCode !== undefined) {
            console.log(`Coupon Code: ${couponCode}`);
        }

        console.log("Order placed successfully!");
    }
}
let c1 = new Customer(101, "Amrutha", "puli@gmail.com");

c1.placeOrder("Laptop");

c1.placeOrder("Mouse", 2);

c1.placeOrder("Keyboard", 3, "SAVE20");
