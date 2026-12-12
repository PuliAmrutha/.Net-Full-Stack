import { ShoppingUtils } from "./utils/ShoppingUtils.js";
// Product details
let productName = "Laptop";
let price = 50000;
let quantity = 2;
let discountPercentage = 10;
// Calculate discount
let discount = ShoppingUtils.calculateDiscount(price, discountPercentage);
// Calculate total
let total = ShoppingUtils.calculateTotal(price, quantity);
// Calculate final amount
let finalAmount = total - (discount * quantity);
// Generate Order ID
let orderId = ShoppingUtils.generateOrderId();
// Display details
console.log("------ Order Details ------");
console.log("Order ID:", orderId);
console.log("Product Name:", productName);
console.log("Product Price:", price);
console.log("Quantity:", quantity);
console.log("Discount per Product:", discount);
console.log("Total Price:", total);
console.log("Final Amount:", finalAmount);
//# sourceMappingURL=main.js.map