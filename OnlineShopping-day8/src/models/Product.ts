
export class Product {
    private productId: number;
    private productName: string;
    private price: number;

    constructor(productId: number, productName: string, price: number) {
        if (price < 0) {
            throw new Error("Price cannot be negative");
        }

        this.productId = productId;
        this.productName = productName;
        this.price = price;
    }

    public setProducts(
        ProductId: number,
        ProductName: string,
        ProductPrice: number
    ): void {

        if (ProductPrice < 0) {
            throw new Error("Price cannot be negative");
        }

        this.productId = ProductId;
        this.productName = ProductName;
        this.price = ProductPrice;
    }

    public getProducts(): object {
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
