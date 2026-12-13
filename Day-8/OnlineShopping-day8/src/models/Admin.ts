import { User } from "./User.js";
import type { ProductOperations } from "../interfaces/ProductOperations.js";

export class Admin extends User implements ProductOperations {

    displayRole(): void {
        console.log(`I am Admin and my name is ${this.name}`);
    }

    addProduct(): void {
        console.log("Admin added a new product successfully");
    }

    updateProduct(): void {
        console.log("Admin updated the product successfully");
    }

    deleteProduct(): void {
        console.log("Admin deleted the product successfully");
    }
}

let a1 = new Admin(102, "Narendra", "nari@gmail.com");

a1.displayRole();
a1.login();
a1.addProduct();
a1.updateProduct();
a1.deleteProduct();
