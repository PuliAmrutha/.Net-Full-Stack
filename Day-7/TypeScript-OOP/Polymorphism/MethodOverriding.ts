class Amazon {
    order(): void {
        console.log("Welcome to Amazon");
    }
}

class Cloths extends Amazon {
    order(): void {
        console.log("Ordering clothes");
    }
}

class Grocessary extends Amazon {
    order(): void {
        console.log("Ordering grocery");
    }
}

class FootWear extends Amazon {
    order(): void {
        console.log("Ordering footwear !!!");
    }
}

class User {
    static buy(a1: Amazon): void {
        a1.order();
    }
}

// Creating objects
let c1 = new Cloths();
let g1 = new Grocessary();
let f1 = new FootWear();

// Calling the static method
User.buy(c1);
User.buy(g1);
User.buy(f1);