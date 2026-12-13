export class Product {
    productId;
    productName;
    price;
    constructor(productId, productName, price) {
        if (price < 0) {
            throw new Error("Price cannot be negative");
        }
        this.productId = productId;
        this.productName = productName;
        this.price = price;
    }
    setProducts(ProductId, ProductName, ProductPrice) {
        if (ProductPrice < 0) {
            throw new Error("Price cannot be negative");
        }
        this.productId = ProductId;
        this.productName = ProductName;
        this.price = ProductPrice;
    }
    getProducts() {
        return {
            ProductId: this.productId,
            ProductName: this.productName,
            Price: this.price
        };
    }
}
let p1 = new Product(105, "Laptop", 200000);
console.log("Before Updating:");
console.log(p1.getProducts());
p1.setProducts(106, "Mouse", 200);
console.log("After Updating:");
console.log(p1.getProducts());
//# sourceMappingURL=Product.js.map