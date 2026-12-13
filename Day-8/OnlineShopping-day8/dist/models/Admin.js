import { User } from "./User.js";
export class Admin extends User {
    displayRole() {
        console.log(`I am Admin and my name is ${this.name}`);
    }
    addProduct() {
        console.log("Admin added a new product successfully");
    }
    updateProduct() {
        console.log("Admin updated the product successfully");
    }
    deleteProduct() {
        console.log("Admin deleted the product successfully");
    }
}
let a1 = new Admin(102, "Narendra", "nari@gmail.com");
a1.displayRole();
a1.login();
a1.addProduct();
a1.updateProduct();
a1.deleteProduct();
//# sourceMappingURL=Admin.js.map